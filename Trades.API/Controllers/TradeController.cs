using Microsoft.AspNetCore.Mvc;
using Trades.Entities.Entities;
using Trades.Services.Interfaces;

namespace Trades.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TradeController : ControllerBase
    {
        private readonly IClassificationService _classificationService;
        private readonly ILogger<TradeController> _logger;
        public TradeController(IClassificationService classificationService, ILogger<TradeController> logger)
        {
            _classificationService = classificationService;
            _logger = logger;
        }

        [HttpPost("ReturnClassifiedCategory")]
        public async Task<IActionResult> ReturnClassifiedCategory([FromBody]IEnumerable<Trade> listTrade)
        {
            try
            {
                _logger.LogInformation("Classificando");
                var listCategories = await _classificationService.ReturnCategories(listTrade);
                return Ok(listCategories);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao classificar");
                return BadRequest();
            }

        }

        [HttpPost("AnalyzeRisk")]
        public async Task<IActionResult> AnalyzeRisk([FromBody] IEnumerable<Trade> listTrade)
        {
            try
            {
                _logger.LogInformation("Analisando");
                var listCategories = await _classificationService.AnalyzeRisk(listTrade);
                return Ok(listCategories);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao analisar");
                return BadRequest();
            }
        }
    }
}
