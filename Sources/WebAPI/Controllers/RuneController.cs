using Microsoft.AspNetCore.Mvc;
using StubLib;
using WebAPI.Converter;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RuneController : ControllerBase
    {
        private StubData.RunesManager runesManager { get; set; } = new StubData.RunesManager(new StubData());

        private readonly ILogger<ChampionController> _logger;

        public RuneController(ILogger<ChampionController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var list = await runesManager.GetItems(0, await runesManager.GetNbItems());
            return Ok(list.Select(rune => rune?.toDTO()));
        }

        [HttpGet("{name}")]
        public async Task<IActionResult> GetById(string name)
        {
            var runeselected = await runesManager.GetItemsByName(name, 0, await runesManager.GetNbItemsByName(name), null);
            return Ok(runeselected.Select(c => c?.toDTO()));
        }

        [HttpPost]
        public async Task<IActionResult> Post(RuneDTO rune)
        {
            var runeToCreate = rune.toModel();
            await runesManager.AddItem(runeToCreate);
            return Ok(runeToCreate?.toDTO());
        }

        //[HttpDelete("{rune}")]
        //public async Task<IActionResult> Delete(ChampionDTO champion)
        //{
        //    var championToDelete = champion.toModel();
        //    //faire recherche pour voir si champion existe
        //    await runesManager.DeleteItem(championToDelete);
        //    return Ok();
        //}

        //[HttpPut]
        //public async Task<IActionResult> Update(string name, ChampionDTO championOld)
        //{
        //    Champion championNew = new Champion(name, championOld.Bio);
        //    await runesManager.UpdateItem(championOld?.toModel(), championNew);
        //    return Ok(championNew);
        //}
    }
}
