# Blazor feature set

Blazor adapter for ui-sdk: `UiSdk.Core` (behavior, framework-agnostic) and `UiSdk.Blazor` (render layer), distributed as NuGet packages for .NET 10+, supporting Blazor Server and WebAssembly. Consumed by projects that use AI agents to compose Blazor components, the same way `@ui-sdk/core` + adapters work for the JS frameworks.

**Status:** every `packages/core` component has a first Blazor part. Behavior matches the user-facing rules called out in [status.md](status.md). Positioning, focus traps, pointer drag, and animation are still open.

See [plan.md](plan.md) for the phased plan, [decisions.md](decisions.md) for settled choices, [status.md](status.md) for per-component progress, and the empty stubs in `.agents/experts/blazor/` for framework knowledge. Root solution lives at `UiSdk.slnx`.

```sh
dotnet test packages/blazor/test
dotnet run --project packages/blazor/playground
```
