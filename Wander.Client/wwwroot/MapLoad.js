export function load_map() {
    let map = L.map('map').setView({ lat: 42.9446, lon: -122.1090 }, 12);
    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', { maxZoom: 19 }).addTo(map);

    return "loaded basemap";
}