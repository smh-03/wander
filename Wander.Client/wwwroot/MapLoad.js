let map;

export function load_map() {
    map = L.map('map').setView({ lat: 42.9446, lon: -122.1090 }, 12);
    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', { maxZoom: 19 }).addTo(map);
    var geojsonLayer = new L.GeoJSON.AJAX("map.geojson");
    geojsonLayer.addTo(map);

    return "loaded basemap";
}

export function custom_load_map(Latitude, Longitude) {
    //Gets the coordinates from user input and sets map location to that area
    map.setView({ lat: Latitude, lon: Longitude }, 12);
    return "loaded basemap location";
}

export function getElementValueById(id) {
    //Identifies and returns the element from a text area by ID
    const element = document.getElementById(id);
    return element ? element.value : '';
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