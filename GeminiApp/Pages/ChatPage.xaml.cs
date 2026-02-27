using GeminiApp.PageModels;

namespace GeminiApp.Pages;

public partial class ChatPage : ContentPage
{
    public ChatPage(ChatViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    private async void OnSettingsClicked(object sender, EventArgs e)
        => await Shell.Current.GoToAsync("settings");
}