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
        return "no data available";
    }
    //console.log(feature.properties); // Add this to check the properties

    let terrain = feature.properties.terrain || "Unknown Terrain";
    let distance = feature.properties.distance
        ? (Math.round(feature.properties.distance * 100) / 100).toFixed(2)
        : "Unknown Distance";       

    return `<b>Path Type:</b> ${terrain}<br>
            <b>Path Distance:</b> ${distance}<br>`;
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
                                //pmIgnore: true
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
export function splitTrail(layer, clickLatLng) {
    if (!mapVars.isSplittingEnabled)
        return;
    console.log("splitting started");
    //  Get geoJson
    let feature = layer.feature;
    let color = layer._color || layer.options.color;
    //let color = layer.getLayers()[0].options.color;
    console.log(color);
    console.log(layer);
    console.log("A");
    let color2 = chroma(color).brighten(1).hex();
    console.log(color2);
    console.log("B");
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
    let newLayers = [];

    splitResult.features.forEach((f, index) => {
        const trailColor = index === 0 ? color : color2;

        let newTrail = L.geoJSON(f, {
            style: { color: trailColor }
        });
        newTrail._color = trailColor;
        newTrail.feature = f;

        newTrail.on('click', function (e) {
            splitTrail(newTrail, e.latlng);
            RemovePlottedTrail(newTrail); // Removes the new trail, along with its split parts
        });

        mapVars.plottingLayer.addLayer(newTrail);
        newLayers.push(newTrail); // Storing the new layers
    });

    // Storing the new layers in the original layer's reference
    layer._splitLayers = newLayers;
    console.log("splitting finised");
}

//****************************************
//  removes a plotted trail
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