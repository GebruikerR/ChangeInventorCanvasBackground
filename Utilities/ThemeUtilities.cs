using Inventor;
using System;

namespace ChangeBackground.Utilities
{
    public static class ThemeUtilities
    {
        /// <summary>
        /// Switches the current canvas background color scheme from dark to light or vice versa.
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

                // Determine if we're in a light or dark theme
                string targetSchemeName = DetermineTargetTheme(currentSchemeName, schemes);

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

                LoggingUtility.Log("Error: Could not find target theme to switch to");
            }
            catch (Exception ex)
            {
                LoggingUtility.Log($"Error switching theme: {ex.Message}");
            }
        }

        /// <summary>
        /// Determines the target theme based on the current theme.
        /// Maps light themes to a dark theme and vice versa.
        /// </summary>
        private static string DetermineTargetTheme(string currentSchemeName, ColorSchemes availableSchemes)
        {
            // List of known light themes
            string[] lightThemes = { "Light", "High Contrast" };
            
            // List of known dark themes
            string[] darkThemes = { "Dark", "Winter Night", "Forest", "Wonderland", "Deep Blue", "Winter Day", "Millennium" };

            bool isCurrentLight = IsLightTheme(currentSchemeName);

            // Get all available scheme names
            System.Collections.Generic.List<string> availableSchemeNames = new System.Collections.Generic.List<string>();
            for (int i = 1; i <= availableSchemes.Count; i++)
            {
                if (availableSchemes[i] is ColorScheme scheme)
                {
                    availableSchemeNames.Add(scheme.Name);
                }
            }

            // If currently light, find a dark theme
            if (isCurrentLight)
            {
                foreach (string darkTheme in darkThemes)
                {
                    if (availableSchemeNames.Contains(darkTheme))
                    {
                        return darkTheme;
                    }
                }
                // If no preferred dark theme found, use the first non-light theme
                foreach (string name in availableSchemeNames)
                {
                    if (!IsLightTheme(name) && name != currentSchemeName)
                    {
                        return name;
                    }
                }
            }
            else
            {
                // If currently dark, find a light theme
                foreach (string lightTheme in lightThemes)
                {
                    if (availableSchemeNames.Contains(lightTheme))
                    {
                        return lightTheme;
                    }
                }
                // If no preferred light theme found, use the first light theme
                foreach (string name in availableSchemeNames)
                {
                    if (IsLightTheme(name) && name != currentSchemeName)
                    {
                        return name;
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Determines if a theme name represents a light theme.
        /// </summary>
        private static bool IsLightTheme(string themeName)
        {
            string[] lightThemes = { "Light", "High Contrast" };
            foreach (string lightTheme in lightThemes)
            {
                if (themeName.Equals(lightTheme, System.StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }
    }
}