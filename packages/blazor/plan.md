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
7. **Behaviors.** The component pass called into small C# controls. The next pass ports `packages/core/src/foundation` so those components share one implementation, the way the TypeScript primitives share the kernel. Order:

   1. **Kernel** (`foundation/kernel`): store follow and view, change details with a source, controller attach and detach, part attributes including `data-slot`, and the primitive lifecycle. The adapter keeps rendering. It stops owning rules the kernel should own.
   2. **Focus** (`foundation/focus`): roving tabindex, tab stops, and collection arrow keys, including right-to-left. Tabs, menu, listbox, toolbar, and radio use it instead of their own key handlers.
   3. **Forms** (`foundation/forms`): hidden input, form reset, fieldset disabled, and validity. Checkbox, switch, radio, slider, and the text fields join it.
   4. **Popups** (`foundation/popups` and `foundation/platform`): anchor position, dismiss on outside press, focus trap, and inert page. Dialog, popover, menu, select, tooltip, and hover card sit on it.
   5. **Selection and lists** (`foundation/selection`, `foundation/lists`): typeahead, highlight, and filtering. Listbox, select, combobox, autocomplete, and command share it.
   6. **Motion** (`foundation/motion`): presence, so open and close can wait for an animation before unmounting.
   7. **Pointer behaviors** (`foundation/drag-and-drop`, `foundation/direct-manipulation`): slider drag, resizable drag, crop drag, carousel swipe, drawer drag. JS interop only where the browser requires pointer capture.
   8. **The rest of foundation:** `date`, `color`, `number`, `image`, `text`, `canvas`, `gauge`, `preferences`, `shortcuts`, `storage`. Each one replaces the matching first-pass control when it lands.

   A behavior is done when a component test that used to encode the rule now calls the shared type, and a second component uses that same type.

## Explicitly not in the current pass

Full parity with `packages/core`, examples site integration, Blazor docs pages, CI wiring for the .NET build, native form reset, and pointer-driven popups. Those last two are phase 7.
