namespace DivStart;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
	}
	private async void OnGo(object sender, EventArgs e)
	{
		await GoToAsync(@"//InitializationPage");
	}

}