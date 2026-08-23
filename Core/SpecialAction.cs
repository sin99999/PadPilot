namespace PadPilot.Core;

public enum SpecialAction
{
    MouseLeft,
    MouseRight,
    MouseMiddle,
    MouseWheelUp,
    MouseWheelDown,
    MouseMoveAnalog,
    MouseWheelAnalog
}

public static class SpecialActions
{
    public static IReadOnlyList<SpecialAction> All { get; } =
    [
        SpecialAction.MouseLeft,
        SpecialAction.MouseRight,
        SpecialAction.MouseMiddle,
        SpecialAction.MouseWheelUp,
        SpecialAction.MouseWheelDown,
        SpecialAction.MouseMoveAnalog,
        SpecialAction.MouseWheelAnalog
    ];

    public static string ToToken(SpecialAction action)
        => action switch
        {
            SpecialAction.MouseLeft => "MouseLeft",
            SpecialAction.MouseRight => "MouseRight",
            SpecialAction.MouseMiddle => "MouseMiddle",
            SpecialAction.MouseWheelUp => "MouseWheelUp",
            SpecialAction.MouseWheelDown => "MouseWheelDown",
            SpecialAction.MouseMoveAnalog => "MouseMoveAnalog",
            SpecialAction.MouseWheelAnalog => "MouseWheelAnalog",
            _ => action.ToString()
        };

    public static string ToFieldText(SpecialAction action)
        => ToFieldText(action, UiLanguage.Japanese);

    public static string ToFieldText(SpecialAction action, UiLanguage language)
        => language == UiLanguage.English
            ? action switch
            {
                SpecialAction.MouseLeft => "Mouse left",
                SpecialAction.MouseRight => "Mouse right",
                SpecialAction.MouseMiddle => "Mouse middle",
                SpecialAction.MouseWheelUp => "Wheel up",
                SpecialAction.MouseWheelDown => "Wheel down",
                SpecialAction.MouseMoveAnalog => "Cursor",
                SpecialAction.MouseWheelAnalog => "Wheel",
                _ => ToDisplay(action, language)
            }
            : action switch
            {
                SpecialAction.MouseLeft => "マウス左",
                SpecialAction.MouseRight => "マウス右",
                SpecialAction.MouseMiddle => "マウス中",
                SpecialAction.MouseWheelUp => "ホイール上",
                SpecialAction.MouseWheelDown => "ホイール下",
                SpecialAction.MouseMoveAnalog => "カーソル",
                SpecialAction.MouseWheelAnalog => "ホイール",
                _ => ToDisplay(action, language)
            };

    public static string ToDisplay(SpecialAction action)
        => ToDisplay(action, UiLanguage.Japanese);

    public static string ToDisplay(SpecialAction action, UiLanguage language)
        => language == UiLanguage.English
            ? action switch
            {
                SpecialAction.MouseLeft => "Left mouse button",
                SpecialAction.MouseRight => "Right mouse button",
                SpecialAction.MouseMiddle => "Middle mouse button",
                SpecialAction.MouseWheelUp => "Mouse wheel up",
                SpecialAction.MouseWheelDown => "Mouse wheel down",
                SpecialAction.MouseMoveAnalog => "Mouse cursor (analog)",
                SpecialAction.MouseWheelAnalog => "Mouse wheel (analog)",
                _ => ToToken(action)
            }
            : action switch
            {
                SpecialAction.MouseLeft => "マウス左ボタン",
                SpecialAction.MouseRight => "マウス右ボタン",
                SpecialAction.MouseMiddle => "マウス中ボタン",
                SpecialAction.MouseWheelUp => "マウスホイール上",
                SpecialAction.MouseWheelDown => "マウスホイール下",
                SpecialAction.MouseMoveAnalog => "マウスカーソル（アナログ）",
                SpecialAction.MouseWheelAnalog => "マウスホイール（アナログ）",
                _ => ToToken(action)
            };

    public static bool TryParse(string? text, out SpecialAction action)
    {
        action = default;
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        string key = text.Trim();
        foreach (SpecialAction item in All)
        {
            if (key.Equals(ToToken(item), StringComparison.OrdinalIgnoreCase)
                || key.Equals(ToFieldText(item, UiLanguage.Japanese), StringComparison.Ordinal)
                || key.Equals(ToFieldText(item, UiLanguage.English), StringComparison.Ordinal)
                || key.Equals(ToDisplay(item, UiLanguage.Japanese), StringComparison.Ordinal)
                || key.Equals(ToDisplay(item, UiLanguage.English), StringComparison.Ordinal))
            {
                action = item;
                return true;
            }
        }

        return false;
    }
}
