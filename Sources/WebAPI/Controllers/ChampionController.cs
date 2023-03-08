using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Model;
using StubLib;
using WebAPI.Converter;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ChampionController : ControllerBase
    {
        private StubData.ChampionsManager championsManager { get; set; } = new StubData.ChampionsManager(new StubData());

        private readonly ILogger<ChampionController> _logger;

        public ChampionController(ILogger<ChampionController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            //si count > nb_max
            //_logger.LogWarning + reaffecter count
             var list = await championsManager.GetItems(0, await championsManager.GetNbItems());
             return Ok(list.Select(champion => champion?.toDTO()));
        }

        [HttpGet("{name}")]
        public async Task<IActionResult> GetById(string name)
        {
            var championSelected = await championsManager.GetItemsByName(name,0, await championsManager.GetNbItemsByName(name),null);
            return Ok(championSelected.Select(c => c?.toDTO()));
        }

        [HttpPost]
        public async Task<IActionResult> Post(ChampionDTO champion)
        {
            var championToCreate = champion.toModel();
            await championsManager.AddItem(championToCreate);
            return Ok(championToCreate?.toDTO());
        }

        [HttpDelete("{champion}")]
        public async Task<IActionResult> Delete(ChampionDTO champion)
        {
            var championToDelete = champion.toModel();
            //faire recherche pour voir si champion existe
            await championsManager.DeleteItem(championToDelete);
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> Update(string name, ChampionDTO championOld)
        {
            Champion championOldModel = championOld.toModel();
            Champion championNew = new Champion(name,championOldModel.Class,"","",championOldModel.Bio);
            await championsManager.UpdateItem(championOldModel, championNew);
            return Ok(championNew);
        }

    }
}

//pagination pr filtrage --> query string
//[FromQuery] string i = string.Empty() / = "" --> adresse API/fjh?name=jfh?bio=fjhgk

//int index, int count, string name="", string age=""
//à mettre index et count ds une class PageRequest
//index et count ds getItems
//nvl obj PageDTO


//aps net core configuration