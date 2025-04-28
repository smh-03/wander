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
        mapVars.hotlineLayer.clearLayers();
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
        return null;
    }

    //console.log(feature.properties); 

    let distance = feature.properties.distance;

    let popupContent = "";

    if (distance !== undefined) {
        popupContent += `<b>Path Distance:</b> ${distance.toFixed(2)} km<br> `;
    }

    return popupContent || null; // Return null if no data to show
}

//****************************************
// generates elevation profile
async function generateHotLine(feature) {
    if (!feature.geometry) {
        return "no data available";
    }
    let coords = [];
    //swap lat and lon
    for (let i = 0; i < feature.geometry.coordinates.length; i++) {
        coords.push([feature.geometry.coordinates[i][1], feature.geometry.coordinates[i][0]]);
    }
    //format string for api call
    let coordString = "[[" + coords.join('],[') + "]]";
    //call api on all coords
    //then convert the reponse to json, then take the content
    //thank CORS for this garbage
    const response = await fetch(
        "https://corsproxy.io/?url=https://www.elevation-api.eu/v1/elevation?pts=" + coordString)
        .then(response => response.json()
            .then(content => {
                const elevations = content.elevations;

                //add the z-axis to the array
                for (let i = 0; i < elevations.length; i++) {
                    coords[i].push(elevations[i]);
                }
                console.log(Math.max(elevations));
                //generate a hotline with arguments
                let max
                L.hotline(coords, {
                    min: Math.min(...elevations),
                    max: Math.max(...elevations),
                    weight:11
                }).addTo(mapVars.hotlineLayer);
            })
        );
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
// Adds lines contained in 'data' to the map
export function addLines(data) {
    console.log("Adding lines");

    // Initialization check
    if (!mapVars.map || !mapVars.geojsonGroup) {
        console.error("Map or geojsonGroup is not initialized. Call intialMapLoad() first.");
        return "Map not initialized";
    }

    let newLayerGroup = L.layerGroup();

    // go through data
    data.forEach(trail => {
        let geojson_data = JSON.parse(String(trail));

        // Set trail
        let outerTrail = L.geoJSON(geojson_data, {
            pmIgnore: true,
            style: {
                color: "#1E3A8A", // Dark blue border
                weight: 6
            }
        });

        // Create the inner line
        let innerTrail = L.geoJSON(geojson_data, {
            pmIgnore: true,
            style: {
                color: "#60A5FA", // Light blue center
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
                    generateHotLine(feature);
                });

                layer.on('mouseout', function () {
                    mapVars.map.closePopup();
                    mapVars.hotlineLayer.clearLayers();
                });

                layer.on('click', function (e) {
                    if (mapVars.isAddLinesToPlottingEnabled) {
                        const geoJson = e.target.toGeoJSON();

                        // Create a new polyline from the GeoJSON (this preserves the feature data)
                        const duplicate = L.geoJSON(geoJson, {
                            style: {
                                color: '#ff5533'
                            }
                        }).getLayers()[0];

                        duplicate.on('click', function (e) {
                            splitTrail(duplicate, e.latlng);
                            RemovePlottedTrail(duplicate);
                        })
                        mapVars.plottingLayer.addLayer(duplicate);
                    }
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
    }, 100);

    mapVars.has_data = true;

    mapVars.map.removeLayer(mapVars.plottingLayer);
    mapVars.map.addLayer(mapVars.plottingLayer);

    return "loaded data";
}

//******************************************************************
// Adds lines contained in 'data' to the plotting layer
export function addPlot(data) {
    console.log("Adding plot");

    // Initialization check
    if (!mapVars.map || !mapVars.geojsonGroup) {
        console.error("Map or geojsonGroup is not initialized. Call intialMapLoad() first.");
        return "Map not initialized";
    }

    data.forEach(trail => {
        let geojson_data = JSON.parse(String(trail));

        // Create the GeoJSON layer group
        let geoJSONGroup = L.geoJSON(geojson_data, {
            pmIgnore: false,
            style: {
                color: '#ff5533'
            }
        });

        // Extract the actual feature layer (similar to getLayers()[0] in your working example)
        let newLine = geoJSONGroup.getLayers()[0];

        // Now attach events to this specific line layer
        newLine.on('click', function (event) {
            splitTrail(newLine, event.latlng);
            RemovePlottedTrail(newLine);
        });

        // Add the individual line to your plotting layer
        mapVars.plottingLayer.addLayer(newLine);
    });
}

//******************************************************************
// Get plotting to c#
export function GetPlotTrails() {
    let trailStrings = [];
    mapVars.plottingLayer.eachLayer(function (layer) {
        if (layer.toGeoJSON) {
            let geoJson = layer.toGeoJSON();
            let geoJsonString = JSON.stringify(geoJson);

            console.log("Adding plotted trail");
            trailStrings.push(geoJsonString);
        }
        console.log("Adding plotted trailfdsafsda");
    });

    console.log("RETURNING FROM GETPLOTTRAILS");
    return trailStrings;
}

//****************************************
// Splits a trail
export function splitTrail(layer, clickLatLng) {
    if (!mapVars.isSplittingEnabled)
        return;
    console.log("splitting started");
    // Get geoJson
    let feature = layer.feature;
    let color = layer._color || layer.options.color;
    let color2 = chroma(color).brighten(1).hex();
    // check for geometry errors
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

    // Check for success
    if (!splitResult || splitResult.features.length < 2) {
        console.error("Split failed");
        return;
    }

    // Old trail
    mapVars.plottingLayer.removeLayer(layer);

    // Add to map
    let newLayers = [];

    splitResult.features.forEach((f, index) => {
        const trailColor = index === 0 ? color : color2;

        // Create the GeoJSON layer group
        let geoJSONGroup = L.geoJSON(f, {
            style: { color: trailColor }
        });

        // Extract the actual feature layer
        let newTrail = geoJSONGroup.getLayers()[0];

        // Transfer properties to the layer
        newTrail._color = trailColor;
        newTrail.feature = f;

        // Add event listener
        newTrail.on('click', function (e) {
            splitTrail(newTrail, e.latlng);
            RemovePlottedTrail(newTrail);
        });

        // Add to plotting layer
        mapVars.plottingLayer.addLayer(newTrail);
        newLayers.push(newTrail);
    });

    // Storing the new layers in the original layer's reference
    layer._splitLayers = newLayers;
    console.log("splitting finished");
}

//****************************************
// removes a plotted trail
export function RemovePlottedTrail(layer) {
    if (!mapVars.isEraseEnabled) return;
    if (!layer) return;

    // Remove all split layers if they exist
    if (layer._splitLayers) {
        layer._splitLayers.forEach(l => {
            mapVars.plottingLayer.removeLayer(l);
        });
    }

    // Remove the original layer (the duplicate or the original clicked trail)
    mapVars.plottingLayer.removeLayer(layer);
}