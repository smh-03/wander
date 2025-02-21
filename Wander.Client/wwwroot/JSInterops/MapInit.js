/************************************************
 * Map initializations 
 * 
 * Event setting
 * 
 ***********************************************/

import { CustomSearchProvider } from './JSClasses.js';

// All global variables are reset on page load
export let map = null;
export let geojsonGroup = null;
export let previousLayerGroup = null;
let geojsonGroupBuffer = null;
let markerGroup = null;
let plotGroup = null;
let baseMaps = null;
let overlayMaps = null;
let layerControl = null;

let has_data = false;
export let zoomThresh = 12;
let isClickEnabled = false;

let debounceTimeout;
const timeoutMilliseconds = 300;
let routeCoords = [];
let marker = null;
let polyline = null;

//**************************************************************************
// Sets all layers, events, and controls, as well as the map itself
// Needs to be set again on page load
// Setup all map layers, including retrieving data from API for base layers
function mapAndLayerIntializations() {

    // Initialize layer groups first
    geojsonGroup = L.layerGroup();
    previousLayerGroup = L.layerGroup();
    geojsonGroup.addLayer(previousLayerGroup);
    geojsonGroupBuffer = L.layerGroup();
    markerGroup = L.layerGroup();
    plotGroup = L.layerGroup();

    const osm = L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
        maxZoom: 19,
        attribution: '© OpenStreetMap'
    });

    const openTopoMap = L.tileLayer('https://{s}.tile.opentopomap.org/{z}/{x}/{y}.png', {
        maxZoom: 19,
        attribution: 'Map data: © OpenStreetMap contributors, SRTM | Map style: © OpenTopoMap (CC-BY-SA)'
    });

    // Initialize map with layers
    map = L.map('map', {
        center: [42.9446, -122.1090],
        zoom: 12,
        layers: [osm, geojsonGroup, geojsonGroupBuffer, markerGroup, plotGroup]
    });

    // Setup layer controls
    baseMaps = {
        "OpenStreetMap": osm,
        "OpenTopoMap": openTopoMap
    };

    overlayMaps = {
        "Trails": geojsonGroup,
        "Markers": markerGroup,
        "Plotted Routes": plotGroup
    };

    return map;
}

//*********************************************************
//  Leaflet Control: a map control that stays still 
//  relative to the whole page, not the map.
function mapControlIntializations() {

    if (!map) return;

    // Add layer control
    L.control.layers(baseMaps, overlayMaps, { position: 'bottomleft' }).addTo(map);

    // Add zoom display control
    L.Control.zoomValue = L.Control.extend({
        onAdd: function (map) {
            const zoomDisplay = L.DomUtil.create('div');
            zoomDisplay.style.backgroundColor = 'rgba(255, 255, 255, 0.8)';
            zoomDisplay.style.padding = '5px';
            zoomDisplay.style.borderRadius = '4px';
            zoomDisplay.textContent = `Zoom Level: ${map.getZoom()}`;
            map.on('zoom', () => {
                zoomDisplay.textContent = `Zoom Level: ${map.getZoom()}`;
            });
            return zoomDisplay;
        },
        onRemove: function (map) { }
    });

    new L.Control.zoomValue().addTo(map);

    //RevealOSM starts here
    const revealControl = new L.Control.RevealOSM({
        position: "topright", // Adjust control position
        option1: "value",     // Replace with actual options if needed
    });

    revealControl.addTo(map);

    //Set up the custom search bar
    setupSearchControl();
}

//******************************************************************
//  Map and window events
function mapEventIntializations(dotNetHelper) {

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
    map.on('geosearch/showlocation', function (event) {
        if (event.location.isCustom) {
            console.log("Selected a custom trail:", event.location.label);
        } else {
            console.log("Selected a default OSM result:", event.location.label);
        }
    });

    // The click event. Take a wild guess
    map.on('click', function (e) {
        // Get the longitude and latitude of the clicked point
        // Invoke the function in MapPage to update the coordinates
        dotNetHelper.invokeMethodAsync('ReceiveCoordinates', e.latlng.lat, e.latlng.lng);
    });


    // Sets window events
    // Document events can be set here, but won't run on page changebacks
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

    // Adds a function to window so it can be accessed globally.
    // Helper is an object (a MapPage instance), so it can be remembered.
    window.addMoveEndHandler = function (helper) {
        map.dotNetHelper = helper;
        map.on('moveend', loadOnStop);
    }

    // Ensures the map is loaded on page load
    window.addEventListener('DOMContentLoaded', () => {
        intialMapLoad();
    });
}

//******************************************************************
// Any functions involing the dotnet helper are set here
export function initialMapLoad(dotNetHelper) {
    mapAndLayerIntializations();
    mapControlIntializations();
    mapEventIntializations(dotNetHelper);

    return "loaded basemap";
}

//******************************************************************
// Initialize the search bar with both sources
async function setupSearchControl() {
    const trails = await fetchTrailNames();
    const provider = new CustomSearchProvider(trails);

    const searchControl = new GeoSearch.GeoSearchControl({
        provider: provider
    });

    map.addControl(searchControl);
}

//******************************************************************
//Gets the trail names from the database
async function fetchTrailNames() {
    const response = await fetch("/api/trail/names");
    return response.ok ? await response.json() : [];
}