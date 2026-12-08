using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LunarHome.Core.Enums;
using LunarHome.Core.Interfaces;

namespace LunarHome.ViewModels;

public sealed record UpcomingPhase(string Name, string When, double Elongation);

public sealed partial class MoonViewModel : ObservableObject
{
    private readonly IMoonPhaseService _moon;
    private readonly TimeProvider _clock;

    public MoonViewModel(IMoonPhaseService moon, TimeProvider clock)
    {
        _moon = moon;
        _clock = clock;
        Refresh();
    }

    [ObservableProperty] private double _elongation;
    [ObservableProperty] private string _phaseName = "";
    [ObservableProperty] private string _illuminationText = "";
    [ObservableProperty] private string _ageText = "";
    [ObservableProperty] private ObservableCollection<UpcomingPhase> _upcoming = new();

    [RelayCommand]
    public void Refresh()
    {
        var now = _clock.GetLocalNow();
        var info = _moon.GetPhaseAt(now);
        Elongation = info.ElongationDegrees;
        PhaseName = info.Name;
        IlluminationText = $"{info.Illumination:P0} được chiếu sáng";
        // Mean synodic month 29.53 days ↔ 360° of elongation (approximation for display only).
        AgeText = $"Tuổi trăng ≈ {info.ElongationDegrees / 360.0 * 29.530588853:0.0} ngày";

        var list = new List<UpcomingPhase>();
        var t = now;
        for (int i = 0; i < 4; i++)
        {
            var (kind, time) = _moon.GetNextPrincipalPhase(t);
            list.Add(new UpcomingPhase(Name(kind), $"{time:dd/MM/yyyy HH:mm}", Angle(kind)));
            t = time.AddHours(1);
        }
        Upcoming = new ObservableCollection<UpcomingPhase>(list);
    }

    private static string Name(MoonPhaseKind k) => k switch
    {
        MoonPhaseKind.NewMoon => "Trăng mới (Sóc)",
        MoonPhaseKind.FirstQuarter => "Bán nguyệt đầu tháng",
        MoonPhaseKind.FullMoon => "Trăng tròn (Vọng)",
        _ => "Bán nguyệt cuối tháng",
    };

    private static double Angle(MoonPhaseKind k) => k switch
    {
        MoonPhaseKind.NewMoon => 0,
        MoonPhaseKind.FirstQuarter => 90,
        MoonPhaseKind.FullMoon => 180,
        _ => 270,
    };
}

