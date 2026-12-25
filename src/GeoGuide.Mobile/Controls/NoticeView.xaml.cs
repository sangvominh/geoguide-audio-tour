namespace GeoGuide.Mobile.Controls;

/// <summary>A strip that tells the visitor about a problem, with a button that helps to fix it.</summary>
public partial class NoticeView : ContentView
{
    public NoticeView()
    {
        InitializeComponent();
    }

    public event EventHandler? ActionClicked;

    public string Icon
    {
        get => IconLabel.Text;
        set => IconLabel.Text = value;
    }

    /// <summary>Shows the message, or hides the strip when there is none. Without an action there is no button.</summary>
    public void Show(string? message, string? action = null)
    {
        IsVisible = message is not null;
        MessageLabel.Text = message;
        ActionButton.IsVisible = action is not null;
        ActionButton.Text = action;
    }

    private void OnActionClicked(object? sender, EventArgs e) => ActionClicked?.Invoke(this, e);
}
