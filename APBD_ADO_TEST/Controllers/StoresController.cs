using APBD_ADO_TEST.DTOs;
using APBD_ADO_TEST.Exceptions;
using APBD_ADO_TEST.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace APBD_ADO_TEST.Controllers;

[ApiController]
[Route("api/stores")]
public class StoresController : ControllerBase
{
    private readonly IStoresService _service;

    public StoresController(IStoresService service)
    {
        _service = service;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetStores(string? name)
    {
        var result = await _service.GetAllAsync(name);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> AddStore([FromBody] AddStoreRequestDto dto)
    {
        try
        {
            await _service.AddStoreAsync(dto);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
        catch (BadRequestException e)
        {
            return BadRequest(e.Message);
        }
        return CreatedAtAction(nameof(GetStores), new {dto.name}, null);
    }
}