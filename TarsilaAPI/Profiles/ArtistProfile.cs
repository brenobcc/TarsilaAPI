using AutoMapper;
using TarsilaAPI.Data.DTO;
using TarsilaAPI.Models;

namespace TarsilaAPI.Profiles;

public class ArtistProfile : Profile
{
    public ArtistProfile()
    {
        CreateMap<ArtistDTO, Artist>();
        CreateMap<Artist, ArtistDTO>();

        CreateMap<ReadArtistDTO, ArtistDTO>();
        CreateMap<ArtistDTO, ReadArtistDTO>();
    }
}
