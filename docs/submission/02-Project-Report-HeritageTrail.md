# PROJECT REPORT — HERITAGETRAIL (.NET Web Application Development)

---

## 1. Certificate of Completion

This is to certify that **Group 1** has successfully designed, developed, and tested the eProject titled **"Heritage Trail — .NET Web Application Development"** as part of the Aptech curriculum.

| No. | Enrollment / Student ID | Student Full Name | Vietnamese Name | Role in Group |
|---|---|---|---|---|
| 1 | `Student1592160` | **KHANG TRAN DINH AN** | Trần Đình An Khang | UI/UX Design, Frontend Views, About/Contact & Documentation |
| 2 | `Student1521425` | **NAM DINH DUC** | Đinh Đức Nam | System Architecture, Database/EF Core, Admin Module & Testing |
| 3 | `Student1521433` | **TUNG DO QUANG** | Đỗ Quang Tùng | User Module, Explore/Pagination, Events, Gallery & Seed Data |

- **eProject Exam Code:** `EPROJECT00348` (Exam `348`)
- **eProject Group ID:** `445` (Group 1)
- **eProject Topic:** `Heritage Trail - .Net Web Application development`
- **End Date:** `17-Dec-2026`
- **Faculty / Mentor Signature:** _________________________

---

## 2. Table of Contents

1. Certificate of Completion
2. Table of Contents
3. Problem Definition (Synopsis)
4. Customer Requirement Specification (SRS)
5. Project Plan
6. E-R Diagrams & Database Schema
7. Algorithms & Core Program Logic
8. GUI Standards Document
9. Interface Design Document
10. Task Sheet
11. Project Review and Monitoring Report
12. Unit Testing & End-to-End Testing Check List
13. Final Check List

---

## 3. Problem Definition

### 3.1 Background & Synopsis
Information about historical places, monuments, temples, forts, palaces, and cultural heritage landmarks is often scattered across disconnected sources, making it difficult for students, researchers, and travellers to explore their historical background, architectural significance, and upcoming preservation activities in one unified platform.

### 3.2 Objective
**HeritageTrail** is a centralized ASP.NET Core MVC web application built to:
- Provide structured, reliable information about historical and cultural heritage sites organized into 6 categories (*Forts, Palaces, Museums, Temples, Monuments, Others*) plus *Other Heritage Locations*.
- Showcase upcoming community programmes (*Heritage Awareness, Cultural Activities, Exhibitions, Heritage Walks*) and allow registered members to express interest.
- Empower registered users to search/explore sites, submit research queries (and track admin replies), and invite friends via email to explore heritage destinations.
- Provide a secure, role-restricted **ADMIN** dashboard to manage all sites, related sites, categories, events, gallery images, members, queries, and static About/Contact content.

---

## 4. Customer Requirement Specification (SRS)

### 4.1 System Actors
- **Guest:** Unauthenticated visitor who can browse Home, Heritage Sites, Explore, About us, Contact Us, Events, Gallery, and register an account.
- **User (Registered Member):** Authenticated member (`Role = "User"`) who inherits Guest permissions and can update Profile, comment on sites, invite friends via email, raise queries and view replies in `My Queries`, and mark `I'm interested` on upcoming events. Cannot edit administrative content.
- **Admin:** Authenticated administrator (`Role = "Admin"`) with exclusive access to `/Admin/*` for managing all site content, users, queries, and programmes.

### 4.2 Functional Requirements Summary

