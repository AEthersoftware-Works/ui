# Plan

Goal: full parity with the JS feature set (`packages/core` + six adapters), built from a small, testable slice outward.

## Layout

- `packages/blazor/core/` — `UiSdk.Core` (net10.0): C# port of the behaviors (kernel, focus, selection, forms, popups, drag and drop). No framework dependency.
- `packages/blazor/src/` — `UiSdk.Blazor` (net10.0): Blazor adapter — render/parts/directives. Works in Blazor Server and WebAssembly.
- `packages/blazor/test/` — xUnit projects for both packages (and later Playwright-style browser tests).
- `UiSdk.slnx` at repo root referencing both projects.
- NuGet versions stay synchronized with the npm package versions (same coordinated release).

## Phases

1. **Slice — checkbox/switch (easy win).** Port the `forms` job (toggle control Checkbox/Switch share) and the kernel pieces it needs, then the `UiSdk.Blazor` render layer for it. Unit tests on both packages; one playground/reference component. Resolves open questions (naming, rendering, test tooling) before the rest is built.
2. **Kernel + platform.** Lifecycle, store, parts/binding, changes/reasons, platform checks (Server vs. WASM detection), popup layer.
3. **Selection, gauges, and fields.** Done as a first pass: toggle, toggle group, radio, segmented control, checkbox group, slider, rating, progress, meter, separator, field, label, input, button. See `status.md` for the gaps.
4. **Overlays and collections.** Every component has a first pass, including menubar, navigation menu, combobox, and trigger menu. A real popup layer (position, focus trap, inert page) is still open.
5. **Remaining inputs.** Every component has a first pass, including date, calendar, color, autocomplete, carousel, resizable, image cropper, and waterfall. Pointer drag, time granularity, and channel editing are still open.
6. **Docs & agents.** Blazor docs pages, example, expert review run before merge.

## Explicitly not in the current pass

Full parity with `packages/core`, examples site integration, Blazor docs pages, CI wiring for the .NET build, native form reset, and pointer-driven popups.
