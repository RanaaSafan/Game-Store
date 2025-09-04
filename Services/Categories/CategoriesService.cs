namespace Game_zone.Services.Categories
{
    public class CategoriesService(ApplicationsDbContexts context) : ICategoriesService
    {
        private readonly ApplicationsDbContexts _context = context;

        public IEnumerable<SelectListItem> GetSelectedList()
        {
            return _context.Categories
                  .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                  .OrderBy(c => c.Text)
                  .AsNoTracking()
                  .ToList();
        }
    }
}
