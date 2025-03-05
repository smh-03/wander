//******************************************************************
// Custom search provider that merges OSM search with trail names
export class CustomSearchProvider extends GeoSearch.OpenStreetMapProvider {
    constructor(trails) {
        //Initialize the base provider
        super();
        //Ensure it's always an array
        this.trails = trails || [];
        this.filteredTrails = trails;
    }

    async search({ query }) {
        //Get default OSM results
        const osmResults = await super.search({ query });

        //Find matching trails and tag them as "custom" to ensure we can recognize them
        const matchingTrails = this.trails
            .filter(name => name.toLowerCase().startsWith(query.toLowerCase()))
            .map(name => ({
                label: `${name} Trail (Custom)`,
                x: 0,
                y: 0,
                isCustom: true
            }));

        // Merge results without filtering
        return [...matchingTrails, ...osmResults.map(result => ({ ...result, isCustom: false }))];
    }

    // Function to update trails based on filters
    updateFilters({ maxDistance, userLocation, materialType }) {
        this.filteredTrails = this.trails.filter(trail => {
            const matchesMaterial = materialType === "any" || trail.material.toLowerCase() === materialType;
            const matchesDistance = !maxDistance || this.calculateDistance(userLocation, trail) <= maxDistance;

            return matchesMaterial && matchesDistance;
        });
    }

}
