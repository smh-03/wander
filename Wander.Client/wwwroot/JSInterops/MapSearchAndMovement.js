/*************************************************
 * Searching and movement functions
 * 
 * 
 */

import { mapVars } from './MapGlobalVariables.js'
import { CustomSearchProvider } from './JSClasses.js';

//******************************************************************
// Initialize the search bar with both sources
export async function setupSearchControl() {
    console.log("In setup 2");
    const trails = await fetchTrailNames();
    const provider = new CustomSearchProvider(trails);

    const searchControl = new GeoSearch.GeoSearchControl({
        provider: provider
    });

    mapVars.map.addControl(searchControl);

    console.log("Added control. Trails: ", trails);
}

//******************************************************************
//Gets the trail names from the database
async function fetchTrailNames() {
    console.log("In fetch");
    try {
        const response = await fetch("api/trail/names");
        console.log("After fetch");

        if (!response.ok) {
            throw new Error(`HTTP error! Status: ${response.status}`);
        }

        const data = await response.json();
        console.log("API Response Data:", data);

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
