/************************************************
 * Map initializations 
 * 
 * Event setting
 * 
 ***********************************************/

import { mapVars } from './MapGlobalVariables.js';
import { setupSearchControl } from './MapSearchAndMovement.js';
import { loadOnStop, showLayer, hideLayer, splitTrail, RemovePlottedTrail } from './MapContent.js';
import { getDistance, saveMarker } from './MapUtil.js';

// All global variables are reset on page load

//**************************************************************************
// Sets all layers, events, and controls, as well as the map itself
// Needs to be set again on page load
// Setup all map layers, including retrieving data from API for base layers
function mapAndLayerIntializations() {

    // Initialize layer groups first
    mapVars.geojsonGroup = L.layerGroup();
    mapVars.previousLayerGroup = L.layerGroup();
    mapVars.geojsonGroup.addLayer(mapVars.previousLayerGroup);
    mapVars.geojsonGroupBuffer = L.layerGroup();
    mapVars.markerGroup = L.layerGroup();
    mapVars.plottingLayer = L.layerGroup();

    const osm = L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
        maxZoom: 19,
        noWrap: true
    });

    const openTopoMap = L.tileLayer('https://{s}.tile.opentopomap.org/{z}/{x}/{y}.png', {
        maxZoom: 19,
        noWrap: true,
        reuseTiles: true,
        keepBuffer: 2,
    });

    var satelliteMap = L.tileLayer('https://server.arcgisonline.com/ArcGIS/rest/services/World_Imagery/MapServer/tile/{z}/{y}/{x}', {
        attribution: 'Tiles &copy; Esri &mdash; Source: Esri, i-cubed, USDA, USGS, AEX, GeoEye, Getmapping, Aerogrid, IGN, IGP, UPR-EGP, and the GIS User Community',
        noWrap: true
    });

    const bounds = L.latLngBounds(
        L.latLng(-85, -180),
        L.latLng(85, 180)
    );

    // Initialize map with layers
    mapVars.map = L.map('map', {
        center: [42.9446, -122.1090],
        zoom: 12,
        minZoom: 3,
        maxBounds: bounds,
        maxBoundsViscosity: 1.0,
        layers: [osm, mapVars.geojsonGroup, mapVars.geojsonGroupBuffer, mapVars.markerGroup, mapVars.plottingLayer],
        pmIgnore: false
    });

    // Setup layer controls
    mapVars.baseMaps = {
        "OpenStreetMap": osm,
        "OpenTopoMap": openTopoMap,
        "SatelliteMap": satelliteMap
    };

    mapVars.overlayMaps = {
        "Trails": mapVars.geojsonGroup,
        "Markers": mapVars.markerGroup,
        "Plotting": mapVars.plottingLayer,
    };

    return mapVars.map;
}

//*********************************************************
// Leaflet Control: a map control that stays still 
// relative to the whole page, not the map.
function mapControlIntializations() {

    if (!mapVars.map) return;

    // Add layer control
    L.control.layers(mapVars.baseMaps, mapVars.overlayMaps, { position: 'bottomleft' }).addTo(mapVars.map);

    // Add zoom display control
    L.Control.zoomValue = L.Control.extend({
        onAdd: function (map) {
            const zoomDisplay = L.DomUtil.create('div');
            zoomDisplay.style.backgroundColor = 'rgba(255, 255, 255, 0.8)';
            zoomDisplay.style.padding = '5px';
            zoomDisplay.style.borderRadius = '4px';
            zoomDisplay.textContent = `Zoom Level: ${mapVars.map.getZoom()}`;
            map.on('zoom', () => {
                zoomDisplay.textContent = `Zoom Level: ${mapVars.map.getZoom()}`;
            });
            return zoomDisplay;
        },
        onRemove: function (map) { }
    });

    new L.Control.zoomValue().addTo(mapVars.map);

    initializePlotting();

    //RevealOSM starts here
    const revealControl = new L.Control.RevealOSM({
        position: "topright", // Adjust control position
        option1: "value",     // Replace with actual options if needed
    });


    //Set up the custom search bar
    setupSearchControl();

    //Load the trails around the starting location
    //mapVars.map.dotNetHelper.invokeMethodAsync('AddInitialTrails');

    //  Initialize almostOver
    mapVars.map.almostOver = new L.Handler.AlmostOver(mapVars.map);
    mapVars.map.almostOver.enable();

    //Random string for the Arbitrary Query for initialization
    var stringChars = "8ogbupip98y20©";

    var finalString = new String(stringChars);

    //userservice.ArbitraryTask(finalString);
}

