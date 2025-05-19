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

//******************************************************************
// Toggle between kilometers and miles
export function toggleDistanceUnit() {
    // Toggle the unit
    mapVars.distanceUnit = mapVars.distanceUnit === 'km' ? 'mi' : 'km';

    console.log("Distance unit toggled to:", mapVars.distanceUnit);

    // If we have trails loaded, refresh them to update the popups
    if (mapVars.has_data) {
        // Force a refresh of the data to update all popups
        mapVars.map.dotNetHelper.invokeMethodAsync('AddAllTrailsBounded');
    }

    // Return the current unit for UI updates
    return mapVars.distanceUnit;
}

//******************************************************************
// Get current distance unit
export function getCurrentDistanceUnit() {
    return mapVars.distanceUnit;
}

//*******************************************************************
//Creates the toggle
export function createDistanceUnitControl() {
    L.Control.DistanceUnit = L.Control.extend({
        options: {
            position: 'bottomright'
        },

        onAdd: function (map) {
            // Create control container
            const container = L.DomUtil.create('div', 'leaflet-control leaflet-control-distance-unit');
            container.style.backgroundColor = 'white';
            container.style.padding = '5px 10px';
            container.style.borderRadius = '4px';
            container.style.boxShadow = '0 1px 5px rgba(0,0,0,0.4)';
            container.style.cursor = 'pointer';

            // Initial text value
            container.innerHTML = `Distance unit: <b>${mapVars.distanceUnit === 'km' ? 'kilometers' : 'miles'}</b>`;

            // Add click event
            L.DomEvent.on(container, 'click', function (e) {
                L.DomEvent.stopPropagation(e);
                // Toggle the unit
                const newUnit = toggleDistanceUnit();
                // Update the display text
                container.innerHTML = `Distance unit: <b>${newUnit === 'km' ? 'kilometers' : 'miles'}</b>`;
            });

            return container;
        }
    });

    return new L.Control.DistanceUnit();
}

