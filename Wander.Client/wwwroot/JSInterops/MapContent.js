/********************************************************
 * Functions for manipulating content on the map
 * 
 *******************************************************/

import { mapVars } from './MapGlobalVariables.js';

//******************************************************************
// Sets the current zoom level threshold for the map
export function setZoomThreshold(threshold) {
    zoomThresh = threshold;
}

//******************************************************************
// Removes the trails layer completly from the map
export function hideLayer() {
    if (geojsonGroup && mapVars.map.hasLayer(geojsonGroup)) {
        map.removeLayer(geojsonGroup);
    }
}

//******************************************************************
// Adds the layer back to the map
export function showLayer() {
    if (geojsonGroup && !mapVars.map.hasLayer(geojsonGroup)) {
        mapVars.map.addLayer(geojsonGroup);
    }
}

//****************************************
// generates info popup
function generateTrailPopup(feature) {
    if (!feature.properties) {
        return "no data available";
    }
    console.log(feature.properties); // Add this to check the properties


    let name = feature.properties.name || "Unknown Trail";
    let surface = feature.properties.surface || "Unknown Surface";

    return `<b>Trail Name:</b> ${name}<br>
            <b>Path Type:</b> ${surface}<br>`;
}

//******************************************************************
// Invokes UploadDataBounded() in blazor c# code
export function loadOnStop() {
    if (mapVars.map.getZoom() >= zoomThresh) {
        clearTimeout(debounceTimeout);

        debounceTimeout = setTimeout(() => {
            mapVars.map.dotNetHelper.invokeMethodAsync('AddAllTrailsBounded');
        }, timeoutMilliseconds)
    }
}

//******************************************************************
//  Adds lines contained in 'data' to the map
export function addLines(data) {

    console.log("in add lines");

    //  Initialization check
    if (!mapVars.map || !geojsonGroup) {
        console.error("Map or geojsonGroup is not initialized. Call intialMapLoad() first.");
        return "Map not initialized";
    }

    let newLayerGroup = L.layerGroup();

    //  go through data
    data.forEach(trail => {
        let geojson_data = JSON.parse(String(trail));

        //  Set trail
        let trail2 = L.geoJSON(geojson_data, {
            //  splitting functionality
            onEachFeature: function (feature, layer) {
                // console.log(feature.properties);
                layer.on('click', function (e) {
                    splitTrail(layer, e.latlng);
                });

                // display trail info
                layer.on('mouseover', function (e) {
                    let popupContent = generateTrailPopup(feature);
                    let popup = L.popup()
                        .setLatLng(e.latlng)
                        .setContent(popupContent)
                        .openOn(map);
                });

                layer.on('mouseout', function () {
                    mapVars.map.closePopup();
                });
            },
            // random color
            style: function (feature) {
                return { color: getRandomColor(), weight: 3 };
            }
        });

        newLayerGroup.addLayer(trail2);
    });

    geojsonGroup.addLayer(newLayerGroup);

    // Timeout allows time for new trails to load in before old trails are removed
    setTimeout(() => {
        if (previousLayerGroup) {
            geojsonGroup.removeLayer(previousLayerGroup);
        }
        previousLayerGroup = newLayerGroup;
        console.log("removed old stuff");
    }, 100);

    //if (popup_data != null) {
    //    layer.bindPopup(popup_data);
    //}

    has_data = true;

    return "loaded data";
}