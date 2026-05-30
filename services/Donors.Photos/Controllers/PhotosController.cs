using Donors.Photos.Dto;
using Donors.Shared.Storage.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Donors.Photos.Controllers;

[ApiController, Route("api/photos"), Authorize]
public sealed class PhotosController : ControllerBase
{
    private readonly IPhotoRepository _repo;
    public PhotosController(IPhotoRepository repo) => _repo = repo;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PhotoDto>>> List([FromQuery] string donorId, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(donorId)) return BadRequest();
        var photos = await _repo.GetByDonorAsync(donorId, ct);
        return Ok(photos.Select(PhotoDto.FromDomain).ToArray());
    }

    [HttpPost]
    [Microsoft.AspNetCore.Mvc.RequestSizeLimit(10 * 1024 * 1024)]
    public async Task<ActionResult<PhotoDto>> Upload(
        [FromForm] IFormFile file,
        [FromForm] string donorId,
        [FromForm] Donors.Shared.Storage.Models.PhotoCategory category,
        [FromForm] int orderIndex,
        CancellationToken ct)
    {
        if (file is null || file.Length == 0) return BadRequest();
        if (string.IsNullOrWhiteSpace(donorId)) return BadRequest();

        using var s = file.OpenReadStream();
        var saved = await _repo.UploadAsync(donorId, category, orderIndex,
            s, file.FileName, file.ContentType ?? "application/octet-stream", ct);
        var dto = PhotoDto.FromDomain(saved);
        return Created($"/api/photos/{saved.Id}", dto);
    }

    [HttpGet("{id}/content")]
    public async Task<IActionResult> Content(string id, CancellationToken ct)
    {
        var meta = await _repo.GetByIdAsync(id, ct);
        if (meta is null) return NotFound();
        var stream = await _repo.OpenContentAsync(id, ct);
        if (stream is null) return NotFound();
        return File(stream, meta.ContentType ?? "application/octet-stream");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id, CancellationToken ct)
        => (await _repo.DeleteAsync(id, ct)) ? NoContent() : NotFound();
}
