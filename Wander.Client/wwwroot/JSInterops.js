//******************************************************************
// Handles map moves. Speed and travel behavior is determined by distance

//******************************************************************
// Invokes UploadDataBounded() in blazor c# code
function loadOnStop() {
    if (map.getZoom() >= zoomThresh) {
        clearTimeout(debounceTimeout);

        debounceTimeout = setTimeout(() => {
            map.dotNetHelper.invokeMethodAsync('AddAllTrailsBounded');
        }, timeoutMilliseconds)
    }
}
// #endregion

// #region map_controls

//******************************************************************
// Generates a random color for the trails
function getRandomColor() {
    return `#${Math.floor(Math.random() * 16777215).toString(16)}`;
}

//******************************************************************
// Add a marker at the clicked location
//function handleMapClick(e) {
//    // Get the latitude and longitude of the click event
//    const { lat, lng } = e.latlng;

//    L.marker([lat, lng]).addTo(markerGroup);
//    console.log(`Marker added at: ${lat}, ${lng}`);
//}

//****************************************
//  Splits a trail 
function splitTrail(layer, clickLatLng) {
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
        console.error("Spit failed");
        return;
    }

    //  old trail
    geojsonGroup.removeLayer(layer);

    //  Add to map
    splitResult.features.forEach(f => {
        let newTrail = L.geoJSON(f, {
            style: function () {
                return { color: getRandomColor(), weight: 3 };
            },
            onEachFeature: function (feature, layer) {
                layer.on('click', function (e) {
                    splitTrail(layer, e.latlng);
                });
            }
        });

        geojsonGroup.addLayer(newTrail);
    });
}
// #endregion

// Contains all functions avaliable to the C# code
// #region export_functions


//******************************************************************
// Returns the current bounds of the map as a pair of coords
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
//  Adds lines contained in 'data' to the map
export function addLines(data) {

    console.log("in add lines");

    //  Initialization check
    if (!map || !geojsonGroup) {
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
                    map.closePopup();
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
// Sets the current zoom level threshold for the map
export function setZoomThreshold(threshold) {
    zoomThresh = threshold;
}

//******************************************************************
// Removes the trails layer completly from the map
export function hideLayer() {
    if (geojsonGroup && map.hasLayer(geojsonGroup)) {
        map.removeLayer(geojsonGroup);
    }
}

//******************************************************************
// Adds the layer back to the map
export function showLayer() {
    if (geojsonGroup && !map.hasLayer(geojsonGroup)) {
        map.addLayer(geojsonGroup);
    }
}

//******************************************************************
// Gets the coordinates from user input and sets map location to that area
export function loadMapLocation(latitude, longitude) {
    map.setView({ lat: latitude, lon: longitude }, 12);
    return "loaded basemap location";
}

//******************************************************************
// Enables adding markers to the map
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
// Gets the distance between two points
// The data we have is three dimensional
// We use the Haversine formula for sphere distances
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
// Enables/disables plotting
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
// Clear plotting elements from map
export function clearPlotting() {
    if (map) {
        map.removeLayer(polyline);
        polyline = null;

        map.removeLayer(marker);
        marker = null;

        routeCoords = [];
    }
}
// #endregion

// #region async_functions
//******************************************************************
//Gets the trail names from the database
async function fetchTrailNames() {
    const response = await fetch("/api/trail/names");
    return response.ok ? await response.json() : [];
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
// #endregion