namespace bienbadong.Helpers
{
    public static class UnsplashHelper
    {
        private static readonly Dictionary<string, string> BeachImages = new()
        {
            { "hero",     "photo-1507525428034-b723cf961d3e" },
            { "sunrise",  "photo-1519046904884-53103b34b206" },
            { "seafood",  "photo-1476673160081-cf065607f449" },
            { "fishing",  "photo-1559827260-dc66d52bef19" },
            { "beach2",   "photo-1506905925346-21bda4d32df4" },
            { "diving",   "photo-1530053969600-caed2596d242" },
            { "waves",    "photo-1500375592092-40eb2168fd21" },
            { "palmtree", "photo-1473116763249-2faaef81ccda" }
        };

        public static string Get(string key, int width = 1920)
        {
            if (!BeachImages.TryGetValue(key, out var id))
                id = "photo-1507525428034-b723cf961d3e";

            return $"https://images.unsplash.com/{id}?auto=format&fit=crop&w={width}&q=80";
        }
    }
}