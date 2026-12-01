using MudBlazor;

namespace CrossLedgerFrontend.Layout;

/// <summary>Shared between MainLayout (the authenticated app shell) and AuthLayout (the
/// pre-login split-screen pages) - both need the exact same brand palette/typography, and
/// a page using one layout never renders the other, so this can't just live as a private
/// field on either.</summary>
public static class CrossLedgerTheme
{
    public static readonly MudTheme Default = new()
    {
        PaletteLight = new PaletteLight
        {
            Primary = "#10B981",
            Secondary = "#22D3EE",
            Tertiary = "#0E7490",
            Background = "#F4F7F6",
            Surface = "#FFFFFF",
            AppbarBackground = "#FFFFFF",
            AppbarText = "#0F172A",
            DrawerBackground = "#FFFFFF",
            DrawerText = "#475569",
            DrawerIcon = "#64748B",
            TextPrimary = "#0F172A",
            TextSecondary = "#64748B",
            LinesDefault = "rgba(15,23,42,0.08)",
            TableLines = "rgba(15,23,42,0.08)",
            ActionDefault = "#64748B",
        },
        PaletteDark = new PaletteDark
        {
            Primary = "#34D399",
            Secondary = "#22D3EE",
            Tertiary = "#5EEAD4",
            Background = "#0B1220",
            Surface = "#111B2E",
            AppbarBackground = "#0F172A",
            AppbarText = "#F8FAFC",
            DrawerBackground = "#0F172A",
            DrawerText = "#CBD5E1",
            DrawerIcon = "#94A3B8",
            TextPrimary = "#F1F5F9",
            TextSecondary = "#94A3B8",
            LinesDefault = "rgba(255,255,255,0.08)",
            TableLines = "rgba(255,255,255,0.08)",
            ActionDefault = "#94A3B8",
        },
        Typography = new Typography
        {
            Default = new Default { FontFamily = ["Inter", "Helvetica", "Arial", "sans-serif"] },
        },
        LayoutProperties = new LayoutProperties
        {
            DefaultBorderRadius = "14px",
            DrawerWidthLeft = "272px",
        },
    };
}
