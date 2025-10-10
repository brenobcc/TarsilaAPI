using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TarsilaAPI.Data;
using TarsilaAPI.Data.DTO;

namespace TarsilaAPI.Controllers;

[ApiController]
[Route("[controller]")]

public class ArtistController : ControllerBase
{
    private TarsilaContext _context;
    private IMapper _mapper;

    public ArtistController(TarsilaContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IEnumerable<ReadArtistDTO> GetArtist()
    {
        var artist = _mapper.Map<List<ReadArtistDTO>>(_context);

        return artist;
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetArtistById(int id)
    {
        var artist = _context.Artist.FirstOrDefault(artist => artist.Id == id);

        if (artist == null) return NotFound();

        var artistDTO = _mapper.Map<ReadArtistDTO>(_context);

        return Ok(artistDTO);
    }
}