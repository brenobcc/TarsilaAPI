namespace TarsilaAPI.Data.DTO;

using Models.Enums;

public class CreateArtistDTO
{
    public string Name { get; set; }
    public StateAcronymEnum BirthState { get; set; }
    public DateOnly BirthDate { get; set; }
    public DateOnly DeathDate { get; set; }
    public string Biography { get; set; }
}
