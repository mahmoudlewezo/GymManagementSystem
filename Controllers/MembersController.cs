
using AutoMapper;
using GymManagementSystem.Data;
using GymManagementSystem.Models;
using GymManagementSystem.ViewModels.Members;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Controllers;

public class MembersController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly IWebHostEnvironment _environment;

    public MembersController(
        ApplicationDbContext context,
        IMapper mapper,
        IWebHostEnvironment environment)
    {
        _context = context;
        _mapper = mapper;
        _environment = environment;
    }

    // GET: Members
    public async Task<IActionResult> Index()
    {
        var members = await _context.Members
            .AsNoTracking()
            .OrderByDescending(m => m.JoinDate)
            .ToListAsync();

        return View(members);
    }

    // GET: Members/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
            return NotFound();

        var member = await _context.Members
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);

        if (member == null)
            return NotFound();

        return View(member);
    }

    // GET: Members/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Members/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MemberCreateViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        if (await _context.Members.AnyAsync(m => m.Email == model.Email))
        {
            ModelState.AddModelError(nameof(model.Email),
                "This email is already registered.");
        }

        if (await _context.Members.AnyAsync(m => m.Phone == model.Phone))
        {
            ModelState.AddModelError(nameof(model.Phone),
                "This phone number is already registered.");
        }

        if (!ModelState.IsValid)
            return View(model);

        var member = _mapper.Map<Member>(model);

        member.JoinDate = DateTime.Now;

        if (model.Photo != null)
        {
            var photoPath = await SavePhoto(model.Photo);

            if (photoPath == null)
            {
                ModelState.AddModelError(nameof(model.Photo),
                    "Invalid image. Allowed formats: JPG, JPEG, PNG, WEBP. Maximum size: 2 MB.");

                return View(model);
            }

            member.Photo = photoPath;
        }

        _context.Members.Add(member);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Member added successfully.";

        return RedirectToAction(nameof(Index));
    }

    // GET: Members/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var member = await _context.Members.FindAsync(id);

        if (member == null)
            return NotFound();

        var model = _mapper.Map<MemberEditViewModel>(member);

        return View(model);
    }

    // POST: Members/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MemberEditViewModel model)
    {
        if (id != model.Id)
            return NotFound();

        if (!ModelState.IsValid)
            return View(model);

        var member = await _context.Members.FindAsync(id);

        if (member == null)
            return NotFound();

        if (await _context.Members.AnyAsync(m =>
            m.Email == model.Email && m.Id != id))
        {
            ModelState.AddModelError(nameof(model.Email),
                "This email is already registered.");
        }

        if (await _context.Members.AnyAsync(m =>
            m.Phone == model.Phone && m.Id != id))
        {
            ModelState.AddModelError(nameof(model.Phone),
                "This phone number is already registered.");
        }

        if (!ModelState.IsValid)
        {
            model.ExistingPhoto = member.Photo;
            return View(model);
        }

        var oldPhoto = member.Photo;

        _mapper.Map(model, member);

        if (model.Photo != null)
        {
            var newPhoto = await SavePhoto(model.Photo);

            if (newPhoto == null)
            {
                ModelState.AddModelError(nameof(model.Photo),
                    "Invalid image. Allowed formats: JPG, JPEG, PNG, WEBP. Maximum size: 2 MB.");

                model.ExistingPhoto = oldPhoto;
                return View(model);
            }

            member.Photo = newPhoto;
            DeletePhoto(oldPhoto);
        }
        else
        {
            member.Photo = oldPhoto;
        }

        await _context.SaveChangesAsync();

        TempData["Success"] = "Member updated successfully.";

        return RedirectToAction(nameof(Index));
    }

    // GET: Members/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var member = await _context.Members
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);

        if (member == null)
            return NotFound();

        return View(member);
    }

    // POST: Members/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var member = await _context.Members.FindAsync(id);

        if (member == null)
            return NotFound();

        DeletePhoto(member.Photo);

        _context.Members.Remove(member);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Member deleted successfully.";

        return RedirectToAction(nameof(Index));
    }

    // Save uploaded photo
    private async Task<string?> SavePhoto(IFormFile photo)
    {
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

        var extension = Path.GetExtension(photo.FileName).ToLowerInvariant();

        if (!allowedExtensions.Contains(extension) ||
            photo.Length == 0 ||
            photo.Length > 2 * 1024 * 1024)
        {
            return null;
        }

        var uploadsFolder = Path.Combine(
            _environment.WebRootPath,
            "uploads",
            "members"
        );

        Directory.CreateDirectory(uploadsFolder);

        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadsFolder, fileName);

        await using var stream = new FileStream(filePath, FileMode.Create);

        await photo.CopyToAsync(stream);

        return $"/uploads/members/{fileName}";
    }

    // Delete uploaded photo
    private void DeletePhoto(string? photoPath)
    {
        if (string.IsNullOrWhiteSpace(photoPath))
            return;

        var fileName = Path.GetFileName(photoPath);

        var filePath = Path.Combine(
            _environment.WebRootPath,
            "uploads",
            "members",
            fileName
        );

        if (System.IO.File.Exists(filePath))
            System.IO.File.Delete(filePath);
    }
}
