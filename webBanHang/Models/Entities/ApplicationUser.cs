using Microsoft.AspNetCore.Identity;

namespace webBanHang.Models.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Avatar { get; set; } = string.Empty;
        public string ShippingRegion { get; set; } = string.Empty;
        public string ShippingCity { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<Banner> CreatedBanners { get; set; } = new List<Banner>();
        public virtual ICollection<Banner> UpdatedBanners { get; set; } = new List<Banner>();

        public virtual ICollection<PopupSetting> CreatedPopupSettings { get; set; } = new List<PopupSetting>();
        public virtual ICollection<PopupSetting> UpdatedPopupSettings { get; set; } = new List<PopupSetting>();

        public virtual ICollection<ContactInfo> CreatedContactInfos { get; set; } = new List<ContactInfo>();
        public virtual ICollection<ContactInfo> UpdatedContactInfos { get; set; } = new List<ContactInfo>();

        public virtual ICollection<ShippingFee> CreatedShippingFees { get; set; } = new List<ShippingFee>();
        public virtual ICollection<ShippingFee> UpdatedShippingFees { get; set; } = new List<ShippingFee>();
        public virtual ICollection<NewsPost> CreatedNewsPosts { get; set; } = new List<NewsPost>();
        public virtual ICollection<NewsPost> UpdatedNewsPosts { get; set; } = new List<NewsPost>();

        public virtual ICollection<NewsSection> CreatedNewsSections { get; set; } = new List<NewsSection>();
        public virtual ICollection<NewsSection> UpdatedNewsSections { get; set; } = new List<NewsSection>();

        public virtual ICollection<AboutPage> CreatedAboutPages { get; set; } = new List<AboutPage>();
        public virtual ICollection<AboutPage> UpdatedAboutPages { get; set; } = new List<AboutPage>();

        public virtual ICollection<AboutPageImage> CreatedAboutPageImages { get; set; } = new List<AboutPageImage>();
        public virtual ICollection<AboutPageImage> UpdatedAboutPageImages { get; set; } = new List<AboutPageImage>();
        public virtual ICollection<ContactMessage> ReadContactMessages { get; set; } = new List<ContactMessage>();
        public virtual ICollection<ContactMessage> RepliedContactMessages { get; set; } = new List<ContactMessage>();
    }
}