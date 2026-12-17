// Skrypty wspólne dla całej aplikacji.

/** Szacowany 1RM (wzór Epleya) - ten sam co po stronie serwera. */
function gtEstimate1RM(weight, reps) {
    if (!(weight > 0) || !(reps > 0)) return null;
    return reps <= 1 ? weight : Math.round(weight * (1 + reps / 30) * 10) / 10;
}

/** Podgląd szacowanego 1RM w formularzu treningu. */
function gtOneRmPreview() {
    const w = document.getElementById('weightInput');
    const r = document.getElementById('repsInput');
    const box = document.getElementById('oneRmPreview');
    const val = document.getElementById('oneRmValue');
    if (!w || !r || !box) return;
    const update = () => {
        const est = gtEstimate1RM(parseFloat(w.value), parseInt(r.value, 10));
        box.hidden = est === null;
        if (est !== null) val.textContent = est.toLocaleString('pl-PL') + ' kg';
    };
    w.addEventListener('input', update);
    r.addEventListener('input', update);
    update();
}

/** Kolor ćwiczenia z arkusza stylów (zmienne --c-squat itd.). */
function gtLiftColor(key) {
    return getComputedStyle(document.documentElement).getPropertyValue('--c-' + key).trim() || '#3b82f6';
}

/** Mini-wykresy szacowanego 1RM na kartach pulpitu. */
function gtSparklines() {
    document.querySelectorAll('.gt-spark').forEach(el => {
        const values = (el.dataset.values || '').split(',').filter(v => v !== '').map(Number);
        if (values.length === 0) return;
        const W = 200, H = 56, pad = 4;
        const min = Math.min(...values), max = Math.max(...values), rng = (max - min) || 1;
        const x = i => values.length === 1 ? W / 2 : pad + i * (W - 2 * pad) / (values.length - 1);
        const y = v => pad + (1 - (v - min) / rng) * (H - 2 * pad);
        const pts = values.map((v, i) => x(i).toFixed(1) + ',' + y(v).toFixed(1)).join(' ');
        el.innerHTML =
            '<svg viewBox="0 0 ' + W + ' ' + H + '" width="100%" height="' + H + '" preserveAspectRatio="none">' +
            '<polyline points="' + pts + '" fill="none" stroke="' + gtLiftColor(el.dataset.lift) + '" stroke-width="2.5" ' +
            'vector-effect="non-scaling-stroke" stroke-linejoin="round" stroke-linecap="round"/></svg>';
    });
}

/** Legenda: kolor i nazwa każdego ćwiczenia. */
function gtLegend(el, lifts) {
    el.innerHTML = lifts.map(l =>
        '<span class="gt-legend-item"><span class="gt-legend-swatch" style="background:' +
        gtLiftColor(l.key) + '"></span>' + l.label + '</span>').join('');
}

/**
 * Wykres liniowy (SVG) wielu serii.
 * points: [{ date, label, values: { squat: 120, ... } }], lifts: [{ key, label }]
 */
