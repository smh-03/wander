var map;
var geojson_layer;
var has_data = false;
export function load_map() {
    if (!map) {
        map = L.map('map').setView({ lat: 42.9446, lon: -122.1090 }, 12);

        L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
            maxZoom: 19,
            attribution: '&copy; <a href="http://www.openstreetmap.org/copyright">OpenStreetMap</a>'
        }).addTo(map);

        //zoom event triggers any time the zoom is changed at all
        map.on('zoom', function () {
            const currentZoom = map.getZoom();
            const zoomDisplay = document.getElementById('zoom-level-display');

            //Update the display to show current zoom level
            if (zoomDisplay) {
                zoomDisplay.textContent = `Zoom Level: ${currentZoom}`;
                console.log("In zoom event");
            }

            if (has_data) {
                console.log("outer IF");
                if (currentZoom < 12) {
                    hideLayer();
                }
                else {
                    showLayer();
                }
            }
        });

        //Create zoom level display
        const zoomDisplay = document.createElement('div');
        zoomDisplay.id = 'zoom-level-display';
        zoomDisplay.style.position = 'absolute';
        zoomDisplay.style.top = '10px';
        zoomDisplay.style.right = '10px';
        zoomDisplay.style.backgroundColor = 'rgba(255, 255, 255, 0.8)';
        zoomDisplay.style.padding = '5px';
        zoomDisplay.style.borderRadius = '4px';
        zoomDisplay.style.zIndex = '1000'; //Ensures it's above the map
        zoomDisplay.textContent = `Zoom Level: ${map.getZoom()}`;
        document.getElementById('map').appendChild(zoomDisplay);

    }
    return "loaded basemap";
}

export function addLines(data) {
    if (!map) {
        console.error('Map is not initialized. Call load_map() first.');
        return "Map not initialized";
    }

    geojson_layer = L.geoJSON().addTo(map);

    var geojson_data = JSON.parse(String(data)); // This is a FeatureCollection

    // Add the entire FeatureCollection directly
    geojson_layer.addData(geojson_data);

    map.fitBounds(geojson_layer.getBounds());

    has_data = true;

    return "loaded data";
}

export function hideLayer() {
    if (map.hasLayer(geojson_layer)) {
        console.log("In hideLayer: {0}", geojson_layer);

        map.removeLayer(geojson_layer);
    }
}

export function showLayer() {
    if (!map.hasLayer(geojson_layer)) {
        console.log("In showLayer");
        map.addLayer(geojson_layer);
    }
}

document.addEventListener('DOMContentLoaded', () => {
    load_map(); // Ensure the map is loaded on page load
});