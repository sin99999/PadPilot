namespace PadPilot.Core;

public sealed class UiStrings
{
    public static UiStrings For(UiLanguage language)
        => language == UiLanguage.English ? English : Japanese;

    public static UiStrings Japanese { get; } = new()
    {
        Start = "始動",
        Stop = "停止",
        Language = "言語",
        StatusLabel = "状態：",
        StatusStopped = "停止中",
        StatusRunning = "稼働中",
        StatusNoPad = "コントローラーがつながっていません",
        HintIdle = "コントローラーの入力欄をクリックして、キーを割り当てます。空にするときは右クリックです。",
        HintListening = "キーを押すか、下の特殊な割り当てを選んでください。空にするときは右クリックです。",
        SpecialCaption = "特殊な割り当て：",
        LeftStick = "左スティック",
        RightStick = "右スティック",
        DPad = "十字キー",
        Buttons = "ボタン",
        Press = "押し",
        PadDpad = "十字",
        Home = "中央",
        AssignHome = "割り当て 中央",
        AssignA = "割り当て A",
        AlreadyRunning = "PadPilot はすでに起動しています。"
    };

    public static UiStrings English { get; } = new()
    {
        Start = "Start",
        Stop = "Stop",
        Language = "Language",
        StatusLabel = "Status:",
        StatusStopped = "Stopped",
        StatusRunning = "Running",
        StatusNoPad = "Controller is not connected",
        HintIdle = "Click a controller field to assign a key. Right-click to clear.",
        HintListening = "Press a key, or choose a special assignment below. Right-click to clear.",
        SpecialCaption = "Special assignment:",
        LeftStick = "Left stick",
        RightStick = "Right stick",
        DPad = "D-pad",
        Buttons = "Buttons",
        Press = "Press",
        PadDpad = "D-pad",
        Home = "Center",
        AssignHome = "Assign Center",
        AssignA = "Assign A",
        AlreadyRunning = "PadPilot is already running."
    };

    public string Start { get; private init; } = "";
    public string Stop { get; private init; } = "";
    public string Language { get; private init; } = "";
    public string StatusLabel { get; private init; } = "";
    public string StatusStopped { get; private init; } = "";
    public string StatusRunning { get; private init; } = "";
    public string StatusNoPad { get; private init; } = "";
    public string HintIdle { get; private init; } = "";
    public string HintListening { get; private init; } = "";
    public string SpecialCaption { get; private init; } = "";
    public string LeftStick { get; private init; } = "";
    public string RightStick { get; private init; } = "";
    public string DPad { get; private init; } = "";
    public string Buttons { get; private init; } = "";
    public string Press { get; private init; } = "";
    public string PadDpad { get; private init; } = "";
    public string Home { get; private init; } = "";
    public string AssignHome { get; private init; } = "";
    public string AssignA { get; private init; } = "";
    public string AlreadyRunning { get; private init; } = "";
}
