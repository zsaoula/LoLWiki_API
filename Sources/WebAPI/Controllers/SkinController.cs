using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Model;
using StubLib;
using WebAPI.Converter;
using WebAPI.DTO;
using static StubLib.StubData;

namespace WebAPI.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class SkinController : ControllerBase
    {
        //private StubData.SkinsManager skinsManager { get; set; } = new StubData.SkinsManager(new StubData());

        private ISkinsManager skinsManager { get; set; }

        private IDataManager DBdataManager { get; set; }

        private readonly ILogger<SkinController> _logger;

        public SkinController(ILogger<SkinController> logger, IDataManager dataManager)
        {
            _logger = logger;
            skinsManager = dataManager.SkinsMgr;
            DBdataManager = dataManager;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var list = await skinsManager.GetItems(0, await skinsManager.GetNbItems());
            return Ok(list.Select(skin => skin?.toDTO()));
        }

        [HttpGet("{name}")]
        public async Task<IActionResult> GetById(string name)
        {
            var skinselected = await skinsManager.GetItemsByName(name, 0, await skinsManager.GetNbItemsByName(name), null);
            return Ok(skinselected.Select(c => c?.toDTO()));
        }
        //from body
        [HttpPost("{championName}")]
        public async Task<IActionResult> Post(SkinDTO skin, string championName)
        {
            var champion = await DBdataManager.ChampionsMgr.GetItemsByName(championName, 0, 1);
            if(champion != null)
            {
                var skinToCreate = skin.toModel(champion?.First());
                var response = await skinsManager.AddItem(skinToCreate);
                if (response != null)
                {
                    _logger.LogInformation($"Skin with {skin.Name} as a name has been succesfully added to {championName} champion.");
                    return Ok(response.toDTO());
                }
                _logger.LogInformation($"Skin with {skin.Name} as a name already exists.");
                return BadRequest("A champion with this name already exists.");
            }
            return NotFound("No champions found.");

        }

        [HttpDelete("{skin}")]
        public async Task<IActionResult> Delete(SkinDTO skin)
        {
            //var skinToDelete = skin.toModel();
            //await skinsManager.DeleteItem(skinToDelete);
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> Update(string name, SkinDTO skinOld)
        {
            //Skin skinOldModel = skinOld.toModel();
            //Skin skinNew = new Skin(name, skinOld.Champion.toModel(),skinOld.Price,skinOld.Icon,"",skinOld.Description);
            //await skinsManager.UpdateItem(skinOldModel, skinNew);
            //return Ok(skinNew);
            return Ok();

        }
    }
}