| ID | Requirement | Module | Status |
|---|---|---|---|
| FR-01 | User Registration with personal & professional data (Full Name, Email, Phone, DOB, Occupation, Organization, Interest Area) | User | Implemented |
| FR-02 | Login, Logout, Password Reset, Profile Management, Server-side Role Authorization (`Admin`/`User`) | Auth | Implemented |
| FR-03 | Homepage with zero large blank space: Hero search banner, 6 Categories, Featured Sites, Upcoming Programmes, About/Gallery showcase, CTA | Public | Implemented |
| FR-04 | Exact 7 Homepage Menus in order: `Home`, `Heritage Sites`, `Explore`, `About us`, `Events`, `Gallery`, `REGISTER` | Public | Implemented |
| FR-05 | Browse Heritage Sites by 6 Categories (*Forts, Palaces, Museums, Temples, Monuments, Others*) + *Other Heritage Locations* with images | Public | Implemented |
| FR-06 | Search & Filter (Explore) by keyword, category, and location with server-side pagination | Public | Implemented |
| FR-07 | Heritage Site Details displaying all 5 mandatory fields: *Site Name, Location, Historical Background, Architecture and Significance, Related Heritage Sites* (with images) | Public | Implemented |
| FR-08 | Invite Friends via Email (1 or multiple email addresses + custom message + `Invitations` log) | User | Implemented |
| FR-09 | Raise Query on dedicated Contact Us page; Admin filters & submits real reply text; User views reply in `My Queries` | User / Admin | Implemented |
| FR-10 | Upcoming Programmes (4 types) with `I'm interested` toggle (1 per user/event) and Admin interest viewer + CSV export | User / Admin | Implemented |
| FR-11 | Public Gallery & Admin Gallery Management | Public / Admin | Implemented |
| FR-12 | Admin CRUD for Heritage Sites (including Edit, Related Sites, Image Upload `<= 5MB`, Soft Delete), Categories (+ Activity History), and Other Heritage Locations | Admin | Implemented |
| FR-13 | Admin editable About us (all 6 sub-sections: *What we do, Our mission, Our team, Our achievements, Our supporters, Read About us*) & Contact Us | Admin | Implemented |
| FR-14 | Admin Members directory (`/Admin/Members`) & Statistics Dashboard (`/Admin`) | Admin | Implemented |

### 4.3 Non-Functional Requirements
- **Security:** ASP.NET Core Identity PBKDF2 password hashing, `[ValidateAntiForgeryToken]` CSRF protection on all POST forms, parameterized EF Core LINQ queries (SQL injection prevention), automatic Razor HTML output encoding (XSS prevention), server-side `[Authorize(Roles = "Admin")]`, and strict file upload validation (`<= 5MB`, `.jpg/.jpeg/.png/.webp`).
- **Usability & Accessibility:** Uniform Bootstrap 5 responsive navigation (375px mobile to 1440px desktop), WCAG AA color contrast (`>= 4.5:1`), visible `:focus-visible` keyboard outlines, skip-to-content link, and `prefers-reduced-motion` support.
- **Performance & Maintainability:** Server-side pagination (`Skip`/`Take`), lazy-loaded images, clean MVC separation, commented code blocks, and EF Core Code-First Migrations.

---

## 5. Project Plan

| Phase | Target Dates | Key Deliverables |
|---|---|---|
| **Phase 1: Analysis & Architecture** | Day 1–3 | Requirement analysis, SQL Server ERD, ASP.NET Core MVC (.NET 9) & Identity setup |
| **Phase 2: Core Modules & UI Design System** | Day 4–7 | `ui-ux-pro-max` Design System, Bootstrap 5 Layout (7 menus), Homepage, Heritage Sites (5 fields + Related Sites + Soft Delete), Other Locations |
| **Phase 3: User & Admin Features + Status 1** | Day 8–10 (12-Dec) | Register/Profile fields, Invite a Friend, Query/Reply + My Queries, About 6 sections + Contact Us, Seed Data (`21 sites, 10 events, 30 gallery images`), Pagination, **1st Status Report** |
| **Phase 4: Documentation & Status 2** | 13–14 Dec | Complete 13-section Project Report, Screenshots, SQL Backup Script, **2nd Status Report** |
| **Phase 5: Final QA & Submission** | 15–17 Dec | Clean-machine ZIP test, Feedback Form, **Final Project Submission** |

---

## 6. E-R Diagrams & Database Schema

Database Engine: **SQL Server LocalDB** (`HeritageTrailDb`), managed via **EF Core 9 Code-First Migrations**.

