const States = Object.freeze({
    STATE_NORMAL: Symbol(0),
    STATE_MARKER: Symbol(1),
    STATE_PLOT: Symbol(2)
});

// All global variables are reset on page load
// #region global_variables
var map;

var geojsonGroup = L.layerGroup();
let previousLayerGroup = L.layerGroup();
geojsonGroup.addLayer(previousLayerGroup);
var geojsonGroupBuffer = L.layerGroup();
var markerGroup = L.layerGroup();
var plotGroup = L.layerGroup();

// These are needed for the layer control
var baseMaps;
var overlayMaps;

var state = States.STATE_NORMAL;
var has_data = false;
var zoomThresh = 12;
var isClickEnabled = false;

var debounceTimeout;
const timeoutMilliseconds = 300;
var dotNetHelper;

var routeCoords = [];
var marker = null;
var polyline = null;
// #endregion

// Sets all layers, events, and controls, as well as the map itself
// Needs to be set again on page load
// #region map_intializations
// Setup all map layers, including retrieving data from API for base layers
function mapAndLayerIntializations() {
    var osm = L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
        maxZoom: 19,
        attribution: '© OpenStreetMap'
    });
    var openTopoMap = L.tileLayer('https://{s}.tile.opentopomap.org/{z}/{x}/{y}.png', {
        maxZoom: 19,
        attribution: 'Map data: © OpenStreetMap contributors, SRTM | Map style: © OpenTopoMap (CC-BY-SA)'
    });

//intialize map, centered on crater lake. Layers controls what layers are active on map load
var map = L.map('map', {
    center: [42.9446, -122.1090],
    zoom: 12,
    layers: [osm, geojsonGroup, geojsonGroupBuffer, markerGroup, plotGroup]
});

    // Sets what layers belongs to what for the purposes of the layer control
    baseMaps = {
        "OpenStreetMap": osm,
        "OpenTopoMap": openTopoMap
    };
    overlayMaps = {
        "Trails": geojsonGroup,
        "Markers": markerGroup,
        "Plotted Routes": plotGroup
    };
}

// Leaflet Control: a map control that stays still relative to the whole page, not the map
function mapControlIntializations() {
    var layerControl = L.control.layers(baseMaps, overlayMaps, { position: 'bottomleft' }).addTo(map);

    //Create zoom level display
    L.Control.zoomValue = L.Control.extend({
        onAdd: function (map) {
            var zoomDisplay = L.DomUtil.create('div');

            zoomDisplay.style.backgroundColor = 'rgba(255, 255, 255, 0.8)';
            zoomDisplay.style.padding = '5px';
            zoomDisplay.style.borderRadius = '4px';
            zoomDisplay.textContent = `Zoom Level: ${map.getZoom()}`;

            //Update the display to show current zoom level
            map.on('zoom', function () { zoomDisplay.textContent = `Zoom Level: ${map.getZoom()}`; });

            return zoomDisplay;
        },

        onRemove: function (map) {
            // Nothing to do here
        }
    });
    var zoomDisplay = new L.Control.zoomValue();
    zoomDisplay.addTo(map);
}

function mapEventIntializations(dotNetHelper) {
    //******************************************************************
    //zoom event triggers any time the zoom is changed at all
    map.on('zoom', function () {
        //Only if we have displayed lines on the map
        if (has_data) {
            //If we zoom out too far hide the trail lines
            if (map.getZoom() < zoomThresh) {
                hideLayer();
            }
            //If we are not zoomed out enough or we zoomed back in display the lines
            else {
                showLayer();
            }
        }
    });

    // The click event. Take a wild guess
    map.on('click', function (e) {
        // Get the longitude and latitude of the clicked point
        // Invoke the function in MapPage to update the coordinates
        dotNetHelper.invokeMethodAsync('ReceiveCoordinates', e.latlng.lat, e.latlng.lng);
    });
}
// #endregion

