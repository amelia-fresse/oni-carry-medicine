using System.IO;
using UnityEngine;

namespace PersonalMedkit
{
    /// <summary>Icons embedded in the DLL (assets/*.png), loaded on first use.</summary>
    public static class MedkitSprites
    {
        private static Sprite badge, restock;
        private static bool loaded;

        /// <summary>Small medkit bag drawn over the medicine portraits of the Kit columns.</summary>
        public static Sprite Badge
        {
            get
            {
                Load();
                return badge;
            }
        }

        /// <summary>Header icon of the "restock only during Downtime" column.</summary>
        public static Sprite Restock
        {
            get
            {
                Load();
                return restock;
            }
        }

        private static void Load()
        {
            if (loaded)
                return;
            loaded = true;
            badge = FromResource("medkit_badge.png");
            restock = FromResource("medkit_restock.png");
        }

        private static Sprite FromResource(string file)
        {
            try
            {
                using (var stream = typeof(MedkitSprites).Assembly.GetManifestResourceStream("PersonalMedkit." + file))
                {
                    if (stream == null)
                    {
                        Log.Warn("Missing embedded icon " + file);
                        return null;
                    }
                    var bytes = new byte[stream.Length];
                    int read = 0;
                    while (read < bytes.Length)
                    {
                        int n = stream.Read(bytes, read, bytes.Length - read);
                        if (n <= 0)
                            break;
                        read += n;
                    }
                    var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
                    if (!texture.LoadImage(bytes))
                        return null;
                    var sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
                    sprite.name = "PersonalMedkit_" + Path.GetFileNameWithoutExtension(file);
                    return sprite;
                }
            }
            catch (System.Exception e)
            {
                Log.Warn("Could not load icon " + file + ": " + e.Message);
                return null;
            }
        }
    }
}
