/*******************************************************************
 * Functions that for getting data about the map
 * 
 ******************************************************************/

import { mapVars, loggingStates } from './MapGlobalVariables.js';

//******************************************************************
// Sets/disables logging from this file
function consoleLog(msg) {
    if (loggingStates.mapUtilsLogs) {
        console.log(msg);
    }
}

//******************************************************************
// Returns the current bounds of the map as a pair of coords
export function getMapBounds() {
    if (mapVars.map) {
        const bounds = mapVars.map.getBounds();
        return {
            southWest: { lat: bounds.getSouthWest().lat, lng: bounds.getSouthWest().lng },
            northEast: { lat: bounds.getNorthEast().lat, lng: bounds.getNorthEast().lng },
        };
    }
    return null;
}

//******************************************************************
// Gets the distance between two points
// The data we have is three dimensional
// We use the Haversine formula for sphere distances
export function getDistance(lat1, lon1, lat2, lon2) {
    // Arrow function to convert to radians
    const toRad = (value) => (value * Math.PI) / 180;

    // Radius of Earth in kilometers
    const earthRadius = 6371;

    // Difference in longitudes and latitudes
    const dLat = toRad(lat2 - lat1);
    const dLon = toRad(lon2 - lon1);

    // Get the distance between two points using the Haversine formula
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
export function saveMarker(markerData) {
    mapVars.map.dotNetHelper.invokeMethodAsync('SubmitPoint', markerData.lat, markerData.lng, markerData.name);
}