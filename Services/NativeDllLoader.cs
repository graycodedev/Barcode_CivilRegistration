 using System.Runtime.InteropServices;
namespace CivilRegistration.Services
{

    public static class NativeDllLoader
    {
        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern bool SetDllDirectory(string lpPathName);

        public static void LoadNativeDlls()
        {
            string baseDir = AppContext.BaseDirectory;
            // Determine bitness
            string archFolder = Environment.Is64BitProcess ? "x64" : "x86";
            string nativePath = Path.Combine(baseDir, archFolder);

            if (Directory.Exists(nativePath))
            {
                SetDllDirectory(nativePath);
            }
        }
    }
}
