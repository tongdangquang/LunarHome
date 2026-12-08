using LunarHome.Services;
using LunarHome.Views;

namespace LunarHome;

public partial class AppShell : Shell
{
    public const string DayDetailRoute = "daydetail";

    public AppShell(IAppLaunchRouter router)
    {
        InitializeComponent();
        Routing.RegisterRoute(DayDetailRoute, typeof(DayDetailPage));
        // A widget tap that cold-started the app is delivered once the shell exists.
        Loaded += async (_, _) => await router.AttachAsync();
    }
}
