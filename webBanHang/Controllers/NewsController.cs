using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webBanHang.Data;

namespace webBanHang.Controllers
{
    public class NewsController : Controller
    {
        private readonly AppDbContext _context;

        public NewsController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? sectionId, string? keyword)
        {
            var query = _context.NewsPosts
                .Include(x => x.NewsSection)
                .Where(x => x.IsVisible && x.Status == "published")
                .OrderByDescending(x => x.PublishedAt)
                .AsQueryable();

            if (sectionId.HasValue && sectionId.Value > 0)
            {
                query = query.Where(x => x.NewsSectionId == sectionId.Value);
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(x =>
                    x.Title.Contains(keyword) ||
                    (x.Summary != null && x.Summary.Contains(keyword)));
            }

            ViewBag.Sections = await _context.NewsSections
                .Where(x => x.IsActive)
                .OrderBy(x => x.Name)
                .ToListAsync();

            ViewBag.SelectedSectionId = sectionId;
            ViewBag.Keyword = keyword;

            var posts = await query.ToListAsync();
            return View(posts);
        }

        public async Task<IActionResult> Details(string slug)
        {
            if (string.IsNullOrWhiteSpace(slug))
            {
                return NotFound();
            }

            var post = await _context.NewsPosts
                .Include(x => x.NewsSection)
                .Include(x => x.NewsPostTags)
                    .ThenInclude(x => x.NewsTag)
                .FirstOrDefaultAsync(x =>
                    x.Slug == slug &&
                    x.IsVisible &&
                    x.Status == "published");

            if (post == null)
            {
                return NotFound();
            }

            var relatedPosts = await _context.NewsPosts
                .Include(x => x.NewsSection)
                .Where(x =>
                    x.Id != post.Id &&
                    x.IsVisible &&
                    x.Status == "published" &&
                    x.NewsSectionId == post.NewsSectionId)
                .OrderByDescending(x => x.PublishedAt)
                .Take(4)
                .ToListAsync();

            ViewBag.RelatedPosts = relatedPosts;

            return View("Detail", post);
        }
    }
}