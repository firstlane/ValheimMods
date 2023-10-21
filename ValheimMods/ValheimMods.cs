using BepInEx;
using Jotunn.Entities;
using Jotunn.Managers;
using Jotunn.Utils;

namespace ValheimMods
{
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    [BepInDependency(Jotunn.Main.ModGuid)]
    //[NetworkCompatibility(CompatibilityLevel.EveryoneMustHaveMod, VersionStrictness.Minor)]
    internal class ValheimMods : BaseUnityPlugin
    {
        public const string PluginGUID = "com.jotunn.ValheimMods";
        public const string PluginName = "ValheimMods";
        public const string PluginVersion = "0.0.1";
        
        // Use this class to add your own localization to the game
        // https://valheim-modding.github.io/Jotunn/tutorials/localization.html
        public static CustomLocalization Localization = LocalizationManager.Instance.GetLocalization();

        private void Awake()
        {
            // Jotunn comes with its own Logger class to provide a consistent Log style for all mods using it
            Jotunn.Logger.LogInfo("ValheimMods has landed");

            // To learn more about Jotunn's features, go to
            // https://valheim-modding.github.io/Jotunn/tutorials/overview.html

            MinimapManager.OnVanillaMapAvailable += CreateMapOverlay;
            MinimapManager.OnVanillaMapDataLoaded += CreateMapDrawing;
        }

        // Map overlay showing the zone boundaries
        private void CreateMapOverlay()
        {
            // Get or create a map overlay instance by name
            var zoneOverlay = MinimapManager.Instance.GetMapOverlay("ZoneOverlay");

            // Create a Color array with space for every pixel of the map
            int mapSize = zoneOverlay.TextureSize * zoneOverlay.TextureSize;
            Color[] mainPixels = new Color[mapSize];

            // Iterate over the dimensions of the overlay and set a color for
            // every pixel in our mainPixels array wherever a zone boundary is
            Color color = Color.white;
            int zoneSize = 64;
            int index = 0;
            for (int x = 0; x < zoneOverlay.TextureSize; ++x)
            {
                for (int y = 0; y < zoneOverlay.TextureSize; ++y, ++index)
                {
                    if (x % zoneSize == 0 || y % zoneSize == 0)
                    {
                        mainPixels[index] = color;
                    }
                }
            }

            // Set the pixel array on the overlay texture
            // This is much faster than setting every pixel individually
            zoneOverlay.OverlayTex.SetPixels(mainPixels);

            // Apply the changes to the overlay
            // This also triggers the MinimapManager to display this overlay
            zoneOverlay.OverlayTex.Apply();
        }

        // Draw a square starting at every map pin
        private void CreateMapDrawing()
        {
            // Get or create a map drawing instance by name
            var pinOverlay = MinimapManager.Instance.GetMapDrawing("PinOverlay");

            // Create Color arrays which can be set as a block on the texture
            // Note: "Populate" is an extension method provided by Jötunn
            // filling the new array with the provided value
            int squareSize = 10;
            Color[] colorPixels = new Color[squareSize * squareSize].Populate(Color.blue);
            Color[] filterPixels = new Color[squareSize * squareSize].Populate(MinimapManager.FilterOff);
            Color[] heightPixels = new Color[squareSize * squareSize].Populate(MinimapManager.MeadowHeight);

            // Loop every loaded pin
            foreach (var p in Minimap.instance.m_pins)
            {
                // Translate the world position of the pin to the overlay position
                var pos = MinimapManager.Instance.WorldToOverlayCoords(p.m_pos, pinOverlay.TextureSize);

                // Set a block of pixels on the MainTex to make the map use our color instead of the vanilla one
                pinOverlay.MainTex.SetPixels((int)pos.x, (int)pos.y, squareSize, squareSize, colorPixels);

                // Set a block of pixels on the ForestFilter and FogFilter, removing forest and fog from the map
                pinOverlay.ForestFilter.SetPixels((int)pos.x, (int)pos.y, squareSize, squareSize, filterPixels);
                pinOverlay.FogFilter.SetPixels((int)pos.x, (int)pos.y, squareSize, squareSize, filterPixels);

                // Set a block of pixels on the HeightFilter so our square will always be drawn at meadow height
                pinOverlay.HeightFilter.SetPixels((int)pos.x, (int)pos.y, squareSize, squareSize, heightPixels);
            }

            // Apply the changes to all textures
            // This also triggers the MinimapManager to display this drawing
            pinOverlay.MainTex.Apply();
            pinOverlay.FogFilter.Apply();
            pinOverlay.ForestFilter.Apply();
            pinOverlay.HeightFilter.Apply();
        }
    }
}

