using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;

namespace LuxuryBagShop.Helpers
{
    public static class ImageHelper
    {
        public static async Task ResizeAndSave(IFormFile file, string path)
        {
            using var image = await Image.LoadAsync(file.OpenReadStream());

            image.Mutate(x => x.Resize(new ResizeOptions
            {
                Size = new Size(800, 800),
                Mode = ResizeMode.Crop
            }));

            await image.SaveAsync(path);
        }
    }
}