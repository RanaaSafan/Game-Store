namespace Game_zone.Services.Categories
{
    public interface ICategoriesService
    {
        IEnumerable<SelectListItem> GetSelectedList();
    }
}
