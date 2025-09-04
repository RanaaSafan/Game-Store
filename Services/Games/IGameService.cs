using Game_zone.ViewModel;

namespace Game_zone.Services.Games
{
    public interface IGameService
    {
        Task Create(CreateGameForm game);
    }
}
