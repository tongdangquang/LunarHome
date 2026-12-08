namespace LunarHome.Services;

public sealed class ShellNavigator : IAppNavigator, IAppLaunchRouter
{
    private DateOnly? _pending;
    private bool _attached;

    public Task GoToDayDetailAsync(DateOnly date)
        => Shell.Current.GoToAsync($"{AppShell.DayDetailRoute}?date={date:yyyy-MM-dd}");

    public Task GoBackAsync() => Shell.Current.GoToAsync("..");

    public void OnDateRequested(DateOnly date)
    {
        _pending = date;
        if (_attached) MainThread.BeginInvokeOnMainThread(async () => await DeliverAsync());
    }

    public async Task AttachAsync()
    {
        _attached = true;
        await DeliverAsync();
    }

    private async Task DeliverAsync()
    {
        if (_pending is not { } date || Shell.Current is null) return;
        _pending = null;
        // Go to the calendar root first so the detail page always has a sane back stack.
        await Shell.Current.GoToAsync("//calendar");
        await GoToDayDetailAsync(date);
    }
}
