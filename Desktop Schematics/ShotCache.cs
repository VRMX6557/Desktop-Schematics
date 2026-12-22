using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Media.Imaging;

namespace MonitorPresets
{
    // One shared cache of decoded full-screen shots. Keeping at most two
    // BitmapImage objects avoids holding a separate ~37 MB frame per tab.
    public static class ShotCache
    {
        private const int Capacity = 2;
        private static readonly object Sync = new object();
        private static readonly LinkedList<string> Order = new LinkedList<string>();
        private static readonly Dictionary<string, BitmapImage> Items =
            new Dictionary<string, BitmapImage>(StringComparer.OrdinalIgnoreCase);
        private static readonly ConditionalWeakTable<BitmapImage, string> Paths =
            new ConditionalWeakTable<BitmapImage, string>();

        public static int Count
        {
            get { lock (Sync) { return Items.Count; } }
        }

        public static BitmapImage Get(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;

            lock (Sync)
            {
                BitmapImage cached;
                if (Items.TryGetValue(path, out cached))
                {
                    Order.Remove(path);
                    Order.AddFirst(path);
                    return cached;
                }
            }

            if (!File.Exists(path))
            {
                Log.Write("shot cache: missing file " + path);
                return null;
            }

            BitmapImage image = null;
            try
            {
                using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    image = new BitmapImage();
                    image.BeginInit();
                    image.CacheOption = BitmapCacheOption.OnLoad;
                    image.StreamSource = stream;
                    image.EndInit();
                }
                image.Freeze();
            }
            catch (Exception ex)
            {
                Log.Write("shot cache load: " + ex.Message);
                return null;
            }

            lock (Sync)
            {
                Items[path] = image;
                Order.Remove(path);
                Order.AddFirst(path);
                Paths.Remove(image);
                Paths.Add(image, path);

                while (Order.Count > Capacity)
                {
                    string oldest = Order.Last.Value;
                    Order.RemoveLast();
                    BitmapImage dropped;
                    if (Items.TryGetValue(oldest, out dropped))
                    {
                        Items.Remove(oldest);
                        Paths.Remove(dropped);
                    }
                }

                Log.Write("shot cache: " + path + " count=" + Items.Count);
            }

            return image;
        }

        public static void Release(string path)
        {
            if (string.IsNullOrEmpty(path)) return;
            lock (Sync)
            {
                BitmapImage image;
                if (Items.TryGetValue(path, out image))
                {
                    Items.Remove(path);
                    Paths.Remove(image);
                }
                Order.Remove(path);
                Log.Write("shot cache release: " + path + " count=" + Items.Count);
            }
        }

        public static string PathOf(BitmapImage image)
        {
            if (image == null) return null;
            lock (Sync)
            {
                string path;
                return Paths.TryGetValue(image, out path) ? path : null;
            }
        }
    }
}
