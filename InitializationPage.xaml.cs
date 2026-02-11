namespace DivStart;

public partial class InitializationPage : ContentPage
{
	public InitializationPage()
	{
		InitializeComponent();
	}

    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        InfoBox.Text = "";
        await Task.Delay(1000);
        for (int i = 0; i < 10; i++)
        {
            InfoBox.Text += Environment.NewLine + $"Line {i}";
            await Task.Delay(500);
        }
        await Shell.Current.GoToAsync(@"//Page1");
    }
}