// Sets window events
// Document events can be set here, but won't run on page changebacks
// #region window_events
//******************************************************************
// Handles map moves. Speed and travel behavior is determined by distance
window.panToLocation = (lat, lon) => {
    if (map) {
        const currentCenter = map.getCenter();

        const distance = getDistance(currentCenter.lat, currentCenter.lng, lat, lon);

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

//******************************************************************
// Adds a function to window so it can be accessed globally.
// Helper is an object (a MapPage instance), so it can be remembered.
window.addMoveEndHandler = function (helper) {
    map.dotNetHelper = helper;
    map.on('moveend', loadOnStop);
}

//******************************************************************
// Ensures the map is loaded on page load
window.addEventListener('DOMContentLoaded', () => {
    intialMapLoad();
});
// #endregion

// #region map_functions
//******************************************************************
// OnClick event when plotting is toggled. 
// Adds a polyline and adds to it as more points are selected
function plotRoute(e) {
    if (map && state == States.STATE_PLOT) {

        // get coords and add to list
        const { lat, lng } = e.latlng;
        const length = routeCoords.push([lat, lng]);

        // initialize
        if (length == 1) {
            polyline = L.polyline(routeCoords, { color: 'blue' }).addTo(plotGroup);
            marker = L.marker(routeCoords[length - 1]).addTo(markerGroup);
        }
        // add
        else {
            polyline.addLatLng(routeCoords[length - 1])
        }
    }
}

//******************************************************************
// Invokes UploadDataBounded() in blazor c# code
function loadOnStop() {
    if (map.getZoom() >= zoomThresh) {
        clearTimeout(debounceTimeout);

        debounceTimeout = setTimeout(() => {
            map.dotNetHelper.invokeMethodAsync('AddAllTrailsBounded');
        }, timeoutMilliseconds)
    }
}
// #endregion

// #region map_controls
//Adds layers to the map
var layerControl = L.control.layers(baseMaps, overlayMaps, { position: 'bottomleft' }).addTo(map);

//Create zoom level display
L.Control.zoomValue = L.Control.extend({
    onAdd: function (map) {
        var zoomDisplay = L.DomUtil.create('div');

        zoomDisplay.style.backgroundColor = 'rgba(255, 255, 255, 0.8)';
        zoomDisplay.style.padding = '5px';
        zoomDisplay.style.borderRadius = '4px';
        zoomDisplay.textContent = `Zoom Level: ${map.getZoom()}`;

//******************************************************************
// Generates a random color for the trails
function getRandomColor() {
    return `#${Math.floor(Math.random() * 16777215).toString(16)}`;
}

//******************************************************************
// Add a marker at the clicked location
function handleMapClick(e) {
    // Get the latitude and longitude of the click event
    const { lat, lng } = e.latlng;

    L.marker([lat, lng]).addTo(markerGroup);
    console.log(`Marker added at: ${lat}, ${lng}`);
}
// #endregion

// Contains all functions avaliable to the C# code
// #region export_functions
//******************************************************************
// Any functions involing the dotnet helper are set here
export function intialMapLoad(dotNetHelper) {
    mapAndLayerIntializations();
    mapControlIntializations();
    mapEventIntializations(dotNetHelper);

    return "loaded basemap";
}

//******************************************************************
// Returns the current bounds of the map as a pair of coords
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
//var layer = null;
//var oldLayer = null;
export function addLines(data, popup_data = null) {
    if (!map || !geojsonGroup) {
        console.error("Map or geojsonGroup is not initialized. Call intialMapLoad() first.");
        return "Map not initialized";
    }

    let newLayerGroup = L.layerGroup();

    var geojson_data = null;

    data.forEach(trail => {
        geojson_data = JSON.parse(String(trail));
        newLayerGroup.addLayer(L.geoJSON(geojson_data));
    });

    geojsonGroup.addLayer(newLayerGroup);

    setTimeout(() => {
        if (previousLayerGroup) {
            geojsonGroup.removeLayer(previousLayerGroup);
        }
        previousLayerGroup = newLayerGroup;
        console.log("removed old stuff");
    }, 100);

    if (popup_data != null) {
        layer.bindPopup(popup_data);
    }

    has_data = true;

    return "loaded data";
}

//******************************************************************
// Sets the current zoom level threshold for the map
export function setZoomThreshold(threshold) {
    zoomThresh = threshold;
}

//******************************************************************
// Removes the trails layer completly from the map
export function hideLayer() {
    if (geojsonGroup && map.hasLayer(geojsonGroup)) {
        map.removeLayer(geojsonGroup);
    }
}

//******************************************************************
// Adds the layer back to the map
export function showLayer() {
    if (geojsonGroup && !map.hasLayer(geojsonGroup)) {
        map.addLayer(geojsonGroup);
    }
}

//******************************************************************
// Gets the coordinates from user input and sets map location to that area
export function loadMapLocation(latitude, longitude) {
    map.setView({ lat: latitude, lon: longitude }, 12);
    return "loaded basemap location";
}

//******************************************************************
// Enables adding markers to the map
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
// Gets the distance between two points
// The data we have is three dimensional
// We use the Haversine formula for sphere distances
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
// Enables/disables plotting
export function togglePlotState() {
    if (map) {
        if (state == States.STATE_NORMAL) {
            map.on('click', plotRoute);
            state = States.STATE_PLOT;
        }
        else if (state == States.STATE_PLOT) {
            map.off('click', plotRoute);
            state = States.STATE_NORMAL;
        }
    }
}

//******************************************************************
// Clear plotting elements from map
export function clearPlotting() {
    if (map) {
        map.removeLayer(polyline);
        polyline = null;

        map.removeLayer(marker);
        marker = null;

        routeCoords = [];
    }
}
// #endregion