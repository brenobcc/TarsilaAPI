using AutoMapper;
using TarsilaAPI.Data.DTO;
using TarsilaAPI.Models;

namespace TarsilaAPI.Profiles;

public class ArtistProfile : Profile
{
    public ArtistProfile()
    {
        // GET
        CreateMap<Artist, ReadArtistDTO>();
        CreateMap<Artist, ReadArtistByIdDTO>();

        // POST
        CreateMap<CreateArtistDTO, Artist>();        
    }
}
