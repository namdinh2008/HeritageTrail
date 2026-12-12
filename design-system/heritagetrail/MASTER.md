# HeritageTrail Design System — MASTER

> **Source of Truth** — Generated with `ui-ux-pro-max` for **HeritageTrail** (ASP.NET Core MVC + Bootstrap 5 + Razor `.cshtml`, Vietnamese & English content).
> Always read this file before styling any page. Check `pages/<page-name>.md` for page-specific overrides.

---

## 1. Visual Direction & Stack

- **Style:** Museum & Heritage Editorial (Minimalism & Swiss Grid + Warm Archival Editorial)
- **Layout Pattern:** Scroll-Triggered Storytelling with zero large whitespace gaps (per eProject specification)
- **CSS Framework:** Bootstrap 5.3.3 (CDN) + Custom CSS Design Tokens (`wwwroot/css/site.css`). **Keep Bootstrap 5 — do not migrate to Tailwind CSS.**
- **Icons:** Bootstrap Icons 1.11.3 (vector icons with `aria-hidden="true"` when decorative beside text). **Never use emojis as UI icons.**

---

## 2. Color Palette (WCAG AA >= 4.5:1 Verified)

Synthesized from `ui-ux-pro-max` Museum/Gallery (`#18181B`, `#FAFAFA`) + Cultural Warm Terracotta (`#9A3412`, `#B45309`).

| Token | CSS Variable | Hex | Role & Contrast |
|---|---|---|---|
| **Primary (Obsidian Ink)** | `--ht-primary` | `#18181B` | Brand mark, headings, dark hero & footer (`#FFFFFF` on `#18181B` = 17.7:1) |
| **Secondary (Charcoal Slate)** | `--ht-secondary` | `#27272A` | Sub-surfaces, dark UI controls |
| **Accent (Heritage Terracotta)** | `--ht-accent` | `#9A3412` | Primary CTAs, REGISTER button, active indicators (`#FFFFFF` on `#9A3412` = 7.4:1) |
| **Accent Hover** | `--ht-accent-hover` | `#7C2D12` | Hover/active state for terracotta CTAs |
| **Accent Soft (Sandstone Gold)** | `--ht-gold` | `#B45309` | Eyebrow kickers, highlights on dark surfaces (`#FDE68A` tint) |
| **Accent Tint** | `--ht-accent-tint` | `#FEF3E8` | Category badges & soft pills (`#7C2D12` text = 8.9:1) |
| **Background (Archival Parchment)** | `--ht-bg` | `#FAF7F2` | Main canvas — warm archival museum paper |
| **Surface (Gallery White)** | `--ht-surface` | `#FFFFFF` | Cards, search bar, forms, panels |
| **Surface Muted (Warm Stone)** | `--ht-surface-muted` | `#F2ECE4` | Alternate section bands, secondary containers |
| **Foreground (Deep Ink)** | `--ht-text` | `#1C1917` | Primary body copy (`#1C1917` on `#FAF7F2` = 16.5:1) |
| **Muted Foreground** | `--ht-text-muted` | `#57534E` | Secondary metadata & captions (`#57534E` on `#FFFFFF` = 7.5:1) |
| **Border (Warm Hairline)** | `--ht-border` | `#E7E0D6` | Card outlines, section dividers |
| **Destructive** | `--ht-danger` | `#DC2626` | Validation errors, delete actions |

### Bootstrap 5 Overrides
- `--bs-primary: #9A3412` / `--bs-primary-rgb: 154, 52, 18`
- `--bs-dark: #18181B` / `--bs-dark-rgb: 24, 24, 27`
- `--bs-body-bg: #FAF7F2`
- `--bs-body-color: #1C1917`
- `--bs-border-color: #E7E0D6`
- `--bs-link-color: #9A3412` / `--bs-link-hover-color: #7C2D12`

---

## 3. Typography (Full Vietnamese Diacritics Support)

Selected from `ui-ux-pro-max` **Classic Elegant** pairing (`Playfair Display` + `Inter`).

- **Display / Headings:** `'Playfair Display', Georgia, 'Times New Roman', serif` (500, 600, 700)
- **Body / UI:** `'Inter', system-ui, -apple-system, sans-serif` (400, 500, 600, 700)

---

## 4. Navigation & Accessibility Rules

1. **Exact 7 Primary Menus in Order (`_Layout.cshtml`):**
   1. `Home` (`Home/Index`)
   2. `Heritage Sites` (`HeritageSites/Index`)
   3. `Explore` (`Explore/Index`)
   4. `About us` (`About/Index`)
   5. `Events` (`Events/Index`)
   6. `Gallery` (`Gallery/Index`)
   7. `REGISTER` (`Account/Register` — styled as terracotta CTA pill, with compact `Login` or user profile/admin/logout controls beside it)
2. **WCAG 2.2 AA Compliance:**
   - `scroll-padding-top: 88px` so sticky header never obscures keyboard focus (`focus-not-obscured`).
   - Clear `:focus-visible` outline (`2px solid #9A3412; outline-offset: 2px`).
   - `@media (prefers-reduced-motion: reduce)` disables transitions and hover transforms.
   - Skip-to-content link at top of `<body>`.
