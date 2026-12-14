# HeritageTrail — Installation Guide, User Guide & Login Credentials

## 1. Login Credentials (For Evaluation)

| Role | Email | Password | Access Scope |
|---|---|---|---|
| **Administrator** | `admin@heritagetrail.local` | `Admin@12345` | Full access to `/Admin/*` (Dashboard, Sites, Other Locations, Categories, Events, Gallery, Members, Queries, About/Contact) |
| **Registered Member (Demo User)** | `user@heritagetrail.local` | `User@12345` | Browse, Profile, My Queries, Invite Friends via Email, Raise Query, Event Interest (`I'm interested`), Site Comments |

### Database Connection String (`appsettings.json`)
- **Default (SQL Server LocalDB):**
  ```json
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=HeritageTrailDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  ```
- **SQL Server Express (if preferred):**
  ```json
  "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=HeritageTrailDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  ```

### Optional SMTP Email Configuration (`appsettings.json`)
By default, `Smtp:Host` is empty and `LocalEmailService` safely logs outgoing emails (Invite a Friend & Admin Query Reply notifications). To enable real SMTP delivery (e.g., Gmail App Password or Mailtrap), fill in `appsettings.json`:
```json
"Smtp": {
  "Host": "smtp.gmail.com",
  "Port": 587,
  "Username": "your-email@gmail.com",
  "Password": "your-app-password",
  "From": "noreply@heritagetrail.local",
  "EnableSsl": true
}
```

---

## 2. Installation Guide

### Prerequisites
1. **.NET 9.0 SDK** (or newer) — verify via `dotnet --version`.
2. **SQL Server LocalDB** (bundled with Visual Studio 2022) or SQL Server Express.
3. Internet connection (to load Bootstrap 5 CDN, Google Fonts, and sample Unsplash heritage photos).

### Step-by-Step Setup
1. Extract the submission ZIP archive to a local folder (e.g., `C:\HeritageTrail`).
2. Open PowerShell / Command Prompt in the extracted folder containing `HeritageTrail.csproj`.
3. *(Optional)* Update `DefaultConnection` in `appsettings.json` if using SQL Server Express instead of LocalDB.
4. Restore packages and run the application:
   ```powershell
   dotnet restore
   dotnet run
   ```
5. On first startup, `DbInitializer.InitializeAsync()` automatically applies all EF Core Migrations (`HeritageTrailDb`) and seeds:
   - `2` demo accounts (Admin & User)
   - `6` heritage categories (*Forts, Palaces, Museums, Temples, Monuments, Others*)
   - `21` heritage sites with related site links
   - `10` upcoming events across all 4 *Our Programmes* types
   - `30` gallery images, `6` About us sections, and `2` Other Heritage Locations
6. Open the URL printed in the terminal (e.g., `http://localhost:5000` or `https://localhost:5001`) in Chrome/Edge.

*(Alternatively, you can create the database schema manually by running `docs/submission/04-HeritageTrailDb-Schema.sql` in SQL Server Management Studio.)*

---

## 3. Quick User Guide

### For Guests & Registered Users
1. **Home (`/`):** Use the Hero search bar or click any of the 6 Heritage Category cards to start exploring.
2. **Heritage Sites (`/HeritageSites`) & Explore (`/Explore`):** Filter by keyword, category, or location with pagination; scroll down on `/HeritageSites` to view *Other Heritage Locations*.
3. **Heritage Site Details (`/HeritageSites/Details/{id}`):** Read *Historical Background*, *Architecture & Significance*, explore *Related Heritage Sites*, post comments, or use **Mời bạn bè khám phá (Invite a friend)** to send invitations to one or more email addresses.
4. **Events (`/Events`):** Browse the 4 *Our Programmes* categories, open an event, and click **I'm interested** (requires login).
5. **About us (`/About`) & Contact Us (`/About/Contact`):** Read the 6 About us sections, submit a Query on Contact Us, and track Admin replies at **My Queries (`/Account/MyQueries`)**.

### For Administrators (`/Admin`)
1. Log in using the Administrator account (`admin@heritagetrail.local` / `Admin@12345`).
2. Click **Admin** in the top navigation bar to open the Dashboard (`/Admin`).
3. Manage all content from the left sidebar:
   - **Di sản (`/Admin/Sites`):** Add, Edit (5 fields + Related Sites + Upload Image `<= 5MB`), or Soft Delete heritage sites.
   - **Địa điểm khác (`/Admin/OtherLocations`):** Manage *Other Heritage Locations* with photos.
   - **Danh mục (`/Admin/Categories`):** Create, toggle active, delete unused categories, and view/export Category Activity History CSV.
   - **Sự kiện (`/Admin/Events`):** Create/Edit/Delete programmes and view/export Event Interests CSV.
   - **Truy vấn (`/Admin/Queries`):** Filter `New`/`Replied` queries and submit official replies visible to users in `My Queries`.
   - **Nội dung giới thiệu (`/Admin/About`):** Edit all 6 About us sub-sections and Contact Us details.
