using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;

namespace ASPdotNETcourse.Controllers
{
    [Route("api/files")]
    [ApiController]
    public class FilesController : ControllerBase
    {

        private readonly FileExtensionContentTypeProvider contentTypeProvider;

        public FilesController(FileExtensionContentTypeProvider contentTypeProvider)
        {
            this.contentTypeProvider = contentTypeProvider;
        }

        [HttpGet("{fileId}")]
        public ActionResult GetFile(string fileId)
        {
            var path = "GrindewaldFirstHike.jpg";
            if (!System.IO.File.Exists(path))
            {
                return NotFound();
            }

            if (!contentTypeProvider.TryGetContentType(path, out var contentType))
            {
                contentType = "application/octet-stream"; // this is a default for arbitrary binary data.
            }

            var bytes = System.IO.File.ReadAllBytes(path);

            // FileStreamResult, PhysicalFileResult, VirtualFileResult, FileResult...
            return File(bytes, contentType, Path.GetFileName(path)); // File() a wrapper above the 4 mentioned result classes.
        }
    }
}