```mermaid
erDiagram
    AspNetUsers ||--o{ Comments : writes
    AspNetUsers ||--o{ EventInterests : marks
    AspNetUsers ||--o{ Invitations : sends
    AspNetUsers ||--o{ ContactQueries : raises

    Categories ||--o{ HeritageSites : classifies
    Categories ||--o{ Events : categorizes
    Categories ||--o{ CategoryActivityHistories : logs

    HeritageSites ||--o{ Comments : receives
    HeritageSites ||--o{ GalleryImages : displays
    HeritageSites ||--o{ Invitations : shared_in
    HeritageSites ||--o{ HeritageSiteRelations : source_of
    HeritageSites ||--o{ HeritageSiteRelations : related_to

    Events ||--o{ EventInterests : tracks

    Categories {
        int Id PK
        string Name
        string Description
        bool IsActive
    }
    HeritageSites {
        int Id PK
        int CategoryId FK
        string Name
        string Location
        string ShortDescription
        string HistoricalBackground
        string ArchitectureSignificance
        string MainImageUrl
        bool IsFeatured
        bool IsPublished
        bool IsDeleted
    }
    HeritageSiteRelations {
        int SourceSiteId PK, FK
        int RelatedSiteId PK, FK
    }
    OtherLocations {
        int Id PK
        string Name
        string Address
        string Description
        string ImageUrl
        bool IsActive
    }
    Events {
        int Id PK
        int CategoryId FK
        string Name
        string Location
        datetime StartAt
        datetime EndAt
        int Status
    }
    EventInterests {
        int Id PK
        int EventId FK
        string UserId FK
        datetime CreatedAt
    }
    GalleryImages {
        int Id PK
        int HeritageSiteId FK
        string Title
        string ImageUrl
    }
    ContactQueries {
        int Id PK
        string UserId FK
        string SenderName
        string Email
        string Subject
        string Message
        int Status
        string ReplyContent
        datetime RepliedAt
    }
    Invitations {
        int Id PK
        string UserId FK
        int HeritageSiteId FK
        string FriendEmail
        string Message
        string Status
        datetime SentAt
    }
    AboutContents {
        int Id PK
        string Title
        string WhatWeDo
        string Mission
        string OurTeam
        string OurAchievements
        string OurSupporters
        string ReadAboutUs
        string ContactEmail
        string ContactPhone
        string ContactAddress
    }
```

---

## 7. Algorithms & Core Program Logic

### 7.1 Heritage Search, Filter & Server-Side Pagination (`HeritageSitesController.Index` / `ExploreController.Index`)
1. Initialize base query: `HeritageSites.Include(Category).Where(IsPublished && !IsDeleted)`.
2. Apply optional keyword filter (`Name`, `ShortDescription`, or `Location` contains `search`), optional `categoryId` filter, and optional `location` filter.
3. Compute `totalCount = await query.CountAsync()` and `totalPages = Max(1, Ceiling(totalCount / pageSize))`.
4. Clamp `page` within `[1, totalPages]`, then fetch only `Skip((page - 1) * pageSize).Take(pageSize)`.
5. Return paginated slice along with active categories and `OtherLocations`.

### 7.2 Role-Based Access Control (RBAC)
1. Cookie authentication configured via ASP.NET Core Identity (`LoginPath = "/Account/Login"`, `AccessDeniedPath = "/Account/AccessDenied"`).
2. `AdminController` is decorated with `[Authorize(Roles = "Admin")]`.
3. Any Guest request to `/Admin/*` is redirected (`HTTP 302`) to `/Account/Login`; any normal User (`Role = "User"`) is redirected to `/Account/AccessDenied`.

### 7.3 Invite a Friend Multi-Email Workflow (`HeritageSitesController.InviteFriend`)
1. Verify user is authenticated (`[Authorize]`) and target `HeritageSite` exists and is published.
2. Split `friendEmails` by `,`, `;`, or newline; trim, deduplicate (case-insensitive), cap at 10 recipients, and validate each address via `System.Net.Mail.MailAddress`.
3. Build absolute link to `/HeritageSites/Details/{id}` and invoke `IEmailService.SendAsync(...)` per recipient inside `try/catch`.
4. Persist an `Invitation` audit record (`Status = "Sent"` or `"Failed"`) for every recipient and display summary feedback via `TempData`.

### 7.4 Query Submission & Admin Reply (`AboutController.Contact` → `AdminController.ReplyQuery` → `AccountController.MyQueries`)
1. On `POST /About/Contact`, validate model and attach `UserId` if authenticated; save `ContactQuery` with `Status = QueryStatus.New`.
2. In `/Admin/Queries`, Admin filters by `New`/`Replied` and submits `POST /Admin/ReplyQuery` with `replyContent`.
3. Server records `ReplyContent`, `RepliedBy`, `RepliedAt = DateTime.UtcNow`, and updates `Status = QueryStatus.Replied`.
4. Authenticated user opens `/Account/MyQueries` to view all matching queries and the Admin's reply.

