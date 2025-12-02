using AutoMapper;
using TarsilaAPI.Data.DTO;
using TarsilaAPI.Models;

namespace TarsilaAPI.Profiles;

public class PaintingProfile : Profile
{
    public PaintingProfile()
    {
        // GET
        CreateMap<Painting, ReadPaintingDTO>();
        CreateMap<Painting, ReadPaintingByArtistDTO>();

        // POST
        CreateMap<CreatePaintingDTO, Painting>();        
    }
}
