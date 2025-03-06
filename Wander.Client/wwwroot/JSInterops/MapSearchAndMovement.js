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
    console.log("In setup");
    const trails = await fetchTrailNames();
    const provider = new CustomSearchProvider(trails);

    const searchControl = new GeoSearch.GeoSearchControl({
        provider: provider
    });

    mapVars.map.addControl(searchControl);
}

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
