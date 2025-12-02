using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<ReadPaintingDTO>>> GetPainting()
    {
        var paintings = await _context.Painting.ToListAsync();

        var paintingDTOs = _mapper.Map<List<ReadPaintingDTO>>(paintings);

        return Ok(paintingDTOs);
    }

    [HttpGet("{artist_id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ReadPaintingByArtistDTO>> GetPaintingByArtistId(int artist_id)
    {
        var paintings = await _context.Painting.Where(p => p.ArtistID == artist_id).ToListAsync();

        if (paintings == null || paintings.Count == 0) return NotFound();

        var paintingDTOs = _mapper.Map<List<ReadPaintingByArtistDTO>>(paintings);

        return Ok(paintingDTOs);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> AddPainting([FromBody] CreatePaintingDTO paintingDTO)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        //check if artist exists
        var artist = await _context.Artist.FindAsync(paintingDTO.ArtistID);
        if (artist == null) return BadRequest("Artist not found.");

        var painting = _mapper.Map<Painting>(paintingDTO);

        _context.Painting.Add(painting);
        await _context.SaveChangesAsync();

        var paintingReadDTO = _mapper.Map<ReadPaintingDTO>(painting);

        return CreatedAtAction(nameof(GetPaintingByArtistId), new { artist_id = painting.ArtistID }, paintingReadDTO);
    }
    
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> DeletePainting(int id)
    {
        var painting = await _context.Painting.FindAsync(id);

        if (painting == null) return NotFound();

        _context.Painting.Remove(painting);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}