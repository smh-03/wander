export function load_map() {
    let map = L.map('map').setView({ lat: 42.9446, lon: -122.1090 }, 12);
    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', { maxZoom: 19 }).addTo(map);
    var geojsonLayer = new L.GeoJSON.AJAX("map.geojson");
    geojsonLayer.addTo(map);

    return "loaded basemap";
}

export function addLines(data) {
    let map = L.map('map');
    var geojson_layer = L.geoJSON().addTo(map);
    var geojson_data = JSON.parse(String(raw));
    for (var geojson_item of geojson_data) {
        geojson_layer.addData(geojson_item);
    }

    return "loaded data";
}