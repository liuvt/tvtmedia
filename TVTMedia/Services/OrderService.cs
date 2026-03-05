using Microsoft.EntityFrameworkCore;
using TVTMedia.Data;
using TVTMedia.Libraries.Entities;
using TVTMedia.Libraries.Models;
using TVTMedia.Services.Interfaces;

namespace TVTMedia.Services;

public class OrderService : IOrderService
{
    private readonly IDbContextFactory<TVTMediaDBContext> _dbFactory;

    public OrderService(IDbContextFactory<TVTMediaDBContext> dbFactory)
        => _dbFactory = dbFactory;

    public async Task<OrderDetailDto> CreateAsync(OrderCreateDto dto, CancellationToken ct = default)
    {
        if (dto.Items is null || dto.Items.Count == 0)
            throw new InvalidOperationException("Order must have at least 1 item.");

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        await using var tx = await db.Database.BeginTransactionAsync(ct);

        // Load products needed
        var productIds = dto.Items.Select(x => x.ProductId).Distinct().ToList();
        var products = await db.Products
            .Where(p => productIds.Contains(p.Id) && p.IsActive)
            .ToListAsync(ct);

        if (products.Count != productIds.Count)
            throw new InvalidOperationException("One or more products not found / inactive.");

        // Validate qty + stock
        foreach (var it in dto.Items)
        {
            if (it.Quantity <= 0) throw new InvalidOperationException("Quantity must be > 0.");

            var p = products.First(x => x.Id == it.ProductId);
            if (p.StockQty < it.Quantity)
                throw new InvalidOperationException($"Not enough stock for SKU {p.Sku}. Available={p.StockQty}, Need={it.Quantity}");
        }

        // Create Order
        var order = new Order
        {
            Id = Guid.NewGuid(),
            UserId = dto.UserId,
            OrderCode = GenerateOrderCode(), // unique best-effort
            OrderStatus = 1,   // Pending
            PaymentStatus = 1, // Unpaid
            PaymentMethod = string.IsNullOrWhiteSpace(dto.PaymentMethod) ? "COD" : dto.PaymentMethod.Trim(),

            CustomerName = dto.CustomerName.Trim(),
            CustomerPhone = dto.CustomerPhone.Trim(),
            ShippingAddress = dto.ShippingAddress.Trim(),
            Note = dto.Note,

            ShippingFee = dto.ShippingFee,
            DiscountTotal = dto.DiscountTotal,
            CreatedAt = DateTime.UtcNow
        };

        // Create items (snapshot pricing)
        decimal subTotal = 0;
        foreach (var it in dto.Items)
        {
            var p = products.First(x => x.Id == it.ProductId);
            var unitPrice = p.SalePrice ?? p.Price;
            var lineTotal = unitPrice * it.Quantity;

            subTotal += lineTotal;

            order.Items.Add(new DetailOrder
            {
                Id = Guid.NewGuid(),
                OrderId = order.Id,
                ProductId = p.Id,
                ProductName = p.Name,
                Sku = p.Sku,
                UnitPrice = unitPrice,
                Quantity = it.Quantity,
                LineTotal = lineTotal,
                CreatedAt = DateTime.UtcNow
            });

            // Trừ kho ngay khi đặt (chiến lược MVP)
            p.StockQty -= it.Quantity;
            p.UpdatedAt = DateTime.UtcNow;
        }

        order.SubTotal = subTotal;
        order.GrandTotal = subTotal - order.DiscountTotal + order.ShippingFee;

        db.Orders.Add(order);
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        return await GetDetailAsync(order.Id, ct) ?? throw new InvalidOperationException("Created order not found.");
    }

    public async Task<OrderDetailDto?> GetDetailAsync(Guid orderId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var order = await db.Orders.AsNoTracking()
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == orderId, ct);

        if (order is null) return null;

