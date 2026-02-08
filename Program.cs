using CivilRegistration.Services;
using Microsoft.Extensions.Hosting.WindowsServices;
using Serilog;
using System.Runtime.InteropServices;

NativeDllLoader.LoadNativeDlls();

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    ContentRootPath = WindowsServiceHelpers.IsWindowsService()
        ? AppContext.BaseDirectory
        : default
});

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .WriteTo.Console()
    .WriteTo.File("Logs/IrisService-.log",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 7)
    .CreateLogger();

builder.Host.UseSerilog();

builder.Host.UseWindowsService(options =>
{
    options.ServiceName = "IrisBiometricService";
});

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(9443);
});

// ========================================================
// 4. SERVICE REGISTRATION
// ========================================================
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

 builder.Services.AddSingleton<IIrisService, IrisService>();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();

// app.UseHttpsRedirection(); 

app.UseAuthorization();

app.MapControllers();

try
{
    Log.Information("Iris Biometric Service starting on http://localhost:9443");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "The service failed to start correctly.");
}
finally
{
    Log.CloseAndFlush();
}

public static class NativeDllLoader
{
    [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern bool SetDllDirectory(string lpPathName);

    public static void LoadNativeDlls()
    {
        try
        {
            string baseDir = AppContext.BaseDirectory;
            // Detect if the app is running as 32-bit (x86) or 64-bit (x64)
            string archFolder = Environment.Is64BitProcess ? "x64" : "x86";
            string nativePath = Path.Combine(baseDir, archFolder);

            if (Directory.Exists(nativePath))
            {
                // This tells Windows to look in the specific arch folder for DLLs
                SetDllDirectory(nativePath);
                Console.WriteLine($"Native DLL directory set to: {nativePath}");
            }
            else
            {
                Console.WriteLine($"Warning: Native DLL folder not found at {nativePath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error setting DLL directory: {ex.Message}");
        }
    }
}