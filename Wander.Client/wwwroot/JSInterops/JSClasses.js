//******************************************************************
// Custom search provider that merges OSM search with trail names

import { mapVars } from './MapGlobalVariables.js';

export class CustomSearchProvider extends GeoSearch.OpenStreetMapProvider {
    constructor(trails) {
        super();
        this.trails = trails || [];
    }

    async search({ query }) {
        console.log("Search Query:", query);

        // Get default OSM results
        const osmResults = await super.search({ query });

        // Find matching trails from the custom trail list based on the query
        const matchingTrails = this.trails
            .filter(trail => trail.trailName && trail.trailHead)
            .filter(trail =>
                !(trail.trailName.startsWith("Unnamed")) &&
                trail.trailName.toLowerCase().includes(query.toLowerCase()) // Filter by query
            )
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
                console.log(parsed.coordinates[0]);
                console.log(parsed.coordinates[1]);
                return {
                    label: `${trail.trailName} Trail (Custom)`,
                    x: parsed.coordinates[0], // Longitude
                    y: parsed.coordinates[1], // Latitude
                    bounds: [ // Ensure bounds exist
                        [parsed.coordinates[1] - 0.001, parsed.coordinates[0] - 0.001], // Southwest corner
                        [parsed.coordinates[1] + 0.001, parsed.coordinates[0] + 0.001]  // Northeast corner
                    ],
                    raw: { // Ensure raw data exists for GeoSearch
                        lon: parsed.coordinates[0],
                        lat: parsed.coordinates[1],
                        display_name: `${trail.trailName} Trail (Custom)`
                    },
                    trailId: trail.trailID,
                    isCustom: true
                };
            })
            .filter(result => result !== null);

        console.log("Matching Trails:", matchingTrails);

        // Return combined results
        return [...matchingTrails, ...osmResults.map(result => ({ ...result, isCustom: false }))];
    }
}
