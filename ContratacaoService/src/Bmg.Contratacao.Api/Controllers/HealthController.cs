using Microsoft.AspNetCore.Mvc;

namespace Bmg.Contratacao.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class HealthController : ControllerBase
{
    /// <summary>
    /// Health check endpoint
    /// </summary>
    /// <returns>Status da aplicação</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Get()
    {
        return Ok(new
        {
            Status = "Healthy",
            Service = "ContratacaoService",
            Timestamp = DateTime.UtcNow,
            Version = "1.0.0"
        });
    }
}