/********************************************************
 * Functions for manipulating content on the map
 * 
 *******************************************************/

import { mapVars } from './MapGlobalVariables.js';

//******************************************************************
// Sets the current zoom level threshold for the map
export function setZoomThreshold(threshold) {
    mapVars.zoomThresh = threshold;
}

//******************************************************************
// Removes the trails layer completly from the map
export function hideLayer() {
    if (mapVars.geojsonGroup && mapVars.map.hasLayer(mapVars.geojsonGroup)) {
        mapVars.map.removeLayer(mapVars.geojsonGroup);
    }
}

//******************************************************************
// Adds the layer back to the map
export function showLayer() {
    if (mapVars.geojsonGroup && !mapVars.map.hasLayer(mapVars.geojsonGroup)) {
        mapVars.map.addLayer(mapVars.geojsonGroup);
    }
}

//****************************************
// generates info popup
function generateTrailPopup(feature) {
    if (!feature.properties) {
        return "no data available";
    }
    console.log(feature.properties); // Add this to check the properties

    let terrain = feature.properties.terrain || "Unknown Terrain";
    let distance = feature.properties.distance || "Unknown Distance";

    return `<b>Path Type:</b> ${terrain}<br>
            <b>Path Distance:</b> ${distance}<br>`;
}

//******************************************************************
// Invokes UploadDataBounded() in blazor c# code
export function loadOnStop() {
    if (mapVars.map.getZoom() >= mapVars.zoomThresh) {
        clearTimeout(mapVars.debounceTimeout);

        mapVars.debounceTimeout = setTimeout(() => {
            mapVars.map.dotNetHelper.invokeMethodAsync('AddAllTrailsBounded');
        }, mapVars.timeoutMilliseconds)
    }
}

//******************************************************************
//  Adds lines contained in 'data' to the map
export function addLines(data) {

    console.log("in add lines");

    //  Initialization check
    if (!mapVars.map || !mapVars.geojsonGroup) {
        console.error("Map or geojsonGroup is not initialized. Call intialMapLoad() first.");
        return "Map not initialized";
    }

    let newLayerGroup = L.layerGroup();

    //  go through data
    data.forEach(trail => {
        let geojson_data = JSON.parse(String(trail));

        //  Set trail
        let outerTrail = L.geoJSON(geojson_data, {
            style: {
                color: "#1E3A8A",  // Dark blue border
                weight: 6,
                opacity: 1
            }
        });

        // Create the inner line
        let innerTrail = L.geoJSON(geojson_data, {
            style: {
                color: "#60A5FA",  //    Light blue center
                weight: 3,
                opacity: 1
            }
        });

        newLayerGroup.addLayer(innerTrail);
        newLayerGroup.addLayer(outerTrail);
        mapVars.map.almostOver.addLayer(innerTrail);

        //  Add popups
        let activePopup = null;
        mapVars.map.on('almost:over', function (e) {
            if (activePopup) return;
            let feature = e.layer.feature;
            let popupContent = generateTrailPopup(feature);
            activePopup = L.popup()
                .setLatLng(e.latlng)
                .setContent(popupContent)
                .openOn(mapVars.map);
        });

        mapVars.map.on('almost:out', function (e) {
            if (activePopup) {
                mapVars.map.closePopup();
                activePopup = null;
            }
        });
    });

    mapVars.geojsonGroup.addLayer(newLayerGroup);

    // Timeout allows time for new trails to load in before old trails are removed
    setTimeout(() => {
        if (mapVars.previousLayerGroup) {
            mapVars.geojsonGroup.removeLayer(mapVars.previousLayerGroup);
        }
        mapVars.previousLayerGroup = newLayerGroup;
        console.log("removed old stuff");
    }, 100);

    mapVars.has_data = true;

    return "loaded data";
}