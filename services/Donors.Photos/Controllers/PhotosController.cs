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
}
