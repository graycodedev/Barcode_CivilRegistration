using static CivilRegistration.Models.CmitechModels;

namespace CivilRegistration.Services
{
    public interface IIrisService
    {
        DeviceInfo GetDeviceInfo();
        Task<CaptureData> CaptureIrisAsync(int timeoutSeconds);
        bool IsConnected();
    }
    public class IrisService : IIrisService
    {
        private readonly ILogger<IrisService> _logger;

        public IrisService(ILogger<IrisService> logger)
        {
            _logger = logger;
        }

        public bool IsConnected()
        {
            // SDK CALL: e.g., return IrisSDK.GetCount() > 0;
            return true;
        }

        public DeviceInfo GetDeviceInfo()
        {
            try
            {
                // SDK CALL: Get device handle and fetch description
                return new DeviceInfo
                {
                    DeviceType = "Dual Iris",
                    Manufacturer = "Aratek",
                    Model = "AI600",
                    SerialNumber = "AR77-00123"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch hardware details");
                throw new Exception("Device not found or not initialized");
            }
        }

        public async Task<CaptureData> CaptureIrisAsync(int timeoutSeconds)
        {
            _logger.LogInformation("Starting Iris Capture...");

            // Start a task to handle the blocking SDK call
            return await Task.Run(() =>
            {
                // SDK CALL: e.g., SDK.Capture(timeoutSeconds)
                // Simulating a delay for capture
                Thread.Sleep(2000);

                // Mock Data for testing
                return new CaptureData
                {
                    LefteyeBase64 = "iVBORw0KGgoAAAANSUhEUg...", // Actual base64 from SDK here
                    RighteyeBase64 = "iVBORw0KGgoAAAANSUhEUg...",
                    QualityScore = 85,
                    Manufacturer = "Aratek",
                    Model = "AI600",
                    SerialNumber = "AR77-00123"
                };
            });
        }
    }
}
