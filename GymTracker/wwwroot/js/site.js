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
