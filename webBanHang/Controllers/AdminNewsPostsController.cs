using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using webBanHang.Data;
using webBanHang.Models;
using webBanHang.Models.Entities;
using webBanHang.Models.ViewModels;


namespace webBanHang.Controllers
{
    public class AdminNewsPostsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public AdminNewsPostsController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public async Task<IActionResult> Index(string? keyword, int? sectionId, string? status)
        {
            var query = _context.NewsPosts
                .Include(x => x.NewsSection)
                .OrderByDescending(x => x.CreatedAt)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(x => x.Title.Contains(keyword));
            }

            if (sectionId.HasValue && sectionId.Value > 0)
            {
                query = query.Where(x => x.NewsSectionId == sectionId.Value);
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(x => x.Status == status);
            }

            ViewBag.Sections = await _context.NewsSections
                .Where(x => x.IsActive)
                .ToListAsync();

            ViewBag.TotalPosts = await _context.NewsPosts.CountAsync();
            ViewBag.PublishedPosts = await _context.NewsPosts.CountAsync(x => x.Status == "published");
            ViewBag.TotalSections = await _context.NewsSections.CountAsync();
            ViewBag.TotalTags = await _context.NewsTags.CountAsync();

            return View(await query.ToListAsync());
        }

        public async Task<IActionResult> Create()
        {
            await LoadDropdownData();

            return View(new NewsPostCreateViewModel
            {
                PublishedAt = DateTime.Now
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NewsPostCreateViewModel model)
        {
            await LoadDropdownData();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string? fileName = null;
            if (model.ThumbnailFile != null)
            {
                fileName = await SaveImage(model.ThumbnailFile);
            }

            var post = new NewsPost
            {
                Title = model.Title,
                Slug = model.Slug,
                Summary = model.Summary,
                Content = model.Content,
                NewsSectionId = model.NewsSectionId,
                Status = model.Status,
                IsVisible = model.IsVisible,
                PublishedAt = model.PublishedAt,
                Thumbnail = fileName,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            _context.NewsPosts.Add(post);
            await _context.SaveChangesAsync();

            if (model.SelectedTagIds.Count > 0)
            {
                var postTags = model.SelectedTagIds
                    .Distinct()
                    .Select(tagId => new NewsPostTag
                    {
                        NewsPostId = post.Id,
                        NewsTagId = tagId
                    })
                    .ToList();

                _context.NewsPostTags.AddRange(postTags);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var post = await _context.NewsPosts
                .Include(x => x.NewsPostTags)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (post == null)
            {
                return NotFound();
            }

            await LoadDropdownData();

            var model = new NewsPostCreateViewModel
            {
                Id = post.Id,
                Title = post.Title,
                Slug = post.Slug,
                Summary = post.Summary,
                Content = post.Content,
                NewsSectionId = post.NewsSectionId,
                Status = post.Status,
                IsVisible = post.IsVisible,
                PublishedAt = post.PublishedAt,
                ExistingThumbnail = post.Thumbnail,
                SelectedTagIds = post.NewsPostTags.Select(x => x.NewsTagId).ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, NewsPostCreateViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            await LoadDropdownData();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var post = await _context.NewsPosts
                .Include(x => x.NewsPostTags)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (post == null)
            {
                return NotFound();
            }

            post.Title = model.Title;
            post.Slug = model.Slug;
            post.Summary = model.Summary;
            post.Content = model.Content;
            post.NewsSectionId = model.NewsSectionId;
            post.Status = model.Status;
            post.IsVisible = model.IsVisible;
            post.PublishedAt = model.PublishedAt;
            post.UpdatedAt = DateTime.Now;

            if (model.ThumbnailFile != null)
            {
                var newFileName = await SaveImage(model.ThumbnailFile);
                post.Thumbnail = newFileName;
            }

            _context.NewsPostTags.RemoveRange(post.NewsPostTags);

            if (model.SelectedTagIds != null && model.SelectedTagIds.Count > 0)
            {
                var newTags = model.SelectedTagIds
                    .Distinct()
                    .Select(tagId => new NewsPostTag
                    {
                        NewsPostId = post.Id,
                        NewsTagId = tagId
                    })
                    .ToList();

                _context.NewsPostTags.AddRange(newTags);
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Cập nhật bài viết thành công.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var post = await _context.NewsPosts.FindAsync(id);
            if (post == null)
            {
                return NotFound();
            }

            _context.NewsPosts.Remove(post);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> ToggleVisible(int id)
        {
            var post = await _context.NewsPosts.FindAsync(id);
            if (post == null)
            {
                return NotFound();
            }

            post.IsVisible = !post.IsVisible;
            post.UpdatedAt = DateTime.Now;

            if (!post.IsVisible)
            {
                post.Status = "hidden";
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadDropdownData()
        {
            ViewBag.Sections = new SelectList(
                await _context.NewsSections.Where(x => x.IsActive).ToListAsync(),
                "Id",
                "Name"
            );

            ViewBag.Tags = await _context.NewsTags
                .OrderBy(x => x.Name)
                .ToListAsync();
        }

        private async Task<string> SaveImage(IFormFile file)
        {
            var folder = Path.Combine(_environment.WebRootPath, "HinhAnh", "Post");

            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            var extension = Path.GetExtension(file.FileName);
            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(folder, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return fileName;
        }
        [HttpPost]
        public async Task<IActionResult> UploadEditorImage(IFormFile upload)
        {
            if (upload == null || upload.Length == 0)
            {
                return BadRequest(new { error = new { message = "Không có file ảnh được chọn." } });
            }

            var extension = Path.GetExtension(upload.FileName).ToLowerInvariant();
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

            if (!allowedExtensions.Contains(extension))
            {
                return BadRequest(new { error = new { message = "Chỉ chấp nhận file ảnh jpg, jpeg, png, gif, webp." } });
            }

            var folder = Path.Combine(_environment.WebRootPath, "HinhAnh", "Post");

            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(folder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await upload.CopyToAsync(stream);
            }

            var imageUrl = Url.Content($"~/HinhAnh/Post/{fileName}");

            return Json(new
            {
                url = imageUrl
            });
        }
    }
}