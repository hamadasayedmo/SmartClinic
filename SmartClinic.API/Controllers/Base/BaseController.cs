using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartClinic.Application.Interfaces.Services.Base;

namespace SmartClinic.API.Controllers.Base;

[ApiController]
[Route("api/[controller]")]
public class BaseController<TDto, TCreateDto, TUpdateDto, TKey> : ControllerBase
{
    protected readonly IBaseService<TDto, TCreateDto, TUpdateDto, TKey> _service;

    public BaseController(IBaseService<TDto, TCreateDto, TUpdateDto, TKey> service)
    {
        _service = service;
    }

    [HttpGet]
    public virtual async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public virtual async Task<IActionResult> GetById(TKey id)
    {
        var result = await _service.GetByIdAsync(id);
        if (result == null)
            return NotFound(new { message = "Record not found" });

        return Ok(result);
    }

    [HttpPost]
    public virtual async Task<IActionResult> Create([FromBody] TCreateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _service.AddAsync(dto);
        return Created("", result);
    }

    [HttpPut("{id}")]
    public virtual async Task<IActionResult> Update(TKey id, [FromBody] TUpdateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _service.UpdateAsync(id, dto);
        if (result == null)
            return NotFound(new { message = "Record not found" });

        return Ok(result);
    }

    [HttpDelete("{id}")]
    public virtual async Task<IActionResult> Delete(TKey id)
    {
        var result = await _service.DeleteAsync(id);
        if (!result)
            return NotFound(new { message = "Record not found" });

        return NoContent();
    }
}