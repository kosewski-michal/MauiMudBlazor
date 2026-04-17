using Android.App;
using Android.Runtime;

namespace MauiMudBlazor.Platforms.Android;

[Application]
// ReSharper disable once UnusedMember.Global
public class MainApplication(IntPtr handle, JniHandleOwnership ownership) : MauiApplication(handle, ownership)
{
    protected override MauiApp CreateMauiApp()
    {
        return MauiProgram.CreateMauiApp();
    }
}
