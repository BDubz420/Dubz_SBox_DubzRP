using Sandbox;
using Sandbox.UI;
using System.Linq;
using NewRP.Modules.Chat;
using NewRP.Modules.Player;

namespace NewRP.UI;

public sealed class ChatPanel : Panel
{
    private Panel _messageList;
    private TextEntry _input;
    private bool _isOpen;
    private float _lastActivityTime;
    private const float FadeDelay = 8f;

    public ChatPanel()
    {
        StyleSheet.Load( "/ui/chat/chat.scss" );
        AddClass( "chat-panel" );

        _messageList = AddChild<Panel>( "message-list" );

        var inputRow = AddChild<Panel>( "input-row" );
        _input = inputRow.AddChild<TextEntry>( "input" );
        _input.Placeholder = "Type a message...";

        _input.AddEventListener( "onsubmit", () => Submit() );

        ChatManager.OnMessageReceived += OnMessage;
        _lastActivityTime = Time.Now;

        SetOpen( false );
    }

    public void Toggle()
    {
        SetOpen( !_isOpen );
    }

    public void SetOpen( bool open )
    {
        _isOpen = open;
        SetClass( "open", _isOpen );

        if ( _isOpen )
        {
            _input.Focus();
            _lastActivityTime = Time.Now;
        }
        else
        {
            _input.Text = "";
        }
    }

    public bool IsOpen => _isOpen;

    private void Submit()
    {
        var text = _input.Text?.Trim();
        _input.Text = "";

        if ( string.IsNullOrEmpty( text ) )
        {
            SetOpen( false );
            return;
        }

        var player = Scene.GetAllComponents<PlayerComponent>()
            .FirstOrDefault( p => p.GameObject.Network.Owner == Connection.Local );

        ChatManager.SendMessage( player, text );
        _lastActivityTime = Time.Now;
    }

    private void OnMessage( ChatMessage message )
    {
        var row = _messageList.AddChild<Panel>( "message" );

        if ( message.IsSystem )
        {
            row.AddClass( "system" );
            var text = row.AddChild<Label>( "text" );
            text.Text = message.Text;
            text.Style.FontColor = Color.Parse( message.ColorHex );
        }
        else
        {
            var sender = row.AddChild<Label>( "sender" );
            sender.Text = message.SenderName + ":";
            sender.Style.FontColor = Color.Parse( message.ColorHex );

            var text = row.AddChild<Label>( "text" );
            text.Text = message.Text;
        }

        _lastActivityTime = Time.Now;

        while ( _messageList.ChildrenCount > 100 )
        {
            var first = _messageList.Children.FirstOrDefault();
            first?.Delete();
        }
    }

    public override void Tick()
    {
        base.Tick();

        if ( !_isOpen )
        {
            bool faded = Time.Now - _lastActivityTime > FadeDelay;
            SetClass( "faded", faded );
        }
        else
        {
            SetClass( "faded", false );
        }
    }

    public override void OnDeleted()
    {
        ChatManager.OnMessageReceived -= OnMessage;
        base.OnDeleted();
    }
}
