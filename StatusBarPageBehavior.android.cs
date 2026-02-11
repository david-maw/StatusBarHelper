#nullable enable

#if ANDROID
namespace DivStart;

public sealed class StatusBarPageBehavior : Behavior<Page>
{
    public static readonly BindableProperty ColorProperty = BindableProperty.Create(
        "StatusBarColor",
        typeof(Color),
        typeof(StatusBarPageBehavior),
        Colors.Transparent);

    public Color Color
    {
        get => (Color)GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }

    public static readonly BindableProperty DarkIconsProperty = BindableProperty.Create(
        nameof(DarkIcons),
        typeof(bool),
        typeof(StatusBarPageBehavior),
        true);

    public bool DarkIcons
    {
        get => (bool)GetValue(DarkIconsProperty);
        set => SetValue(DarkIconsProperty, value);
    }

    public static readonly BindableProperty IsVisibleProperty = BindableProperty.Create(
        nameof(IsVisible),
        typeof(bool),
        typeof(StatusBarPageBehavior),
        false);

    public bool IsVisible
    {
        get => (bool)GetValue(IsVisibleProperty);
        set => SetValue(IsVisibleProperty, value);
    }

    protected override void OnAttachedTo(Page bindable)
    {
        base.OnAttachedTo(bindable);
        bindable.NavigatedTo += OnNavigatedTo;
    }

    protected override void OnDetachingFrom(Page bindable)
    {
        bindable.NavigatedTo -= OnNavigatedTo;
        base.OnDetachingFrom(bindable);
    }

    private void OnNavigatedTo(object? sender, NavigatedToEventArgs e)
    {
        if (!OperatingSystem.IsAndroidVersionAtLeast(33))
            return;

        var activity = Platform.CurrentActivity;
        if (activity is null)
            return;

#if ANDROID
        Platforms.Android.StatusBarHelper.SetStatusBar(activity, Color, darkIcons: DarkIcons, isVisible: IsVisible); 
#endif
    }
}
#endif
