# eProject 1st Status Report — Review Document

| Field | Details |
|---|---|
| **eProject Exam Code** | `EPROJECT00348` (Exam `348`) |
| **eProject Topic** | Heritage Trail — .Net Web Application development |
| **Group** | Group 1 (`EProjectGroupId: 445`) |
| **Members** | 1. `Student1592160` — **KHANG TRAN DINH AN** *(Trần Đình An Khang)*<br>2. `Student1521425` — **NAM DINH DUC** *(Đinh Đức Nam)*<br>3. `Student1521433` — **TUNG DO QUANG** *(Đỗ Quang Tùng)* |
| **Report Stage** | 1st Status Report |
| **Sent Date** | 12-Dec-2026 |
| **End Date** | 17-Dec-2026 |
| **Overall Progress** | **85% Completed** |

---

## 1. Executive Summary
Group 1 has completed the core architecture, database schema & migrations, responsive Bootstrap 5 UI design system, and all required **ADMIN** and **USER** functional modules for the **HeritageTrail** web application using **ASP.NET Core MVC (.NET 9.0)**, **Entity Framework Core 9**, **SQL Server LocalDB**, and **ASP.NET Core Identity**. All core flows have been verified with **37/37 passing end-to-end automated tests**.

---

## 2. Completed Tasks & Current Status

| # | Module / Deliverable | Owner | Status | Verification |
|---|---|---|---|---|
| 1 | Project Setup (.NET 9 MVC, EF Core 9, SQL Server LocalDB, Identity) | NAM DINH DUC | **Completed** | Build: 0 Warning, 0 Error |
| 2 | Database Design & EF Core Migrations (12 domain & Identity tables) | NAM DINH DUC | **Completed** | Auto-migrate verified |
| 3 | UI/UX Design System (Bootstrap 5, 7 exact menus, zero blank space) | KHANG TRAN DINH AN | **Completed** | Responsive 375px–1440px |
| 4 | Homepage (Hero search, 6 Categories, Featured Sites, Programmes, Gallery, CTA) | KHANG TRAN DINH AN | **Completed** | Verified HTTP 200 |
| 5 | Heritage Sites (5 required fields, Related Sites, Soft Delete, Image Upload <= 5MB) | NAM DINH DUC | **Completed** | Admin CRUD + Public Details |
| 6 | Other Heritage Locations (Admin CRUD + Public display with images) | TUNG DO QUANG | **Completed** | Verified on `/HeritageSites` |
| 7 | Explore & Server-side Pagination (keyword, category, location filter) | TUNG DO QUANG | **Completed** | `/HeritageSites?page=2`, `/Explore?page=2` |
| 8 | User Registration (personal & professional fields) + Profile + Login | TUNG DO QUANG | **Completed** | E2E Register/Profile PASS |
| 9 | Invite a Friend via Email (`Invitations` log table) | NAM DINH DUC | **Completed** | E2E 2-email invite PASS |
| 10 | About us (6 editable sub-sections) + dedicated Contact Us + Query/Reply + My Queries | KHANG TRAN DINH AN | **Completed** | E2E Admin Reply -> User PASS |
| 11 | Our Programmes / Events (4 types, `I'm interested`, CSV export) & Gallery | TUNG DO QUANG | **Completed** | 10 Events, 30 Gallery images |
| 12 | Seed Data (6 Categories, 21 Heritage Sites, 10 Events, 30 Gallery Images) | All Members | **Completed** | Verified on live DB |
| 13 | Final 13-Section Project Report, DB Backup & Feedback Form | All Members | **In Progress (60%)** | Target: 14-Dec-2026 |

---

## 3. Challenges Faced & Resolutions
1. **SDK Version Mismatch (`net10.0` vs `.NET 9.0.321`):** Aligned `HeritageTrail.csproj` and EF Core/Identity packages to `.NET 9.0` (`9.0.0`), achieving a clean build with 0 warnings and 0 errors.
2. **SQL Server Multiple Cascade Paths on Self-Referencing Related Sites:** Designed an explicit join entity `HeritageSiteRelation` with composite primary key `(SourceSiteId, RelatedSiteId)` and `DeleteBehavior.Restrict` on both foreign keys.
3. **Vietnamese Diacritics & Accessibility Compliance:** Selected `Playfair Display` + `Inter` font pairing with full Vietnamese support and verified WCAG AA contrast (`>= 4.5:1`) across all light and dark sections.

---

## 4. Next Steps (Towards 2nd Status Report — 14-Dec-2026)
- Capture full UI screenshots for the Interface Design Document.
- Finalize the 13-section Project Report (Word/PDF) and fill `eProject_Feeback_Form.xls`.
- Export final SQL Server database backup script and perform clean-machine verification before final submission (`16–17 Dec 2026`).
