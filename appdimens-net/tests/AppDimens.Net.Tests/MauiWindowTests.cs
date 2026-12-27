using System.Reflection;
using AppDimens.Net.Maui.Platform;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Graphics;
using Xunit;

namespace AppDimens.Net.Tests;

/// <summary>A MAUI window that goes from the main monitor (density 1) to another one (density 2).</summary>
public class MauiWindowTests
{
    private sealed class MainDisplay : IDeviceDisplay
    {
        public bool KeepScreenOn { get; set; }
        public DisplayInfo MainDisplayInfo => new(1920, 1080, 1, DisplayOrientation.Landscape, DisplayRotation.Rotation0);
        public event EventHandler<DisplayInfoChangedEventArgs>? MainDisplayInfoChanged { add { } remove { } }
    }

    /// <summary>What the platform does for a window on the screen.</summary>
    private sealed class PlatformWindow : IElementHandler
    {
        public float Density = 1;
        public object? PlatformView => this;
        public IElement? VirtualView { get; private set; }
        public IMauiContext? MauiContext => null;
        public void SetMauiContext(IMauiContext mauiContext) { }
        public void SetVirtualView(IElement view) => VirtualView = view;
        public void UpdateValue(string property) { }
        public void DisconnectHandler() => VirtualView = null;

        public void Invoke(string command, object? args)
        {
            if (command == nameof(IWindow.RequestDisplayDensity) && args is DisplayDensityRequest request) request.SetResult(Density);
        }

        public void Move(Window window, float density)
        {
            Density = density;
            ((IWindow)window).DisplayDensityChanged(density);
        }
    }

    [Fact]
    public void Scope_follows_the_size_and_the_monitor_of_its_window()
    {
        typeof(DeviceDisplay).GetMethod("SetCurrent", BindingFlags.Static | BindingFlags.NonPublic)!.Invoke(null, [new MainDisplay()]);
        var window = new Window();
        using var scope = new WindowDimensScope(window);
        Assert.Equal((1920, 1), (scope.Configuration.ScreenWidthDp, scope.Density)); // not on the screen yet: the main display

        var platform = new PlatformWindow { Density = 1.5f };
        ((IWindow)window).FrameChanged(new Rect(0, 0, 600, 900));
        window.Handler = platform;
        Assert.Equal((600, 900, 240), (scope.Configuration.ScreenWidthDp, scope.Configuration.ScreenHeightDp, scope.Configuration.DensityDpi));

        var changes = 0;
        using var _ = scope.RegisterConfigurationListener(() => changes++);
        platform.Move(window, 2);
        Assert.Equal((2f, 320, 1), (scope.Density, scope.Configuration.DensityDpi, changes));
        ((IWindow)window).FrameChanged(new Rect(0, 0, 1200, 900));
        Assert.Equal((1200, 320, 2), (scope.Configuration.ScreenWidthDp, scope.Configuration.DensityDpi, changes));

        scope.Dispose();
        platform.Move(window, 3);
        Assert.Equal(2, changes);
    }
}
