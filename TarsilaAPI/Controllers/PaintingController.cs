using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TarsilaAPI.Data;
using TarsilaAPI.Data.DTO;
using TarsilaAPI.Models;

namespace TarsilaAPI.Controllers;

[ApiController]
[Route("[controller]")]

public class PaintingController : ControllerBase
{
    private TarsilaContext _context;
    private IMapper _mapper;

    public PaintingController(TarsilaContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IEnumerable<ReadPaintingDTO> GetPainting()
    {
        var painting = _mapper.Map<List<ReadPaintingDTO>>(_context);

        return painting;
    }

    [HttpGet("[controller]/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetPaintingById(int id)
    {
        var painting = _context.Painting.FirstOrDefault(painting => painting.Id == id);

        if (painting == null) return NotFound();

        var paintingDTO = _mapper.Map<ReadPaintingDTO>(_context);

        return Ok(paintingDTO);
    }

    [HttpGet("{artistId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]

    public IEnumerable<ReadPaintingByArtistDTO> GetPaintingByArtist(int artistId)
    {
        var painting = _context.Painting.Select(painting => painting.ArtistID == artistId);

        if (painting == null) return NotFound();

        var paintingByArtist = _mapper.Map<List<ReadPaintingByArtistDTO>>(painting);

        return Ok(paintingByArtist);
    }
}