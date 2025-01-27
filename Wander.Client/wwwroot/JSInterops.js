const States = Object.freeze({
    STATE_NORMAL: Symbol(0),
    STATE_MARKER: Symbol(1),
    STATE_PLOT: Symbol(2)
});

var state = States.STATE_NORMAL;
var map;
var has_data = false;
var geojsonGroup;
var zoomThresh = 12;
let isClickEnabled = false;
let isPlottingEnabled = false;

let debounceTimeout;
const timeoutMilliseconds = 1000;
let dotNetHelper;

//******************************************************************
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

        //SetupScrollHandler();

        window.panToLocation = (lat, lon) => {
            if (map) {
                const currentCenter = map.getCenter();
                const currentLat = currentCenter.lat;
                const currentLon = currentCenter.lng;

                const distance = getDistance(currentLat, currentLon, lat, lon);

                if (distance < 50) {
                    // Very close: Pan slowly
                    map.flyTo([lat, lon], 13, { duration: 2.5 });
                } else if (distance < 200) {
                    // Medium distance: Pan quicker
                    map.flyTo([lat, lon], 13, { duration: 1.5 });
                } else {
                    // Far distance: Snap immediately
                    map.setView([lat, lon], 13);
                }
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

//******************************************************************
//  Adds a function to window so it can be accessed globally.
//  helper is an object (a MapPage instance), so it can be remembered.
window.addMoveEndHandler = function (helper) {
    map.dotNetHelper = helper;
    map.on('moveend', LoadOnStop);
}

//******************************************************************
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

//******************************************************************
export function addLines(data) {
    if (!map || !geojsonGroup) {
        console.error("Map or geojsonGroup is not initialized. Call load_map() first.");
        return "Map not initialized";
    }

    var geojson_data = JSON.parse(String(data));

    //Create a new geojson layer and add it to the group
    var layer = L.geoJSON(geojson_data);
    geojsonGroup.addLayer(layer);

    //map.fitBounds(layer.getBounds());

    has_data = true;

    return "loaded data";
}

//******************************************************************
export function setZoomThreshold(threshold) {
    zoomThresh = threshold;
}

//******************************************************************
export function hideLayer() {
    if (geojsonGroup && map.hasLayer(geojsonGroup)) {
        map.removeLayer(geojsonGroup);
    }
}

//******************************************************************
export function showLayer() {
    if (geojsonGroup && !map.hasLayer(geojsonGroup)) {
        map.addLayer(geojsonGroup);
    }
}

//******************************************************************
export function custom_load_map(latitude, longitude) {
    //Gets the coordinates from user input and sets map location to that area
    map.setView({ lat: latitude, lon: longitude }, 12);
    return "loaded basemap location";
}

//******************************************************************
document.addEventListener('DOMContentLoaded', () => {
    load_map(); // Ensure the map is loaded on page load
});

//******************************************************************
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

//******************************************************************
function handleMapClick(e) {
    // Get the latitude and longitude of the click event
    const { lat, lng } = e.latlng;

    // Add a marker at the clicked location
    L.marker([lat, lng]).addTo(map);
    console.log(`Marker added at: ${lat}, ${lng}`);
}

//******************************************************************
export function getDistance(lat1, lon1, lat2, lon2) {
    //Arrow function to convert to radians
    const toRad = (value) => (value * Math.PI) / 180;

    // Radius of Earth in kilometers
    const earthRadius = 6371; 

    //Difference in longitudes and latitudes
    const dLat = toRad(lat2 - lat1);
    const dLon = toRad(lon2 - lon1);

    //Get the distance between two points using the Haversine formula
    const haversineComponent =
        Math.sin(dLat / 2) * Math.sin(dLat / 2) +
        Math.cos(toRad(lat1)) *
        Math.cos(toRad(lat2)) *
        Math.sin(dLon / 2) *
        Math.sin(dLon / 2);

    // Calculates the angular distance in radians
    const centralAngle = 2 * Math.asin(Math.sqrt(haversineComponent));

    // Distance in kilometers
    return earthRadius * centralAngle; 
}

//******************************************************************
export function TogglePlotState() {
    if (map) {
        if (state == States.STATE_NORMAL) {
            map.on('click', PlotRoute);
            state = States.STATE_PLOT;
        }
        else if (state == States.STATE_PLOT) {
            map.off('click', PlotRoute);
            state = States.STATE_NORMAL;
        }
    }
}

//******************************************************************
//  clear plotting elements from map
export function ClearPlotting() {
    if (map) {
        map.removeLayer(polyline);
        polyline = null;

        map.removeLayer(marker);
        marker = null;

        routeCoords = [];
    }
}

//******************************************************************
//  OnClick when plotting is toggled. 
//  Adds a polyline and adds to it as more points are selected
var routeCoords = [];
let marker = null;
let polyline = null;
function PlotRoute(e) {
    if (map && state == States.STATE_PLOT) {

        //  get coords and add to list
        const { lat, lng } = e.latlng;
        const length = routeCoords.push([lat, lng]);

        //  initialize
        if (length == 1) {
            polyline = L.polyline(routeCoords, { color: 'blue' }).addTo(map);
            marker = L.marker(routeCoords[length - 1]).addTo(map);
        }
        //  add
        else {
            polyline.addLatLng(routeCoords[length - 1])
        }
    }
}

//******************************************************************
//  Map stop-scrolling handler
//  Uses a debounce to add a delay of timeoutMilliseconds
function SetupScrollHandler() {
    map.on('moveend', function () {

});}

//******************************************************************
//  Invokes UploadDataBounded() in blazor c# code

function LoadOnStop() {
    clearTimeout(debounceTimeout);

    debounceTimeout = setTimeout(() => {
        //const center = map.getCenter();
        //map.dotNetHelper.invokeMethodAsync('OnMapMoveEnd',
        //    center.lat,
        //    center.lng,
        //    map.getZoom()
        //);
        map.dotNetHelper.invokeMethodAsync('UploadDataBounded');
    }, timeoutMilliseconds)
}