//******************************************************************
// Map and window events
function mapEventIntializations(dotNetHelper) {

    // zoom event triggers any time the zoom is changed at all
    mapVars.map.on('zoom', function () {
        // Only if we have displayed lines on the map
        if (mapVars.has_data) {
            // If we zoom out too far hide the trail lines
            if (mapVars.map.getZoom() < mapVars.zoomThresh) {
                hideLayer();
            }
            // If we are not zoomed out enough or we zoomed back in display the lines
            else {
                showLayer();
            }
        }
    });

    mapVars.map.on('geosearch/showlocation', function (event) {
        if (event.location.isCustom) {
            console.log("Selected a custom trail:", event.location.label);
            // Use x and y properties
        } else {
            console.log("Selected a default result:", event.location.label);
        }
    });

    // The click event. Take a wild guess
    mapVars.map.on('click', function (e) {
        // Get the longitude and latitude of the clicked point
        // Invoke the function in MapPage to update the coordinates
        dotNetHelper.invokeMethodAsync('ReceiveCoordinates', e.latlng.lat, e.latlng.lng);
    });

    // Sets window events
    // Document events can be set here, but won't run on page changebacks
}

// Adds a function to window so it can be accessed globally.
// Helper is an object (a MapPage instance), so it can be remembered.
window.addMoveEndHandler = function (helper) {
    mapVars.map.dotNetHelper = helper;
    mapVars.map.on('moveend', loadOnStop);
}

// Ensures the map is loaded on page load
window.addEventListener('DOMContentLoaded', () => {
    intialMapLoad();
});

export function panToLocation(lat, lon) {
    if (mapVars.map) {
        const currentCenter = mapVars.map.getCenter();

        const distance = getDistance(currentCenter.lat, currentCenter.lng, lat, lon);

        if (distance < 50) {
            // Very close: Pan slowly
            mapVars.map.flyTo([lat, lon], 13, { duration: 2.5 });
        } else if (distance < 200) {
            // Medium distance: Pan quicker
            mapVars.map.flyTo([lat, lon], 13, { duration: 1.5 });
        } else {
            // Far distance: Snap immediately
            mapVars.map.setView([lat, lon], 13);
        }
    }
};

//******************************************************************
// Any functions involing the dotnet helper are set here
export function initialMapLoad(dotNetHelper) {
    mapAndLayerIntializations();
    mapControlIntializations();
    mapEventIntializations(dotNetHelper);

    return "loaded basemap";
}

