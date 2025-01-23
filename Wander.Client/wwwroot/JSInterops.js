var map;
var has_data = false;
var geojsonGroup;
var zoomThresh = 12;

let isClickEnabled = false;
export function load_map(dotNetHelper) {
    if (!map) {
        map = L.map('map').setView({ lat: 42.9446, lon: -122.1090 }, 12);

        L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
            maxZoom: 19,
            attribution: '&copy; <a href="http://www.openstreetmap.org/copyright">OpenStreetMap</a>'
        }).addTo(map);

        geojsonGroup = L.layerGroup().addTo(map);

        //zoom event triggers any time the zoom is changed at all
        map.on('zoom', function () {
            const currentZoom = map.getZoom();
            const zoomDisplay = document.getElementById('zoom-level-display');

            //Update the display to show current zoom level
            if (zoomDisplay) {
                zoomDisplay.textContent = `Zoom Level: ${currentZoom}`;
            }

            //Only if we have displayed lines on the map
            if (has_data) {
            //If we zoom out too far hide the trail lines
                if (currentZoom < zoomThresh) {
                    hideLayer();
                }
                //If we are not zoomed out enough or we zoomed back in display the lines
                else {
                    showLayer();
                }
            }
        });

        //The click event. Take a wild guess
        map.on('click', function (e) {
            //Get the longitude and latitude of the clicked point
            var lat = e.latlng.lat;
            var lng = e.latlng.lng;

            //Invoke the function in MapPage to update the coordinates
            dotNetHelper.invokeMethodAsync('ReceiveCoordinates', lat, lng);
        });

        window.panToLocation = (lat, lon) => {
            if (map) {
                map.setView([lat, lon], 13); // Pan to the given coordinates with zoom level 13
            }
        };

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
export function getMapBounds() {
    if (map) {
        const bounds = map.getBounds();
        return {
            southWest: { lat: bounds.getSouthWest().lat, lng: bounds.getSouthWest().lng },
            northEast: { lat: bounds.getNorthEast().lat, lng: bounds.getNorthEast().lng },
        };
    }
    return null;
}

export function addLines(data) {
    if (!map || !geojsonGroup) {
        console.error("Map or geojsonGroup is not initialized. Call load_map() first.");
        return "Map not initialized";
    }

    var geojson_data = JSON.parse(String(data));

    //Create a new geojson layer and add it to the group
    var layer = L.geoJSON(geojson_data);
    geojsonGroup.addLayer(layer);

    map.fitBounds(layer.getBounds());

    has_data = true;

    return "loaded data";
}

export function setZoomThreshold(threshold) {
    zoomThresh = threshold;
}

export function hideLayer() {
    if (geojsonGroup && map.hasLayer(geojsonGroup)) {
        map.removeLayer(geojsonGroup);
    }
}

export function showLayer() {
    if (geojsonGroup && !map.hasLayer(geojsonGroup)) {
        map.addLayer(geojsonGroup);
    }
}

export function custom_load_map(latitude, longitude) {
    //Gets the coordinates from user input and sets map location to that area
    map.setView({ lat: latitude, lon: longitude }, 12);
    return "loaded basemap location";
}

document.addEventListener('DOMContentLoaded', () => {
    load_map(); // Ensure the map is loaded on page load
});


//export function load_map() {
//    map = L.map('map').setView({ lat: 42.9446, lon: -122.1090 }, 12);
//    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', { maxZoom: 19 }).addTo(map);
//    var geojsonLayer = new L.GeoJSON.AJAX("map.geojson");
//    geojsonLayer.addTo(map);

//    return "loaded basemap";
//}

//export function custom_load_map(Latitude, Longitude) {
//    //Gets the coordinates from user input and sets map location to that area
//    map.setView({ lat: Latitude, lon: Longitude }, 12);
//    return "loaded basemap location";
//}

//export function getElementValueById(id) {
//    //Identifies and returns the element from a text area by ID
//    const element = document.getElementById(id);
//    return element ? element.value : '';
//}

//export function addLines(data) {
//    let map = L.map('map');
//    var geojson_layer = L.geoJSON().addTo(map);
//    var geojson_data = JSON.parse(String(raw));
//    for (var geojson_item of geojson_data) {
//        geojson_layer.addData(geojson_item);
//    }

//    return "loaded data";
//}

export function toggleClickToAddMarker() {
    if (!map) {
        return "Map is not initialized";
    }

    // Add click event listener
    if (isClickEnabled) {
        map.off('click', handleMapClick);
        isClickEnabled = false;
        return "Click-to-add-marker disabled";
    } else {
        map.on('click', handleMapClick);
        isClickEnabled = true;
        return "Click-to-add-marker enabled";
    }
}

function handleMapClick(e) {
    // Get the latitude and longitude of the click event
    const { lat, lng } = e.latlng;

    // Add a marker at the clicked location
    L.marker([lat, lng]).addTo(map);
    console.log(`Marker added at: ${lat}, ${lng}`);
}