//****************************************
// generates info popup
function generateTrailPopup(feature) {
    if (!feature.properties) {
        return null;
    }

    //console.log(feature.properties); 

    let distance = feature.properties.distance;
    let name = feature.properties.name;

    let popupContent = "";

    if (name !== "none") {
        popupContent += `<b>Trail Name:</b> ${name}<br>`;
    }

    if (distance !== undefined) {
        if (mapVars.distanceUnit === 'mi') {
            // Convert km to miles
            const distanceMiles = distance * 0.621371;
            popupContent += `<b>Trail Length:</b> ${distanceMiles.toFixed(2)} mi<br> `;
        } else {
            popupContent += `<b>Trail Length:</b> ${distance.toFixed(2)} km<br> `;
        }
    }

    return popupContent || null; // Return null if no data to show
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
                });

                layer.on('mouseout', function () {
                    mapVars.map.closePopup();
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

/**
 * Splits a trail at the clicked point with a visible gap
 * @param {L.Layer} layer - The Leaflet layer representing the trail to split
 * @param {L.LatLng} clickLatLng - The point where the split should occur
 * @param {number} gapSize - Size of the gap in meters (default: 5)
 */
export function splitTrail(layer, clickLatLng, gapSize = 40) {
    if (!mapVars.isSplittingEnabled) return;
    console.log("splitting started");

    // Get the feature from the layer
    let feature = layer.feature;
    let color = layer._color || layer.options.color;

    // Check for geometry errors
    if (!feature || !feature.geometry || feature.geometry.type !== "LineString") {
        console.error("Error with feature geometry", feature);
        return;
    }

    // Extract the coordinates array from the feature
    const coordinates = feature.geometry.coordinates;
    if (!coordinates || coordinates.length < 2) {
        console.error("Invalid coordinates in feature", feature);
        return;
    }

    // Find the closest segment to the click point
    const closestSegmentInfo = findClosestSegment(coordinates, [clickLatLng.lng, clickLatLng.lat]);
    if (!closestSegmentInfo) {
        console.error("Couldn't find closest segment");
        return;
    }

    // Create a gap at the nearest point
    const { segmentIndex, nearestPoint, distance } = closestSegmentInfo;

    // For very short trails, make sure our gap size is proportional
    let adjustedGapSize = gapSize;
    if (coordinates.length === 2) {
        // Calculate the total length of the line
        const start = coordinates[0];
        const end = coordinates[1];
        const totalLength = calculateDistance(start, end);

        // Ensure the gap doesn't exceed 20% of the total length
        adjustedGapSize = Math.min(gapSize, totalLength * 0.2);
    }

    const segmentsWithGap = createGapAtPoint(coordinates, segmentIndex, nearestPoint, adjustedGapSize);

    if (segmentsWithGap.length !== 2) {
        console.error("Failed to create gap in trail");
        return;
    }

    // Remove the original layer
    mapVars.plottingLayer.removeLayer(layer);

    // Create two new features from the segments
    let newLayers = [];
    segmentsWithGap.forEach((segment, index) => {
        // Skip empty segments
        if (segment.length < 2) return;

        // Create a new GeoJSON feature for this segment
        const newFeature = {
            type: "Feature",
            properties: { ...feature.properties }, // Copy original properties
            geometry: {
                type: "LineString",
                coordinates: segment
            }
        };

        const trailColor = index === 0 ? color : color;

        // Create the GeoJSON layer group
        let geoJSONGroup = L.geoJSON(newFeature, {
            style: { color: trailColor }
        });

        // Extract the actual feature layer
        let newTrail = geoJSONGroup.getLayers()[0];

        // Transfer properties to the layer
        newTrail._color = trailColor;
        newTrail.feature = newFeature;

        // Add event listener for further splitting
        newTrail.on('click', function (e) {
            splitTrail(newTrail, e.latlng);
            RemovePlottedTrail(newTrail);
        });

        // Add to plotting layer
        mapVars.plottingLayer.addLayer(newTrail);
        newLayers.push(newTrail);
    });

    // Store the new layers in the original layer's reference
    layer._splitLayers = newLayers;
    console.log("splitting finished");
}

/**
 * Finds the closest segment in a line to a given point
 * @param {Array} coordinates - Array of [lng, lat] points representing the line
 * @param {Array} point - [lng, lat] array of the point to find closest to
 * @returns {Object} Information about the closest segment
 */
function findClosestSegment(coordinates, point) {
    let minDistance = Infinity;
    let closestSegmentIndex = -1;
    let closestPoint = null;

    // Check each segment of the line
    for (let i = 0; i < coordinates.length - 1; i++) {
        const start = coordinates[i];
        const end = coordinates[i + 1];

        // Find closest point on this segment and its distance
        const { point: nearestPoint, distance } = pointToSegmentDistance(point, start, end);

        if (distance < minDistance) {
            minDistance = distance;
            closestSegmentIndex = i;
            closestPoint = nearestPoint;
        }
    }

    if (closestSegmentIndex === -1) return null;

    return {
        segmentIndex: closestSegmentIndex,
        nearestPoint: closestPoint,
        distance: minDistance
    };
}

/**
 * Creates a gap at a specific point in a line by splitting it into two segments
 * @param {Array} coordinates - Original array of [lng, lat] coordinates
 * @param {number} segmentIndex - Index of the segment where the split occurs
 * @param {Array} splitPoint - [lng, lat] where the split should happen
 * @param {number} gapSize - Size of the gap in meters
 * @returns {Array} Array containing two segments (each an array of coordinates)
 */
function createGapAtPoint(coordinates, segmentIndex, splitPoint, gapSize) {
    // First segment: from start to near split point
    let firstSegment = [];

    // Add all coordinates up to the segment where split occurs
    firstSegment = firstSegment.concat(coordinates.slice(0, segmentIndex));

    // Add the segment start point
    firstSegment.push(coordinates[segmentIndex]);

    // Create a point at the exact split location minus half the gap size
    const gapPointA = createGapPoint(
        splitPoint,
        coordinates[segmentIndex + 1], // Direction away from end point
        gapSize / 2
    );
    firstSegment.push(gapPointA);

    // Second segment: from after split point to end
    let secondSegment = [];

    // Create a point at the exact split location plus half the gap size
    const gapPointB = createGapPoint(
        splitPoint,
        coordinates[segmentIndex], // Direction away from start point
        gapSize / 2
    );
    secondSegment.push(gapPointB);

    // Add remaining coordinates starting from the end of split segment
    secondSegment = secondSegment.concat(coordinates.slice(segmentIndex + 1));

    return [firstSegment, secondSegment];
}

/**
 * Creates a point that's shifted away from a target point
 * @param {Array} basePoint - [lng, lat] array of the reference point
 * @param {Array} targetPoint - [lng, lat] array of the point to shift away from
 * @param {number} distance - Distance to shift in meters
 * @returns {Array} New [lng, lat] array
 */
function createGapPoint(basePoint, targetPoint, distance) {
    // Calculate direction vector
    const dx = basePoint[0] - targetPoint[0];
    const dy = basePoint[1] - targetPoint[1];

    // Normalize
    const length = Math.sqrt(dx * dx + dy * dy);
    if (length === 0) return [...basePoint]; // Cannot create gap point, return copy of base point

    const normalizedDx = dx / length;
    const normalizedDy = dy / length;

    // Convert distance from meters to degrees (approximate)
    // 111,319.9 meters per degree latitude
    // 111,319.9 * cos(latitude) meters per degree longitude
    const latMetersPerDegree = 111319.9;
    const lngMetersPerDegree = 111319.9 * Math.cos(basePoint[1] * Math.PI / 180);

    const distanceInDegreesLat = distance / latMetersPerDegree;
    const distanceInDegreesLng = distance / lngMetersPerDegree;

    // Multiply normalized direction by distance
    const moveX = normalizedDx * distanceInDegreesLng;
    const moveY = normalizedDy * distanceInDegreesLat;

    // Add to base point to get new point that's shifted away from target
    return [
        basePoint[0] + moveX,
        basePoint[1] + moveY
    ];
}

/**
 * Calculates distance between two points in meters
 * @param {Array} point1 - [lng, lat] array of first point
 * @param {Array} point2 - [lng, lat] array of second point
 * @returns {number} Distance in meters
 */
function calculateDistance(point1, point2) {
    // Earth radius in meters
    const earthRadius = 6371000;

    // Convert coordinates from degrees to radians
    const lat1 = point1[1] * Math.PI / 180;
    const lon1 = point1[0] * Math.PI / 180;
    const lat2 = point2[1] * Math.PI / 180;
    const lon2 = point2[0] * Math.PI / 180;

    // Haversine formula
    const dLat = lat2 - lat1;
    const dLon = lon2 - lon1;
    const a = Math.sin(dLat / 2) * Math.sin(dLat / 2) +
        Math.cos(lat1) * Math.cos(lat2) *
        Math.sin(dLon / 2) * Math.sin(dLon / 2);
    const c = 2 * Math.atan2(Math.sqrt(a), Math.sqrt(1 - a));

    return earthRadius * c;
}

/**
 * Calculates the distance from a point to a line segment and the nearest point on that segment
 * @param {Array} point - [lng, lat] array of the point
 * @param {Array} lineStart - [lng, lat] array of the line segment start
 * @param {Array} lineEnd - [lng, lat] array of the line segment end
 * @returns {Object} Contains the nearest point and distance
 */
function pointToSegmentDistance(point, lineStart, lineEnd) {
    const x = point[0];
    const y = point[1];
    const x1 = lineStart[0];
    const y1 = lineStart[1];
    const x2 = lineEnd[0];
    const y2 = lineEnd[1];

    // Line segment length squared
    const lenSq = (x2 - x1) * (x2 - x1) + (y2 - y1) * (y2 - y1);

    // If segment is a point, return distance to that point
    if (lenSq === 0) {
        const d = Math.sqrt((x - x1) * (x - x1) + (y - y1) * (y - y1));
        return { point: [x1, y1], distance: d };
    }

    // Calculate projection of point onto line
    let t = ((x - x1) * (x2 - x1) + (y - y1) * (y2 - y1)) / lenSq;

    // Constrain to segment
    t = Math.max(0, Math.min(1, t));

    // Find nearest point on line segment
    const nearestX = x1 + t * (x2 - x1);
    const nearestY = y1 + t * (y2 - y1);

    // Calculate distance
    const distance = Math.sqrt((x - nearestX) * (x - nearestX) + (y - nearestY) * (y - nearestY));

    return {
        point: [nearestX, nearestY],
        distance: distance
    };
}