//******************************************************************
// Plotting stuff
function initializePlotting() {
    mapVars.map.pm.addControls({
        position: 'topleft',
        drawCircleMarker: false,
        drawRectangle: false,
        drawPolygon: false,
        drawCircle: false,
        drawText: false,
        cutPolygon: false,
        rotateMode: false,
        oneBlock: true,
        removalMode: false,
    });

    mapVars.map.pm.setGlobalOptions({ layerGroup: mapVars.plottingLayer });

    /* ERASE ALL */
    mapVars.map.pm.Toolbar.createCustomControl({
        name: "eraseAll",
        block: "custom",
        className: "leaflet-pm-icon-delete",
        title: "Erase All Drawings (Shortcut: e)", // change showing e
        toggle: false,
        onClick: eraseAllDrawings,
    });

    function eraseAllDrawings() {
        mapVars.plottingLayer.clearLayers();
    }

    /* ADD EXISTING TRAILS */
    mapVars.map.pm.Toolbar.createCustomControl({
        name: "addExistingTrails",
        block: "custom",
        className: "leaflet-pm-icon-rotate",
        title: "Add Existing Trails to Plot (Shortcut: a)", // change showing a
        onClick: toggleAddExistingTrails,
    });
    function toggleAddExistingTrails() {
        mapVars.isAddLinesToPlottingEnabled = !mapVars.isAddLinesToPlottingEnabled;
    }

    /* TOGGLE SPLITTING */
    mapVars.map.pm.Toolbar.createCustomControl({
        name: "splitTrails",
        block: "custom",
        className: "leaflet-pm-icon-cut",
        title: "Split a trail (Shortcut: s)", // changes showing s
        onClick: toggleSplitting,
    });
    function toggleSplitting() {
        mapVars.isSplittingEnabled = !mapVars.isSplittingEnabled;
    }

    /* TOGGLE ERASING */
    mapVars.map.pm.Toolbar.createCustomControl({
        name: "eraseTrails",
        block: "custom",
        className: "leaflet-pm-icon-delete",
        title: "Erase trails (Shortcut: d)",//changes showing d
        onClick: toggleErasing,
    });
    function toggleErasing() {
        mapVars.isEraseEnabled = !mapVars.isEraseEnabled;
    }

    mapVars.map.pm.setPathOptions({
        color: 'red'
    });

    // Runs when you finish plotting a line
    mapVars.map.on('pm:create', function (e) {
        if (e.shape === 'Line' || e.shape === 'Polyline') {
            const newLine = e.layer;

            // add geojson feature so splitting is possible
            const coordinates = newLine.getLatLngs().map(latlng => [latlng.lng, latlng.lat]);
            newLine.feature = {
                type: "Feature",
                geometry: {
                    type: "LineString",
                    coordinates: coordinates
                },
                properties: {}
            };

            // prevent nested coords
            if (!(coordinates.length > 0 && Array.isArray(coordinates[0]) && coordinates[0].length > 0 && !isNaN(coordinates[0][0]))) {
                const flatCoordinates = coordinates[0].map(latlng => [latlng.lng, latlng.lat]);
                newLine.feature.geometry.coordinates = flatCoordinates;
            }

            newLine.on('click', function (event) {
                splitTrail(newLine, event.latlng);
                RemovePlottedTrail(newLine);
            });
        }
    });

    // Keyboard shortcuts actual key events
    document.addEventListener("keydown", function (event) {
        if (isTypingInInput()) return;

        switch (event.key.toLowerCase()) {
            case "e": // Erase all
                eraseAllDrawings();
                break;
            case "r": // Add existing trails
                toggleAddExistingTrails();
                break;
            case "t": // Toggle splitting   
                toggleSplitting();
                break;
            case "y": // Toggle erasing
                toggleErasing();
                break;
        }
    });

    let currentPopup = null;

    mapVars.map.on('pm:create', function (e) {
        if (e.shape === 'Marker') {
            const marker = e.layer;

            marker.on('click', function () {
                // Close existing popup if any
                if (currentPopup) {
                    mapVars.map.closePopup(currentPopup);
                    currentPopup = null;
                }

                // Create container
                const container = L.DomUtil.create('div');

                const input = L.DomUtil.create('input', '', container);
                input.type = 'text';
                input.placeholder = 'Enter name';
                input.style.marginRight = '5px';

                const button = L.DomUtil.create('button', '', container);
                button.innerText = 'Save';

                // Prevent map click propagation
                L.DomEvent.disableClickPropagation(container);

                // Save action
                button.onclick = () => {
                    const name = input.value.trim();
                    if (name) {
                        saveMarker({
                            name,
                            lat: marker.getLatLng().lat,
                            lng: marker.getLatLng().lng
                        });
                        mapVars.map.closePopup(currentPopup);
                        currentPopup = null;
                    }
                };

                // Create and show popup BELOW the marker
                currentPopup = L.popup({
                    offset: [0, 0],
                    closeOnClick: false,
                    autoClose: true,
                    closeButton: false
                })
                    .setLatLng(marker.getLatLng())
                    .setContent(container)
                    .openOn(mapVars.map);
            });
        }
    });

    mapVars.map.on('click', function (e) {
        // Close the popup if it's open
        if (currentPopup) {
            mapVars.map.closePopup(currentPopup);
            currentPopup = null;
        }
    });

    // pan distance in pixels
    const panAmount = 200;

    //  WASD map movement
    document.addEventListener('keydown', function (e) {
        if (isTypingInInput()) return;

        switch (e.key.toLowerCase()) {
            case 'w':
                mapVars.map.panBy([0, -panAmount]);
                break;
            case 'a':
                mapVars.map.panBy([-panAmount, 0]);
                break;
            case 's':
                mapVars.map.panBy([0, panAmount]);
                break;
            case 'd':
                mapVars.map.panBy([panAmount, 0]);
                break;
        }
    });

    function isTypingInInput() {
        const activeElement = document.activeElement;
        return activeElement.tagName === "INPUT" || activeElement.tagName === "TEXTAREA";
    }
}
export function clearCanvas() {
    mapVars.plottingLayer.clearLayers();
}

export function getCurrentPosition() {
    return new Promise(function (resolve, reject) {
        if (!navigator.geolocation) {
            reject('Geolocation not supported.');
        } else {
            navigator.geolocation.getCurrentPosition(
                function (position) {
                    resolve({
                        Lat: position.coords.latitude,
                        Lng: position.coords.longitude
                    });
                },
                function (error) {
                    reject(error.message);
                });
        }
    });
}