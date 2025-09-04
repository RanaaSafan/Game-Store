using Game_zone.Constants.Paths;
using Game_zone.ViewModel;


namespace Game_zone.Services.Games
{
    public class GameService : IGameService
    {
        // save data in data base

        private readonly ApplicationsDbContexts _context;
        private readonly IWebHostEnvironment _webHostEnvironment;


        private readonly string _imagePath;


        public GameService(ApplicationsDbContexts context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
            _imagePath = Path.Combine(_webHostEnvironment.WebRootPath,Paths.GamesImagePath);
            

        }


        public async Task Create(CreateGameForm model)
        {
            // Generate unique file name
            var coverName = $"{Guid.NewGuid()}{Path.GetExtension(model.Cover.FileName)}";

            // create file path ( location of file and name  file itself)  //save in server "cover"
            var path = Path.Combine(_imagePath, coverName);

           // new file in this path to read data of image
            using var stream =File.Create(path); // close automatically

            // game .cover is image of user is upload
            //copy of image in stream
            // or stream read data image
            await model.Cover.CopyToAsync(stream);


            // save in data base
            Game game = new()
            {
                Name = model.Name,
                Description = model.Description,
                CategoryId = model.CategoryId,
                Cover = coverName,
                gameDevices = model.SelectedDevices.Select(d => new GameDevice { DeviceId = d }).ToList(),


            };
            _context.Add(game);
            _context.SaveChanges(); 
          
        }
    }
}
