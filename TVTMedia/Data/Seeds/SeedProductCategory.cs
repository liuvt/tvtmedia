using Microsoft.EntityFrameworkCore;
using TVTMedia.Libraries.Models;

namespace TVTMedia.Data.Seeds;

public static class SeedProductCategory
{

    private static readonly DateTime SeedUtc =
            new DateTime(2026, 02, 24, 0, 0, 0, DateTimeKind.Utc);

    // Category IDs cố định (để bạn dùng ổn định)
    private static readonly Guid CatMedia = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid CatAI = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly Guid CatSV = Guid.Parse("33333333-3333-3333-3333-333333333333");
    private static readonly Guid CatHW = Guid.Parse("44444444-4444-4444-4444-444444444444");

    public static async Task SeedEcommerceAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TVTMediaDBContext>();

        // ===== 1) Upsert Categories =====
        var categories = new[]
        {
            new Category
            {
                Id = CatMedia,
                Name = "Công cụ media",
                Slug = "cong-cu-media",
                ParentId = null,
                Description = "Các gói công cụ edit video/thiết kế, template, preset…",
                SortOrder = 1,
                IsActive = true,
                CreatedAt = SeedUtc
            },
            new Category
            {
                Id = CatAI,
                Name = "Tool AI",
                Slug = "tool-ai",
                ParentId = null,
                Description = "Các gói AI video, chatbot, thiết kế, productivity…",
                SortOrder = 2,
                IsActive = true,
                CreatedAt = SeedUtc
            },
            new Category
            {
                Id = CatSV,
                Name = "Server - VPS",
                Slug = "server-vps",
                ParentId = null,
                Description = "Server - VPS hệ thống",
                SortOrder = 3,
                IsActive = true,
                CreatedAt = SeedUtc
            },
            new Category
            {
                Id = CatHW,
                Name = "Phần cứng",
                Slug = "phan-cung",
                ParentId = null,
                Description = "Thiết bị hỗ trợ livestream/creator: micro, đèn, capture card…",
                SortOrder = 4,
                IsActive = true,
                CreatedAt = SeedUtc
            }
        };

        var catIds = categories.Select(x => x.Id).ToList();
        var catDb = await db.Categories.Where(x => catIds.Contains(x.Id)).ToListAsync();

        foreach (var seed in categories)
        {
            var exist = catDb.FirstOrDefault(x => x.Id == seed.Id);
            if (exist is null)
            {
                db.Categories.Add(seed);
            }
            else
            {
                exist.Name = seed.Name;
                exist.Slug = seed.Slug;
                exist.ParentId = seed.ParentId;
                exist.Description = seed.Description;
                exist.SortOrder = seed.SortOrder;
                exist.IsActive = seed.IsActive;

                if (exist.CreatedAt == default) exist.CreatedAt = SeedUtc;
                exist.UpdatedAt = DateTime.UtcNow;
            }
        }

