//******************************************************************
// Custom search provider that merges OSM search with trail names
export class CustomSearchProvider extends GeoSearch.OpenStreetMapProvider {
    constructor(trails) {
        super();
        this.trails = trails || [];
    }

    async search({ query }) {
        console.log("In search");
        // Get default OSM results
        const osmResults = await super.search({ query });

        // Find matching trails from the custom trail list
        const matchingTrails = this.trails
            .filter(trail => trail.TrailName)
            .filter(trail => trail.TrailName.toLowerCase().startsWith(query.toLowerCase()))
            .map(trail => ({
                label: `${trail.TrailName} Trail (Custom)`,
                trailId: trail.TrailID,
                location: trail.TrailHead,
                isCustom: true
            }));

        // Return custom trails and OSM results combined
        return [...matchingTrails, ...osmResults.map(result => ({ ...result, isCustom: false }))];
    }
}
