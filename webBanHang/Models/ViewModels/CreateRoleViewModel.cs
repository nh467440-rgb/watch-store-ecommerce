using System.ComponentModel.DataAnnotations;

namespace webBanHang.Models.ViewModels
{
    public class CreateRoleViewModel
    {
        [Required]
        public string RoleName { get; set; }
    }
}