using System;
using System.Collections.Generic;

namespace MDIndiaTask.Models;

public partial class CustomerAddress
{
    public int AddressId { get; set; }

    public int CustomerId { get; set; }

    public string Address { get; set; } = null!;

    public string Pincode { get; set; } = null!;

    public string? City { get; set; }

    public string? State { get; set; }

    public string? Country { get; set; }

    public virtual Customer Customer { get; set; } = null!;
}
