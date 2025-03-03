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
            pmIgnore: true,
            style: {
                color: "#1E3A8A",  // Dark blue border
                weight: 6,
                opacity: 1
            }
        });

        // Create the inner line
        let innerTrail = L.geoJSON(geojson_data, {
            pmIgnore: true,
            style: {
                color: "#60A5FA",  //    Light blue center
                weight: 4,
                opacity: 1
            },
            onEachFeature: function (feature, layer) {
                // display trail info
                layer.on('mouseover', function (e) {
                    let popupContent = generateTrailPopup(feature);
                    let popup = L.popup()
                        .setLatLng(e.latlng)
                        .setContent(popupContent)
                        .openOn(mapVars.map);
                });

                layer.on('mouseout', function () {
                    mapVars.map.closePopup();
                });
                layer.on('click', function (e) {
                    if (mapVars.isAddLinesToPlottingEnabled) {
                        const duplicate = L.polyline(e.target.getLatLngs(), {
                            color: 'red',
                            //pmIgnore: true
                        });
                        duplicate.on('click', function (e) {
                            splitTrail(duplicate, e.latlng);
                        })
                        mapVars.plottingLayer.addLayer(duplicate);
                    }
                    //else if (mapVars.isSplittingEnabled) {
                        //splitTrail(layer, e.latlng);
                    //}
                });
            },
        });

        newLayerGroup.addLayer(innerTrail);
        newLayerGroup.addLayer(outerTrail);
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

    mapVars.map.removeLayer(mapVars.plottingLayer);
    mapVars.map.addLayer(mapVars.plottingLayer);

    return "loaded data";
}

//******************************************************************
//  Get plotting to c#
export function GetPlotTrails() {
    let trailStrings = [];
    mapVars.plottingLayer.eachLayer(function (layer) {
        if (layer.toGeoJSON) {
            let geoJson = layer.toGeoJSON();
            let geoJsonString = JSON.stringify(geoJson);

            console.log("Adding plotted trail");
            trailStrings.push(geoJsonString);
        }
    });

    return trailStrings;
}

//****************************************
//  Splits a trail 
function splitTrail(layer, clickLatLng) {
    if (!mapVars.isSplittingEnabled)
        return;

    //  Get geoJson
    let feature = layer.feature;

    //  check for geometry errors
    if (!feature || !feature.geometry || feature.geometry.type !== "LineString") {
        console.error("Error with feature geometry", feature);
        return;
    }

    // Create turf vars
    let clickPoint = turf.point([clickLatLng.lng, clickLatLng.lat]);
    let lineFeature = turf.feature(feature.geometry);

    // Find nearest point
    let nearest = turf.nearestPointOnLine(lineFeature, clickPoint);

    // Split the line
    let splitResult = turf.lineSplit(lineFeature, nearest);

    //  Check for success
    if (!splitResult || splitResult.features.length < 2) {
        console.error("Split failed");
        return;
    }

    //  old trail
    mapVars.plottingLayer.removeLayer(layer);

    //  Add to map
    splitResult.features.forEach(f => {
        let newTrail = L.geoJSON(f, {
            color: 'blue',
            onEachFeature: function (feature, layer) {
                layer.on('click', function (e) {
                    splitTrail(layer, e.latlng);
                });
            }
        });

        mapVars.plottingLayer.addLayer(newTrail);
    });
    console.log("splitting success");
}
