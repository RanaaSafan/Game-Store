
namespace Game_zone.Services.Devices
{
    public class DevicesService(ApplicationsDbContexts context) : IDevicesService
    {
        private readonly ApplicationsDbContexts _context = context;

        public IEnumerable<SelectListItem> Devices()
        {
            return _context.Devices
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                .OrderBy(c => c.Text)
                .AsNoTracking()
                .ToList();
        }
    }
}
