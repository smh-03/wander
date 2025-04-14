//******************************************************************
// Custom search provider that merges OSM search with trail names

import { mapVars, loggingStates } from './MapGlobalVariables.js';

//******************************************************************
// Sets/disables logging from this file
function consoleLog(msg) {
    if (loggingStates.jsClassesLogs) {
        console.log(msg);
    }
}

export class CustomSearchProvider extends GeoSearch.OpenStreetMapProvider {
    constructor(trails) {
        super();
        this.trails = trails || [];
    }

    async search({ query }) {
        consoleLog("In search");
        // Get default OSM results
        const osmResults = await super.search({ query });

        // Find matching trails from the custom trail list
        const matchingTrails = this.trails
            .filter(trail => trail.trailName && trail.trailHead)
            .filter(trail => !(trail.trailName.startsWith("Unnamed")))
            .map(trail => {
                let parsed;
                try {
                    parsed = JSON.parse(trail.trailHead);
                } catch (error) {
                    console.error("Error parsing trailHead:", trail.trailHead);
                    return null;
                }
                if (!parsed.coordinates || parsed.coordinates.length < 2) {
                    console.error("Invalid coordinates for trail:", trail);
                    return null;
                }
                return {
                    label: `${trail.trailName} Trail (Custom)`,
                    x: parsed.coordinates[0], // Longitude
                    y: parsed.coordinates[1], // Latitude
                    trailId: trail.trailID,
                    isCustom: true
                };
            })
            .filter(result => result !== null);


        // Return custom trails and OSM results combined
        return [...matchingTrails, ...osmResults.map(result => ({ ...result, isCustom: false }))];
    }
}