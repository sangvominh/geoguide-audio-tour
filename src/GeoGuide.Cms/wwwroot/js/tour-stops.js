// Lets the admin choose the stops of a tour, change their order and see the walk on a map.
(() => {
    const data = JSON.parse(document.getElementById('tour-data').textContent);
    const places = new Map(data.places.map(place => [place.id, place]));
    let stops = data.stopIds.filter(id => places.has(id));

    const list = document.getElementById('stops');
    const picker = document.getElementById('new-stop');
    const length = document.getElementById('tour-length');

    const map = L.map('tour-map').setView([10.7769, 106.7009], 13); // Ho Chi Minh City
    L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
        maxZoom: 19,
        attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a>'
    }).addTo(map);
    const route = L.layerGroup().addTo(map);

    function button(text, label, enabled, action) {
        const element = document.createElement('button');
        element.type = 'button';
        element.className = 'btn btn-sm btn-outline-secondary ms-1';
        element.textContent = text;
        element.setAttribute('aria-label', label);
        element.disabled = !enabled;
        element.addEventListener('click', () => { action(); draw(); });
        return element;
    }

    function swap(a, b) {
        [stops[a], stops[b]] = [stops[b], stops[a]];
    }

    function draw() {
        list.replaceChildren(...stops.map((id, i) => {
            const place = places.get(id);
            const name = document.createElement('span');
            name.className = 'flex-grow-1 ms-2';
            name.textContent = place.name + (place.isActive ? '' : ' (đang ẩn, app bỏ qua)');

            const field = document.createElement('input');
            field.type = 'hidden';
            field.name = 'StopIds';
            field.value = id;

            const row = document.createElement('li');
            row.className = 'list-group-item d-flex align-items-center';
            row.append(
                name,
                field,
                button('↑', `Đưa ${place.name} lên trước`, i > 0, () => swap(i, i - 1)),
                button('↓', `Đưa ${place.name} xuống sau`, i < stops.length - 1, () => swap(i, i + 1)),
                button('Bỏ', `Bỏ ${place.name} khỏi tour`, true, () => stops.splice(i, 1)));
            return row;
        }));

        for (const option of picker.options) {
            option.hidden = option.disabled = stops.includes(option.value);
        }

        drawRoute();
    }

    function drawRoute() {
        const points = stops.map(id => L.latLng(places.get(id).latitude, places.get(id).longitude));
        route.clearLayers();
        L.polyline(points, { color: '#0d6efd', dashArray: '6 8' }).addTo(route);
        points.forEach((point, i) => {
            const name = document.createElement('span');
            name.textContent = places.get(stops[i]).name;
            const number = L.divIcon({ className: 'badge rounded-pill text-bg-primary fs-6', html: String(i + 1), iconSize: null, iconAnchor: [14, 14] });
            L.marker(point, { icon: number }).bindTooltip(name).addTo(route);
        });

        const meters = points.slice(1).reduce((sum, point, i) => sum + point.distanceTo(points[i]), 0);
        length.textContent = points.length < 2 ? '' : `Dài khoảng ${(meters / 1000).toFixed(1).replace('.', ',')} km theo đường thẳng.`;
        if (points.length > 0) map.fitBounds(L.latLngBounds(points), { padding: [40, 40], maxZoom: 17, animate: false });
    }

    picker.addEventListener('change', () => {
        if (picker.value) stops.push(picker.value);
        picker.value = '';
        draw();
    });

    draw();
})();
