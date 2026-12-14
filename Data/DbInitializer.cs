using HeritageTrail.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HeritageTrail.Data;

// Initializes the database, applies EF Core migrations, and seeds standard eProject sample data
// (>= 6 categories, >= 20 heritage sites, >= 8 events across 4 programmes, >= 30 gallery images).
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

        // 1. Seed Roles and default Admin / User accounts
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { "Admin", "User" })
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));

        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        const string adminEmail = "admin@heritagetrail.local";
        var existingAdmin = await userManager.FindByEmailAsync(adminEmail);
        if (existingAdmin is null)
        {
            var admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "HeritageTrail Administrator",
                Occupation = "System Administrator",
                Organization = "HeritageTrail",
                EmailConfirmed = true
            };
            var res = await userManager.CreateAsync(admin, "Admin@12345");
            if (res.Succeeded) await userManager.AddToRoleAsync(admin, "Admin");
        }
        else if (existingAdmin.Occupation == "Quản trị hệ thống")
        {
            existingAdmin.Occupation = "System Administrator";
            await userManager.UpdateAsync(existingAdmin);
        }

        const string userEmail = "user@heritagetrail.local";
        var existingUser = await userManager.FindByEmailAsync(userEmail);
        if (existingUser is null)
        {
            var member = new ApplicationUser
            {
                UserName = userEmail,
                Email = userEmail,
                FullName = "Minh Anh Nguyen",
                PhoneNumber = "0909123456",
                DateOfBirth = new DateTime(2002, 8, 20),
                Occupation = "Student",
                Organization = "Aptech Computer Education",
                InterestArea = "Temples",
                EmailConfirmed = true
            };
            var res = await userManager.CreateAsync(member, "User@12345");
            if (res.Succeeded) await userManager.AddToRoleAsync(member, "User");
        }
        else if (existingUser.Occupation == "Sinh viên")
        {
            existingUser.FullName = "Minh Anh Nguyen";
            existingUser.Occupation = "Student";
            existingUser.Organization = "Aptech Computer Education";
            await userManager.UpdateAsync(existingUser);
        }

        // 2. Ensure the exact 6 required categories: Forts, Palaces, Museums, Temples, Monuments, Others
        var requiredCategories = new (string Name, string Desc)[]
        {
            ("Forts", "Historic fortresses, citadels, and defensive ramparts"),
            ("Palaces", "Royal palaces, imperial complexes, and court residences"),
            ("Museums", "Museums preserving archaeological artifacts and cultural archives"),
            ("Temples", "Sacred temples, sanctuaries, and spiritual architecture"),
            ("Monuments", "Iconic monuments, memorials, and architectural ensembles"),
            ("Others", "Historic towns, cultural landscapes, and mixed heritage sites")
        };

        foreach (var (name, desc) in requiredCategories)
        {
            var existingCat = await db.Categories.FirstOrDefaultAsync(c => c.Name == name);
            if (existingCat is null)
            {
                db.Categories.Add(new Category { Name = name, Description = desc, IsActive = true });
            }
            else
            {
                existingCat.Description = desc;
                existingCat.IsActive = true;
            }
        }
        await db.SaveChangesAsync();

        var catMap = await db.Categories.ToDictionaryAsync(c => c.Name, c => c.Id);

        // Clean up legacy Vietnamese categories if present in an older DB instance
        var legacyCategoryNames = new[] { "Di sản văn hoá", "Di sản thiên nhiên", "Di sản hỗn hợp" };
        var legacyCategories = await db.Categories
            .Where(c => legacyCategoryNames.Contains(c.Name))
            .ToListAsync();
        if (legacyCategories.Count > 0)
        {
            var legacyIds = legacyCategories.Select(c => c.Id).ToList();
            var fallbackCatId = catMap["Others"];
            var monumentCatId = catMap["Monuments"];

            var legacySites = await db.HeritageSites.Where(s => legacyIds.Contains(s.CategoryId)).ToListAsync();
            foreach (var site in legacySites)
            {
                site.CategoryId = site.Name.Contains("Tràng An", StringComparison.OrdinalIgnoreCase) ||
                                  site.Name.Contains("Trang An", StringComparison.OrdinalIgnoreCase)
                    ? fallbackCatId
                    : monumentCatId;
            }

            var legacyEvents = await db.Events.Where(e => legacyIds.Contains(e.CategoryId)).ToListAsync();
            foreach (var ev in legacyEvents)
            {
                ev.CategoryId = fallbackCatId;
            }

            var legacyHistories = await db.CategoryActivityHistories.Where(h => legacyIds.Contains(h.CategoryId)).ToListAsync();
            if (legacyHistories.Count > 0)
            {
                db.CategoryActivityHistories.RemoveRange(legacyHistories);
            }

            await db.SaveChangesAsync();
            db.Categories.RemoveRange(legacyCategories);
            await db.SaveChangesAsync();

            catMap = await db.Categories.ToDictionaryAsync(c => c.Name, c => c.Id);
        }

        // 3. Seed >= 20 Heritage Sites with all 5 required fields (including HistoricalBackground & ArchitectureSignificance)
        var seedSites = new (string Name, string LegacyName, string Cat, string Loc, string ShortDesc, string History, string Arch, string Img, bool Featured)[]
        {
            ("Red Fort (Lal Qila)", "Red Fort (Lal Qila)", "Forts", "Delhi, India",
                "Monumental red sandstone fortress in Delhi that served as the primary residence of the Mughal emperors.",
                "Commissioned by Mughal Emperor Shah Jahan and completed in 1648 when the imperial capital shifted to Shahjahanabad. Inscribed as a UNESCO World Heritage Site in 2007.",
                "Massive red sandstone ramparts enclose audience halls, marble pavilions, and Persian-inspired charbagh gardens blending Timurid, Persian, and Indian architectural traditions.",
                "https://images.unsplash.com/photo-1587474260584-136574528ed5?auto=format&fit=crop&w=1000&q=80", true),
            ("Amer Fort", "Amer Fort", "Forts", "Jaipur, Rajasthan, India",
                "Hilltop Rajput fortress overlooking Maota Lake, part of the Hill Forts of Rajasthan ensemble.",
                "Constructed in the late 16th century under Raja Man Singh I and expanded by successive rulers; recognized as a UNESCO World Heritage Site in 2013.",
                "Combines Hindu Rajput and Mughal artistry across four grand courtyards, the painted Ganesh Pol gateway, and the glittering Sheesh Mahal (Mirror Palace).",
                "https://images.unsplash.com/photo-1599661046289-e31897846e41?auto=format&fit=crop&w=1000&q=80", false),
            ("Ho Dynasty Citadel", "Thành Nhà Hồ", "Forts", "Thanh Hoa, Vietnam",
                "Rare late-14th-century stone citadel built as the imperial capital of the Ho Dynasty.",
                "Constructed in 1397 under Ho Quy Ly in just three months to serve as Dai Ngu's political and military center; designated a UNESCO World Heritage Site in 2011.",
                "Engineered from massive interlocking green limestone blocks weighing up to 20 tons without mortar, featuring monumental arched stone gates.",
                "https://images.unsplash.com/photo-1583417319070-4a69db38a482?auto=format&fit=crop&w=1000&q=80", false),
            ("Agra Fort", "Agra Fort", "Forts", "Agra, Uttar Pradesh, India",
                "Grand red sandstone royal fortress along the banks of the Yamuna River near the Taj Mahal.",
                "Rebuilt in red sandstone by Emperor Akbar starting in 1565 and expanded in white marble by Shah Jahan; inscribed as a UNESCO World Heritage Site in 1983.",
                "A 2.5-kilometer fortified perimeter enclosing the Jahangiri Mahal, Khas Mahal, Diwan-i-Khas, and the octagonal Musamman Burj tower facing the Taj Mahal.",
                "https://images.unsplash.com/photo-1548013146-72479768bada?auto=format&fit=crop&w=1000&q=80", false),
            ("Imperial City of Hue", "Hoàng thành Huế", "Palaces", "Hue, Vietnam",
                "Walled imperial palace complex of the Nguyen Dynasty along the Perfume River.",
                "Founded in 1804 under Emperor Gia Long, serving as Vietnam's imperial capital for 143 years (1802–1945); recognized as a UNESCO World Heritage Site in 1993.",
                "Designed according to Eastern geomancy with three concentric enclosures—Citadel, Imperial City, and Forbidden Purple City—highlighted by the Noon Gate and Thai Hoa Palace.",
                "https://images.unsplash.com/photo-1559592413-7cec4d0cae2b?auto=format&fit=crop&w=1000&q=80", true),
            ("Mysore Palace", "Mysore Palace", "Palaces", "Mysuru, Karnataka, India",
                "Historic royal residence of the Wadiyar dynasty and an architectural icon of southern India.",
                "Rebuilt between 1897 and 1912 after a fire destroyed the earlier wooden palace, designed by British architect Henry Irwin for the royal family of Mysore.",
                "A celebrated Indo-Saracenic masterpiece uniting domes, carved granite colonnades, stained-glass ceilings, and illuminated arches during the Dasara festival.",
                "https://images.unsplash.com/photo-1600100397608-f010f423b971?auto=format&fit=crop&w=1000&q=80", true),
            ("Imperial Citadel of Thang Long", "Hoàng thành Thăng Long", "Palaces", "Hanoi, Vietnam",
                "Millennium-old royal citadel complex reflecting successive dynasties in Hanoi.",
                "Established in 1010 under the Ly Dynasty and continuously occupied as the seat of Vietnamese royal courts through the Tran and Le dynasties; UNESCO listed in 2010.",
                "Noted for the Doan Mon gate, Kinh Thien Palace foundations, Hanoi Flag Tower, and layered archaeological relics at 18 Hoang Dieu.",
                "https://images.unsplash.com/photo-1555921015-5532091f6026?auto=format&fit=crop&w=1000&q=80", true),
            ("Hawa Mahal", "Hawa Mahal", "Palaces", "Jaipur, Rajasthan, India",
                "Iconic Palace of Winds featuring a five-story honeycomb facade with 953 latticed windows.",
                "Built in 1799 by Maharaja Sawai Pratap Singh so royal court ladies could observe everyday street festivals unseen from outside.",
                "Crafted from pink and red sandstone using natural Venturi-effect airflow through intricately carved jharokha windows to cool the interior.",
                "https://images.unsplash.com/photo-1477587458883-47145ed94245?auto=format&fit=crop&w=1000&q=80", false),
            ("National Museum, New Delhi", "National Museum, New Delhi", "Museums", "New Delhi, India",
                "India's premier national museum housing over 200,000 artworks and archaeological treasures.",
                "Inaugurated in 1949 following a landmark exhibition of Indian art in London, initially housed at Rashtrapati Bhavan before moving to its current Janpath building.",
                "Showcases 5,000 years of civilization spanning Harappan artifacts, Gupta sculptures, miniature paintings, textiles, and ancient manuscripts.",
                "https://images.unsplash.com/photo-1566127444979-b3d2b654e3d7?auto=format&fit=crop&w=1000&q=80", false),
            ("Vietnam National Museum of History", "Bảo tàng Lịch sử Quốc gia", "Museums", "Hanoi, Vietnam",
                "National historical museum preserving artifacts from prehistoric Vietnam to the modern era.",
                "Originally built between 1926 and 1932 as the Musee Louis Finot by French architect Ernest Hebrard.",
                "A landmark of Indochine architecture harmonizing traditional tiered Vietnamese tiled roofs with symmetrical European gallery layouts.",
                "https://images.unsplash.com/photo-1518998053901-5348d3961a04?auto=format&fit=crop&w=1000&q=80", false),
            ("Museum of Cham Sculpture", "Bảo tàng Điêu khắc Chăm", "Museums", "Da Nang, Vietnam",
                "Specialized museum holding the world's largest collection of ancient Champa sandstone sculpture.",
                "Founded in 1915 and opened in 1919 through the initiative of the French School of the Far East (EFEO).",
                "Open-air sunlit galleries organized by archaeological provenance—including My Son, Tra Kieu, and Dong Duong—highlighting classical Cham relief motifs.",
                "https://images.unsplash.com/photo-1544531586-fde5298cdd40?auto=format&fit=crop&w=1000&q=80", false),
            ("Temple of Literature (Van Mieu)", "Văn Miếu - Quốc Tử Giám", "Temples", "Hanoi, Vietnam",
                "Historic Confucian temple and Vietnam's first national university.",
                "Founded in 1070 under Emperor Ly Thanh Tong, with the Imperial Academy added in 1076; its 82 Doctoral Stelae are inscribed on UNESCO's Memory of the World Register.",
                "Organized across five tranquil walled courtyards featuring the Khue Van Cac pavilion, Well of Heavenly Clarity, stone turtle stelae, and traditional timber halls.",
                "https://images.unsplash.com/photo-1509030450996-dd1a26dda07a?auto=format&fit=crop&w=1000&q=80", true),
            ("My Son Sanctuary", "Thánh địa Mỹ Sơn", "Temples", "Quang Nam, Vietnam",
                "Cluster of sacred fired-brick Hindu temple towers built by the ancient Champa kingdom.",
                "Developed between the 4th and 13th centuries as the spiritual and ceremonial capital of Champa; inscribed as a UNESCO World Heritage Site in 1999.",
                "Renowned for seamless mortarless fired-brick masonry adorned with sandstone carvings of Shiva, Apsara dancers, and mythic creatures.",
                "https://images.unsplash.com/photo-1563492065599-3520f775eeed?auto=format&fit=crop&w=1000&q=80", false),
            ("Meenakshi Amman Temple", "Meenakshi Amman Temple", "Temples", "Madurai, Tamil Nadu, India",
                "Historic Dravidian Hindu temple complex dedicated to Goddess Meenakshi and Lord Sundareswarar.",
                "A major spiritual and cultural heart of Tamil Nadu for centuries, with most of its present monumental structures built during the 16th and 17th centuries.",
                "Celebrated for 14 towering polychrome gopuram gateways covered in thousands of sculpted deities, plus the Hall of a Thousand Pillars.",
                "https://images.unsplash.com/photo-1582510003544-4d00b7f74220?auto=format&fit=crop&w=1000&q=80", false),
            ("Konark Sun Temple", "Konark Sun Temple", "Temples", "Konark, Odisha, India",
                "13th-century stone temple dedicated to the Sun God Surya, sculpted as a colossal ceremonial chariot.",
                "Commissioned around 1250 CE by King Narasimhadeva I of the Eastern Ganga dynasty; designated a UNESCO World Heritage Site in 1984.",
                "Features 24 intricately carved stone wheels functioning as sundials and seven spirited stone horses symbolizing the passage of time.",
                "https://images.unsplash.com/photo-1590050752117-238cb0fb12b1?auto=format&fit=crop&w=1000&q=80", false),
            ("Taj Mahal", "Taj Mahal", "Monuments", "Agra, Uttar Pradesh, India",
                "Ivory-white marble mausoleum on the southern bank of the Yamuna River, a pinnacle of Mughal architecture.",
                "Commissioned in 1632 by Emperor Shah Jahan in memory of Empress Mumtaz Mahal and completed in 1653; inscribed by UNESCO in 1983.",
                "Masterpiece of bilateral symmetry crowned by an onion dome, framed by four minarets, pietra dura semi-precious stone inlay, and reflecting charbagh gardens.",
                "https://images.unsplash.com/photo-1564507592333-c60657eea523?auto=format&fit=crop&w=1000&q=80", true),
            ("Hampi", "Hampi", "Monuments", "Karnataka, India",
                "Monumental stone ruins of Vijayanagara, the 14th–16th century imperial capital of southern India.",
                "Once one of the richest trading cities of the medieval world; inscribed as a UNESCO World Heritage Site in 1986.",
                "Hundreds of granite temples, royal enclosures, and the iconic Vittala stone chariot set dramatically among boulder-strewn hills along the Tungabhadra River.",
                "https://images.unsplash.com/photo-1590766940554-634a7ed41450?auto=format&fit=crop&w=1000&q=80", false),
            ("Angkor Wat", "Angkor Wat", "Monuments", "Siem Reap, Cambodia",
                "World's largest religious monument and the crowning architectural achievement of the Khmer Empire.",
                "Built in the early 12th century under King Suryavarman II as a state temple and mausoleum; recognized as a UNESCO World Heritage Site in 1992.",
                "Five lotus-bud towers representing Mount Meru surrounded by a vast moat and galleries covered in hundreds of meters of epic sandstone bas-reliefs.",
                "https://images.unsplash.com/photo-1528181304800-259b08848526?auto=format&fit=crop&w=1000&q=80", false),
            ("Hoi An Ancient Town", "Phố cổ Hội An", "Others", "Quang Nam, Vietnam",
                "Exceptionally well-preserved Southeast Asian trading port dating from the 15th to 19th centuries.",
                "Flourished as an international maritime hub linking East and West; designated a UNESCO World Heritage Site in 1999.",
                "Characterized by timber-frame merchant shophouses, yin-yang tiled roofs, assembly halls, lantern-lit alleys, and the Japanese Covered Bridge.",
                "https://images.unsplash.com/photo-1559592413-7cec4d0cae2b?auto=format&fit=crop&w=1000&q=80", false),
            ("Trang An Landscape Complex", "Quần thể Tràng An", "Others", "Ninh Binh, Vietnam",
                "Southeast Asia's first UNESCO mixed Cultural and Natural World Heritage property.",
                "Closely linked to the 10th-century Hoa Lu ancient capital and prehistoric cave dwellings; inscribed by UNESCO in 2014.",
                "Dramatic flooded limestone karst peaks threaded by navigable waterways, grottoes, ancient pagodas, and rich biodiversity.",
                "https://images.unsplash.com/photo-1573270689103-d7a4e42b609a?auto=format&fit=crop&w=1000&q=80", false)
        };

        var seededCoordinates = new Dictionary<string, (double Latitude, double Longitude)>
        {
            ["Red Fort (Lal Qila)"] = (28.6562, 77.2410),
            ["Amer Fort"] = (26.9855, 75.8513),
            ["Ho Dynasty Citadel"] = (20.0733, 105.6043),
            ["Agra Fort"] = (27.1795, 78.0211),
            ["Imperial City of Hue"] = (16.4698, 107.5786),
            ["Mysore Palace"] = (12.3052, 76.6552),
            ["Imperial Citadel of Thang Long"] = (21.0368, 105.8416),
            ["Hawa Mahal"] = (26.9239, 75.8267),
            ["National Museum, New Delhi"] = (28.6118, 77.2195),
            ["Vietnam National Museum of History"] = (21.0245, 105.8412),
            ["Museum of Cham Sculpture"] = (16.0605, 108.2237),
            ["Temple of Literature (Van Mieu)"] = (21.0270, 105.8354),
            ["My Son Sanctuary"] = (15.7651, 108.1238),
            ["Meenakshi Amman Temple"] = (9.9195, 78.1193),
            ["Konark Sun Temple"] = (19.8876, 86.0945),
            ["Taj Mahal"] = (27.1751, 78.0421),
            ["Hampi"] = (15.3350, 76.4600),
            ["Angkor Wat"] = (13.4125, 103.8670),
            ["Hoi An Ancient Town"] = (15.8801, 108.3380),
            ["Trang An Landscape Complex"] = (20.2506, 105.9745)
        };

        foreach (var s in seedSites)
        {
            var existing = await db.HeritageSites.FirstOrDefaultAsync(x => x.Name == s.Name || x.Name == s.LegacyName);
            if (existing is null)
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
            else
            {
                existing.Name = s.Name;
                existing.CategoryId = catMap[s.Cat];
                existing.Location = s.Loc;
                existing.ShortDescription = s.ShortDesc;
                existing.Description = $"{s.History}\n\n{s.Arch}";
                existing.HistoricalBackground = s.History;
                existing.ArchitectureSignificance = s.Arch;
                existing.MainImageUrl = s.Img;
                existing.IsFeatured = s.Featured;
                existing.IsPublished = true;
            }
        }
        await db.SaveChangesAsync();

        // Remove any extra legacy Vietnamese-only demo site if duplicated under an older seed
        var extraLegacySites = await db.HeritageSites
            .Where(s => s.Name.Contains("Vịnh Hạ Long") || s.Name.Contains("Cố đô Huế"))
            .ToListAsync();
        foreach (var legacySite in extraLegacySites)
        {
            legacySite.IsDeleted = true;
            legacySite.IsPublished = false;
        }
        if (extraLegacySites.Count > 0) await db.SaveChangesAsync();

        // Populate coordinates for all seeded sites missing Latitude/Longitude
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

        // Seed bidirectional Related Heritage Sites links
        var allSites = await db.HeritageSites.Where(x => !x.IsDeleted && x.IsPublished).ToListAsync();
        var siteByName = allSites.GroupBy(x => x.Name).ToDictionary(g => g.Key, g => g.First().Id);
        var relatedPairs = new (string A, string B)[]
        {
            ("Taj Mahal", "Red Fort (Lal Qila)"),
            ("Taj Mahal", "Agra Fort"),
            ("Imperial City of Hue", "Hoi An Ancient Town"),
            ("Hoi An Ancient Town", "My Son Sanctuary"),
            ("Temple of Literature (Van Mieu)", "Imperial Citadel of Thang Long"),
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

        // 4. Ensure >= 8 Events spanning all 4 "Our Programmes" types
        var seedEvents = new (string Name, string LegacyName, string Cat, string Loc, string Venue, string Desc, int DaysAhead, bool Featured)[]
        {
            ("Heritage Walk: Strolling Through Hoi An Ancient Town", "Heritage Walk: Dạo bước Phố cổ Hội An", "Others", "Quang Nam, Vietnam", "Hoi An Ancient Town",
                "[Heritage Walks] Guided walking tour exploring 17th-century merchant houses, the Japanese Covered Bridge, and maritime trade stories with conservation experts.", 10, true),
            ("Photo Exhibition: Mughal Architecture & Stone Monuments", "Triển lãm ảnh: Kiến trúc Mughal & Di sản Đá", "Monuments", "Hanoi, Vietnam", "Heritage Exhibition Center",
                "[Exhibitions] Curated archival photography and architectural models of the Taj Mahal, Red Fort, and Agra Fort with expert commentary.", 18, true),
            ("Symposium: Advancing Youth Heritage Awareness", "Hội thảo: Nâng cao nhận thức bảo tồn di sản", "Museums", "Hanoi, Vietnam", "National History Museum Hall",
                "[Heritage Awareness] Interactive talks on digital archiving, timber monument conservation, and how students can actively safeguard living heritage.", 24, true),
            ("Imperial Cultural Night: Court Music & Lantern Craft", "Đêm văn hoá Cố đô: Nhã nhạc & Đèn lồng", "Palaces", "Hue, Vietnam", "Hue Imperial Citadel",
                "[Cultural Activities] Evening showcase of traditional royal court music, artisan demonstrations, and community heritage storytelling.", 30, false),
            ("Heritage Walk: Tracing the Citadel of Thang Long", "Heritage Walk: Theo dấu kinh thành Thăng Long", "Palaces", "Hanoi, Vietnam", "Imperial Citadel of Thang Long",
                "[Heritage Walks] Curated archaeological walk examining layered Ly, Tran, and Le dynasty foundations in central Hanoi.", 36, false),
            ("Exhibition: Champa Sandstone Sculpture & My Son Towers", "Triển lãm: Điêu khắc Chăm Pa & Đền tháp Mỹ Sơn", "Temples", "Da Nang, Vietnam", "Museum of Cham Sculpture",
                "[Exhibitions] Special exhibition highlighting classical Cham bas-reliefs and ancient mortarless brick temple engineering.", 42, false),
            ("Workshop: Field Documentation & Heritage Photography", "Workshop: Kỹ năng ghi chép & chụp ảnh di sản", "Forts", "Thanh Hoa, Vietnam", "Ho Dynasty Citadel",
                "[Heritage Awareness] Hands-on workshop equipping students and volunteers with field sketching, archival logging, and architectural photography skills.", 48, false),
            ("Asian Cultural Heritage Community Festival", "Ngày hội Giao lưu Văn hoá Di sản Á Đông", "Temples", "Hanoi, Vietnam", "Temple of Literature (Van Mieu)",
                "[Cultural Activities] Calligraphy demonstrations, traditional folk music, and cultural exchange celebrating shared Asian heritage.", 55, false)
        };

        foreach (var ev in seedEvents)
        {
            var existingEv = await db.Events.FirstOrDefaultAsync(e => e.Name == ev.Name || e.Name == ev.LegacyName);
            if (existingEv is null)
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
            else
            {
                existingEv.Name = ev.Name;
                existingEv.CategoryId = catMap[ev.Cat];
                existingEv.Location = ev.Loc;
                existingEv.VenueName = ev.Venue;
                existingEv.VenueAddress = ev.Loc;
                existingEv.Description = ev.Desc;
                existingEv.IsFeatured = ev.Featured;
            }
        }
        await db.SaveChangesAsync();

        // Hide any extra older Vietnamese demo events that are not part of the 8 standard English events
        var validEventNames = seedEvents.Select(e => e.Name).ToHashSet();
        var legacyExtraEvents = await db.Events
            .Where(e => !validEventNames.Contains(e.Name) && (e.Name.Contains("Hội thảo") || e.Name.Contains("Triển lãm") || e.Name.Contains("Đi bộ") || e.Name.Contains("Di sản")))
            .ToListAsync();
        foreach (var le in legacyExtraEvents)
        {
            le.Status = EventStatus.Unpublished;
            le.IsFeatured = false;
        }
        if (legacyExtraEvents.Count > 0) await db.SaveChangesAsync();

        // 5. Ensure >= 30 Gallery Images in English with valid URLs
        var captions = new[]
        {
            "Architectural Panorama",
            "Historic Stone & Carving Detail",
            "Golden Hour Heritage View"
        };
        var existingGallery = await db.GalleryImages.OrderBy(g => g.Id).ToListAsync();
        if (existingGallery.Count < 30 && allSites.Count > 0)
        {
            int needed = 30 - existingGallery.Count;
            for (int i = 0; i < needed; i++)
            {
                var site = allSites[i % allSites.Count];
                var suffix = captions[(i / allSites.Count) % captions.Length];
                db.GalleryImages.Add(new GalleryImage
                {
                    Title = $"{site.Name} — {suffix}",
                    Description = $"Archival photograph capturing the architectural beauty and cultural atmosphere of {site.Name} ({site.Location}).",
                    ImageUrl = site.MainImageUrl ?? "/images/placeholder.svg",
                    HeritageSiteId = site.Id,
                    TakenAt = DateTime.UtcNow.AddDays(-(i * 3))
                });
            }
            await db.SaveChangesAsync();
            existingGallery = await db.GalleryImages.OrderBy(g => g.Id).ToListAsync();
        }

        // Normalize existing seeded gallery items to English & valid image URLs
        var siteById = allSites.ToDictionary(s => s.Id, s => s);
        bool galleryChanged = false;
        for (int i = 0; i < existingGallery.Count; i++)
        {
            var g = existingGallery[i];
            if (g.HeritageSiteId.HasValue && siteById.TryGetValue(g.HeritageSiteId.Value, out var linkedSite))
            {
                var suffix = captions[(i / Math.Max(allSites.Count, 1)) % captions.Length];
                var newTitle = $"{linkedSite.Name} — {suffix}";
                var newDesc = $"Archival photograph capturing the architectural beauty and cultural atmosphere of {linkedSite.Name} ({linkedSite.Location}).";
                var newUrl = linkedSite.MainImageUrl ?? "/images/placeholder.svg";

                if (g.Title != newTitle || g.Description != newDesc || g.ImageUrl != newUrl)
                {
                    g.Title = newTitle;
                    g.Description = newDesc;
                    g.ImageUrl = newUrl;
                    galleryChanged = true;
                }
            }
        }
        if (galleryChanged) await db.SaveChangesAsync();

        // 6. Ensure AboutContent has all 6 required sub-sections + Contact Us info in English
        var about = await db.AboutContents.FirstOrDefaultAsync();
        if (about is null)
        {
            about = new AboutContent();
            db.AboutContents.Add(about);
        }

        about.Title = "About HeritageTrail";
        about.Introduction = "HeritageTrail is a centralized digital platform dedicated to documenting historic forts, palaces, museums, temples, and monuments while connecting communities through conservation programmes.";
        about.WhatWeDo = "We curate verified historical and architectural profiles across six heritage categories and organize four flagship community conservation programmes.";
        about.Mission = "To spread historical awareness, inspire cultural pride, and empower future generations to cherish and protect living heritage.";
        about.OurTeam = "A dedicated team of cultural researchers, archival editors, and software engineers committed to open heritage education.";
        about.OurAchievements = "Digitized 20+ landmark heritage profiles, curated 30+ archival photographs, and hosted community Heritage Walks and exhibitions.";
        about.OurSupporters = "Partner museums, cultural centers, academic advisors, and passionate Heritage Walks volunteers worldwide.";
        about.ReadAboutUs = "Born as a comprehensive digital heritage archive, HeritageTrail serves as a single trusted destination where visitors can explore monuments, submit research queries, and invite friends to discover history.";
        about.Vision = "To become the leading digital heritage archive and community discovery platform.";
        about.Values = "Authenticity · Preservation · Connection · Education";
        about.OriginStory = "Created to bridge the gap between historical scholarship and accessible modern web discovery.";
        about.ContactEmail = "contact@heritagetrail.local";
        about.ContactPhone = "+84 24 3800 1234";
        about.ContactAddress = "No. 8 Ton That Thuyet, Cau Giay, Hanoi, Vietnam";
        await db.SaveChangesAsync();

        // 7. Seed / update Other Heritage Locations in English with verified working images
        var otherLocs = await db.OtherLocations.OrderBy(o => o.Id).ToListAsync();
        if (otherLocs.Count == 0)
        {
            db.OtherLocations.AddRange(
                new OtherLocation
                {
                    Name = "HeritageTrail Research & Coordination Office",
                    Address = "Hanoi, Vietnam",
                    Description = "Central hub for research inquiries, Heritage Walks registration, and community volunteer coordination.",
                    ImageUrl = "https://images.unsplash.com/photo-1513635269975-59663e0ac1ad?auto=format&fit=crop&w=800&q=80",
                    IsActive = true
                },
                new OtherLocation
                {
                    Name = "Heritage Archival Exhibition Center",
                    Address = "Hue, Vietnam",
                    Description = "Curated gallery showcasing archival photography, architectural blueprints, and seasonal conservation exhibitions.",
                    ImageUrl = "https://images.unsplash.com/photo-1566127444979-b3d2b654e3d7?auto=format&fit=crop&w=800&q=80",
                    IsActive = true
                }
            );
            await db.SaveChangesAsync();
        }
        else
        {
            if (otherLocs.Count >= 1)
            {
                otherLocs[0].Name = "HeritageTrail Research & Coordination Office";
                otherLocs[0].Address = "Hanoi, Vietnam";
                otherLocs[0].Description = "Central hub for research inquiries, Heritage Walks registration, and community volunteer coordination.";
                otherLocs[0].ImageUrl = "https://images.unsplash.com/photo-1513635269975-59663e0ac1ad?auto=format&fit=crop&w=800&q=80";
            }
            if (otherLocs.Count >= 2)
            {
                otherLocs[1].Name = "Heritage Archival Exhibition Center";
                otherLocs[1].Address = "Hue, Vietnam";
                otherLocs[1].Description = "Curated gallery showcasing archival photography, architectural blueprints, and seasonal conservation exhibitions.";
                otherLocs[1].ImageUrl = "https://images.unsplash.com/photo-1566127444979-b3d2b654e3d7?auto=format&fit=crop&w=800&q=80";
            }
            await db.SaveChangesAsync();
        }
    }
}