function gtLineChart(el, points, lifts, unit) {
    unit = unit || ' kg';
    const keys = lifts.map(l => l.key);
    const all = [];
    points.forEach(p => keys.forEach(k => { if (p.values[k] != null) all.push(p.values[k]); }));
    if (!points.length || !all.length) {
        el.innerHTML = '<div class="text-gt-faint small text-center py-5">Brak danych do wyświetlenia.</div>';
        return;
    }

    const W = 680, H = 320, padL = 52, padR = 14, padT = 14, padB = 34;
    let lo = Math.min(...all), hi = Math.max(...all);
    const rng = (hi - lo) || 10;
    lo = Math.max(0, Math.floor((lo - rng * 0.12) / 5) * 5);
    hi = Math.ceil((hi + rng * 0.12) / 5) * 5;
    if (hi === lo) hi = lo + 5;
    const n = points.length;
    const x = i => padL + (n === 1 ? (W - padL - padR) / 2 : i * (W - padL - padR) / (n - 1));
    const y = v => padT + (1 - (v - lo) / (hi - lo)) * (H - padT - padB);
    const fmt = v => Math.round(v).toLocaleString('pl-PL');

    let svg = '<svg viewBox="0 0 ' + W + ' ' + H + '" width="100%" style="display:block">';
    for (let i = 0; i <= 4; i++) {
        const t = lo + (hi - lo) * i / 4;
        svg += '<line x1="' + padL + '" x2="' + (W - padR) + '" y1="' + y(t) + '" y2="' + y(t) +
               '" class="gt-grid" stroke-dasharray="3 3"/>' +
               '<text x="' + (padL - 8) + '" y="' + (y(t) + 4) + '" text-anchor="end" font-size="11" class="gt-axis">' +
               fmt(t) + '</text>';
    }
    const step = Math.max(1, Math.ceil(n / 6));
    points.forEach((p, i) => {
        if (i % step === 0 || i === n - 1) {
            svg += '<text x="' + x(i) + '" y="' + (H - 12) + '" text-anchor="middle" font-size="11" class="gt-axis">' +
                   p.label + '</text>';
        }
    });
    keys.forEach(k => {
        const color = gtLiftColor(k);
        const pts = [];
        points.forEach((p, i) => { if (p.values[k] != null) pts.push([x(i), y(p.values[k]), p.values[k], p.label]); });
        if (!pts.length) return;
        svg += '<polyline points="' + pts.map(q => q[0].toFixed(1) + ',' + q[1].toFixed(1)).join(' ') +
               '" fill="none" stroke="' + color + '" stroke-width="2.5" stroke-linejoin="round" stroke-linecap="round"/>';
        pts.forEach(q => {
            svg += '<circle cx="' + q[0].toFixed(1) + '" cy="' + q[1].toFixed(1) + '" r="3" fill="' + color + '">' +
                   '<title>' + q[3] + ': ' + q[2].toLocaleString('pl-PL') + unit + '</title></circle>';
        });
    });
    svg += '</svg>';
    el.innerHTML = svg;
}

/** Przełączanie trybu jasny/ciemny (wybór zapamiętany w przeglądarce). */
function gtToggleTheme() {
    const html = document.documentElement;
    const next = html.getAttribute('data-theme') === 'light' ? 'dark' : 'light';
    html.setAttribute('data-theme', next);
    try { localStorage.setItem('gt-theme', next); } catch (e) { }
    const meta = document.querySelector('meta[name="theme-color"]');
    if (meta) meta.setAttribute('content', next === 'light' ? '#f4f4f5' : '#09090b');
    // wykresy odczytują kolory ze stylów - odśwież je
    document.dispatchEvent(new Event('gt-theme-changed'));
}

/** Zmniejsza zdjęcie w przeglądarce (dłuższy bok maks. maxDim px, JPEG). */
function gtCompressImage(file, maxDim, quality) {
    return new Promise((resolve, reject) => {
        const img = new Image();
        const url = URL.createObjectURL(file);
        img.onload = () => {
            URL.revokeObjectURL(url);
            let w = img.naturalWidth, h = img.naturalHeight;
            if (w >= h && w > maxDim) { h = Math.round(h * maxDim / w); w = maxDim; }
            else if (h > w && h > maxDim) { w = Math.round(w * maxDim / h); h = maxDim; }
            const canvas = document.createElement('canvas');
            canvas.width = w; canvas.height = h;
            canvas.getContext('2d').drawImage(img, 0, 0, w, h);
            canvas.toBlob(b => b ? resolve(b) : reject(new Error('kompresja')), 'image/jpeg', quality);
        };
        img.onerror = () => { URL.revokeObjectURL(url); reject(new Error('odczyt')); };
        img.src = url;
    });
}

/** Pole zdjęcia: kompresja przed wysłaniem i podgląd. */
function gtPhotoInput() {
    const input = document.getElementById('photoInput');
    if (!input) return;
    const preview = document.getElementById('photoPreview');
    const info = document.getElementById('photoInfo');
    input.addEventListener('change', async () => {
        const file = input.files && input.files[0];
        if (!file) { preview.hidden = true; info.textContent = ''; return; }
        try {
            const blob = await gtCompressImage(file, 1280, 0.7);
            const name = file.name.replace(/\.[^.]+$/, '') + '.jpg';
            const dt = new DataTransfer();
            dt.items.add(new File([blob], name, { type: 'image/jpeg' }));
            input.files = dt.files;
            info.textContent = 'Zdjęcie zmniejszone do ' + Math.round(blob.size / 1024) + ' kB.';
            preview.src = URL.createObjectURL(blob);
        } catch (e) {
            info.textContent = 'Nie udało się zmniejszyć zdjęcia - zostanie wysłane oryginalne.';
            preview.src = URL.createObjectURL(file);
        }
        preview.hidden = false;
    });
}
