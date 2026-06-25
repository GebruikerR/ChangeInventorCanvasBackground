using Inventor;
using System;

namespace ChangeBackground.Utilities
{
    public static class ThemeUtilities
    {
        private const string LightThemeName = "Light";
        private const string DarkThemeName = "Dark";

        /// <summary>
        /// Switches the current canvas background color scheme from dark to light or vice versa.
        /// Always switches between "Light" and "Dark" themes only.
        /// </summary>
        public static void SwitchTheme(Inventor.Application invApplication)
        {
            try
            {
                if (invApplication == null)
                {
                    LoggingUtility.Log("Error: Inventor Application is null");
                    return;
                }

                var schemes = invApplication.ColorSchemes as ColorSchemes;
                if (schemes == null || schemes.Count == 0)
                {
                    LoggingUtility.Log("Error: No color schemes available");
                    return;
                }

                ColorScheme activeScheme = invApplication.ActiveColorScheme as ColorScheme;
                if (activeScheme == null)
                {
                    LoggingUtility.Log("Error: Could not determine active color scheme");
                    return;
                }

                string currentSchemeName = activeScheme.Name;
                LoggingUtility.Log($"Current theme: {currentSchemeName}");

                // Determine target theme
                string targetSchemeName = DetermineTargetTheme(currentSchemeName);

                if (targetSchemeName != null)
                {
                    // Find and activate the target scheme
                    for (int i = 1; i <= schemes.Count; i++)
                    {
                        if (schemes[i] is ColorScheme scheme && scheme.Name == targetSchemeName)
                        {
                            scheme.Activate();
                            LoggingUtility.Log($"Theme switched to: {targetSchemeName}");
                            return;
                        }
                    }
                }

                LoggingUtility.Log($"Error: Could not find '{targetSchemeName}' theme to switch to");
            }
            catch (Exception ex)
            {
                LoggingUtility.Log($"Error switching theme: {ex.Message}");
            }
        }

        /// <summary>
        /// Determines the target theme based on the current theme.
        /// If current is "Light", switch to "Dark". If current is anything else, switch to "Light".
        /// </summary>
        private static string DetermineTargetTheme(string currentSchemeName)
        {
            if (currentSchemeName.Equals(LightThemeName, System.StringComparison.OrdinalIgnoreCase))
            {
                return DarkThemeName;
            }
            else
            {
                return LightThemeName;
            }
        }
    }
}
