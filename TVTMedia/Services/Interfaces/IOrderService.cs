using TVTMedia.Libraries.Entities;

namespace TVTMedia.Services.Interfaces;
public interface IOrderService
{
    // Tạo đơn hàng mới, trả về chi tiết đơn hàng vừa tạo
    Task<OrderDetailDto> CreateAsync(OrderCreateDto dto, CancellationToken ct = default);
    // Lấy chi tiết đơn hàng theo ID, chỉ trả về null nếu không tìm thấy đơn hàng
    Task<OrderDetailDto?> GetDetailAsync(Guid orderId, CancellationToken ct = default);
    // Lấy danh sách đơn hàng của user, có phân trang và filter theo trạng thái đơn hàng, trạng thái thanh toán, khoảng thời gian
    Task<PagedResult<OrderDetailDto>> ListAsync(OrderListQueryDto q, CancellationToken ct = default);

    // Cập nhật trạng thái đơn hàng và trạng thái thanh toán, trả về true nếu cập nhật thành công, false nếu không tìm thấy đơn hàng
    Task<bool> UpdateStatusAsync(Guid orderId, short orderStatus, short paymentStatus, CancellationToken ct = default);
    // Hủy đơn hàng, chỉ cho phép hủy nếu đơn hàng chưa hoàn thành hoặc đã thanh toán, trả về true nếu hủy thành công, false nếu không tìm thấy đơn hàng hoặc không thể hủy
    Task<bool> CancelAsync(Guid orderId, CancellationToken ct = default);
    // Thống kê đơn hàng của user theo năm (tổng đơn, tổng tiền, trung bình mỗi đơn)
    Task<OrderUserStatsDto> GetUserStatsAsync(string userId, int year, CancellationToken ct = default);
}
