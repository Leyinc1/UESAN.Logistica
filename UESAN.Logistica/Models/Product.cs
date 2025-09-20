using System;
using System.Collections.Generic;

namespace UESAN.Logistica.Models;

public partial class Product
{
    public int Id { get; set; }

    public string? Description { get; set; }

    public decimal? Unitprice { get; set; }
}
