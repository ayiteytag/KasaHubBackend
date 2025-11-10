using Microsoft.AspNetCore.Mvc;
using System.IO;

namespace KasaHubBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MediaController : ControllerBase
    {
        private readonly IWebHostEnvironment _environment;

        public MediaController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        [HttpPost("upload/audio")]
        public async Task<IActionResult> UploadAudio([FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            // Only allow audio file types
            var allowedExtensions = new[] { ".mp3", ".wav", ".m4a" };
            var ext = Path.GetExtension(file.FileName).ToLower();

            if (!allowedExtensions.Contains(ext))
                return BadRequest("Unsupported file type. Please upload an audio file (.mp3, .wav, .m4a)");

            // Create uploads directory if not exist
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "audio");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            // Unique file name
            var uniqueFileName = $"{Guid.NewGuid()}{ext}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            // Save file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Generate accessible URL
            var fileUrl = $"{Request.Scheme}://{Request.Host}/uploads/audio/{uniqueFileName}";

            return Ok(new { Url = fileUrl });
        }
    }
}
