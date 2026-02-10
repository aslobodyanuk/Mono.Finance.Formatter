using System;
using System.IO;

namespace Finance.Formatter.Core
{
    public static class FilePathHelper
    {
        public static string GetTimestampedOutputPath(string prefix = "Output", string extension = ".xlsx")
        {
            var exePath = System.Reflection.Assembly.GetExecutingAssembly().Location;
            var exeDir = Path.GetDirectoryName(exePath) ?? Environment.CurrentDirectory;
            var timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            var fileName = $"{prefix}_{timestamp}{extension}";
            return Path.Combine(exeDir, fileName);
        }
    }
}
