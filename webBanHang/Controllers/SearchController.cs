using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text;
using webBanHang.Data;

namespace webBanHang.Controllers
{
    public class SearchController : Controller
    {
        private readonly AppDbContext _context;

        public SearchController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Suggest(string? keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return Json(new List<object>());
            }

            keyword = keyword.Trim();
            var normalizedKeyword = NormalizeText(keyword);

            var products = await _context.Products
                .AsNoTracking()
                .Include(p => p.Images)
                .Select(p => new
                {
                    p.ProductId,
                    p.Name,
                    p.Price,
                    p.Description,
                    p.ImageUrl,
                    FirstImage = p.Images
                        .OrderBy(i => i.ImageId)
                        .Select(i => i.ImageUrl)
                        .FirstOrDefault()
                })
                .ToListAsync();

            var result = products
                .Select(p => new
                {
                    p.ProductId,
                    p.Name,
                    p.Price,
                    ImageUrl = NormalizeImageUrl(
                        !string.IsNullOrWhiteSpace(p.FirstImage)
                            ? p.FirstImage
                            : p.ImageUrl
                    ),
                    Score = CalculateSearchScore(
                        p.Name,
                        p.Description,
                        keyword,
                        normalizedKeyword
                    )
                })
                .Where(x => x.Score > 0)
                .OrderByDescending(x => x.Score)
                .ThenBy(x => x.Name)
                .Take(8)
                .Select(x => new
                {
                    productId = x.ProductId,
                    name = x.Name,
                    imageUrl = x.ImageUrl,
                    price = x.Price,
                    priceText = string.Format(new CultureInfo("vi-VN"), "{0:N0} đ", x.Price)
                })
                .ToList();

            return Json(result);
        }

        private static string NormalizeImageUrl(string? imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
                return "/HinhAnh/no-image.png";

            imageUrl = imageUrl.Trim();

            if (imageUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                imageUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                return imageUrl;
            }

            if (!imageUrl.StartsWith("/"))
            {
                imageUrl = "/" + imageUrl;
            }

            return imageUrl.Replace("\\", "/");
        }

        private static int CalculateSearchScore(string? name, string? description, string keyword, string normalizedKeyword)
        {
            var score = 0;
            name ??= string.Empty;
            description ??= string.Empty;

            var normalizedName = NormalizeText(name);
            var normalizedDescription = NormalizeText(description);

            if (string.Equals(name, keyword, StringComparison.OrdinalIgnoreCase))
                score += 1000;

            if (string.Equals(normalizedName, normalizedKeyword, StringComparison.OrdinalIgnoreCase))
                score += 950;

            if (name.StartsWith(keyword, StringComparison.OrdinalIgnoreCase))
                score += 700;

            if (normalizedName.StartsWith(normalizedKeyword, StringComparison.OrdinalIgnoreCase))
                score += 650;

            if (name.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                score += 500;

            if (normalizedName.Contains(normalizedKeyword, StringComparison.OrdinalIgnoreCase))
                score += 450;

            if (description.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                score += 120;

            if (normalizedDescription.Contains(normalizedKeyword, StringComparison.OrdinalIgnoreCase))
                score += 100;

            return score;
        }

        private static string NormalizeText(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            text = text.Trim().ToLowerInvariant();
            text = text.Replace('đ', 'd').Replace('Đ', 'D');

            var normalizedString = text.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder();

            foreach (var c in normalizedString)
            {
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
        }
    }
}