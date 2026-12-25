// Lets people choose a place's position on a map instead of typing coordinates.
(() => {
    const box = document.getElementById('location-picker');
    if (!box) return;

    const latitude = document.getElementById('Latitude');
    const longitude = document.getElementById('Longitude');
    const radius = document.getElementById('TriggerRadiusMeters');
    const message = document.getElementById('location-message');
    const centre = [10.7769, 106.7009]; // Ho Chi Minh City

    const map = L.map(box).setView(centre, 13);
    L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
        maxZoom: 19,
        attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a>'
    }).addTo(map);

    let marker, circle;

    function position() {
        const lat = parseFloat(latitude.value), lng = parseFloat(longitude.value);
        return Math.abs(lat) <= 90 && Math.abs(lng) <= 180 ? [lat, lng] : null;
    }

    function draw(zoom) {
        const at = position();
        if (!at) return;
        if (!marker) {
            marker = L.marker(at, { draggable: true }).addTo(map);
            marker.on('dragend', () => choose(marker.getLatLng()));
        }
        marker.setLatLng(at);
        if (radius) {
            circle ??= L.circle(at, { radius: 0 }).addTo(map);
            circle.setLatLng(at).setRadius(parseInt(radius.value, 10) || 0);
        }
        if (zoom) map.setView(at, zoom);
    }

    function choose(at, zoom) {
        latitude.value = at.lat.toFixed(6);
        longitude.value = at.lng.toFixed(6);
        message.textContent = '';
        window.jQuery?.([latitude, longitude]).each((_, input) => window.jQuery(input).valid?.());
        draw(zoom);
    }

    map.on('click', e => choose(e.latlng));
    longitude.addEventListener('change', () => draw(17));
    radius?.addEventListener('input', () => draw());

    // Google Maps copies a position as "10.7608, 106.7035".
    latitude.addEventListener('paste', e => {
        const pair = e.clipboardData.getData('text').match(/^\s*\(?(-?\d+(?:\.\d+)?)\s*,\s*(-?\d+(?:\.\d+)?)\)?\s*$/);
        if (!pair) return;
        e.preventDefault();
        choose({ lat: +pair[1], lng: +pair[2] }, 17);
    });
    latitude.addEventListener('change', () => draw(17));

    document.getElementById('use-my-location').addEventListener('click', () => {
        message.textContent = 'Đang tìm vị trí của bạn…';
        navigator.geolocation.getCurrentPosition(
            p => choose({ lat: p.coords.latitude, lng: p.coords.longitude }, 18),
            () => { message.textContent = 'Không lấy được vị trí. Hãy cho phép trình duyệt dùng vị trí, hoặc bấm trên bản đồ.'; },
            { enableHighAccuracy: true, timeout: 15000 });
    });

    draw(17);
})();
