using Microsoft.AspNetCore.Mvc;
using WorkingWithAzureFiles.Models;
using WorkingWithAzureFiles.Services;

namespace AzureFilesMvc.Controllers;

[Route("[controller]/[action]")]
public class FilesController : Controller
{
    private readonly IAzureFileShareService _files;

    public FilesController(IAzureFileShareService files) => _files = files;

    [HttpGet("/")]
    [HttpGet]
    public async Task<IActionResult> Index(string? dir = null)
    {
        var list = await _files.ListAsync(dir);
        return View(new FileListViewModel { CurrentDirectory = dir ?? "", Items = list });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(200_000_000)] // 200 MB, adjust as needed
    public async Task<IActionResult> Upload(string? dir, IFormFile? file, CancellationToken ct)
    {
        if (file == null || file.Length == 0)
        {
            TempData["Error"] = "Please choose a file.";
            return RedirectToAction(nameof(Index), new { dir });
        }

        await _files.UploadAsync(file, dir, ct);
        TempData["Message"] = $"Uploaded {file.FileName}.";
        return RedirectToAction(nameof(Index), new { dir });
    }

    [HttpGet]
    public async Task<IActionResult> Download(string name, string? dir)
    {
        var stream = await _files.DownloadAsync(name, dir);
        return File(stream, "application/octet-stream", name);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string name, string? dir)
    {
        await _files.DeleteAsync(name, dir);
        TempData["Message"] = $"Deleted {name}.";
        return RedirectToAction(nameof(Index), new { dir });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateDirectory(string newDirName, string? dir)
    {
        await _files.CreateDirectoryAsync(newDirName, dir);
        TempData["Message"] = $"Created folder {newDirName}.";
        return RedirectToAction(nameof(Index), new { dir });
    }
}