---

## 8. GUI Standards Document

Full specification stored in `design-system/heritagetrail/MASTER.md`.
- **Framework:** Bootstrap 5.3.3 + Bootstrap Icons 1.11.3 + custom theme overrides in `wwwroot/css/site.css`.
- **Color Palette (WCAG AA >= 4.5:1):**
  - Primary Obsidian Ink: `#18181B`
  - Accent Heritage Terracotta: `#9A3412` (Hover `#7C2D12`, Tint `#FEF3E8`)
  - Archival Parchment Background: `#FAF7F2` · Gallery White Surface: `#FFFFFF` · Warm Stone Band: `#F2ECE4`
  - Body Ink: `#1C1917` · Muted Text: `#57534E` · Border: `#E7E0D6`
- **Typography:** `Playfair Display` (headings) + `Inter` (body/UI), supporting full Vietnamese diacritics.
- **Navigation Standard:** Sticky top navbar with exact 7 primary links in order (`Home`, `Heritage Sites`, `Explore`, `About us`, `Events`, `Gallery`, `REGISTER`), `scroll-padding-top: 88px`, and `:focus-visible` outlines.

---

## 9. Interface Design Document

| Screen | Route | Key UI Components |
|---|---|---|
| Homepage | `/` | Dark archival Hero with quick search & live stats, 6 Category tiles, 3-col Featured Sites, 4 Programmes & Upcoming Events, About 6 pillars + 2x2 Gallery, Register CTA |
| Heritage Sites | `/HeritageSites` | Search/Category filter bar, 3-col paginated site cards, Other Heritage Locations photo cards |
| Site Details | `/HeritageSites/Details/{id}` | Main image, Historical Background, Architecture & Significance, Related Sites with photos, Comments, Quick Info & Invite a Friend card |
| Explore | `/Explore` | 3-criteria filter bar (keyword, category, location), Map panel + paginated results |
| Events & Details | `/Events`, `/Events/Details/{id}` | 4 Programme badges, filter bar, archival date badges, `I'm interested` button |
| Gallery | `/Gallery` | 3-col responsive photo grid linked to Heritage Sites |
| About & Contact | `/About`, `/About/Contact` | 6 About us cards + dedicated Contact Us page with Raise Query form |
| Account | `/Account/Register`, `/Login`, `/Profile`, `/MyQueries` | Full personal/professional registration, profile editor, Query reply history |
| Admin Panel | `/Admin/*` | Dashboard KPIs, Sites CRUD (+ Edit & Soft Delete), Other Locations, Categories (+ History CSV), Events (+ Interests CSV), Gallery, Members, Queries Reply, About Editor |

*(Insert screenshots of running pages here when exporting to Word/PDF.)*

---

## 10. Task Sheet (Group 1)

| Task ID | Task Description | Assigned Member | Planned Effort | Status |
|---|---|---|---|---|
| T01 | Project setup (.NET 9 MVC, EF Core, SQL Server, Identity) | NAM DINH DUC (`Student1521425`) | 4h | Done |
| T02 | Database schema, Migrations & Seed Data (21 sites, 10 events, 30 photos) | NAM DINH DUC & TUNG DO QUANG | 6h | Done |
| T03 | Design System (`MASTER.md`), `_Layout.cshtml` (7 menus), Homepage | KHANG TRAN DINH AN (`Student1592160`) | 6h | Done |
| T04 | Heritage Sites (5 fields, Related Sites, Soft Delete, Image Upload) | NAM DINH DUC (`Student1521425`) | 6h | Done |
| T05 | Other Heritage Locations (Admin CRUD + Public Section) | TUNG DO QUANG (`Student1521433`) | 3h | Done |
| T06 | Explore, Events (`I'm interested`), Gallery & Server Pagination | TUNG DO QUANG (`Student1521433`) | 5h | Done |
| T07 | Register/Profile (personal & professional fields), Invite a Friend | NAM DINH DUC & TUNG DO QUANG | 5h | Done |
| T08 | About us (6 sections), Contact Us, Admin Query Reply & My Queries | KHANG TRAN DINH AN (`Student1592160`) | 5h | Done |
| T09 | End-to-End Testing (37 test cases), Bug Fixing & Documentation | All 3 Members | 6h | Done / Finishing |

