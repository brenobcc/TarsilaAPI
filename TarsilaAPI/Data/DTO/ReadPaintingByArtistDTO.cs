using TarsilaAPI.Models;
using TarsilaAPI.Models.Enums;

namespace TarsilaAPI.Data.DTO;

public class ReadPaintingByArtistDTO
{
    public string Title { get; set; }
    public PaintingTechniqueEnum PaintingTechnique { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
    public string Description { get; set; }
    public int Year { get; set; }
    public Uri ImageUrl { get; set; }
}
