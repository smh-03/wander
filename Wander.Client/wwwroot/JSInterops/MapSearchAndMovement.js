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
//Gets the trail names from the database
async function fetchTrailNames() {
    console.log("before fetching");
    const response = await fetch("/api/trail/names");
    console.log("after fetching");
    return response.ok ? await response.json() : [];
}

// Fetch trail data (map segments) by TrailID
async function fetchTrailData(trailId) {
    const response = await fetch(`/api/trail/${trailId}`); // Fixed URL template
    return response.ok ? await response.json() : [];
}

//******************************************************************
// Gets the coordinates from user input and sets map location to that area
export function loadMapLocation(latitude, longitude) {
    mapVars.map.setView({ lat: latitude, lon: longitude }, 12);
    return "loaded basemap location";
}