---

## 11. Project Review and Monitoring Report

- **Review 1 (12-Dec-2026 — 1st Status Report):** Verified full database migration, 7-menu Bootstrap 5 UI, all Admin & User functional modules, and 37/37 E2E automated test cases passing on live SQL Server LocalDB.
- **Review 2 (14-Dec-2026 — 2nd Status Report):** Final review of 13-section Project Report, UI screenshots, SQL Server schema/backup script, code comments, and Feedback Form.

---

## 12. Unit Testing & End-to-End Testing Check List

All 37 test cases executed against live ASP.NET Core MVC + SQL Server LocalDB (`HeritageTrailDb`):

| # | Test Case | Role | Expected Result | Actual Result | Status |
|---|---|---|---|---|---|
| 01 | Server startup & automatic EF Core migration | System | HTTP 200, DB migrated | HTTP 200 | **PASS** |
| 02 | Homepage renders 7 exact menus + Bootstrap 5 | Guest | All 7 menus in order | Verified | **PASS** |
| 03 | `/HeritageSites` renders >= 20 sites + Other Locations | Guest | 21 sites + Other Locations | Verified (21) | **PASS** |
| 04 | Search `/HeritageSites?search=Hội An` | Guest | Matching site returned | HTTP 200 | **PASS** |
| 05 | Pagination `/HeritageSites?page=2` & `/Explore?page=2` | Guest | Page 2 rendered cleanly | HTTP 200 | **PASS** |
| 06 | Site Details displays 5 required fields + Invite box | Guest | All 5 fields visible | Verified | **PASS** |
| 07 | `/Events` renders >= 8 programmes (4 types) | Guest | 10 events rendered | Verified (10) | **PASS** |
| 08 | `/Gallery` renders >= 30 images | Guest | 30 images rendered | Verified (30) | **PASS** |
| 09 | `/About` renders all 6 About us sub-sections | Guest | All 6 sections visible | Verified | **PASS** |
| 10 | `/About/Contact` renders dedicated Contact Us form | Guest | Form rendered | HTTP 200 | **PASS** |
| 11 | Security: Guest blocked from `/Admin` & `/Account/MyQueries` | Guest | HTTP 302 redirect to Login | HTTP 302 | **PASS** |
| 12 | Register with personal & professional data + verify Profile | User | Account created & fields saved | Verified | **PASS** |
| 13 | Security: Normal User blocked from `/Admin` | User | HTTP 302 Access Denied | HTTP 302 | **PASS** |
| 14 | Invite a Friend to 2 emails on Site Details | User | 2/2 emails logged in `Invitations` | Verified | **PASS** |
| 15 | Raise Query on `/About/Contact` & view in `/Account/MyQueries` | User | Query visible with status New | Verified | **PASS** |
| 16 | Admin login & access all 10 `/Admin/*` pages | Admin | All 10 pages HTTP 200 | Verified | **PASS** |
| 17 | Admin replies to User Query -> User sees reply in `/Account/MyQueries` | Admin/User | Reply persisted & visible | Verified | **PASS** |

---

## 13. Final Check List

- [x] Source code builds cleanly (`0 Warning(s), 0 Error(s)`) on `.NET 9`
- [x] All 7 homepage menus match exact order and zero large blank space
- [x] All ADMIN and USER requirements from `HeritageTrail-website.doc` implemented
- [x] Seed data meets minimums: 6 categories, 21 sites, 10 events, 30 gallery images
- [x] All 37 E2E tests pass (Guest, User, Admin, RBAC security)
- [x] SQL database schema script generated (`docs/submission/04-HeritageTrailDb-Schema.sql`)
- [ ] Screenshots inserted into Word/PDF export of this report
- [ ] `eProject_Feeback_Form.xls` completed and included in final ZIP
- [ ] Clean ZIP (`Batch_Group1_HeritageTrail.zip`) tested on fresh folder without `bin/` & `obj/`
