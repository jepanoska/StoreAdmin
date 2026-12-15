using System.ComponentModel.DataAnnotations;

namespace StoreAdmin.Data.Entities;

/// <summary>Пользователь системы (для JWT-аутентификации).</summary>
public class User
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string Role { get; set; } = "Admin";

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
