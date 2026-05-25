using Microsoft.Maui.Graphics;

namespace ReStartApp;

public class DashboardCard
{
    public string Title { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public Color AccentColor { get; set; } = Colors.Black;
    public Color IconBackgroundColor { get; set; } = Colors.White;
}