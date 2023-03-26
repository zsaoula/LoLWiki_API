using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Model;
using StubLib;
using System.Collections.Generic;
using WebAPI.Converter;
using WebAPI.DTO;
using static StubLib.StubData;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [ApiVersion("1.0")]
    public class ChampionController : ControllerBase
    {
        //private StubData.ChampionsManager championsManager { get; set; } = new StubData.ChampionsManager(new StubData());
        private IChampionsManager championsManager { get; set; }


        private readonly ILogger<ChampionController> _logger;

        public ChampionController(ILogger<ChampionController> logger, IDataManager dataManager)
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


        [HttpGet]
        public async Task<IActionResult> Get(int index, int count, string? order = null, bool descending = false)
        {
                if (index < 0)
                {
                    _logger.LogWarning($"Invalid index value {index} in Get method.");
                    return BadRequest("Index must be a non-negative integer.");
                }
                if (count <= 0)
                {
                    _logger.LogWarning($"Invalid count value {count} in Get method.");
                    return BadRequest("Count must be a positive integer.");
                }

                var list = await championsManager.GetItems(index, count, order, descending);

                if (list == null || !list.Any())
                {
                    _logger.LogWarning($"No champions found in Get method with index {index} and count {count}.");
                    return NotFound("No champions found.");
                }

                _logger.LogInformation($"Returning list of {list.Count()} champions in Get method with index {index} and count {count}.");
                 return Ok(list.toDTOs());

        }

        [HttpGet("name/{name}")]
        public async Task<IActionResult> GetByName(string name)
        {
            if (string.IsNullOrEmpty(name))
            { 
                _logger.LogInformation("Name must be a not null or empty.");
                return BadRequest("Name is null or empty.");
            }
            var champion = await championsManager.GetItemsByName(name, 0, 1);

           if (champion == null || !champion.Any())
           {
                _logger.LogWarning($"No champions found in GetByName method with {name} as a name.");
                return NotFound("No champions found.");
           }

                _logger.LogInformation($"Returning champion in GetByName method with {name} as a name.");
                return Ok(champion.toDTOs().First());
        }

        [HttpGet("skill/{name}")]
        public async Task<IActionResult> GetBySkill(string name, int index, int count, string? order = null, bool descending = false)
        {
            if (index < 0)
            {
                _logger.LogWarning($"Invalid index value {index} in Get method.");
                return BadRequest("Index must be a non-negative integer.");
            }
            if (count <= 0)
            {
                _logger.LogWarning($"Invalid count value {count} in Get method.");
                return BadRequest("Count must be a positive integer.");
            }
                if (string.IsNullOrEmpty(name))
            {
                _logger.LogInformation("Skill name must be a not null or empty.");
                return BadRequest("Skill name is null or empty.");
            }
            var champion = await championsManager.GetItemsBySkill(name, index, count, order, descending);

            if (champion == null || !champion.Any())
            {
                _logger.LogWarning($"No champions found in GetBySkill method with {name} as a skill.");
                return NotFound("No champions found.");
            }

            _logger.LogInformation($"Returning champion in GetBySkill method with {name} as a skill.");
            return Ok(champion.toDTOs());
        }

        [HttpGet("characteristic/{name}")]
        public async Task<IActionResult> GetByCharacteristic(string name, int index, int count, string? order = null, bool descending = false)
        {
            if (index < 0)
            {
                _logger.LogWarning($"Invalid index value {index} in Get method.");
                return BadRequest("Index must be a non-negative integer.");
            }
            if (count <= 0)
            {
                _logger.LogWarning($"Invalid count value {count} in Get method.");
                return BadRequest("Count must be a positive integer.");
            }
            if (string.IsNullOrEmpty(name))
            {
                _logger.LogInformation("Characteristic name must be a not null or empty.");
                return BadRequest("Characteristic name is null or empty.");
            }
            var champion = await championsManager.GetItemsByCharacteristic(name, index, count, order, descending);

            if (champion == null || !champion.Any())
            {
                _logger.LogWarning($"No champions found in GetByCharacteristic method with {name} as a characteristic.");
                return NotFound("No champions found.");
            }

            _logger.LogInformation($"Returning champion in GetByCharacteristic method with {name} as a characteristic.");
            return Ok(champion.toDTOs());
        }

        [HttpGet("class/{name}")]
        public async Task<IActionResult> GetByClass(ChampionClass name, int index, int count, string? order = null, bool descending = false)
        {
            if (index < 0)
            {
                _logger.LogWarning($"Invalid index value {index} in Get method.");
                return BadRequest("Index must be a non-negative integer.");
            }
            if (count <= 0)
            {
                _logger.LogWarning($"Invalid count value {count} in Get method.");
                return BadRequest("Count must be a positive integer.");
            }
            if (string.IsNullOrEmpty(name.ToString()))
            {
                _logger.LogInformation("Class name must be a not null or empty.");
                return BadRequest("Class name is null or empty.");
            }
            var champion = await championsManager.GetItemsByClass(name, index, count, order, descending);

            if (champion == null || !champion.Any())
            {
                _logger.LogWarning($"No champions found in GetByClass method with {name} as a class.");
                return NotFound("No champions found.");
            }

            _logger.LogInformation($"Returning champion in GetByClass method with {name} as a class.");
            return Ok(champion.toDTOs());
        }

        [HttpPost]
        public async Task<IActionResult> Post(ChampionDTO champion)
        {
            Champion championToCreate = champion.toModel();
            var response = await championsManager.AddItem(championToCreate);
            if( response != null)
            {
                _logger.LogInformation($"The champion with {champion.Name} as a name has been succesfully added.");
                return Ok(response.toDTO());
            }
            _logger.LogInformation($"Champion with {champion.Name} as a name already exists.");
            return BadRequest("A champion with this name already exists.");
        }

        [HttpDelete("name/{name}")]
        public async Task<IActionResult> DeleteByName(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                _logger.LogInformation("Name must be a not null or empty.");
                return BadRequest("Name is null or empty.");
            }
            var champion = await championsManager.GetItemsByName(name, 0, 1);

             if (champion == null || !champion.Any())
            {
                _logger.LogWarning($"No champions found in DeleteByName method with {name} as a name.");
                return NotFound("No champions found.");
            }

            var response = await championsManager.DeleteItem(champion.First());
            if (response == false )
            {
                _logger.LogWarning($"Delete failed in DeleteByName method with {name} as a champion name.");
                return BadRequest("A champion with this name already exists.");
            }
            return Ok("Delete done.");
        }

        [HttpPut("name/{name}")]
        public async Task<IActionResult> UpdateByName(string name, [FromRoute] string nameChampion)
        {
            if (string.IsNullOrEmpty(nameChampion))
            {
                _logger.LogInformation("Name must be a not null or empty.");
                return BadRequest("Name is null or empty.");
            }
            var champion = await championsManager.GetItemsByName(nameChampion, 0, 1);

            if (champion == null || !champion.Any())
            {
                _logger.LogWarning($"No champions found in UpdateByName method with {nameChampion} as a name.");
                return NotFound("No champions found.");
            }

            Champion championOld = champion.First();
            Champion championNew = new Champion(name, championOld.Class, "", "", championOld.Bio);
            var response = await championsManager.UpdateItem(championOld, championNew);
            if (response != null)
            {
                _logger.LogInformation($"The champion with {nameChampion} as a name has been succesfully updated.");
                return Ok(response.toDTO());
            }
            _logger.LogInformation($"Champion with {nameChampion} as a name already exists.");
            return BadRequest("A champion with this name already exists.");
        }

    }

}
