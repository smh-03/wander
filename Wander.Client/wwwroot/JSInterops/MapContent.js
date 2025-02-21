/********************************************************
 * Functions for manipulating content on the map
 * 
 *******************************************************/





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
function loadOnStop() {
    if (map.getZoom() >= zoomThresh) {
        clearTimeout(debounceTimeout);

        debounceTimeout = setTimeout(() => {
            map.dotNetHelper.invokeMethodAsync('AddAllTrailsBounded');
        }, timeoutMilliseconds)
    }
}