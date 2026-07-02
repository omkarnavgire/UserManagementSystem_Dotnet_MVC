using System;
using System.Collections.Generic;

namespace UserMangementSystem.Models;

public partial class TblUser
{
    public int UserId { get; set; }

    public string UserName { get; set; } = null!;

    public string? Gender { get; set; }

    public DateOnly? BirthDate { get; set; }

    public string EmailAddress { get; set; } = null!;

    public string? MobileNumber { get; set; }

    public int RoleId { get; set; }

    public string? ProfilePhoto { get; set; }

    public string? LocalAddress { get; set; }

    public DateTime RegistrationDate { get; set; }

    public bool IsActive { get; set; }

    public string Password { get; set; } = null!;

    public virtual TblRole Role { get; set; } = null!;
}
