using System;
using System.IO;

namespace Game.Core.Tests
{
    internal static class TestPaths
    {
        public static string ContentDirectory => FindContentDirectory();

        public static string ReadContentFile(string fileName) =>
            File.ReadAllText(Path.Combine(ContentDirectory, fileName));

        private static string FindContentDirectory()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                var candidate = Path.Combine(dir.FullName, "client", "Assets", "Resources", "Content");
                if (Directory.Exists(candidate))
                {
                    return candidate;
                }
                dir = dir.Parent;
            }
            throw new DirectoryNotFoundException(
                "Could not locate client/Assets/Data/Content by walking up from " + AppContext.BaseDirectory);
        }
    }
}
