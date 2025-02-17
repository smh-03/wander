const States = Object.freeze({
    STATE_NORMAL: Symbol(0),
    STATE_MARKER: Symbol(1),
    STATE_PLOT: Symbol(2)
});

// #region map_and_layers_intialization
//Setup all map layers, including retrieving data from API for base layers
var osm = L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
    maxZoom: 19,
    attribution: '© OpenStreetMap'
});
var openTopoMap = L.tileLayer('https://{s}.tile.opentopomap.org/{z}/{x}/{y}.png', {
    maxZoom: 19,
    attribution: 'Map data: © OpenStreetMap contributors, SRTM | Map style: © OpenTopoMap (CC-BY-SA)'
});
var geojsonGroup = L.layerGroup();
var markerGroup = L.layerGroup();
var plotGroup = L.layerGroup();

//intialize map, centered on crater lake. Layers controls what layers are active on map load
var map = L.map('map', {
    center: [42.9446, -122.1090],
    zoom: 12,
    layers: [osm, geojsonGroup, markerGroup, plotGroup]
});

var baseMaps = {
    "OpenStreetMap": osm,
    "OpenTopoMap": openTopoMap
};
var overlayMaps = {
    "Trails": geojsonGroup,
    "Markers": markerGroup,
    "Plotted Routes" : plotGroup
};
// #endregion

// #region global_variables
var state = States.STATE_NORMAL;
var has_data = false;
var zoomThresh = 12;
let isClickEnabled = false;

let debounceTimeout;
const timeoutMilliseconds = 300;
let dotNetHelper;

var routeCoords = [];
let marker = null;
let polyline = null;
// #endregion

// #region map_and_window_events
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

//******************************************************************
//  Handles map moves. Speed and travel behavior is determined by distance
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
//  Adds a function to window so it can be accessed globally.
//  helper is an object (a MapPage instance), so it can be remembered.
window.addMoveEndHandler = function (helper) {
    map.dotNetHelper = helper;
    map.on('moveend', loadOnStop);
}
// #endregion

// #region map_functions
//******************************************************************
//  OnClick when plotting is toggled. 
//  Adds a polyline and adds to it as more points are selected
function plotRoute(e) {
    if (map && state == States.STATE_PLOT) {

        //  get coords and add to list
        const { lat, lng } = e.latlng;
        const length = routeCoords.push([lat, lng]);

        //  initialize
        if (length == 1) {
            polyline = L.polyline(routeCoords, { color: 'blue' }).addTo(plotGroup);
            marker = L.marker(routeCoords[length - 1]).addTo(markerGroup);
        }
        //  add
        else {
            polyline.addLatLng(routeCoords[length - 1])
        }
    }
}

//******************************************************************
//  Invokes UploadDataBounded() in blazor c# code
function loadOnStop() {
    clearTimeout(debounceTimeout);

    debounceTimeout = setTimeout(() => {
        map.dotNetHelper.invokeMethodAsync('AddAllTrailsBounded');
    }, timeoutMilliseconds)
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
// #endregion

// #region export_functions
//******************************************************************
export function intialMapLoad(dotNetHelper) {
    //The click event. Take a wild guess
    map.on('click', function (e) {
        //Get the longitude and latitude of the clicked point
        var lat = e.latlng.lat;
        var lng = e.latlng.lng;

        //Invoke the function in MapPage to update the coordinates
        dotNetHelper.invokeMethodAsync('ReceiveCoordinates', lat, lng);
    });

    return "loaded basemap";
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
export function addLines(data, popup_data = null) {
    if (!map || !geojsonGroup) {
        console.error("Map or geojsonGroup is not initialized. Call intialMapLoad() first.");
        return "Map not initialized";
    }

    var geojson_data = JSON.parse(String(data));
    //Create a new geojson layer and add it to the group
    var layer = L.geoJSON(geojson_data);
    geojsonGroup.addLayer(layer);

    if (popup_data !=  null) {
        layer.bindPopup(popup_data);
    }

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
export function loadMapLocation(latitude, longitude) {
    //Gets the coordinates from user input and sets map location to that area
    map.setView({ lat: latitude, lon: longitude }, 12);
    return "loaded basemap location";
}

//******************************************************************
document.addEventListener('DOMContentLoaded', () => {
    intialMapLoad(); // Ensure the map is loaded on page load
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
    L.marker([lat, lng]).addTo(markerGroup);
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
//  clear plotting elements from map
export function clearPlotting() {
    if (map) {
        map.removeLayer(polyline);
        polyline = null;

        map.removeLayer(marker);
        marker = null;

        routeCoords = [];
    }
}
//******************************************************************
//  Adjusts map size while constantly updating
//******************************************************************
window.resizeMap = function() {
    let mapDiv = document.getElementById("map");
    if (mapDiv) {
        let width = window.innerWidth;
        let height = width * 0.5; //Adjust the ratio here

        mapDiv.style.width = width + "px";
        mapDiv.style.height = height + "px";
    }
}

// Run on load
window.addEventListener("load", resizeMap);

// Run when resizing the window
window.addEventListener("resize", resizeMap);

// #endregion