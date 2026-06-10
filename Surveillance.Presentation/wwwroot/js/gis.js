


window.gisMap = {
   
    map: null,
    markers: [],
    markerClusterGroup: null,
    heatLayer: null,
    wardLayer: null,
    wardData: null,
    legendControl: null,

    initialize: async function () {

        const container = document.getElementById('gisMap');

        if (!container)
            return;

        if (this.map) {
            this.map.remove();
            this.map = null;
            this.markerClusterGroup = null;
        }

        this.map = L.map('gisMap').setView(
            [20.2961, 85.8245],
            11
        );

      
        L.tileLayer(
            'https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png',
            {
                attribution: '&copy; OpenStreetMap contributors'
            })
            .addTo(this.map);

        const response =
            await fetch('/data/bbsr_boundary.json');
        const boundary =
            await response.json();
        L.geoJSON(boundary, {

            style: {
                color: '#000',
                weight: 4,
                fillOpacity: 0
            }

        }).addTo(this.map);

        this.markerClusterGroup = L.markerClusterGroup();

        this.map.addLayer(this.markerClusterGroup);

        setTimeout(() => {
            this.map.invalidateSize();
        }, 300);
    },

    addHeatMap: function (cases) {

        if (this.heatLayer) {
            this.map.removeLayer(this.heatLayer);
            this.heatLayer = null;
        }

        const heatPoints = cases.map(c => [
            c.latitude,
            c.longitude,
            1
        ]);

        this.heatLayer = L.heatLayer(heatPoints, {
            radius: 30,
            blur: 20,
            maxZoom: 17
        });

        this.heatLayer.addTo(this.map);
    },

    clearMarkers: function () {

        if (this.markerClusterGroup) {
            this.markerClusterGroup.clearLayers();
        }
        if (this.heatLayer) {
            this.map.removeLayer(this.heatLayer);
            this.heatLayer = null;
        }
        if (this.wardLayer) {
            this.map.removeLayer(this.wardLayer);
            this.wardLayer = null;
        }

        this.markers = [];
    },

    destroy: function () {
        if (this.map) {
            this.map.remove();
            this.map = null;
            this.markerClusterGroup = null;
            this.markers = [];
        }
    },


    addMarkers: function (cases) {

        if (this.markerClusterGroup) {
            this.markerClusterGroup.clearLayers();
        }

        if (this.heatLayer) {
            this.map.removeLayer(this.heatLayer);
            this.heatLayer = null;
        }

        this.markers = [];

        cases.forEach(c => {

            const marker = L.marker([
                c.latitude,
                c.longitude
            ]);

            marker.bindPopup(`
            <b>${c.diseaseName}</b><br/>
            Patient : ${c.patientName}<br/>
            Facility : ${c.facilityName}<br/>
            Address : ${c.addressOfPatient}
        `);

            this.markerClusterGroup.addLayer(marker);
            this.markers.push(marker);
        });
    },
    addMarkersAndHeatMap: function (cases) {

        if (this.markerClusterGroup) {
            this.markerClusterGroup.clearLayers();
        }

        if (this.heatLayer) {
            this.map.removeLayer(this.heatLayer);
            this.heatLayer = null;
        }

        this.markers = [];

        cases.forEach(c => {

            const marker = L.marker([
                c.latitude,
                c.longitude
            ]);

            marker.bindPopup(`
            <b>${c.diseaseName}</b><br/>
            Patient : ${c.patientName}<br/>
            Facility : ${c.facilityName}<br/>
            Address : ${c.addressOfPatient}
        `);

            this.markerClusterGroup.addLayer(marker);
            this.markers.push(marker);
        });

        const heatPoints = cases.map(c => [
            c.latitude,
            c.longitude,
            1
        ]);

        this.heatLayer = L.heatLayer(heatPoints, {
            radius: 30,
            blur: 20,
            maxZoom: 17
        });

        this.heatLayer.addTo(this.map);
    },

    loadWardGeoJson: async function () {

        if (this.wardData)
            return;

        const response =
            await fetch('/data/wards_latest.json');

        this.wardData =
            await response.json();
    },

    addWardHeatMap: async function (wardCounts) {

        await this.loadWardGeoJson();

        if (this.markerClusterGroup) {
            this.markerClusterGroup.clearLayers();
        }

        if (this.heatLayer) {
            this.map.removeLayer(this.heatLayer);
            this.heatLayer = null;
        }

        if (this.wardLayer) {
            this.map.removeLayer(this.wardLayer);
            this.wardLayer = null;
        }

        const countMap = {};

        wardCounts.forEach(w => {
            countMap[w.wardNo] = w.caseCount;
        });

        const getColor = function (count) {
            if (count >= 20) return '#dc3545';
            if (count >= 10) return '#fd7e14';
            if (count >= 5) return '#ffc107';
            if (count >= 1) return '#198754';
            return '#e9ecef';
        };

        this.wardLayer = L.geoJSON(this.wardData, {

            style: function (feature) {

                const wardNo = feature.properties.wardno;
                const count = countMap[wardNo] || 0;

                return {
                    fillColor: count > 0
                        ? getColor(count)
                        : '#3C0061' ,   // default grey for unaffected wards

                    weight: 1.4,
                    opacity: 1,
                    color: '#374151',  // visible ward border
                    fillOpacity: count > 0
                        ? 0.72
                        : 0.7
                };
            }, 

            onEachFeature: function (feature, layer) {

                const wardNo = feature.properties.wardno;
                const zone = feature.properties.municipalz || '';
                const count = countMap[wardNo] || 0;

                layer.bindPopup(`
                <b>${wardNo}</b><br/>
                Zone: ${zone}<br/>
                Cases: ${count}
            `);
            }
        });

        this.wardLayer.addTo(this.map);

        this.map.fitBounds(this.wardLayer.getBounds());
        this.addLegend();
    },
    addLegend: function () {

        if (this.legendControl) {
            this.map.removeControl(this.legendControl);
        }

        this.legendControl = L.control({ position: 'bottomright' });

        this.legendControl.onAdd = function () {

            const div = L.DomUtil.create('div', 'info legend');

            div.innerHTML = `
            <div style="
                background:white;
                padding:10px;
                border-radius:8px;
                box-shadow:0 0 10px rgba(0,0,0,.2);
                font-size:14px;
                min-width:150px;">
                
                <b>Disease Cases</b><br/><br/>
                 <div style="display:inline-flex;">
                    <span style="
                        display:inline-block;
                        width:18px;
                        height:18px;
                        background:#3C0061;
                        margin-right:8px;">
                    </span>
                    0 Cases
                </div>
                <div>
                    <span style="
                        display:inline-block;
                        width:18px;
                        height:18px;
                        background:#198754;
                        margin-right:8px;">
                    </span>
                    1 - 4 Cases
                </div>

                <div>
                    <span style="
                        display:inline-block;
                        width:18px;
                        height:18px;
                        background:#ffc107;
                        margin-right:8px;">
                    </span>
                    5 - 9 Cases
                </div>

                <div>
                    <span style="
                        display:inline-block;
                        width:18px;
                        height:18px;
                        background:#fd7e14;
                        margin-right:8px;">
                    </span>
                    10 - 19 Cases
                </div>

                <div>
                    <span style="
                        display:inline-block;
                        width:18px;
                        height:18px;
                        background:#dc3545;
                        margin-right:8px;">
                    </span>
                    20+ Cases
                </div>

            </div>
        `;

            return div;
        };

        this.legendControl.addTo(this.map);
    },

};