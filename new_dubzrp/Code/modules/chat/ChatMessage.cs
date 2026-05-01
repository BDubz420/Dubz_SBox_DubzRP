namespace NewRP.Modules.Chat;

public sealed class ChatMessage
{
    public string SenderName { get; }
    public string Text { get; }
    public string ColorHex { get; }
    public float Timestamp { get; }
    public bool IsSystem { get; }

    public ChatMessage( string senderName, string text, string colorHex = "#FFFFFF", bool isSystem = false )
    {
        SenderName = senderName;
        Text = text;
        ColorHex = colorHex;
        Timestamp = Sandbox.Time.Now;
        IsSystem = isSystem;
    }
}
