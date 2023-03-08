using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Model;
using StubLib;
using WebAPI.Converter;

namespace WebAPI.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class SkinController : ControllerBase
    {
        private StubData.SkinsManager skinsManager { get; set; } = new StubData.SkinsManager(new StubData());

        private readonly ILogger<SkinController> _logger;

        public SkinController(ILogger<SkinController> logger)
        {
            _logger = logger;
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
        [HttpPost]
        public async Task<IActionResult> Post(SkinDTO skin)
        {
            var skinToCreate = skin.toModel();
            await skinsManager.AddItem(skinToCreate);
            return Ok(skinToCreate?.toDTO());
        }

        [HttpDelete("{skin}")]
        public async Task<IActionResult> Delete(SkinDTO skin)
        {
            var skinToDelete = skin.toModel();
            await skinsManager.DeleteItem(skinToDelete);
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> Update(string name, SkinDTO skinOld)
        {
            Skin skinOldModel = skinOld.toModel();
            Skin skinNew = new Skin(name, skinOld.Champion.toModel(),skinOld.Price,skinOld.Icon,"",skinOld.Description);
            await skinsManager.UpdateItem(skinOldModel, skinNew);
            return Ok(skinNew);
        }
    }
}
