using HeritageTrail.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HeritageTrail.Data;

// Khoi tao DB, chay EF Core Migrations va nap du lieu mau dat chuan de eProject (>= 6 danh muc, >= 20 di san, >= 8 su kien, >= 30 anh Gallery)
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

        // 1. Vai tro va tai khoan mau (Admin & User)
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { "Admin", "User" })
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));

        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        const string adminEmail = "admin@heritagetrail.local";
        if (await userManager.FindByEmailAsync(adminEmail) is null)
        {
            var admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "HeritageTrail Administrator",
                Occupation = "Quản trị hệ thống",
                Organization = "HeritageTrail",
                EmailConfirmed = true
            };
            var res = await userManager.CreateAsync(admin, "Admin@12345");
            if (res.Succeeded) await userManager.AddToRoleAsync(admin, "Admin");
        }

        const string userEmail = "user@heritagetrail.local";
        if (await userManager.FindByEmailAsync(userEmail) is null)
        {
            var member = new ApplicationUser
            {
                UserName = userEmail,
                Email = userEmail,
                FullName = "Nguyễn Minh Anh",
                PhoneNumber = "0909123456",
                DateOfBirth = new DateTime(2002, 8, 20),
                Occupation = "Sinh viên",
                Organization = "Aptech",
                InterestArea = "Temples",
                EmailConfirmed = true
            };
            var res = await userManager.CreateAsync(member, "User@12345");
            if (res.Succeeded) await userManager.AddToRoleAsync(member, "User");
        }

        // 2. Dam bao du 6 danh muc bat buoc theo AGENTS.md: Forts, Palaces, Museums, Temples, Monuments, Others
        var requiredCategories = new (string Name, string Desc)[]
        {
            ("Forts", "Historic forts and defensive structures."),
            ("Palaces", "Royal residences and palace complexes."),
            ("Museums", "Museums preserving heritage artifacts."),
            ("Temples", "Temples, shrines, and religious heritage sites."),
            ("Monuments", "Historic landmarks and architectural ensembles."),
            ("Others", "Other cultural and natural heritage places.")
        };

        foreach (var (name, desc) in requiredCategories)
        {
            var category = await db.Categories.FirstOrDefaultAsync(c => c.Name == name);
            if (category is null)
            {
                db.Categories.Add(new Category { Name = name, Description = desc, IsActive = true });
            }
            else if (category.Description != desc)
            {
                category.Description = desc;
            }
        }
        await db.SaveChangesAsync();

        var legacyCategoryMappings = new Dictionary<string, string>
        {
            ["Di sản văn hoá"] = "Monuments",
            ["Di sản thiên nhiên"] = "Others",
            ["Di sản hỗn hợp"] = "Others"
        };

        foreach (var (legacyName, replacementName) in legacyCategoryMappings)
        {
            var legacyCategory = await db.Categories.FirstOrDefaultAsync(c => c.Name == legacyName);
            var replacementCategory = await db.Categories.FirstOrDefaultAsync(c => c.Name == replacementName);
            if (legacyCategory is null || replacementCategory is null) continue;

            var legacySites = await db.HeritageSites
                .Where(site => site.CategoryId == legacyCategory.Id)
                .ToListAsync();
            foreach (var site in legacySites)
                site.CategoryId = replacementCategory.Id;

            var legacyEvents = await db.Events
                .Where(item => item.CategoryId == legacyCategory.Id)
                .ToListAsync();
            foreach (var item in legacyEvents)
                item.CategoryId = replacementCategory.Id;

            var categoryHistory = await db.CategoryActivityHistories
                .Where(history => history.CategoryId == legacyCategory.Id)
                .ToListAsync();
            foreach (var history in categoryHistory)
                history.CategoryId = replacementCategory.Id;

            db.Categories.Remove(legacyCategory);
        }
        await db.SaveChangesAsync();

        var catMap = await db.Categories.ToDictionaryAsync(c => c.Name, c => c.Id);

        // 3. Dam bao >= 20 di san day du 5 truong (HistoricalBackground, ArchitectureSignificance, RelatedSites)
        var seedSites = new (string Name, string Cat, string Loc, string ShortDesc, string History, string Arch, string Img, bool Featured)[]
        {
            ("Red Fort (Lal Qila)", "Forts", "Delhi, Ấn Độ",
                "Pháo đài đá sa thạch đỏ ở Delhi, từng là nơi ở chính của các hoàng đế Mughal.",
                "Do hoàng đế Mughal Shah Jahan cho xây dựng, hoàn thành năm 1648 khi thủ đô dời về Shahjahanabad. UNESCO công nhận Di sản thế giới năm 2007.",
                "Tường thành đá sa thạch đỏ bao quanh quần thể cung điện, sảnh tiếp kiến và vườn Mughal kết hợp tinh hoa Ba Tư và Ấn Độ.",
                "https://images.unsplash.com/photo-1587474260584-136574528ed5?auto=format&fit=crop&w=1000&q=80", true),
            ("Amer Fort", "Forts", "Jaipur, Rajasthan, Ấn Độ",
                "Pháo đài trên đồi ở Rajasthan, thuộc quần thể Hill Forts of Rajasthan.",
                "Khởi công cuối thế kỷ 16 dưới thời Raja Man Singh I, được UNESCO công nhận Di sản thế giới năm 2013.",
                "Kiến trúc kết hợp Hindu và Mughal với sân lớn, cổng Ganesh Pol và cung điện gương Sheesh Mahal tinh xảo.",
                "https://images.unsplash.com/photo-1599661046289-e31897846e41?auto=format&fit=crop&w=1000&q=80", false),
            ("Thành Nhà Hồ", "Forts", "Thanh Hoá, Việt Nam",
                "Kinh đô bằng đá nguyên khối độc đáo của triều đại nhà Hồ cuối thế kỷ 14.",
                "Hồ Quý Ly cho xây dựng năm 1397 chỉ trong ba tháng; UNESCO công nhận Di sản văn hoá thế giới năm 2011.",
                "Tường thành ghép từ những khối đá vôi xanh nặng hàng chục tấn không dùng chất kết dính, cổng vòm đá cuốn chuẩn xác.",
                "https://images.unsplash.com/photo-1583417319070-4a69db38a482?auto=format&fit=crop&w=1000&q=80", false),
            ("Agra Fort", "Forts", "Agra, Uttar Pradesh, Ấn Độ",
                "Pháo đài hoàng gia đồ sộ bằng đá sa thạch đỏ bên bờ sông Yamuna.",
                "Được hoàng đế Akbar tái thiết từ năm 1565 và là trung tâm quyền lực của đế chế Mughal; UNESCO công nhận năm 1983.",
                "Tường thành dài 2,5km ôm trọn các cung điện cẩm thạch trắng Jahangiri Mahal, Khas Mahal và tháp bát giác nhìn sang Taj Mahal.",
                "https://images.unsplash.com/photo-1548013146-72479768bada?auto=format&fit=crop&w=1000&q=80", false),
            ("Hoàng thành Huế", "Palaces", "Huế, Việt Nam",
                "Quần thể cung điện kinh đô triều Nguyễn, trung tâm Cố đô Huế.",
                "Xây dựng từ năm 1804 dưới thời vua Gia Long, là kinh đô Việt Nam suốt 143 năm (1802–1945); UNESCO công nhận năm 1993.",
                "Bố cục vòng thành Kinh thành – Hoàng thành – Tử Cấm Thành theo phong thuỷ phương Đông với Ngọ Môn và Điện Thái Hoà uy nghi.",
                "https://images.unsplash.com/photo-1559592413-7cec4d0cae2b?auto=format&fit=crop&w=1000&q=80", true),
            ("Mysore Palace", "Palaces", "Mysuru, Karnataka, Ấn Độ",
                "Cung điện hoàng gia của vương triều Wadiyar, biểu tượng kiến trúc miền Nam Ấn Độ.",
                "Cung điện hiện nay được khởi công sau trận hoả hoạn năm 1897 và hoàn thành năm 1912 theo thiết kế của Henry Irwin.",
                "Phong cách Indo-Saracenic hoà trộn mái vòm, cột đá chạm trổ và hàng trăm nghìn bóng đèn rực rỡ trong dịp lễ hội.",
                "https://images.unsplash.com/photo-1600100397608-f010f423b971?auto=format&fit=crop&w=1000&q=80", true),
            ("Hoàng thành Thăng Long", "Palaces", "Hà Nội, Việt Nam",
                "Quần thể di tích gắn với lịch sử kinh đô Thăng Long qua hơn một thiên niên kỷ.",
                "Khởi đầu từ thời Lý năm 1010 và liên tục là trung tâm quyền lực các triều Lý, Trần, Lê; UNESCO công nhận năm 2010.",
                "Nổi bật với Đoan Môn, nền Điện Kính Thiên, Cột cờ Hà Nội và khu khảo cổ 18 Hoàng Diệu với nhiều tầng di chỉ chồng lớp.",
                "https://images.unsplash.com/photo-1555921015-5532091f6026?auto=format&fit=crop&w=1000&q=80", true),
            ("Hawa Mahal", "Palaces", "Jaipur, Rajasthan, Ấn Độ",
                "Cung điện Gió nổi tiếng với mặt tiền hình tổ ong gồm 953 ô cửa sổ nhỏ.",
                "Do Maharaja Sawai Pratap Singh xây dựng năm 1799 nhằm giúp cung nữ quan sát sinh hoạt phố phường bên dưới.",
                "Mặt tiền 5 tầng bằng đá sa thạch hồng và đỏ thiết kế thông gió tự nhiên theo nguyên lý Venturi đầy sáng tạo.",
                "https://images.unsplash.com/photo-1477587458883-47145ed94245?auto=format&fit=crop&w=1000&q=80", false),
            ("National Museum, New Delhi", "Museums", "New Delhi, Ấn Độ",
                "Bảo tàng quốc gia lưu giữ hàng trăm nghìn hiện vật nghệ thuật và khảo cổ Ấn Độ.",
                "Thành lập năm 1949, khởi nguồn từ triển lãm nghệ thuật Ấn Độ tại London và chuyển về dinh Tổng thống rồi trụ sở hiện nay.",
                "Trưng bày xuyên suốt 5.000 năm lịch sử từ văn minh sông Ấn, điêu khắc Gupta đến nghệ thuật trang trí và bản thảo cổ.",
                "https://images.unsplash.com/photo-1565060169194-19fabf63012c?auto=format&fit=crop&w=1000&q=80", false),
            ("Bảo tàng Lịch sử Quốc gia", "Museums", "Hà Nội, Việt Nam",
                "Bảo tàng lưu giữ hệ thống hiện vật lịch sử Việt Nam từ tiền sử đến cận đại.",
                "Tiền thân là Bảo tàng Louis Finot xây dựng năm 1926–1932 do kiến trúc sư Ernest Hébrard thiết kế.",
                "Công trình tiêu biểu của phong cách kiến trúc Đông Dương kết hợp mái ngói truyền thống Việt Nam với bố cục châu Âu.",
                "https://images.unsplash.com/photo-1518998053901-5348d3961a04?auto=format&fit=crop&w=1000&q=80", false),
            ("Bảo tàng Điêu khắc Chăm", "Museums", "Đà Nẵng, Việt Nam",
                "Bảo tàng lưu giữ bộ sưu tập điêu khắc đá Chăm Pa lớn nhất thế giới.",
                "Khởi công năm 1915 và mở cửa năm 1919 theo sáng kiến của Trường Viễn Đông Bác Cổ Pháp.",
                "Không gian trưng bày mở đón ánh sáng tự nhiên với các phòng Mỹ Sơn, Trà Kiệu, Đồng Dương đầy tính biểu tượng.",
                "https://images.unsplash.com/photo-1544531586-fde5298cdd40?auto=format&fit=crop&w=1000&q=80", false),
            ("Văn Miếu - Quốc Tử Giám", "Temples", "Hà Nội, Việt Nam",
                "Quần thể di tích thờ Khổng Tử và là trường đại học đầu tiên của Việt Nam.",
                "Văn Miếu xây dựng năm 1070 thời Lý Thánh Tông; Quốc Tử Giám mở năm 1076. 82 bia Tiến sĩ được UNESCO ghi danh Ký ức Thế giới.",
                "Bố cục 5 khu sân liên hoàn qua Khuê Văn Các, hồ Thiên Quang, vườn bia Tiến sĩ và điện Đại Thành theo kiến trúc gỗ truyền thống.",
                "https://images.unsplash.com/photo-1509030450996-dd1a26dda07a?auto=format&fit=crop&w=1000&q=80", true),
            ("Thánh địa Mỹ Sơn", "Temples", "Quảng Nam, Việt Nam",
                "Quần thể đền tháp gạch nung linh thiêng của vương quốc Chăm Pa cổ.",
                "Hình thành từ thế kỷ 4 đến thế kỷ 13 làm trung tâm tôn giáo lớn nhất của Chăm Pa; UNESCO công nhận năm 1999.",
                "Kỹ thuật xây gạch nung khít mạch độc đáo, trang trí phù điêu thần Shiva, vũ nữ Apsara mang đậm dấu ấn Ấn Độ giáo.",
                "https://images.unsplash.com/photo-1563492065599-3520f775eeed?auto=format&fit=crop&w=1000&q=80", false),
            ("Meenakshi Amman Temple", "Temples", "Madurai, Tamil Nadu, Ấn Độ",
                "Ngôi đền Hindu lịch sử thờ nữ thần Meenakshi và thần Sundareswarar.",
                "Là trung tâm tín ngưỡng và văn hoá lâu đời bậc nhất miền Nam Ấn Độ, phần lớn công trình hiện nay xây dựng thế kỷ 16–17.",
                "Gây ấn tượng mạnh với 14 tháp cổng Gopuram cao vút phủ kín hàng nghìn bức tượng điêu khắc đa sắc màu.",
                "https://images.unsplash.com/photo-1582510003544-4d00b7f74220?auto=format&fit=crop&w=1000&q=80", false),
            ("Konark Sun Temple", "Temples", "Konark, Odisha, Ấn Độ",
                "Đền thờ thần Mặt trời thế kỷ 13 tạo hình như một cỗ xe đá khổng lồ.",
                "Xây dựng khoảng năm 1250 dưới triều vua Narasimhadeva I; UNESCO công nhận Di sản thế giới năm 1984.",
                "24 bánh xe đá chạm khắc tinh vi làm đồng hồ mặt trời cùng bảy con ngựa đá kéo cỗ xe biểu trưng cho dòng chảy thời gian.",
                "https://images.unsplash.com/photo-1590050752117-238cb0fb12b1?auto=format&fit=crop&w=1000&q=80", false),
            ("Taj Mahal", "Monuments", "Agra, Uttar Pradesh, Ấn Độ",
                "Lăng mộ cẩm thạch trắng bên sông Yamuna, tuyệt tác kiến trúc Mughal.",
                "Hoàng đế Shah Jahan xây dựng từ 1632–1653 tưởng nhớ hoàng hậu Mumtaz Mahal; UNESCO công nhận năm 1983.",
                "Đối xứng hoàn hảo với mái vòm củ hành trung tâm, bốn tiểu tháp, nghệ thuật khảm đá quý Pietra Dura và vườn Charbagh.",
                "https://images.unsplash.com/photo-1564507592333-c60657eea523?auto=format&fit=crop&w=1000&q=80", true),
            ("Hampi", "Monuments", "Karnataka, Ấn Độ",
                "Quần thể phế tích hùng vĩ của kinh đô đế chế Vijayanagara thế kỷ 14–16.",
                "Từng là một trong những đô thị giàu có nhất thế giới thời trung đại; UNESCO công nhận Di sản thế giới năm 1986.",
                "Hàng trăm đền đá, cung điện và cỗ xe đá Vittala nằm hài hoà giữa địa hình đá tảng granite kỳ vĩ bên sông Tungabhadra.",
                "https://images.unsplash.com/photo-1590766940554-634a7ed41450?auto=format&fit=crop&w=1000&q=80", false),
            ("Angkor Wat", "Monuments", "Siem Reap, Campuchia",
                "Quần thể đền đài tôn giáo lớn nhất thế giới, kiệt tác của đế chế Khmer.",
                "Xây dựng đầu thế kỷ 12 dưới thời vua Suryavarman II; UNESCO công nhận Di sản thế giới năm 1992.",
                "Năm ngọn tháp hình búp sen tượng trưng núi Meru, bao quanh bởi hào nước rộng và hành lang phù điêu sử thi dài hàng trăm mét.",
                "https://images.unsplash.com/photo-1569154941061-e231b4725ef1?auto=format&fit=crop&w=1000&q=80", false),
            ("Phố cổ Hội An", "Others", "Quảng Nam, Việt Nam",
                "Đô thị cổ lưu giữ trọn vẹn dấu ấn thương cảng quốc tế thế kỷ 15–19.",
                "Từng là thương cảng phồn thịnh nối liền Đông – Tây; UNESCO công nhận Di sản văn hoá thế giới năm 1999.",
                "Nhà cổ mái ngói âm dương, Chùa Cầu, các hội quán và không gian phố đèn lồng mang giá trị kiến trúc dân gian hiếm có.",
                "https://images.unsplash.com/photo-1559592413-7cec4d0cae2b?auto=format&fit=crop&w=1000&q=80", false),
            ("Quần thể Tràng An", "Others", "Ninh Bình, Việt Nam",
                "Di sản hỗn hợp Văn hoá và Thiên nhiên đầu tiên của Đông Nam Á.",
                "Gắn với Cố đô Hoa Lư thế kỷ 10 và di chỉ người tiền sử; UNESCO công nhận năm 2014.",
                "Địa hình karst ngập nước xen lẫn hang động xuyên thuỷ, đền chùa cổ kính và hệ sinh thái tự nhiên nguyên sơ.",
                "https://images.unsplash.com/photo-1573270689103-d7a4e42b609a?auto=format&fit=crop&w=1000&q=80", false)
        };

        var seededCoordinates = new Dictionary<string, (double Latitude, double Longitude)>
        {
            ["Red Fort (Lal Qila)"] = (28.6562, 77.2410),
            ["Amer Fort"] = (26.9855, 75.8513),
            ["Thành Nhà Hồ"] = (20.0733, 105.6043),
            ["Agra Fort"] = (27.1795, 78.0211),
            ["Hoàng thành Huế"] = (16.4698, 107.5786),
            ["Mysore Palace"] = (12.3052, 76.6552),
            ["Hoàng thành Thăng Long"] = (21.0368, 105.8416),
            ["Hawa Mahal"] = (26.9239, 75.8267),
            ["National Museum, New Delhi"] = (28.6118, 77.2195),
            ["Bảo tàng Lịch sử Quốc gia"] = (21.0245, 105.8412),
            ["Bảo tàng Điêu khắc Chăm"] = (16.0605, 108.2237),
            ["Văn Miếu - Quốc Tử Giám"] = (21.0270, 105.8354),
            ["Thánh địa Mỹ Sơn"] = (15.7651, 108.1238),
            ["Meenakshi Amman Temple"] = (9.9195, 78.1193),
            ["Konark Sun Temple"] = (19.8876, 86.0945),
            ["Taj Mahal"] = (27.1751, 78.0421),
            ["Hampi"] = (15.3350, 76.4600),
            ["Angkor Wat"] = (13.4125, 103.8670),
            ["Phố cổ Hội An"] = (15.8801, 108.3380),
            ["Quần thể Tràng An"] = (20.2506, 105.9745)
        };

        foreach (var s in seedSites)
        {
            if (!await db.HeritageSites.AnyAsync(x => x.Name == s.Name))
            {
                db.HeritageSites.Add(new HeritageSite
                {
                    Name = s.Name,
                    CategoryId = catMap[s.Cat],
                    Location = s.Loc,
                    ShortDescription = s.ShortDesc,
                    Description = $"{s.History}\n\n{s.Arch}",
                    HistoricalBackground = s.History,
                    ArchitectureSignificance = s.Arch,
                    MainImageUrl = s.Img,
                    IsFeatured = s.Featured,
                    IsPublished = true,
                    IsDeleted = false
                });
            }
        }
        await db.SaveChangesAsync();

        var sitesWithoutCoordinates = await db.HeritageSites
            .Where(site => !site.IsDeleted && (!site.Latitude.HasValue || !site.Longitude.HasValue))
            .ToListAsync();
        foreach (var site in sitesWithoutCoordinates)
        {
            if (!seededCoordinates.TryGetValue(site.Name, out var coordinates)) continue;
            site.Latitude = coordinates.Latitude;
            site.Longitude = coordinates.Longitude;
        }
        await db.SaveChangesAsync();

        // Bo sung lien ket giua cac cap di san lien quan
        var allSites = await db.HeritageSites.Where(x => !x.IsDeleted).ToListAsync();
        var siteByName = allSites.GroupBy(x => x.Name).ToDictionary(g => g.Key, g => g.First().Id);
        var relatedPairs = new (string A, string B)[]
        {
            ("Taj Mahal", "Red Fort (Lal Qila)"),
            ("Taj Mahal", "Agra Fort"),
            ("Hoàng thành Huế", "Phố cổ Hội An"),
            ("Phố cổ Hội An", "Thánh địa Mỹ Sơn"),
            ("Văn Miếu - Quốc Tử Giám", "Hoàng thành Thăng Long"),
            ("Amer Fort", "Hawa Mahal")
        };

        foreach (var (a, b) in relatedPairs)
        {
            if (siteByName.TryGetValue(a, out var idA) && siteByName.TryGetValue(b, out var idB))
            {
                if (!await db.HeritageSiteRelations.AnyAsync(r => r.SourceSiteId == idA && r.RelatedSiteId == idB))
                    db.HeritageSiteRelations.Add(new HeritageSiteRelation { SourceSiteId = idA, RelatedSiteId = idB });
                if (!await db.HeritageSiteRelations.AnyAsync(r => r.SourceSiteId == idB && r.RelatedSiteId == idA))
                    db.HeritageSiteRelations.Add(new HeritageSiteRelation { SourceSiteId = idB, RelatedSiteId = idA });
            }
        }
        await db.SaveChangesAsync();

        // 4. Dam bao >= 8 su kien chia du 4 nhom Our Programmes
        var seedEvents = new (string Name, string Cat, string Loc, string Venue, string Desc, int DaysAhead, bool Featured)[]
        {
            ("Heritage Walk: Dạo bước Phố cổ Hội An", "Others", "Quảng Nam, Việt Nam", "Phố cổ Hội An",
                "[Heritage Walks] Chuyến đi bộ khám phá kiến trúc nhà cổ, Chùa Cầu và câu chuyện thương cảng thế kỷ 17 cùng chuyên gia.", 10, true),
            ("Triển lãm ảnh: Kiến trúc Mughal & Di sản Đá", "Monuments", "Hà Nội, Việt Nam", "Trung tâm Trưng bày Di sản",
                "[Exhibitions] Trưng bày ảnh tư liệu và mô hình kiến trúc Taj Mahal, Red Fort, Agra Fort với thuyết minh song ngữ.", 18, true),
            ("Hội thảo: Nâng cao nhận thức bảo tồn di sản", "Museums", "Hà Nội, Việt Nam", "Hội trường Bảo tàng Lịch sử",
                "[Heritage Awareness] Chia sẻ phương pháp số hoá tư liệu, bảo tồn kiến trúc gỗ và vai trò của cộng đồng trẻ.", 24, true),
            ("Đêm văn hoá Cố đô: Nhã nhạc & Đèn lồng", "Palaces", "Huế, Việt Nam", "Đại Nội Huế",
                "[Cultural Activities] Hoạt động trình diễn văn hoá cung đình, trải nghiệm thủ công mỹ nghệ truyền thống.", 30, false),
            ("Heritage Walk: Theo dấu kinh thành Thăng Long", "Palaces", "Hà Nội, Việt Nam", "Hoàng thành Thăng Long",
                "[Heritage Walks] Hành trình tìm hiểu các tầng văn hoá khảo cổ Lý – Trần – Lê tại khu di tích trung tâm.", 36, false),
            ("Triển lãm: Điêu khắc Chăm Pa & Đền tháp Mỹ Sơn", "Temples", "Đà Nẵng, Việt Nam", "Bảo tàng Điêu khắc Chăm",
                "[Exhibitions] Giới thiệu bộ sưu tập phù điêu sa thạch và kỹ thuật xây tháp gạch nung Chăm Pa cổ.", 42, false),
            ("Workshop: Kỹ năng ghi chép & chụp ảnh di sản", "Forts", "Thanh Hoá, Việt Nam", "Thành Nhà Hồ",
                "[Heritage Awareness] Hướng dẫn học sinh, sinh viên cách khảo sát hiện trường và lưu trữ hồ sơ di sản.", 48, false),
            ("Ngày hội Giao lưu Văn hoá Di sản Á Đông", "Temples", "Hà Nội, Việt Nam", "Văn Miếu - Quốc Tử Giám",
                "[Cultural Activities] Trải nghiệm thư pháp, giới thiệu âm nhạc dân gian và giao lưu cộng đồng yêu di sản.", 55, false)
        };

        foreach (var ev in seedEvents)
        {
            if (!await db.Events.AnyAsync(e => e.Name == ev.Name))
            {
                db.Events.Add(new Event
                {
                    Name = ev.Name,
                    CategoryId = catMap[ev.Cat],
                    Location = ev.Loc,
                    VenueName = ev.Venue,
                    VenueAddress = ev.Loc,
                    Description = ev.Desc,
                    StartAt = DateTime.UtcNow.AddDays(ev.DaysAhead),
                    EndAt = DateTime.UtcNow.AddDays(ev.DaysAhead).AddHours(4),
                    Status = EventStatus.Published,
                    IsFeatured = ev.Featured
                });
            }
        }
        await db.SaveChangesAsync();

        // 5. Dam bao >= 30 anh trong Gallery (gan voi cac di san trong DB)
        var currentGalleryCount = await db.GalleryImages.CountAsync();
        if (currentGalleryCount < 30 && allSites.Count > 0)
        {
            var captions = new[]
            {
                "Toàn cảnh kiến trúc",
                "Chi tiết chạm khắc cổ",
                "Góc nhìn di sản lúc hoàng hôn"
            };
            int needed = 30 - currentGalleryCount;
            for (int i = 0; i < needed; i++)
            {
                var site = allSites[i % allSites.Count];
                var suffix = captions[(i / allSites.Count) % captions.Length];
                db.GalleryImages.Add(new GalleryImage
                {
                    Title = $"{site.Name} — {suffix}",
                    Description = $"Hình ảnh tư liệu ghi lại vẻ đẹp kiến trúc và không gian văn hoá tại {site.Name} ({site.Location}).",
                    ImageUrl = site.MainImageUrl ?? "/images/placeholder.svg",
                    HeritageSiteId = site.Id,
                    TakenAt = DateTime.UtcNow.AddDays(-(i * 3))
                });
            }
            await db.SaveChangesAsync();
        }

        // 6. Dam bao AboutContent co du 6 muc con + thong tin Contact Us
        var about = await db.AboutContents.FirstOrDefaultAsync();
        if (about is null)
        {
            db.AboutContents.Add(new AboutContent
            {
                Title = "Về HeritageTrail",
                Introduction = "HeritageTrail là nền tảng thông tin tập trung về các di sản lịch sử, kiến trúc và văn hoá, kết nối cộng đồng qua các chương trình bảo tồn.",
                WhatWeDo = "Biên soạn hồ sơ lịch sử – kiến trúc chuẩn xác cho hàng chục di sản thuộc 6 danh mục và tổ chức 4 nhóm chương trình cộng đồng.",
                Mission = "Lan toả hiểu biết, khơi dậy niềm tự hào và khuyến khích thế hệ trẻ chung tay bảo tồn di sản.",
                OurTeam = "Đội ngũ sinh viên, nhà nghiên cứu văn hoá và lập trình viên tâm huyết xây dựng kho tư liệu di sản mở.",
                OurAchievements = "Số hoá hơn 20 hồ sơ di sản tiêu biểu, xây dựng thư viện hơn 30 ảnh tư liệu và kết nối cộng đồng yêu di sản.",
                OurSupporters = "Các bảo tàng, trung tâm văn hoá, giảng viên hướng dẫn và cộng đồng tình nguyện viên Heritage Walks.",
                ReadAboutUs = "HeritageTrail ra đời với mục tiêu trở thành điểm dừng chân tin cậy duy nhất giúp mọi người tìm hiểu, đặt câu hỏi và chia sẻ vẻ đẹp di sản.",
                Vision = "Trở thành nền tảng lưu trữ và khám phá di sản số hàng đầu cho cộng đồng.",
                Values = "Chuẩn xác · Gìn giữ · Kết nối · Lan toả",
                OriginStory = "Khởi nguồn từ đồ án eProject nhằm đưa tri thức di sản đến gần hơn với cộng đồng.",
                ContactEmail = "contact@heritagetrail.local",
                ContactPhone = "024 3800 1234",
                ContactAddress = "Số 8 Tôn Thất Thuyết, Cầu Giấy, Hà Nội"
            });
            await db.SaveChangesAsync();
        }
        else if (string.IsNullOrWhiteSpace(about.WhatWeDo))
        {
            about.WhatWeDo = "Biên soạn hồ sơ lịch sử – kiến trúc chuẩn xác cho các di sản thuộc 6 danh mục và tổ chức 4 nhóm chương trình cộng đồng.";
            about.OurTeam = "Đội ngũ nghiên cứu văn hoá, biên tập nội dung và phát triển nền tảng số tâm huyết với công tác bảo tồn di sản.";
            about.OurAchievements = "Số hoá hơn 20 hồ sơ di sản tiêu biểu, thư viện hơn 30 ảnh tư liệu và tổ chức chuỗi sự kiện Heritage Walks.";
            about.OurSupporters = "Các bảo tàng, trung tâm văn hoá, trường đại học và tình nguyện viên yêu di sản.";
            about.ReadAboutUs = about.OriginStory ?? "HeritageTrail ra đời nhằm kết nối tri thức di sản với cộng đồng bằng giao diện số hiện đại.";
            about.ContactPhone ??= "024 3800 1234";
            about.ContactAddress ??= "Số 8 Tôn Thất Thuyết, Cầu Giấy, Hà Nội";
            await db.SaveChangesAsync();
        }

        // 7. Nap du lieu mau cho Other Heritage Locations neu chua co
        if (!await db.OtherLocations.AnyAsync())
        {
            db.OtherLocations.AddRange(
                new OtherLocation
                {
                    Name = "Văn phòng HeritageTrail",
                    Address = "Hà Nội, Việt Nam",
                    Description = "Nơi tiếp nhận câu hỏi nghiên cứu, đăng ký chương trình Heritage Walks và kết nối tình nguyện viên.",
                    ImageUrl = "https://images.unsplash.com/photo-1513635269975-59663e0ac1ad?auto=format&fit=crop&w=800&q=80",
                    IsActive = true
                },
                new OtherLocation
                {
                    Name = "Trung tâm trưng bày tư liệu di sản",
                    Address = "Huế, Việt Nam",
                    Description = "Không gian trưng bày ảnh tư liệu, bản vẽ kiến trúc và tổ chức các buổi triển lãm chuyên đề.",
                    ImageUrl = "https://images.unsplash.com/photo-1565060169194-19fabf63012c?auto=format&fit=crop&w=800&q=80",
                    IsActive = true
                }
            );
            await db.SaveChangesAsync();
        }
    }
}
