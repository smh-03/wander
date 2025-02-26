/*************************************************
 * Searching and movement functions
 * 
 * 
 */

import { mapVars } from './MapGlobalVariables.js'
import { CustomSearchProvider } from './JSClasses.js';
import { panToLocation } from './MapInit.js';


//******************************************************************
// Initialize the search bar with both sources
export async function setupSearchControl() {
    const trails = await fetchTrailNames();
    const provider = new CustomSearchProvider(trails);

    const searchControl = new GeoSearch.GeoSearchControl({
        provider: provider
    });

    mapVars.map.addControl(searchControl);
}

//******************************************************************
//Gets the trail names from the database
async function fetchTrailNames() {
    const response = await fetch("/api/trail/names");
    return response.ok ? await response.json() : [];
}

//******************************************************************
// Gets the coordinates from user input and sets map location to that area
export function loadMapLocation(latitude, longitude) {
    mapVars.map.setView({ lat: latitude, lon: longitude }, 12);
    return "loaded basemap location";
}

export const gpsTracker = {
    watchId: null,
    startTracking: function (map, dotNetHelper) {
        if (navigator.geolocation) {
            this.watchId = navigator.geolocation.watchPosition(
                function (position) {
                    // Invoke method to update location in Blazor
                    dotNetHelper.invokeMethodAsync('UpdateLocation', position.coords.latitude, position.coords.longitude);

                    // Center map to user location and zoom level 13
                    map.setView([position.coords.latitude, position.coords.longitude], 13);

                    // Call panToLocation to ensure smooth panning to user's location
                    panToLocation(position.coords.latitude, position.coords.longitude);  // Now it gets real coordinates
                },
                function (error) {
                    console.error("Geolocation error:", error);
                },
                { enableHighAccuracy: true, maximumAge: 0 }
            );
        } else {
            console.error("Geolocation is not supported.");
        }
    },
    stopTracking: function () {
        if (this.watchId) {
            navigator.geolocation.clearWatch(this.watchId);
            this.watchId = null;
        }
    }
};

// Add location tracking feature to MapSearchAndMovement.js
export function startUserLocationTracking(map, dotNetHelper) {
    gpsTracker.startTracking(map, dotNetHelper);
}

export function stopUserLocationTracking() {
    gpsTracker.stopTracking();
}

// Function to initialize dotNetHelper from Blazor
let dotNetHelper = null;
function initializeDotNetHelper(dotNetObj) {
    dotNetHelper = dotNetObj; // Save the reference
    console.log("dotNetHelper initialized");
}

// Expose this initialization function to Blazor
window.initializeDotNetHelper = initializeDotNetHelper;