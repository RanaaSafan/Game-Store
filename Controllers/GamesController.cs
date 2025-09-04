using Game_zone.Data.Contexts;
using Game_zone.Services.Categories;
using Game_zone.Services.Devices;
using Game_zone.Services.Games;
using Game_zone.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace Game_zone.Controllers
{
    public class GamesController(ICategoriesService categoriesService, IDevicesService devicesService, IGameService gameService) : Controller
    {
       
        private readonly ICategoriesService _categoriesService = categoriesService;
        private readonly IDevicesService _devicesService = devicesService;
        private readonly IGameService _gameService = gameService;

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Create() //display form itself
        {
            CreateGameForm createGameForm = new()
            {
                catagories = _categoriesService.GetSelectedList(),

                Devices = _devicesService.Devices(),




            };
            return View(createGameForm); 
        }

        [HttpPost]
        [ValidateAntiForgeryToken] // for secure
        public async Task<IActionResult> Create(CreateGameForm model)
        {
            //client side validation
            // server side validation second thing for secure
            
            if (!ModelState.IsValid)
            {
                model.catagories = _categoriesService.GetSelectedList();
                model.Devices = _devicesService.Devices();
                return View(model);
            }

            // save game to data base
            // save  cover to server

           await _gameService.Create(model);

            return RedirectToAction(nameof(Index));
        }


    }
}
