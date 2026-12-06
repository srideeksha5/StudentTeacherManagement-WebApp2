using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentTeacherManagement.API.DTOs;
using StudentTeacherManagement.API.Services;
namespace StudentTeacherManagement.API.Controllers;
[ApiController, Route("api/[controller]"), Authorize]
public class RecordsController(IRecordService records) : ControllerBase {
    [HttpGet] public async Task<IActionResult> GetAll() => Ok(await records.GetAll());
    [HttpGet("{id:int}")] public async Task<IActionResult> Get(int id) {
        var item=await records.Get(id); return item is null ? NotFound(new {message="Record not found."}) : Ok(item);
    }
    [HttpPost, Authorize(Roles="Teacher")]
    public async Task<IActionResult> Create(CreateRecordRequest request) {
        var id=int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (request is null || string.IsNullOrWhiteSpace(request.Title) || request.Title.Trim().Length < 2) return BadRequest();
        var item=await records.Create(request,id); return CreatedAtAction(nameof(Get),new {id=item.RecordId},item);
    }
    [HttpPut("{id:int}"), Authorize(Roles="Teacher")]
    public async Task<IActionResult> Update(int id,UpdateRecordRequest request) {
        if (request is null || string.IsNullOrWhiteSpace(request.Title) || request.Title.Trim().Length < 2) return BadRequest();
        var item=await records.Update(id,request); return item is null ? NotFound(new {message="Record not found."}) : Ok(item);
    }
    [HttpDelete("{id:int}"), Authorize(Roles="Teacher")]
    public async Task<IActionResult> Delete(int id) => await records.Delete(id) ? NoContent() : NotFound(new {message="Record not found."});
}
