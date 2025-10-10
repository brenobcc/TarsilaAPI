using TarsilaAPI.Models;
using TarsilaAPI.Models.Enums;

namespace TarsilaAPI.Data.DTO;

public class ReadPaintingDTO
{
    public int Id { get; set; }
    public string Title { get; set; }
    public PaintingTechniqueEnum PaintingTechnique { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
    public string Description { get; set; }
    public int Year { get; set; }
    public Uri ImageUrl { get; set; }
    public int ArtistID { get; set; }
    public Artist Artist { get; set; }
}
