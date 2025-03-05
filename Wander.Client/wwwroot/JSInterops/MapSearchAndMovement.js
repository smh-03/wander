/*************************************************
 * Searching and movement functions
 * 
 * 
 */

import { mapVars } from './MapGlobalVariables.js'
import { CustomSearchProvider } from './JSClasses.js';
import { hideLayer, addLines } from './MapContent.js';


//******************************************************************
// Initialize the search bar with both sources
export async function setupSearchControl() {
    // Fetch trails for search and filters
    const trails = await fetchTrailNames();
    const provider = new CustomSearchProvider(trails);

    // Create the search control with a custom HTML layout for filters
    const searchControl = new GeoSearch.GeoSearchControl({
        provider: provider,
        position: 'topright',  // Set position to top right
        style: 'bar',          // Use bar style for better visibility
        autoComplete: true,    // Enable autocomplete
        autoCompleteDelay: 250 // Reduce delay for better user experience
    });

    // Add the search control to the map
    mapVars.map.addControl(searchControl);

    // Create the filter dropdowns within the control
    const filterContainer = L.DomUtil.create('div', 'leaflet-control leaflet-control-search-filters');
    filterContainer.style.backgroundColor = 'white';
    filterContainer.style.padding = '10px';
    filterContainer.style.borderRadius = '4px';

    filterContainer.innerHTML = `
        <label for="trailMaterial">Trail Material:</label>
        <select id="trailMaterial">
            <option value="">All< >Gravel< >Asphalt</option>
            ${[...new Set(trails.map(t => t.material))].map(m => `<option value="${m}">${m}</option>`).join('')}
        </select>

        <label for="trailLength">Max Length (km):</label>
        <input type="range" id="trailLength" min="1" max="50" step="1" value="25">
        <span id="lengthDisplay">25 km</span>
    `;

    // Add the filter container as a separate control above the search bar
    mapVars.map.getContainer().appendChild(filterContainer);

    // Add event listeners for filter changes
    document.getElementById('trailMaterial').addEventListener('change', () => filterTrails(trails));
    document.getElementById('trailLength').addEventListener('input', function () {
        document.getElementById('lengthDisplay').innerText = `${this.value} km`;
        filterTrails(trails);
    });

    // Ensure the map doesn't zoom when clicking the filter container
    L.DomEvent.disableClickPropagation(filterContainer);
}

// Filter trails based on the selected criteria
function filterTrails(trails) {
    const material = document.getElementById('trailMaterial').value;
    const maxLength = parseInt(document.getElementById('trailLength').value);

    const filteredTrails = trails.filter(trail =>
        (!material || trail.material === material) &&
        trail.length <= maxLength
    );

    // Update the map with filtered trails
    updateMapWithFilteredTrails(material, null, maxLength);
}


//*****************************************************************
// Initialize filter UI controls
//export async function initalizeTrailFilters() {
//    const trails = await fetchFilteredTrailData();

//    // Create a Leaflet control for the filters
//    L.Control.TrailFilter = L.Control.extend({
//        onAdd: function (map) {
//            const container = L.DomUtil.create('div', 'leaflet-control leaflet-control-trail-filter');
//            container.id = 'trailFilterContainer';
//            container.style.backgroundColor = 'white';
//            container.style.padding = '10px';
//            container.style.borderRadius = '4px';

//            container.innerHTML = `
//                <label for="trailMaterial">Trail Material:</label>
//                <select id="trailMaterial">
//                    <option value="">All</option>
//                    ${[...new Set(trails.map(t => t.material))].map(m => `<option value="${m}">${m}</option>`).join('')}
//                </select>
//                <label for="trailLength">Max Length (km):</label>
//                <input type="range" id="trailLength" min="1" max="50" step="1" value="25">
//                <span id="lengthDisplay">25 km</span>
//            `;
//            // Prevent map click events from propagating through the control
//            L.DomEvent.disableClickPropagation(container);

//            // Add event listeners
//            setTimeout(() => {
//                document.getElementById('trailMaterial').addEventListener('change', () => this._filterTrails(trails));
//                document.getElementById('trailLength').addEventListener('input', function () {
//                    document.getElementById('lengthDisplay').innerText = `${this.value} km`;
//                    this._filterTrails(trails);
//                }.bind(this));
//            }, 100);

//            return container;
//        },

//        _filterTrails: function (trails) {
//            const material = document.getElementById('trailMaterial').value;
//            const maxLength = parseInt(document.getElementById('trailLength').value);

//            // Filter trails based on criteria
//            const filteredTrails = trails.filter(trail =>
//                (!material || trail.material === material) &&
//                trail.length <= maxLength
//            );

//            // Update the map with filtered trails
//            updateMapWithFilteredTrails(material, null, maxLength);
//        }
//    });

//    // Add the control to the map
//    new L.Control.TrailFilter({ position: 'topright' }).addTo(mapVars.map);
//}


//******************************************************************
//Gets the trail names from the database
async function fetchTrailNames() {
    const response = await fetch("/api/trail/names");
    return response.ok ? await response.json() : [];
}

//**************************************
// Fetch filtered trails from the API
async function fetchFilteredTrailData() {
    try {
        console.log("Fetching trail data...");
        const response = await fetch("/api/trailsegments/filter");
        if (!response.ok) {
            console.error("Failed to fetch trail data:", response.status, response.statusText);
            return [];
        }
        const data = await response.json();
        console.log("Received trail data:", data);
        return data;
    } catch (error) {
        console.error("Error fetching trail data:", error);
        return [];
    }
}

// Update map with filtered trails
export async function updateMapWithFilteredTrails(terrain, minDistance, maxDistance) {

    const trails = await fetchFilteredTrails(terrain, minDistance, maxDistance);
    // Clear existing trails before adding new ones
    hideLayer();

    // Add the new filtered trails
    trails.forEach(trail => {
        addLines(trail.SegmentPath);
    });
}

async function fetchFilteredTrails(terrain, minDistance, maxDistance) {
    let url = `/api/trailsegment/filter?`;
    if (terrain) url += `terrain=${encodeURIComponent(terrain)}&`;
    if (minDistance) url += `minDistance=${minDistance}&`;
    if (maxDistance) url += `maxDistance=${maxDistance}&`;

    console.log("Fetching filtered trails from:", url);
    try {
        const response = await fetch(url);
        if (!response.ok) {
            console.error("Failed to fetch filtered trails:", response.status, response.statusText);
            return [];
        }
        return await response.json();
    } catch (error) {
        console.error("Error fetching filtered trails:", error);
        return [];
    }
}

//******************************************************************
// Gets the coordinates from user input and sets map location to that area
export function loadMapLocation(latitude, longitude) {
    mapVars.map.setView({ lat: latitude, lon: longitude }, 12);
    return "loaded basemap location";
}