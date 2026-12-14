# eProject 2nd Status Report — Review Document

| Field | Details |
|---|---|
| **eProject Exam Code** | `EPROJECT00348` (Exam `348`) |
| **eProject Topic** | Heritage Trail — .Net Web Application Development |
| **Group** | Group 1 (`EProjectGroupId: 445`) |
| **Members** | 1. `Student1592160` — **KHANG TRAN DINH AN**<br>2. `Student1521425` — **NAM DINH DUC**<br>3. `Student1521433` — **TUNG DO QUANG** |
| **Report Stage** | 2nd Status Report (Pre-Final Verification) |
| **Sent Date** | 14-Dec-2026 |
| **End Date** | 17-Dec-2026 |
| **Overall Progress** | **98% Completed** |

---

## 1. Executive Summary
Group 1 has finalized **100% of functional modules, full English localization, visual QA verification, and technical documentation** for the **HeritageTrail** web application (**ASP.NET Core MVC .NET 9.0 + EF Core 9 + SQL Server LocalDB + Bootstrap 5**). Since the 1st Status Report (`12-Dec-2026`), the team completed the interactive **Leaflet + OpenStreetMap** heritage map on `/Explore`, Admin member **Lock/Unlock** controls, **100% English UI and database seed conversion**, Chrome DevTools visual QA across Desktop (`1440px`) and Mobile (`375px`), and embedded 6 high-resolution application screenshots into the 13-section Word Project Report (`.docx`).

---

## 2. Milestones Completed Since Status Report 1 (`12-Dec` → `14-Dec-2026`)

| # | Deliverable / Enhancement | Owner | Status | Verification |
|---|---|---|---|---|
| 1 | Interactive Leaflet 1.9.4 + OpenStreetMap map with site markers & popups (`/Explore`) | TUNG DO QUANG | **Completed** | Verified 15/15 tiles, markers & popup click in Chrome DevTools |
| 2 | Member account Lock / Unlock (`Admin/Members`) + automated Query Reply email notification | NAM DINH DUC | **Completed** | Verified 38/38 E2E PASS |
| 3 | Full 100% English Localization across all 30+ Razor Views, Controllers, ViewModels, Services & Seed DB | All Members | **Completed** | Automated regex scan: 0 non-English UI strings; 6 clean categories (`Forts`, `Palaces`, `Museums`, `Temples`, `Monuments`, `Others`) |
| 4 | Visual QA Audit (Chrome DevTools Desktop `1440px` & Mobile `375px`) & Asset Repair | KHANG TRAN DINH AN | **Completed** | 0 horizontal overflow, 0 broken images (`30/30` Gallery, `20/20` Sites), WCAG AA contrast verified |
| 5 | 13-Section English Project Report (`EPROJECT00348_Group445_HeritageTrail_Project_Report.docx`) | All Members | **Completed** | Embedded 6 live English screenshots into Section 9 (*Interface Design Document*) |
| 6 | Final Packaging (`Batch_Group_HeritageTrail.zip`) & Feedback Form (`eProject_Feeback_Form.xls`) | All Members | **In Progress (90%)** | Scheduled for clean-machine test & final submission (`16–17 Dec 2026`) |

---

## 3. Quality & Verification Summary
- **Build & Architecture:** `.NET 9.0` clean build (`0 Warnings, 0 Errors`), ASP.NET Identity password hashing, `[ValidateAntiForgeryToken]` CSRF protection, `[Authorize(Roles = "Admin")]` role isolation.
- **Data Completeness:** Exactly **6 Categories**, **20 Landmark Heritage Sites** (all 5 mandatory fields + bidirectional Related Sites), **8+ Events** across all **4 Our Programmes** (*Heritage Awareness, Cultural Activities, Exhibitions, Heritage Walks*), **30 Gallery Images** (`30/30` HTTP 200), **6 About Us Sub-Sections**, and **2 Other Heritage Locations**.
- **Visual & Responsive Verification:** Audited live in Chrome DevTools across Home (Desktop `1440px` & Mobile `375px`), `/HeritageSites`, `/HeritageSites/Details`, `/Explore` (Leaflet), `/About`, `/About/Contact`, `/Events`, `/Gallery`, `/Account/Register`, and `/Account/Login`.

---

## 4. Remaining Steps Before Final Submission (`16–17 Dec 2026`)
1. Fill `Centre Name` and `Batch/Semester` on the Certificate of Completion cover page in the `.docx` report.
2. Complete `eProject_Feeback_Form.xls` with all 3 group members' details.
3. Package the single final submission archive (`Batch_Group_HeritageTrail.zip`, excluding `bin/` and `obj/`), verify clean-directory execution via `dotnet run`, and submit before `17-Dec-2026`.
