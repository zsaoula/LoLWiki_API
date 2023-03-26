using Microsoft.AspNetCore.Mvc;
using Model;
using ModelEFLink;
using StubLib;
using WebAPI.Converter;
using WebAPI.DTO;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RuneController : ControllerBase
    {
        private StubData.RunesManager runesManager { get; set; } = new StubData.RunesManager(new StubData());

        //private IRunesManager runesManager { get; set; }

        private readonly ILogger<ChampionController> _logger;

        //public RuneController(ILogger<ChampionController> logger, IDataManager dataManager)
        //{
        //    _logger = logger;
        //    runesManager = dataManager.RunesMgr;
        //}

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
        public async Task<IActionResult> GetByName(string name)
        {
            var runeselected = await runesManager.GetItemsByName(name, 0, await runesManager.GetNbItemsByName(name), null);
            return Ok(runeselected.Select(c => c?.toDTO()));
        }
        //from body
        [HttpPost]
        public async Task<IActionResult> Post(RuneDTO rune)
        {
            var runeToCreate = rune.toModel();
            await runesManager.AddItem(runeToCreate);
            return Ok(runeToCreate?.toDTO());
        }

        [HttpDelete("{rune}")]
        public async Task<IActionResult> Delete(RuneDTO rune)
        {
            var runeToDelete = rune.toModel();
            await runesManager.DeleteItem(runeToDelete);
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> Update(string name, RuneDTO runeOld)
        {
            Rune runeOldModel = runeOld.toModel();
            Rune runeNew = new Rune(name,runeOldModel.Family, runeOldModel.Description);
            await runesManager.UpdateItem(runeOldModel, runeNew);
            return Ok(runeNew);
        }
    }
}
