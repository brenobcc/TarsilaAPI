using TarsilaAPI.Models.Enums;

namespace TarsilaAPI.Data.DTO;

public class ReadArtistDTO
{
    public int Id { get; set; }
    public string Name { get; set; }
    public StateAcronymEnum BirthState { get; set; }
    public DateOnly BirthDate { get; set; }
    public DateOnly DeathDate { get; set; }
    public string Biography { get; set; }
}
