using TarsilaAPI.Models.Enums;

namespace TarsilaAPI.Models;

public class Painting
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
