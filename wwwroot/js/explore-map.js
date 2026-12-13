(() => {
    const mapElement = document.getElementById("explore-map");
    const pointsElement = document.getElementById("explore-map-points");
    if (!mapElement || !pointsElement || !window.L) return;

    let sites;
    try {
        sites = JSON.parse(pointsElement.textContent || "[]");
    } catch {
        sites = [];
    }

    const map = L.map(mapElement, { scrollWheelZoom: false }).setView([22, 101], 4);
    L.tileLayer("https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png", {
        maxZoom: 19,
        attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap contributors</a>'
    }).addTo(map);

    const markerIcon = L.divIcon({
        className: "",
        html: '<span class="explore-map-marker"></span>',
        iconSize: [18, 18],
        iconAnchor: [9, 9]
    });
    const markers = [];

    for (const site of sites) {
        const latitude = Number(site.latitude);
        const longitude = Number(site.longitude);
        if (!Number.isFinite(latitude) || !Number.isFinite(longitude)) continue;
        if (latitude < -90 || latitude > 90 || longitude < -180 || longitude > 180) continue;

        const marker = L.marker([latitude, longitude], { icon: markerIcon });
        const popup = document.createElement("div");
        popup.className = "explore-map-popup";

        const title = document.createElement("strong");
        title.textContent = site.name;
        const category = document.createElement("small");
        category.textContent = `${site.category} · ${site.location}`;
        const link = document.createElement("a");
        link.href = site.url;
        link.textContent = "Xem chi tiết di sản";

        popup.append(title, category, link);
        marker.bindPopup(popup);
        marker.addTo(map);
        markers.push(marker);
    }

    if (markers.length === 1) {
        map.setView(markers[0].getLatLng(), 11);
    } else if (markers.length > 1) {
        map.fitBounds(L.featureGroup(markers).getBounds().pad(0.12), { maxZoom: 8 });
    }

    window.setTimeout(() => map.invalidateSize(), 100);
})();
