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

    // Debugging: Check if search control was added successfully
    console.log("Search control added successfully");

    document.addEventListener('click', function (event) {
        const searchResults = document.querySelectorAll('.leaflet-control-geosearch .results > *');

        searchResults.forEach((result) => {
            result.addEventListener('click', function () {
                const selectedLabel = result.innerText.trim();
                console.log("Clicked search result:", selectedLabel);

                // Find the corresponding custom trail
                const selectedTrail = provider.trails.find(trail =>
                    trail.trailName && selectedLabel.includes(trail.trailName)
                );

                if (selectedTrail) {
                    console.log("Moving to custom trail:", selectedTrail.trailName);

                    let parsed;
                    try {
                        parsed = JSON.parse(selectedTrail.trailHead);
                    } catch (error) {
                        console.error("Error parsing trailHead:", selectedTrail.trailHead);
                        return;
                    }

                    if (parsed.coordinates && parsed.coordinates.length >= 2) {
                        mapVars.map.setView([parsed.coordinates[1], parsed.coordinates[0]], 15);
                    } else {
                        console.error("Invalid coordinates:", parsed.coordinates);
                    }
                }
            });
        });
    });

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
