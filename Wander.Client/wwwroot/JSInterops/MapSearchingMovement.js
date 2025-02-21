/*************************************************
 * Functions related to searching and moving 
 * on the map.
 * 
 ************************************************/

import { CustomSearchProvider } from './JSClasses.js';
import { map } from 'MapInit.js';


//******************************************************************
// Gets the coordinates from user input and sets map location to that area
export function loadMapLocation(latitude, longitude) {
    map.setView({ lat: latitude, lon: longitude }, 12);
    return "loaded basemap location";
}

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