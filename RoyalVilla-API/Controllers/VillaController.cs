using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoyalVilla_API.Data;
using RoyalVilla_API.Models;
using RoyalVilla_API.Models.DTO;
namespace RoyalVillaAPI.Controllers
{
    [Route("api/villa")]
    [ApiController]
    public class VillaController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;
        public VillaController(ApplicationDbContext db,IMapper mapper)
        {
            _db = db;
            _mapper = mapper;

        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<VillaDTO>>> GetAllVillas()
        {
            var villas = await _db.Villas.ToListAsync();
            return Ok(_mapper.Map<List<VillaDTO>>(villas));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ApiResponse<VillaDTO>>> GetVilaById(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return new ApiResponse<VillaDTO>
                    {
                        StatusCode = 400,
                        Errors= "Villa ID must be grater than 0",
                        Success=false,
                        Message="Bad Request"
                    };
                }
                var villa = await _db.Villas.FirstOrDefaultAsync(u => u.Id == id);
                if (villa == null)
                {
                    return NotFound($"Villa with ID {id} was not found");
                }
                return new ApiResponse<VillaDTO>
                {
                    StatusCode = 200,
                    Success = true,
                    Message = "Villas Fetched Successfully!!",
                    data= _mapper.Map<VillaDTO>(villa)
                };

            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"An error occured while retrieving villa with ID {id}:{ex.Message}");
            }
        }

        [HttpPost]
        public async Task<ActionResult<VillaDTO>> CreateVilla(VillaCreateDTO villaDTO)
        {
            try
            {
                if (villaDTO == null)
                {
                    return BadRequest("Villa data is required");
                }
                var duplicateVilla = await _db.Villas.FirstOrDefaultAsync(u => u.Name.ToLower() == villaDTO.Name.ToLower());
                if(duplicateVilla != null)
                {
                    return Conflict($"Villa the name '{villaDTO.Name}' is already exists");
                }
                var villa = _mapper.Map<Villa>(villaDTO);
                villa.CreatedDate = DateTime.UtcNow;
                await _db.Villas.AddAsync(villa);
                await _db.SaveChangesAsync();
                return CreatedAtAction(nameof(CreateVilla),new { id=villa.Id });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"An error occured while creating the villa:{ex.Message}");
            }
        }


        [HttpPut("{id:int}")]
        public async Task<ActionResult<VillaDTO>> UpdateVilla(int id, VillaUpdateDTO villaDTO)
        {
            try
            {
                if (villaDTO == null)
                {
                    return BadRequest("Villa data is required");
                }
                if(id != villaDTO.Id)
                {
                    return BadRequest("Villa ID in URL does not match Villa ID in request body");
                }
                var existingVilla = await _db.Villas.FirstOrDefaultAsync(u => u.Id == id);
                if(existingVilla == null)
                {
                    return NotFound($"Villa with ID {id} was not found");
                }
                var duplicateVilla = await _db.Villas.FirstOrDefaultAsync(u => u.Name.ToLower() == villaDTO.Name.ToLower() && u.Id != id);
                if(duplicateVilla != null)
                {
                    return Conflict($"A villa with then name '{villaDTO.Name}' already exists");
                }
                _mapper.Map(villaDTO,existingVilla);
                existingVilla.UdatedDate = DateTime.UtcNow;
                await _db.SaveChangesAsync();
                return Ok(_mapper.Map<VillaDTO>(existingVilla));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"An error occured while updating the villa:{ex.Message}");
            }
        }



        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteVilla(int id)
        {
            try
            {
                var existingVilla = await _db.Villas.FirstOrDefaultAsync(u => u.Id == id);
                if (existingVilla == null)
                {
                    return NotFound($"Villa with ID {id} was not found");
                }
                _db.Villas.Remove(existingVilla);
                await _db.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"An error occured while updating the villa:{ex.Message}");
            }
        }
    }
}
