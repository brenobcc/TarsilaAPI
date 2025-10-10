using AutoMapper;
using TarsilaAPI.Data.DTO;
using TarsilaAPI.Models;

namespace TarsilaAPI.Profiles;

public class PaintingProfile : Profile
{
    public PaintingProfile()
    {
        CreateMap<ReadPaintingDTO, Painting>();
        CreateMap<Painting, ReadPaintingDTO>();

        CreateMap<ReadPaintingDTO, PaintingDTO>();
        CreateMap<PaintingDTO, ReadPaintingDTO>();

        CreateMap<ReadPaintingByArtistDTO, PaintingDTO>();
        CreateMap<PaintingDTO, ReadPaintingByArtistDTO>();
    }
}
