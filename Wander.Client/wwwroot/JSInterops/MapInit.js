/************************************************
 * Map initializations 
 * 
 * Event setting
 * 
 ***********************************************/

import { mapVars } from './MapGlobalVariables.js';
import { setupSearchControl } from './MapSearchAndMovement.js';
import { loadOnStop, showLayer, hideLayer, splitTrail, RemovePlottedTrail } from './MapContent.js';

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
        maxZoom: 19
    });

    const openTopoMap = L.tileLayer('https://{s}.tile.opentopomap.org/{z}/{x}/{y}.png', {
        maxZoom: 19
    });

    // Initialize map with layers
    mapVars.map = L.map('map', {
        center: [42.9446, -122.1090],
        zoom: 12,
        layers: [osm, mapVars.geojsonGroup, mapVars.geojsonGroupBuffer, mapVars.markerGroup, mapVars.plottingLayer],
        pmIgnore: false
    });

    // Setup layer controls
    mapVars.baseMaps = {
        "OpenStreetMap": osm,
        "OpenTopoMap": openTopoMap
    };

    mapVars.overlayMaps = {
        "Trails": mapVars.geojsonGroup,
        "Markers": mapVars.markerGroup,
        "Plotting": mapVars.plottingLayer,
    };

    return mapVars.map;
}

//*********************************************************
//  Leaflet Control: a map control that stays still 
//  relative to the whole page, not the map.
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

    revealControl.addTo(mapVars.map);

    //Set up the custom search bar
    setupSearchControl();

    //  Initialize almostOver
    mapVars.map.almostOver = new L.Handler.AlmostOver(mapVars.map);
    mapVars.map.almostOver.enable();
}

window.mostRecentLine = null;

//******************************************************************
//  Map and window events
function mapEventIntializations(dotNetHelper) {

    //zoom event triggers any time the zoom is changed at all
    mapVars.map.on('zoom', function () {
        //Only if we have displayed lines on the map
        if (mapVars.has_data) {
            //If we zoom out too far hide the trail lines
            if (mapVars.map.getZoom() < mapVars.zoomThresh) {
                hideLayer();
            }
            //If we are not zoomed out enough or we zoomed back in display the lines
            else {
                showLayer();
            }
        }
    });

    mapVars.map.on('geosearch/showlocation', async function (event) {
        if (event.location.isCustom) {
            const trailId = event.location.trailId;
            const trailData = await fetchTrailData(trailId);

            if (trailData.length > 0) {
                // Get the first segment's coordinates
                const firstPoint = trailData[0]; // Assuming trailData contains X, Y coordinates for each point
                const latLng = L.latLng(firstPoint.Y, firstPoint.X); // Switch X and Y if necessary

                // Move camera to the trail's location and zoom in
                mapVars.map.setView(latLng, 12); // You can adjust zoom level as needed
            } else {
                console.log("No trail data found for this trail.");
            }

            console.log("Selected a custom trail:", event.location.label);
        } else {
            console.log("Selected an OSM location:", event.location.label);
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
    window.panToLocation = (lat, lon) => {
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

    mapVars.map.on('pm:create', function (e) {
        const layer = e.layer;
        console.log('pm:create event triggered', e);

        // Only handle line features
        if (e.shape === 'Line') {
            // Store the most recently created line
            window.mostRecentLine = layer;

            const preview = layer.toGeoJSON();
            console.log('Line GeoJSON preview:', preview);
        }
    });

}

// Get the GeoJSON of the most recent line
export function getSelectedTrail() {
    console.log('getSelectedTrail called');

    if (window.mostRecentLine) {
        // Convert the single feature to GeoJSON without wrapping in a FeatureCollection
        const singleFeature = window.mostRecentLine.toGeoJSON();

        const jsonString = JSON.stringify(singleFeature);
        console.log('Returning GeoJSON:', jsonString);

        return jsonString;
    }

    // Return empty string if no line exists
    return "";
};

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

//******************************************************************
// Any functions involing the dotnet helper are set here
export function initialMapLoad(dotNetHelper) {
    mapAndLayerIntializations();
    mapControlIntializations();
    mapEventIntializations(dotNetHelper);

    return "loaded basemap";
}

//******************************************************************
//  Plotting stuff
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
        title: "Erase All Drawings",
        toggle: false,
        onClick: () => {
            mapVars.plottingLayer.clearLayers();
        },
    });

    /* ADD EXISTING TRAILS */
    mapVars.map.pm.Toolbar.createCustomControl({
        name: "addExistingTrails",
        block: "custom",
        className: "leaflet-pm-icon-rotate",
        title: "Add Existing Trails to Plot",
        onClick: () => {
            mapVars.isAddLinesToPlottingEnabled = !mapVars.isAddLinesToPlottingEnabled;
        },
    });

    /* TOGGLE SPLITTING */
    mapVars.map.pm.Toolbar.createCustomControl({
        name: "splitTrails",
        block: "custom",
        className: "leaflet-pm-icon-cut",
        title: "Split a trail",
        onClick: () => {
            mapVars.isSplittingEnabled = !mapVars.isSplittingEnabled;
        },
    });

    /* TOGGLE ERASING */
    mapVars.map.pm.Toolbar.createCustomControl({
        name: "eraseTrails",
        block: "custom",
        className: "leaflet-pm-icon-delete",
        title: "Erase trails",
        onClick: () => {
            mapVars.isEraseEnabled = !mapVars.isEraseEnabled;
        },
    });

    mapVars.map.pm.setPathOptions({
        color: 'red'
    });

    //Runs when you finish plotting a line
    mapVars.map.on('pm:create', function (e) {
        // Check if the created shape is a line
        if (e.shape === 'Line' || e.shape === 'Polyline') {
            const newLine = e.layer;

            newLine.on('click', function (event) {
                splitTrail(newLine, event.latlng);
                RemovePlottedTrail(newLine);
            });
        }
    });
}