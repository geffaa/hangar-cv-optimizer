// Pointer and keyboard control for the floor plan. The browser moves the shape
// so dragging stays smooth; the server checks clearance and owns the position.
const CHECK_EVERY_MS = 120;
const round = (v) => Math.round(v * 10) / 10;

export function attach(svg, dotnet) {
  let drag = null;

  const toFloor = (e) =>
    new DOMPoint(e.clientX, e.clientY).matrixTransform(svg.getScreenCTM().inverse());

  svg.addEventListener('pointerdown', (e) => {
    const g = e.target.closest('[data-aircraft]');
    if (!g || e.button !== 0) return;
    const p = toFloor(e);
    drag = {
      g, id: g.dataset.aircraft, rot: g.dataset.rot,
      dx: +g.dataset.x - p.x, dy: +g.dataset.y - p.y,
      x: +g.dataset.x, y: +g.dataset.y, moved: false, last: 0, busy: false,
    };
    svg.setPointerCapture(e.pointerId);
    g.focus({ preventScroll: true });
  });

  svg.addEventListener('pointermove', (e) => {
    if (!drag) return;
    const d = drag;
    const p = toFloor(e);
    d.x = round(p.x + d.dx);
    d.y = round(p.y + d.dy);
    d.moved = true;
    d.g.setAttribute('transform', `translate(${d.x} ${d.y}) rotate(${d.rot})`);
    const now = performance.now();
    if (!d.busy && now - d.last > CHECK_EVERY_MS) {
      d.last = now;
      d.busy = true;
      dotnet.invokeMethodAsync('PreviewMove', d.id, d.x, d.y).finally(() => { d.busy = false; });
    }
  });

  const drop = () => {
    if (!drag) return;
    const d = drag;
    drag = null;
    if (d.moved) dotnet.invokeMethodAsync('CommitMove', d.id, d.x, d.y);
  };
  svg.addEventListener('pointerup', drop);
  svg.addEventListener('pointercancel', drop);

  const STEP = { ArrowLeft: [-0.5, 0], ArrowRight: [0.5, 0], ArrowUp: [0, -0.5], ArrowDown: [0, 0.5] };
  svg.addEventListener('keydown', (e) => {
    const g = e.target.closest('[data-aircraft]');
    if (!g || e.metaKey || e.ctrlKey) return;
    if (STEP[e.key]) {
      e.preventDefault();
      dotnet.invokeMethodAsync('Nudge', g.dataset.aircraft, ...STEP[e.key]);
    } else if (e.key.toLowerCase() === 'r') {
      e.preventDefault();
      dotnet.invokeMethodAsync('Rotate', g.dataset.aircraft, e.shiftKey ? -15 : 15);
    }
  });
}
