using Game_zone.Attributes;
using Game_zone.Constants.FileExtensions;

using System.ComponentModel.DataAnnotations;

namespace Game_zone.ViewModel
{
    public class CreateGameForm
    {
        [MaxLength(250)] 
        public string Name { get; set; } = null!;

        [MaxLength(2500)]

        public string Description { get; set; } = null!;

        // validate extension and size
        [AllowedExtensions(ExentionsAndSize.AllowedExtensions),   // class AllowedExtensionsAttributes with params. class ExenstionAndSize      remove attribute from name class
           AllowedSizeFile(ExentionsAndSize.MaxFileSizeInMB)  // class AllowedSizeFileAttribute with params. class ExenstionAndSize    remove attribute from name class

            ]


        public IFormFile Cover { get; set; } = default!;

        [Display(Name="Category")]
        public int CategoryId { get; set; }

        public IEnumerable<SelectListItem> catagories { get; set; } =Enumerable.Empty<SelectListItem>();

        [Display(Name ="Supported Devices")]
        public List<int> SelectedDevices { get; set; } =default!;

        public IEnumerable<SelectListItem> Devices { get; set ;} =Enumerable.Empty<SelectListItem>();

    }
}
