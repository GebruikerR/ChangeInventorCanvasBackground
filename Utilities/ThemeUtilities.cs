//using Wpf.Ui.Appearance;
//using System.Windows;
//using Wpf.Ui;
//using System.Windows.Media;

//namespace ChangeBackground.Utilities;

//public static class ThemeUtilities
//{
//    public static void ApplyTheme(this FrameworkElement frameworkElement)
//    {
//        ApplicationThemeManager.Apply(frameworkElement);

//        void themeChanged(ApplicationTheme currentApplicationTheme, Color currentSystemAccent)
//        {
//            ApplicationThemeManager.Apply(frameworkElement);
//            if (frameworkElement is Window window)
//            {
//                if (window != UiApplication.Current.MainWindow)
//                {
//                    WindowBackgroundManager.UpdateBackground(
//                        window,
//                        currentApplicationTheme, // Use the parameter from the event
//                        Wpf.Ui.Controls.WindowBackdropType.None
//                    );
//                }
//            }
//        }

//        if (frameworkElement.IsLoaded)
//        {
//            ApplicationThemeManager.Changed += themeChanged;
//        }

//        frameworkElement.Loaded += (s, e) =>
//        {
//            ApplicationThemeManager.Changed += themeChanged;
//        };
//        frameworkElement.Unloaded += (s, e) =>
//        {
//            ApplicationThemeManager.Changed -= themeChanged;
//        };
//    }

//    public static void ChangeTheme()
//    {
//        ApplicationTheme applicationTheme =
//            ApplicationThemeManager.GetAppTheme() == ApplicationTheme.Light
//                ? ApplicationTheme.Dark
//                : ApplicationTheme.Light;

//        ApplicationThemeManager.Apply(applicationTheme, updateAccent: false);
//    }
//}