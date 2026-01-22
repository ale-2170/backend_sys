using backend_sys.DTOs;
using backend_sys.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace backend_sys.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SnapshotController : ControllerBase
    {
        private readonly ISnapshot _snapshotService;

        public SnapshotController(ISnapshot _snapshotService)
        {
            this._snapshotService = _snapshotService;
        }

        [HttpGet("GetAllAsync")]
        public async Task<List<Snapshot>> GetAllAsync() =>
            await _snapshotService.GetAllAsync();

        [HttpGet("GetTempNow")]
        public async Task<Snapshot> GetTempNow() =>
    await _snapshotService.GetTempNow();

        [HttpGet("GetByIdAsync")]
        public async Task<Snapshot?> GetByIdAsync(int id) =>
            await _snapshotService.GetByIdAsync(id);

        [HttpGet("TempPorTiempo")]
        public async Task<Snapshot> TempPorTiempo(int minutos) =>
            await _snapshotService.TempPorTiempo(minutos);

        [HttpPost("CreateAsync")]
        public async Task<ActionResult> CreateAsync(SnapshotDTO dto)
        {
            var result = await _snapshotService.CreateAsync(dto);

            if (result == "Ok")
            {
                return Ok(new { message = "Temperatura registrada" });
            }
            else
            {
                return BadRequest(new{ message = result });
            }

        }

        [HttpDelete("DeleteAsync")]
        public async Task<ActionResult> DeleteAsync(int id)
        {
            var result = await _snapshotService.DeleteAsync(id);

            if (result == "Ok")
            {
                return Ok(new { message = "Temperatura eliminada" });
            }
            else
            {
                return BadRequest(new { message = result });
            }

        }
    }

}
