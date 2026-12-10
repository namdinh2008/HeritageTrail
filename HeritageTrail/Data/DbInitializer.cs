using HeritageTrail.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HeritageTrail.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();

        var canConnect = await db.Database.CanConnectAsync();
        if (canConnect)
        {
            var appliedMigrations = await db.Database.GetAppliedMigrationsAsync();
            if (!appliedMigrations.Any())
            {
                await db.Database.EnsureDeletedAsync();
            }
        }
        await db.Database.MigrateAsync();

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { "Admin", "User" })
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));

        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        const string adminEmail = "admin@heritagetrail.local";
        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin is null)
        {
            admin = new ApplicationUser { UserName = adminEmail, Email = adminEmail, FullName = "HeritageTrail Administrator", EmailConfirmed = true };
            var result = await userManager.CreateAsync(admin, "Admin@12345");
            if (result.Succeeded) await userManager.AddToRoleAsync(admin, "Admin");
        }

        if (!await db.Categories.AnyAsync())
        {
            var culture = new Category { Name = "Di sản văn hoá", Description = "Các di sản có giá trị văn hoá, lịch sử." };
            var nature = new Category { Name = "Di sản thiên nhiên", Description = "Các cảnh quan và di sản thiên nhiên." };
            var mixed = new Category { Name = "Di sản hỗn hợp", Description = "Di sản kết hợp giá trị văn hoá và thiên nhiên." };
            db.Categories.AddRange(culture, nature, mixed);
            await db.SaveChangesAsync();

            db.HeritageSites.AddRange(
                new HeritageSite { Name = "Phố cổ Hội An", ShortDescription = "Đô thị cổ lưu giữ dấu ấn giao thương và giao thoa văn hoá.", Description = "Phố cổ Hội An là một quần thể kiến trúc đô thị cổ được bảo tồn tốt, phản ánh sự giao thoa văn hoá qua nhiều thế kỷ.", Location = "Quảng Nam, Việt Nam", MainImageUrl = "https://images.unsplash.com/photo-1559592413-7cec4d0cae2b?auto=format&fit=crop&w=1000&q=80", IsFeatured = true, CategoryId = culture.Id },
                new HeritageSite { Name = "Vịnh Hạ Long", ShortDescription = "Cảnh quan biển đảo đá vôi đặc sắc của vùng Đông Bắc.", Description = "Vịnh Hạ Long nổi bật với hàng nghìn đảo đá vôi và cảnh quan biển đặc sắc.", Location = "Quảng Ninh, Việt Nam", MainImageUrl = "https://images.unsplash.com/photo-1528127269322-539801943592?auto=format&fit=crop&w=1000&q=80", IsFeatured = true, CategoryId = nature.Id },
                new HeritageSite { Name = "Quần thể Tràng An", ShortDescription = "Cảnh quan núi đá, hang động và các giá trị văn hoá lâu đời.", Description = "Tràng An là quần thể cảnh quan kết hợp hài hoà giữa núi đá, hang động, dòng nước và dấu tích văn hoá.", Location = "Ninh Bình, Việt Nam", MainImageUrl = "https://images.unsplash.com/photo-1573270689103-d7a4e42b609a?auto=format&fit=crop&w=1000&q=80", IsFeatured = true, CategoryId = mixed.Id }
            );
            db.Events.AddRange(
                new Event { Name = "Đêm phố cổ Hội An", Description = "Trải nghiệm không gian phố cổ, đèn lồng và hoạt động văn hoá truyền thống.", Location = "Hội An", VenueName = "Phố cổ Hội An", VenueAddress = "Hội An, Quảng Nam", StartAt = DateTime.UtcNow.AddDays(14), EndAt = DateTime.UtcNow.AddDays(14).AddHours(4), Status = EventStatus.Published, IsFeatured = true, CategoryId = culture.Id },
                new Event { Name = "Ngày hội di sản", Description = "Gặp gỡ, tìm hiểu và kết nối với những câu chuyện di sản Việt Nam.", Location = "Hà Nội", VenueName = "Trung tâm Văn hoá", VenueAddress = "Hà Nội", StartAt = DateTime.UtcNow.AddDays(25), EndAt = DateTime.UtcNow.AddDays(25).AddHours(6), Status = EventStatus.Published, CategoryId = mixed.Id }
            );
            db.GalleryImages.Add(new GalleryImage { Title = "Sắc màu di sản", Description = "Hình ảnh giới thiệu di sản.", ImageUrl = "https://images.unsplash.com/photo-1548013146-72479768bada?auto=format&fit=crop&w=1000&q=80" });
            db.AboutContents.Add(new AboutContent
            {
                Title = "Về HeritageTrail",
                Introduction = "HeritageTrail là nền tảng giới thiệu và khám phá các địa điểm di sản, sự kiện văn hoá và những câu chuyện đáng gìn giữ.",
                Mission = "Lan toả hiểu biết và khuyến khích cộng đồng trân trọng, bảo tồn các giá trị di sản.",
                Vision = "Trở thành điểm kết nối số cho những hành trình khám phá di sản.",
                Values = "Trân trọng · Gìn giữ · Kết nối · Trải nghiệm",
                OriginStory = "Dự án được xây dựng nhằm đưa thông tin di sản Việt Nam đến cộng đồng bằng giao diện số hiện đại.",
                ContactEmail = "contact@heritagetrail.local"
            });
            await db.SaveChangesAsync();
        }
    }
}
