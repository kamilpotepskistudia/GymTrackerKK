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
