using System.ComponentModel.DataAnnotations;

namespace CIDM4390Final.Models;

public class Guestlist
{
    public int Id { get; set; }
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Display(Name = "Opt in to mailer")]
    public bool MailerOptIn { get; set; }
}