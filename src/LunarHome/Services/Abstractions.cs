namespace LunarHome.Services;

/// <summary>Asks the platform to redraw the home-screen widget(s). Android implementation lives in Platforms/Android.</summary>
public interface IWidgetUpdater
{
    void RequestUpdate();
}

/// <summary>Routes external launch requests (e.g. a widget tap) to the right screen.</summary>
public interface IAppLaunchRouter
{
    /// <summary>Called by the platform when the app is launched/resumed with a target date.</summary>
    void OnDateRequested(DateOnly date);

    /// <summary>Called once the Shell is ready, to deliver a request that arrived during a cold start.</summary>
    Task AttachAsync();
}

public interface IAppNavigator
{
    Task GoToDayDetailAsync(DateOnly date);
    Task GoBackAsync();
}