        return new OrderDetailDto(
            order.Id,
            order.OrderCode,
            order.UserId,
            order.OrderStatus,
            order.PaymentStatus,
            order.PaymentMethod,
            order.SubTotal,
            order.DiscountTotal,
            order.ShippingFee,
            order.GrandTotal,
            order.CustomerName,
            order.CustomerPhone,
            order.ShippingAddress,
            order.Note,
            order.CreatedAt,
            order.Items
                .OrderBy(x => x.CreatedAt)
                .Select(x => new OrderItemDto(
                    x.ProductId,
                    x.Sku,
                    x.ProductName,
                    x.UnitPrice,
                    x.Quantity,
                    x.LineTotal
                ))
                .ToList()
        );
    }

    public async Task<PagedResult<OrderDetailDto>> ListAsync(OrderListQueryDto q, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var query = db.Orders.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(q.UserId))
            query = query.Where(x => x.UserId == q.UserId);

        if (q.OrderStatus is not null)
            query = query.Where(x => x.OrderStatus == q.OrderStatus);

        if (q.PaymentStatus is not null)
            query = query.Where(x => x.PaymentStatus == q.PaymentStatus);

        if (q.FromUtc is not null)
            query = query.Where(x => x.CreatedAt >= q.FromUtc);

        if (q.ToUtc is not null)
            query = query.Where(x => x.CreatedAt <= q.ToUtc);

        var total = await query.CountAsync(ct);

        var orders = await query
            .OrderByDescending(x => x.CreatedAt)
            .Skip((q.Page - 1) * q.PageSize)
            .Take(q.PageSize)
            .Select(x => new OrderDetailDto(
                x.Id,
                x.OrderCode,
                x.UserId,
                x.OrderStatus,
                x.PaymentStatus,
                x.PaymentMethod,
                x.SubTotal,
                x.DiscountTotal,
                x.ShippingFee,
                x.GrandTotal,
                x.CustomerName,
                x.CustomerPhone,
                x.ShippingAddress,
                x.Note,
                x.CreatedAt,
                Array.Empty<OrderItemDto>() // list page: không include items để nhẹ
            ))
            .ToListAsync(ct);

        return new PagedResult<OrderDetailDto>(orders, q.Page, q.PageSize, total);
    }

    public async Task<bool> UpdateStatusAsync(Guid orderId, short orderStatus, short paymentStatus, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var order = await db.Orders.FirstOrDefaultAsync(x => x.Id == orderId, ct);
        if (order is null) return false;

        order.OrderStatus = orderStatus;
        order.PaymentStatus = paymentStatus;

        // Optional timestamps
        if (paymentStatus == 2 && order.PaidAt is null) order.PaidAt = DateTime.UtcNow; // Paid
        if (orderStatus == 3 && order.ShippedAt is null) order.ShippedAt = DateTime.UtcNow; // Shipping
        if (orderStatus == 4 && order.CompletedAt is null) order.CompletedAt = DateTime.UtcNow; // Completed
        if (orderStatus == 5 && order.CancelledAt is null) order.CancelledAt = DateTime.UtcNow; // Cancelled

        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> CancelAsync(Guid orderId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        await using var tx = await db.Database.BeginTransactionAsync(ct);

        var order = await db.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == orderId, ct);

        if (order is null) return false;

        // Nếu đã completed thì tuỳ policy, ở đây chặn:
        if (order.OrderStatus == 4) throw new InvalidOperationException("Cannot cancel a completed order.");

        // hoàn kho
        var productIds = order.Items.Select(i => i.ProductId).Distinct().ToList();
        var products = await db.Products.Where(p => productIds.Contains(p.Id)).ToListAsync(ct);

        foreach (var it in order.Items)
        {
            var p = products.First(x => x.Id == it.ProductId);
            p.StockQty += it.Quantity;
            p.UpdatedAt = DateTime.UtcNow;
        }

        order.OrderStatus = 5;   // Cancelled
        order.CancelledAt = DateTime.UtcNow;

        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return true;
    }

    private static string GenerateOrderCode()
        => $"OD{DateTime.UtcNow:yyyyMMddHHmmss}{Random.Shared.Next(100, 999)}";


    //Provider user order stats for dashboard (filter by year, monthly breakdown)
    public async Task<OrderUserStatsDto> GetUserStatsAsync(string userId, int year, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        // danh sách năm có đơn (để dropdown)
        var years = await db.Orders.AsNoTracking()
            .Where(o => o.UserId == userId)
            .Select(o => o.CreatedAt.Year)
            .Distinct()
            .OrderByDescending(y => y)
            .ToListAsync(ct);

        if (years.Count == 0)
        {
            years = new List<int> { DateTime.UtcNow.Year };
        }

        if (!years.Contains(year))
            year = years[0];

        var from = new DateTime(year, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var to = from.AddYears(1);

        var baseQuery = db.Orders.AsNoTracking()
            .Where(o => o.UserId == userId && o.CreatedAt >= from && o.CreatedAt < to);

        var totalOrders = await baseQuery.CountAsync(ct);

        var cancelledOrders = await baseQuery.Where(o => o.OrderStatus == 5).CountAsync(ct);
        var completedOrders = await baseQuery.Where(o => o.OrderStatus == 4).CountAsync(ct);

        var paidOrdersQuery = baseQuery.Where(o => o.PaymentStatus == 2);
        var paidOrders = await paidOrdersQuery.CountAsync(ct);
        var paidAmountTotal = await paidOrdersQuery.SumAsync(o => (decimal?)o.GrandTotal, ct) ?? 0m;

        // monthly group
        var monthAgg = await baseQuery
            .GroupBy(o => o.CreatedAt.Month)
            .Select(g => new
            {
                Month = g.Key,
                Total = g.Count(),
                Cancelled = g.Count(x => x.OrderStatus == 5),
                Completed = g.Count(x => x.OrderStatus == 4),
                PaidCount = g.Count(x => x.PaymentStatus == 2),
                PaidAmount = g.Where(x => x.PaymentStatus == 2).Sum(x => (decimal?)x.GrandTotal) ?? 0m
            })
            .ToListAsync(ct);

        // fill 12 months
        var monthly = Enumerable.Range(1, 12)
            .Select(m =>
            {
                var x = monthAgg.FirstOrDefault(a => a.Month == m);
                return new OrderMonthStatDto(
                    Year: year,
                    Month: m,
                    TotalOrders: x?.Total ?? 0,
                    CancelledOrders: x?.Cancelled ?? 0,
                    CompletedOrders: x?.Completed ?? 0,
                    PaidOrders: x?.PaidCount ?? 0,
                    PaidAmount: x?.PaidAmount ?? 0m
                );
            })
            .ToList();

        return new OrderUserStatsDto(
            AvailableYears: years,
            Year: year,
            TotalOrders: totalOrders,
            CancelledOrders: cancelledOrders,
            CompletedOrders: completedOrders,
            PaidOrders: paidOrders,
            PaidAmountTotal: paidAmountTotal,
            Monthly: monthly
        );
    }
}
