#nullable enable

using Android.App;
using Android.Views;
using Android.Widget;
using AndroidX.Core.View;
using Microsoft.Maui.Controls.Compatibility.Platform.Android;
using AndroidWindow = Android.Views.Window;
using Color = Microsoft.Maui.Graphics.Color;
using View = Android.Views.View;

namespace DivStart.Platforms.Android;

public static class StatusBarHelper
{
    private const int OverlayTagKey = 0x44564231; // 'DVB1'

    private class StatusBarInsetsListener(Activity activity, Color color) : Java.Lang.Object, View.IOnApplyWindowInsetsListener
    {
        public WindowInsets OnApplyWindowInsets(View v, WindowInsets insets)
        {
            var status = insets.GetInsets(WindowInsets.Type.StatusBars());
            var height = status.Top;

            if (v is ViewGroup group)
            {
                if (group.FindViewWithTag(OverlayTagKey) is not View overlay)
                {
                    overlay = new View(activity)
                    {
                        LayoutParameters = new FrameLayout.LayoutParams(
                            ViewGroup.LayoutParams.MatchParent,
                            height)
                    };
                    overlay.SetTag(OverlayTagKey, overlay);
                    group.AddView(overlay);
                }

                overlay.LayoutParameters = new FrameLayout.LayoutParams(
                    ViewGroup.LayoutParams.MatchParent,
                    height);
                overlay.SetBackgroundColor(color.ToAndroid());
            }

            return insets;
        }
    }

    public static void SetStatusBar(Activity activity, Color color, bool darkIcons, bool isVisible = true)
    {
        SetStatusBarVisible(activity, isVisible);
        if (!isVisible)
            return;

        SetStatusBarColor(activity, color);
        SetLightStatusBar(activity, darkIcons);
    }

    public static void SetStatusBarColor(Activity activity, Color color)
    {
        var window = activity.Window;
        var decor = window!.DecorView;

        if (OperatingSystem.IsAndroidVersionAtLeast(35))
            decor.SetOnApplyWindowInsetsListener(new StatusBarInsetsListener(activity, color));
        else
            window.SetStatusBarColor(color.ToAndroid());
    }
    public static void SetLightStatusBar(Activity activity, bool light)
    {
        var window = activity.Window;

        var controller = WindowCompat.GetInsetsController(window, window?.DecorView);

        if (controller is null)
            return;

        controller.AppearanceLightStatusBars = light;
    }

    public static void SetStatusBarVisible(Activity activity, bool visible)
    {
        if (activity.Window is null)
            return;
        AndroidWindow window = activity.Window;
        var controller = WindowCompat.GetInsetsController(window, window?.DecorView);
        if (controller is null)
            return;

        WindowCompat.SetDecorFitsSystemWindows(window, visible);

        if (visible)
            window!.ClearFlags(WindowManagerFlags.Fullscreen);
        else
            window!.AddFlags(WindowManagerFlags.Fullscreen);

        if (!visible)
            controller.SystemBarsBehavior = WindowInsetsControllerCompat.BehaviorShowTransientBarsBySwipe;

        if (visible)
            controller.Show(WindowInsetsCompat.Type.StatusBars());
        else
            controller.Hide(WindowInsetsCompat.Type.StatusBars());

        if (window.DecorView is not null)
            window.DecorView.Post(() => ViewCompat.RequestApplyInsets(window.DecorView));
    }


}
