namespace CivilRegistration.Models
{
    public class CmitechModels
    {
        public class BaseResponse<T>
        {
            public string Status { get; set; } = "success";
            public string Message { get; set; } = "";
            public T? Data { get; set; }
        }

        public class DeviceInfo
        {
            public string DeviceType { get; set; } = "Dual Iris";
            public string Manufacturer { get; set; } = "ABC";
            public string Model { get; set; } = "ABC_123";
            public string SerialNumber { get; set; } = "xx123";
        }

        public class CaptureData
        {
            public string LefteyeBase64 { get; set; } = "";
            public string RighteyeBase64 { get; set; } = "";
            public int QualityScore { get; set; }
            public string Manufacturer { get; set; } = "";
            public string Model { get; set; } = "";
            public string SerialNumber { get; set; } = "";
        }
    }
}
