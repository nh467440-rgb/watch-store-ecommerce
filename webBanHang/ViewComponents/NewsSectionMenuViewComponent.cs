using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webBanHang.Data;

namespace webBanHang.ViewComponents
{
    public class NewsSectionMenuViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;

        public NewsSectionMenuViewComponent(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var sections = await _context.NewsSections
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .ToListAsync();

            return View(sections);
        }
    }
}