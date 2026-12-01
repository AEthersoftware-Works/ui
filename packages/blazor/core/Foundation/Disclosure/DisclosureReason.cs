namespace UiSdk.Core.Foundation.Disclosure;

public enum CollapsibleOpenChangeReason
{
    TriggerPress,
    FindInPage,
    Imperative,
}

public enum AccordionValueChangeReason
{
    TriggerPress,
    FindInPage,
    Imperative,
}

public enum TabsValueChangeReason
{
    ItemPress,
    ListNavigation,
    FindInPage,
    ItemRemoved,
    Imperative,
}

public enum TabsActivation
{
    Automatic,
    Manual,
}

public enum TabsOrientation
{
    Horizontal,
    Vertical,
}
