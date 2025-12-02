using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TarsilaAPI.Data;
using TarsilaAPI.Data.DTO;
using TarsilaAPI.Models;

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
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<ReadArtistDTO>>> GetArtist()
    {
        var artists = await _context.Artist.ToListAsync();

        var artistDTOs = _mapper.Map<List<ReadArtistDTO>>(artists);

        return Ok(artistDTOs);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ReadArtistByIdDTO>> GetArtistById(int id)
    {
        var artist = await _context.Artist.FindAsync(id);

        if (artist == null) return NotFound();

        var artistDTO = _mapper.Map<ReadArtistByIdDTO>(artist);

        return Ok(artistDTO);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> AddArtist([FromBody] CreateArtistDTO artistDTO)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var artist = _mapper.Map<Artist>(artistDTO);

        _context.Artist.Add(artist);
        await _context.SaveChangesAsync();

        var artistReadDTO = _mapper.Map<ReadArtistDTO>(artist);

        return CreatedAtAction(nameof(GetArtistById), new { id = artist.Id }, artistReadDTO);
    }
    
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> DeleteArtist(int id)
    {
        var artist = await _context.Artist.FindAsync(id);

        if (artist == null) return NotFound();

        _context.Artist.Remove(artist);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}