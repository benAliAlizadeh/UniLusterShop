using System.ComponentModel.DataAnnotations;

namespace Shop_Domain.Entities.Users;
public class Role
{
    [Key]
    public int RoleId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; }

    [Required]
    [MaxLength(100)]
    public string DisplayTitle { get; set; }

    public List<User> Users { get; set; }
    public List<RoleClaim> RoleClaims { get; set; }
}