using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using WedHenho.Data;
using WedHenho.Models;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace WedHenho.Controllers
{
    public class UsersController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public UsersController(AppDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // 1. READ: Hiện danh sách
        public IActionResult Index()
        {
            var users = _context.Users.ToList();
            return View(users);
        }

        // 2. CREATE (GET)
        public IActionResult Create()
        {
            return View();
        }

        // 2. CREATE (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(User user, IFormFile profilePicture)
        {
            if (ModelState.IsValid)
            {
                if (profilePicture != null && profilePicture.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "users");
                    if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + profilePicture.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await profilePicture.CopyToAsync(fileStream);
                    }

                    // Đảm bảo Model User.cs có thuộc tính ProfilePicture
                    user.ProfilePicture = uniqueFileName;
                }

                _context.Users.Add(user);
                // ✅ Sửa lỗi: Thêm SaveChangesAsync() thay vì SaveChanges()
                await _context.SaveChangesAsync(); 
                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }

        // 3. UPDATE (GET)
        public IActionResult Edit(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null) return NotFound();
            return View(user);
        }

        // 3. UPDATE (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(User user, IFormFile profilePicture)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (profilePicture != null) 
                    {
                        string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "users");
                        string uniqueFileName = Guid.NewGuid().ToString() + "_" + profilePicture.FileName;
                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            await profilePicture.CopyToAsync(fileStream);
                        }
                        user.ProfilePicture = uniqueFileName;
                    }
                    
                    _context.Users.Update(user);
                    // ✅ Sửa lỗi: Thêm SaveChangesAsync()
                    await _context.SaveChangesAsync(); 
                }
                catch { return NotFound(); }
                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }

        // 4. DELETE
        public IActionResult Delete(int id)
        {
            var user = _context.Users.Find(id);
            if (user != null)
            {
                if (!string.IsNullOrEmpty(user.ProfilePicture))
                {
                    string filePath = Path.Combine(_webHostEnvironment.WebRootPath, "images", "users", user.ProfilePicture);
                    if (System.IO.File.Exists(filePath)) System.IO.File.Delete(filePath);
                }

                _context.Users.Remove(user);
                // Vì hàm Delete không dùng Task nên dùng SaveChanges() bình thường
                _context.SaveChanges(); 
            }
            return RedirectToAction(nameof(Index));
        }
    }
}