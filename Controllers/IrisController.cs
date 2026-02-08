using CivilRegistration.Services;
using Microsoft.AspNetCore.Mvc;
using static CivilRegistration.Models.CmitechModels;

namespace CivilRegistration.Controllers
{
    [ApiController]
    [Route("")]
    public class IrisController : ControllerBase
    {
        private readonly IIrisService _irisHardware;
        private readonly ILogger<IrisController> _logger;

        public IrisController(IIrisService irisHardware, ILogger<IrisController> logger)
        {
            _irisHardware = irisHardware;
            _logger = logger;
        }

        [HttpPost("irisdeviceinfo")]
        public IActionResult GetDeviceInfo()
        {
            try
            {
                var info = _irisHardware.GetDeviceInfo();
                return Ok(new BaseResponse<DeviceInfo>
                {
                    Status = "success",
                    Message = "Device ready",
                    Data = info
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get device info");
                return Ok(new BaseResponse<object> { Status = "failure", Message = ex.Message });
            }
        }

        [HttpPost("captureiris")]
        public async Task<IActionResult> Capture()
        {
            try
            {
                // Timeout logic (15 seconds as per spec)
                var result = await _irisHardware.CaptureIrisAsync(15);

                return Ok(new BaseResponse<CaptureData>
                {
                    Status = "success",
                    Message = "Iris Captured Successfully",
                    Data = result
                });
            }
            catch (TimeoutException)
            {
                return Ok(new BaseResponse<object> { Status = "failure", Message = "Capture timeout" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Capture error");
                return Ok(new BaseResponse<object> { Status = "failure", Message = ex.Message });
            }
        }
    }
}
