using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Model;
using StubLib;
using WebAPI.Converter;
using WebAPI.DTO;
using static Model.RunePage;

namespace WebAPI.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class RunePageController : ControllerBase
    {
        private StubData.RunePagesManager runePageManager { get; set; } = new StubData.RunePagesManager(new StubData());

        private readonly ILogger<RunePageController> _logger;

        public RunePageController(ILogger<RunePageController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var list = await runePageManager.GetItems(0, await runePageManager.GetNbItems());
            return Ok(list.Select(rune => rune?.toDTO()));
        }

        [HttpGet("{name}")]
        public async Task<IActionResult> GetById(string name)
        {
            var runeselected = await runePageManager.GetItemsByName(name, 0, await runePageManager.GetNbItemsByName(name), null);
            return Ok(runeselected.Select(c => c?.toDTO()));
        }
        //from body
        [HttpPost]
        public async Task<IActionResult> Post(RunePageDTO rune)
        {
            var runeToCreate = rune.toModel();
            await runePageManager.AddItem(runeToCreate);
            return Ok(runeToCreate?.toDTO());
        }

        [HttpDelete("{rune}")]
        public async Task<IActionResult> Delete(RunePageDTO rune)
        {
            var runeToDelete = rune.toModel();
            await runePageManager.DeleteItem(runeToDelete);
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> Update(string name, RunePageDTO runeOld)
        {
            RunePage runeOldModel = runeOld.toModel();
            RunePage runeNew = new RunePage(name);
            foreach (KeyValuePair<Category, Rune> dico in runeOldModel.Runes)
            {
                runeNew[dico.Key] = dico.Value;
            }
            await runePageManager.UpdateItem(runeOldModel, runeNew);
            return Ok(runeNew);
        }
    }
}

