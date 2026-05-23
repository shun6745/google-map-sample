namespace DotNetStarterProject.Models;

public sealed class HomeIndexViewModel
{
    public IReadOnlyList<SampleItem> SampleItems { get; init; } = [];

    public string GoogleMapsApiKey { get; init; } = string.Empty;
}