        // ===== 2) Upsert Products =====
        var products = new[]
        {
            new Product
            {
                Id = Guid.Parse("aaaaaaa1-0000-0000-0000-000000000001"),
                CategoryId = CatAI,
                Sku = "AI-GEMINI-PRO-VEO3-PRO-Y1",
                Name = "Gemini Pro + Veo3 Pro (Add fam chính chủ) - Gói năm",
                Slug = "gemini-pro-veo-3-pro-add-fam-goi-nam",
                Price = 428000m,
                SalePrice = null,
                StockQty = 999,
                ThumbnailUrl = "imgs/products/gemini/GeminiPro_VeoPro.png",
                Description =
@"TÓM TẮT:
- Gói: Gemini Pro + Veo3 Pro
- Hình thức: Add fam chính chủ
- Thời hạn: 12 tháng
- Bàn giao: Trong ngày (tuỳ thời điểm)

CHI TIẾT:
- Áp dụng cho tài khoản Gmail của khách hàng.
- Hỗ trợ hướng dẫn sử dụng, kiểm tra trạng thái.
- Bảo hành trong thời hạn sử dụng (theo chính sách shop).",
                IsActive = true,
                CreatedAt = SeedUtc
            },
            new Product
            {
                Id = Guid.Parse("aaaaaaa2-0000-0000-0000-000000000002"),
                CategoryId = CatAI,
                Sku = "AI-GEMINI-ULTRA-VEO3-ULTRA-Y1",
                Name = "Gemini Ultra + Veo3 Ultra (Add fam chính chủ) - Gói năm",
                Slug = "gemini-ultra-veo-3-ultra-add-fam-goi-nam",
                Price = 5992000m,
                SalePrice = null,
                StockQty = 999,
                ThumbnailUrl = "imgs/products/gemini/GeminiUltra_VeoUltra.png",
                Description =
@"TÓM TẮT:
- Gói: Gemini Ultra + Veo3 Ultra
- Hình thức: Add fam chính chủ
- Thời hạn: 12 tháng
- Bàn giao: Trong ngày (tuỳ thời điểm)

CHI TIẾT:
- Áp dụng cho tài khoản Gmail của khách hàng.
- Ưu tiên hỗ trợ kỹ thuật trong quá trình sử dụng.
- Bảo hành trong thời hạn sử dụng (theo chính sách shop).",
                IsActive = true,
                CreatedAt = SeedUtc
            },
            new Product
            {
                Id = Guid.Parse("aaaaaaa2-0000-0000-0000-000000000003"),
                CategoryId = CatAI,
                Sku = "AI-GEMINI-ULTRA-VEO3-ULTRA-M1",
                Name = "Gemini Ultra + Veo3 Ultra (Add fam chính chủ) - Gói tháng",
                Slug = "gemini-ultra-veo-3-ultra-add-fam-goi-thang",
                Price = 856000m,
                SalePrice = null,
                StockQty = 999,
                ThumbnailUrl = "imgs/products/gemini/GeminiUltra_VeoUltra.png",
                Description =
@"TÓM TẮT:
- Gói: Gemini Ultra + Veo3 Ultra
- Hình thức: Add fam chính chủ
- Thời hạn: 30 ngày
- Bàn giao: Trong ngày (tuỳ thời điểm)

CHI TIẾT:
- Áp dụng cho tài khoản Gmail của khách hàng.
- Ưu tiên hỗ trợ kỹ thuật trong quá trình sử dụng.
- Bảo hành trong thời hạn sử dụng (theo chính sách shop).",
                IsActive = true,
                CreatedAt = SeedUtc
            },
            new Product
            {
                Id = Guid.Parse("aaaaaaa3-0000-0000-0000-000000000004"),
                CategoryId = CatAI,
                Sku = "AI-CHATGPT-PLUS-TKCAP-M1",
                Name = "ChatGPT Plus (Tài khoản cấp) - 1 tháng",
                Slug = "chatgpt-plus-tai-khoan-cap-1-thang",
                Price = 220000m,
                SalePrice = null,
                StockQty = 999,
                ThumbnailUrl = "imgs/products/chatgpt/ChatGPT_Plus.png",
                Description =
@"TÓM TẮT:
- Hình thức: Tài khoản cấp
- Thời hạn: 30 ngày
- Bàn giao: Nhanh

CHI TIẾT:
- Không cần thẻ thanh toán.
- Hỗ trợ đăng nhập, kiểm tra trạng thái gói.
- Bảo hành trong thời hạn sử dụng (theo chính sách shop).",
                IsActive = true,
                CreatedAt = SeedUtc
            },
            new Product
            {
                Id = Guid.Parse("aaaaaaa3-0000-0000-0000-000000000005"),
                CategoryId = CatAI,
                Sku = "AI-CHATGPT-PLUS-ADD-FARM",
                Name = "ChatGPT Plus (Add fam chính chủ) - 1 tháng",
                Slug = "chatgpt-plus-add-fam-chinh-chu-1-thang",
                Price = 369000m,
                SalePrice = null,
                StockQty = 999,
                ThumbnailUrl = "imgs/products/chatgpt/ChatGPT_Plus.png",
                Description =
@"TÓM TẮT:
- Hình thức: Tài khoản cấp
- Thời hạn: 30 ngày
- Bàn giao: Nhanh

CHI TIẾT:
- Không cần thẻ thanh toán.
- Hỗ trợ đăng nhập, kiểm tra trạng thái gói.
- Bảo hành trong thời hạn sử dụng (theo chính sách shop).",
                IsActive = true,
                CreatedAt = SeedUtc
            },
            new Product
            {
                Id = Guid.Parse("aaaaaaa4-0000-0000-0000-000000000006"),
                CategoryId = CatMedia,
                Sku = "AI-CANVA-PRO-Y1",
                Name = "Canva Pro - Gói năm",
                Slug = "canva-pro-goi-nam",
                Price = 329000m,
                SalePrice = null,
                StockQty = 999,
                ThumbnailUrl = "imgs/products/canva/Canva_Pro.png",
                Description =
@"TÓM TẮT:
- Gói: Canva Pro
- Thời hạn: 12 tháng
- Bàn giao: Trong ngày

CHI TIẾT:
- Hình thức bàn giao tuỳ gói (add team/add fam hoặc cấp tài khoản).
- Hỗ trợ kỹ thuật cơ bản khi sử dụng.",
                IsActive = true,
                CreatedAt = SeedUtc
            },
            new Product
            {
                Id = Guid.Parse("aaaaaaa5-0000-0000-0000-000000000007"),
                CategoryId = CatMedia,
                Sku = "AI-GROK-SUPER-M1",
                Name = "Grok Super - 1 tháng",
                Slug = "grok-super-1-thang",
                Price = 550000m,
                SalePrice = null,
                StockQty = 999,
                ThumbnailUrl = "imgs/products/grok/Grok_AI.jpg",
                Description =
@"TÓM TẮT:
- Gói: Grok Super
- Thời hạn: 30 ngày
- Bàn giao: Nhanh

CHI TIẾT:
- Hình thức bàn giao tuỳ chính sách (cấp tài khoản / kích hoạt).
- Bảo hành trong thời hạn sử dụng (theo chính sách shop).",
                IsActive = true,
                CreatedAt = SeedUtc
            },
            new Product
            {
                Id = Guid.Parse("bbbbbbb1-0000-0000-0000-000000000008"),
                CategoryId = CatMedia,
                Sku = "MEDIA-CAPCUT-PRO-M1",
                Name = "CapCut Pro - 1 tháng",
                Slug = "capcut-pro-1-thang",
                Price = 85000m,
                SalePrice = null,
                StockQty = 999,
                ThumbnailUrl = "imgs/products/capcut/Capcut_Pro.png",
                Description =
@"TÓM TẮT:
- Gói: CapCut Pro
- Thời hạn: 30 ngày
- Bàn giao: Nhanh

CHI TIẾT:
- Hình thức bàn giao: tài khoản cấp.
- Hỗ trợ kích hoạt & kiểm tra trạng thái.",
                IsActive = true,
                CreatedAt = SeedUtc
            },
            new Product
            {
                Id = Guid.Parse("bbbbbbb2-0000-0000-0000-000000000009"),
                CategoryId = CatMedia,
                Sku = "MEDIA-CAPCUT-PRO-Y1",
                Name = "CapCut Pro - Gói năm",
                Slug = "capcut-pro-goi-nam",
                Price = 428000m,
                SalePrice = 575000m,
                StockQty = 999,
                ThumbnailUrl = "imgs/products/capcut/Capcut_Pro.png",
                Description =
@"TÓM TẮT:
- Gói: CapCut Pro
- Thời hạn: 12 tháng
- Bàn giao: Trong ngày

CHI TIẾT:
- Hình thức bàn giao: tài khoản cấp.
- Bảo hành trong thời hạn sử dụng (theo chính sách shop).",
                IsActive = true,
                CreatedAt = SeedUtc
            }
        };

        var prodIds = products.Select(x => x.Id).ToList();
        var prodDb = await db.Products.Where(x => prodIds.Contains(x.Id)).ToListAsync();

        foreach (var seed in products)
        {
            var exist = prodDb.FirstOrDefault(x => x.Id == seed.Id);
            if (exist is null)
            {
                db.Products.Add(seed);
            }
            else
            {
                exist.CategoryId = seed.CategoryId;
                exist.Sku = seed.Sku;
                exist.Name = seed.Name;
                exist.Slug = seed.Slug;
                exist.Price = seed.Price;
                exist.SalePrice = seed.SalePrice;
                exist.StockQty = seed.StockQty;
                exist.ThumbnailUrl = seed.ThumbnailUrl;
                exist.Description = seed.Description;
                exist.IsActive = seed.IsActive;

                if (exist.CreatedAt == default) exist.CreatedAt = SeedUtc;
                exist.UpdatedAt = DateTime.UtcNow;
            }
        }

        await db.SaveChangesAsync();
    }
}