using HaberturkAnakumandaTicker.Models;
using DrawingColor = System.Drawing.Color;

namespace HaberturkAnakumandaTicker.UI
{
    internal static class WidgetStatusStyle
    {
        internal static string Text(WidgetStatus state)
        {
            switch (state)
            {
                case WidgetStatus.Closed:
                case WidgetStatus.Inactive: return "KAPALI";
                case WidgetStatus.Active: return "AÇIK";
                case WidgetStatus.OnAir: return "YAYINDA";
                case WidgetStatus.Entering: return "GİRİYOR";
                case WidgetStatus.Leaving: return "ÇIKIYOR";
                case WidgetStatus.Moving: return "GEÇİŞTE";
                case WidgetStatus.Offline: return "BAĞLANTI YOK";
                case WidgetStatus.Error: return "OKUNAMADI";
                case WidgetStatus.PreviewIn: return "PROVA • VER";
                case WidgetStatus.PreviewOut: return "PROVA • AL";
                case WidgetStatus.Preview: return "PROVA";
                case WidgetStatus.Untracked: return "TAKİP YOK";
                default: return "BİLİNMİYOR";
            }
        }

        internal static DrawingColor Color(WidgetStatus state)
        {
            switch (state)
            {
                case WidgetStatus.OnAir: return DrawingColor.FromArgb(179,34,57);
                case WidgetStatus.Active: return DrawingColor.FromArgb(12,101,78);
                case WidgetStatus.PreviewIn:
                case WidgetStatus.PreviewOut:
                case WidgetStatus.Preview: return DrawingColor.FromArgb(31,85,151);
                case WidgetStatus.Entering:
                case WidgetStatus.Leaving:
                case WidgetStatus.Moving: return DrawingColor.FromArgb(139,80,8);
                case WidgetStatus.Error: return DrawingColor.FromArgb(143,56,24);
                default: return DrawingColor.FromArgb(70,89,109);
            }
        }
    }
}
