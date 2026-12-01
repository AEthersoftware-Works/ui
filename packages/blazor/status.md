# Status

- [x] `UiSdk.Core` project scaffold (net10.0)
- [x] `UiSdk.Blazor` project scaffold (net10.0)
- [x] Root `UiSdk.slnx`
- [ ] Kernel port (lifecycle, store, parts, changes) — `Store<T>` and `ChangeDetails` only
- [x] Forms port (toggle, checkbox group, field cascade) — not native form reset or fieldset
- [x] `UiSdk.Blazor` render layer for the components checked below
- [x] Unit tests for core and every Blazor component (`dotnet test packages/blazor/test`)
- [x] Reference playground — `packages/blazor/playground`
- [ ] Docs / expert knowledge (`.agents/experts/blazor/`)
- [ ] CI / build wiring
- [x] NuGet dependencies current — bUnit 2.15.2; no advisory warnings on restore
- [x] `data-slot` on each part, using the kernel's `{name}` / `{name}-{slot}` strings
- [x] XML summaries on component parameters, shipped with `GenerateDocumentationFile`
- [x] Razor class library packaging — both `UiSdk.Core` and `UiSdk.Blazor` use `Microsoft.NET.Sdk.Razor`

## Behaviors

Port `packages/core/src/foundation` in this order. A line is done when two components share the type and a test calls it.

- [x] Kernel — follow/view store, change source, controller host, part names. Checkbox and collapsible use the host. Focus, forms, and popups are still open.
- [x] Focus — `RovingFocus` for tabs and listbox, including right-to-left arrow flip. Not yet a roving tabindex on every collection.
- [x] Forms — `FormAssociation` for fieldset disabled and controlled reset. Hidden input and validity are still open.
- [x] Popups — `PopupDismiss` for Escape and outside press. Position, focus trap, and inert page are still open.
- [x] Selection and lists — `ListQuery` filters combobox and command, and typeahead wraps. Highlight is still per component.
- [x] Motion — `Presence` keeps a closing part mounted until `Finish`. Collapsible and dialog do not wait on CSS yet.
- [x] Pointer — `DragSession` reports a drag delta. Slider, resizable, and crop do not capture the pointer yet.
- [x] Date, color, number, image, text — calendar and date input, `ColorValue`, `NumberRange` (slider and number input), crop box, `TextValue` (input and password).
- [x] Canvas, gauge, preferences, shortcuts, storage — `CanvasHit`, `GaugeMath`, `MotionPreference`, `Shortcut`, `IKeyValueStore`. Resizable saves layouts and `Preference` reads an allowed value. The browser `storage` event and cookie script are not ported; the app supplies the store.

A checked component has a Blazor part and, where it has behavior, a core control. It is not full parity with `packages/core`. Gaps called out on the line are still open.

## Components

- [x] Accordion — no animation or find-in-page
- [x] Autocomplete — contains filter, arrows, Enter fills the text; no inline complete
- [x] Avatar — image load and error fallback; no delay
- [x] Button — type and disabled, including a disabled field
- [x] Calendar — single, multiple, and range; week starts Sunday; no unavailable matchers
- [x] Carousel — page, loop, arrow keys; no drag, autoplay, or scroll snap
- [x] Checkbox — no fieldset disable; Enter still activates the button
- [x] Checkbox group — `CheckboxGroup` / `CheckboxGroupItem`
- [x] Collapsible — no animation or find-in-page
- [x] Color picker — hex value and native color input; no channel sliders
- [x] Combobox — query filters items; single closes, multiple toggles and keeps the list open
- [x] Command — query filters items by text
- [x] Date input — year, month, and day; arrows step a segment; no time granularity
- [x] Date picker — button opens a calendar and a pick writes an ISO date
- [x] Dialog — open, Escape, close; no focus trap, inert page, or positioning
- [x] Drawer — same open/close as dialog, `Side` only; no drag
- [x] Field — name, disabled, invalid cascade; `FieldLabel`, `FieldError`
- [x] File input — native file input; no drop zone
- [x] Hover card — hover open; no delay or positioning
- [x] Image cropper — crop box in image pixels, arrow keys, aspect ratio; no pointer drag
- [x] Input — string value, field name and disabled
- [x] Label — `FieldLabel`
- [x] Listbox — single or multiple, arrow keys; no typeahead
- [x] Menu — open, item select closes it; no submenu or typeahead
- [x] Menubar — one menu open, arrows move between menus, Escape closes
- [x] Meter
- [x] Navigation menu — one panel, press and optional hover; no delay
- [x] Number input — step and clamp; no formatting or scrub
- [x] OTP input — one character per slot
- [x] Pagination — page window with gaps; not links
- [x] Password input — show and hide
- [x] Popover — open and Escape; no anchor positioning
- [x] Progress — determinate and indeterminate
- [x] Radio — `RadioGroup` / `Radio`, no roving focus
- [x] Rating — press again clears; no half stars
- [x] Resizable — percent layout, arrow keys on the handle; no pointer drag
- [x] Scroll area — overflow only; no custom scrollbar
- [x] Segmented control — same behavior as `RadioGroup`
- [x] Select — button plus listbox; no typeahead or positioning
- [x] Separator
- [x] Slider — one thumb, keyboard only
- [x] Switch
- [x] Tabs — no right-to-left, no animation
- [x] Timeline — list and item status
- [x] Toast — `Toaster` and `ToastStore`; no timeout or swipe
- [x] Toggle — pressed state
- [x] Toggle group — single or multiple
- [x] Token input — Enter or comma adds, remove deletes
- [x] Toolbar — role and orientation; no roving focus
- [x] Tooltip — hover and focus; no delay or positioning
- [x] Tree — expand and single select; no keyboard or checkbox mode
- [x] Trigger menu — a trigger character opens matches and Enter inserts the item
- [x] Waterfall — spans, selection, expand children, bars from the time range
