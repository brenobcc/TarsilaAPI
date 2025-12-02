namespace TarsilaAPI.Models;

using Enums;

public class Artist
{
    public int Id { get; set; }
    public string Name { get; set; }
    public StateAcronymEnum BirthState { get; set; }
    public DateOnly BirthDate { get; set; }
    public DateOnly DeathDate { get; set; }
    public string Biography { get; set; }
}
