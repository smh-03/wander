/*******************************************************************
 * Functions that for getting data about the map
 * 
 ******************************************************************/

//******************************************************************
// Returns the current bounds of the map as a pair of coords
export function getMapBounds() {
    if (map) {
        const bounds = map.getBounds();
        return {
            southWest: { lat: bounds.getSouthWest().lat, lng: bounds.getSouthWest().lng },
            northEast: { lat: bounds.getNorthEast().lat, lng: bounds.getNorthEast().lng },
        };
    }
    return null;
}

//******************************************************************
// Gets the distance between two points
// The data we have is three dimensional
// We use the Haversine formula for sphere distances
export function getDistance(lat1, lon1, lat2, lon2) {
    //Arrow function to convert to radians
    const toRad = (value) => (value * Math.PI) / 180;

    // Radius of Earth in kilometers
    const earthRadius = 6371;

    //Difference in longitudes and latitudes
    const dLat = toRad(lat2 - lat1);
    const dLon = toRad(lon2 - lon1);

    //Get the distance between two points using the Haversine formula
    const haversineComponent =
        Math.sin(dLat / 2) * Math.sin(dLat / 2) +
        Math.cos(toRad(lat1)) *
        Math.cos(toRad(lat2)) *
        Math.sin(dLon / 2) *
        Math.sin(dLon / 2);

    // Calculates the angular distance in radians
    const centralAngle = 2 * Math.asin(Math.sqrt(haversineComponent));

    // Distance in kilometers
    return earthRadius * centralAngle;
}

//******************************************************************
//  Adds lines contained in 'data' to the map
export function addLines(data) {

    console.log("in add lines");

    //  Initialization check
    if (!map || !geojsonGroup) {
        console.error("Map or geojsonGroup is not initialized. Call intialMapLoad() first.");
        return "Map not initialized";
    }

    let newLayerGroup = L.layerGroup();

    //  go through data
    data.forEach(trail => {
        let geojson_data = JSON.parse(String(trail));

        //  Set trail
        let trail2 = L.geoJSON(geojson_data, {
            //  splitting functionality
            onEachFeature: function (feature, layer) {
                // console.log(feature.properties);
                layer.on('click', function (e) {
                    splitTrail(layer, e.latlng);
                });

                // display trail info
                layer.on('mouseover', function (e) {
                    let popupContent = generateTrailPopup(feature);
                    let popup = L.popup()
                        .setLatLng(e.latlng)
                        .setContent(popupContent)
                        .openOn(map);
                });

                layer.on('mouseout', function () {
                    map.closePopup();
                });
            },
            // random color
            style: function (feature) {
                return { color: getRandomColor(), weight: 3 };
            }
        });

        newLayerGroup.addLayer(trail2);
    });

    geojsonGroup.addLayer(newLayerGroup);

    // Timeout allows time for new trails to load in before old trails are removed
    setTimeout(() => {
        if (previousLayerGroup) {
            geojsonGroup.removeLayer(previousLayerGroup);
        }
        previousLayerGroup = newLayerGroup;
        console.log("removed old stuff");
    }, 100);

    //if (popup_data != null) {
    //    layer.bindPopup(popup_data);
    //}

    has_data = true;

    return "loaded data";
}