using System;
using System.Collections.Generic;

namespace UserMangementSystem.Models;

public partial class TblAdmin
{
    public int AdminId { get; set; }

    public string UserName { get; set; } = null!;

    public string Password { get; set; } = null!;
}
