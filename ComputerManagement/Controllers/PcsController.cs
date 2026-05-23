using ComputerManagement.DTOs.Pcs;
using ComputerManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace ComputerManagement.Controllers;

[ApiController]
[Route("api/pcs")]
public class PcsController(PcService pcService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PcResponse>>> GetAllAsync()
    {
        var pcs = await pcService.GetAllAsync();
        return Ok(pcs);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PcResponse>> GetByIdAsync(int id)
    {
        var pc = await pcService.GetByIdAsync(id);
        if (pc is null)
        {
            return NotFound();
        }

        return Ok(pc);
    }

    [HttpGet("{id:int}/components")]
    public async Task<ActionResult<IReadOnlyList<PcComponentResponse>>> GetComponentsAsync(int id)
    {
        var components = await pcService.GetComponentsAsync(id);
        if (components is null)
        {
            return NotFound();
        }

        return Ok(components);
    }

    [HttpPost]
    public async Task<ActionResult<PcResponse>> CreateAsync([FromBody] PcRequest request)
    {
        var createdPc = await pcService.CreateAsync(request);
        return Created($"/api/pcs/{createdPc.Id}", createdPc);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<PcResponse>> UpdateAsync(int id, [FromBody] PcRequest request)
    {
        var updatedPc = await pcService.UpdateAsync(id, request);
        if (updatedPc is null)
        {
            return NotFound();
        }

        return Ok(updatedPc);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var deleted = await pcService.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
