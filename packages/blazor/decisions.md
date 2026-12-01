# Decisions

- **Language & distribution:** C# / .NET 10+ (`net10.0` minimum), distributed as NuGet packages. No runtime JS/TS dependency; translation from `packages/core` is manual, not via TS interop. JS interop only where the platform forces it (e.g. pointer capture, clipboard).
- **Package IDs:** `UiSdk.Core` and `UiSdk.Blazor` (PascalCase, consistent with .NET conventions).
- **Layout:** root folder `packages/blazor/`; `.slnx` solution at repo root referencing the projects in `packages/blazor/*`. `UiSdk.Core` mirrors `packages/core/src`: `Foundation/`, `Foundation/Forms/`, `Foundation/Disclosure/`. Namespaces follow the folders (`UiSdk.Core.Foundation`, `UiSdk.Core.Foundation.Forms`, `UiSdk.Core.Foundation.Disclosure`). The Blazor project groups a component's files in `src/<Component>/`.
- **C# over TypeScript where they disagree.** Change reasons are enums, not string unions. Two-way state is a parameter plus `EventCallback` (`Open` / `OpenChanged`, `Value` / `ValueChanged`), which is `@bind-Open` and `@bind-Value`. Booleans that read as questions use `Is` (`IsOpen`, `IsDisabled`). Lists are `IReadOnlyList<string>`. Component parts stay the same names as the other adapters (`CollapsibleTrigger`, `AccordionItem`, `Tab`, `TabPanel`).
- **Blazor targets:** both Blazor Server and WebAssembly.
- **Versioning:** synchronized with the npm release versions of the other packages (same coordinated release).
- **First slice:** checkbox/switch — easy win that exercises the kernel, forms job, adapter, and test tooling before the rest is built.
- **Partial components stay checked with a gap note.** `status.md` lists every `packages/core` component. A check means a Blazor part exists and the user-facing rule is the same where it is implemented: a range calendar needs two presses, a looping carousel wraps, a trigger menu only opens on its trigger character. A check is not full parity. Do not mark a component done to hide a missing popup, animation, or pointer drag.
- **Tracking:** markdown files under `packages/blazor/` (this file set) — kept in sync as the feature set grows.
