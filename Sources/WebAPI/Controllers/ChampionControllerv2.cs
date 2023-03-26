using Microsoft.AspNetCore.Mvc;
using Model;
using WebAPI.Converter;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [ApiVersion("2.0")]
    public class ChampionControllerv2 : ControllerBase
    {
        private IChampionsManager championsManager { get; set; }


        private readonly ILogger<ChampionController> _logger;

        public ChampionControllerv2(ILogger<ChampionController> logger, IDataManager dataManager)
        {
            _logger = logger;
            championsManager = dataManager.ChampionsMgr;
        }

        [HttpGet("getall")]
        public async Task<IActionResult> GetAll()
        {
            var list = await championsManager.GetItems(0, await championsManager.GetNbItems());
            if (list == null || !list.Any())
            {
                _logger.LogWarning($"No champions found in GetAll method.");
                return NotFound("No champions found.");
            }
            _logger.LogInformation($"Returning list of {list.Count()} champions in GetAll method.");
            return Ok(list.toDTOs());
        }
    }
}
