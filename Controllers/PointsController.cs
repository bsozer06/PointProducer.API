using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PointProducer.API.Services;

namespace PointProducer.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PointsController : ControllerBase
    {
        private readonly Services.PointPublisherService _publisher;

        public PointsController(PointPublisherService pointPublisherService)
        {
            _publisher = pointPublisherService;
        }

        [HttpPost("update")]
        public async Task<IActionResult> UpdatePointAsync([FromBody] PointUpdateDto dto)
        {
            await _publisher.PublishPointChangeAsync(dto.PointId, dto.X, dto.Y);
            return Ok(new { Status = "Sent", dto.PointId, dto.X, dto.Y });
        }

    }

    public record PointUpdateDto(int PointId, double X, double Y);

}
