using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop_Domain.Entities.Users;
public class RoleClaim
{
    [Key]
    public int ClaimId { get; set; }
    public int RoleId { get; set; }
    public string Key { get; set; }
    public string Value { get; set; }

    [ForeignKey("RoleId")]
    public Role Role { get; set; }
}