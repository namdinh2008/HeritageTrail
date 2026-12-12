# Homepage Design Override — `Views/Home/Index.cshtml`

> Inherits all tokens from `../MASTER.md`.
> Goal: Zero large whitespace gaps; cohesive editorial storytelling from hero to footer.

## Section Cadence
1. **Full-Bleed Editorial Hero Banner:** Archival dark obsidian backdrop with geometric SVG pattern, Display H1, mission subtitle, inline quick search form (`GET /HeritageSites?search=...&categoryId=...`), and right-side Heritage Archive Stats card.
2. **6 Heritage Categories Strip:** Tactile 6-column grid linking directly to `/HeritageSites?categoryId=<id>` (Forts, Palaces, Museums, Temples, Monuments, Others).
3. **Featured Heritage Sites:** 3-column Bootstrap grid of featured sites with image (or category-themed archival visual fallback), category badge, location, description, and detail link (`/HeritageSites/Details/{id}`).
4. **Upcoming Programmes & Events:** Warm stone band highlighting the 4 programme types (`Heritage Awareness`, `Cultural Activities`, `Exhibitions`, `Heritage Walks`) + upcoming event cards with archival date badges.
5. **About HeritageTrail & Curated Gallery:** Asymmetric 2-column showcase with the 6 About Us pillars on the left and 2x2 Gallery preview grid on the right.
6. **Community Registration CTA:** High-contrast obsidian/terracotta card linking to `Account/Register` and `Explore/Index`.
