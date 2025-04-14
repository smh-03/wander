/*************************************************
 * Searching and movement functions
 * 
 * 
 */

import { mapVars, loggingStates } from './MapGlobalVariables.js'
import { CustomSearchProvider } from './JSClasses.js';

//******************************************************************
// Sets/disables logging from this file
function consoleLog(msg) {
    if (loggingStates.mapSearchAndMovementLogs) {
        console.log(msg);
    }
}

//******************************************************************
// Initialize the search bar with both sources
export async function setupSearchControl() {
    consoleLog("In setup 2");
    const trails = await fetchTrailNames();
    const provider = new CustomSearchProvider(trails);

    const searchControl = new GeoSearch.GeoSearchControl({
        provider: provider
    });

    mapVars.map.addControl(searchControl);

    consolLog("Added control. Trails: ", trails);
}

//******************************************************************
// Gets the trail names from the database
async function fetchTrailNames() {
    consoleLog("In fetch");
    try {
        const response = await fetch("api/trail/names");
        consoleLog("After fetch");

        if (!response.ok) {
            throw new Error(`HTTP error! Status: ${response.status}`);
        }

        const data = await response.json();
        consoleLog("API Response Data:", data);

        return data;
    } catch (error) {
        console.error("Fetch failed:", error);
        return [];
    }
}

//******************************************************************
// Gets the coordinates from user input and sets map location to that area
export function loadMapLocation(latitude, longitude) {
    mapVars.map.setView({ lat: latitude, lon: longitude }, 12);
    return "loaded basemap location";
}