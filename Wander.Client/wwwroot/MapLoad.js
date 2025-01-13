var map;
export function load_map() {
    if (!map) {
        map = L.map('map').setView({ lat: 42.9446, lon: -122.1090 }, 12);

        L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
            maxZoom: 19,
            attribution: '&copy; <a href="http://www.openstreetmap.org/copyright">OpenStreetMap</a>'
        }).addTo(map);
    }


    return "loaded basemap";
}

export function addLines(data) {
    var geojson_layer = L.geoJSON().addTo(map);


    var geojson_data = JSON.parse(String(data)); // This is a FeatureCollection

    // Add the entire FeatureCollection directly
    geojson_layer.addData(geojson_data);

    map.fitBounds(geojson_layer.getBounds());

    return "loaded data";
}
