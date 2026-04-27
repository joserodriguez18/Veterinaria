using System;
using System.Collections.Generic;

namespace Veterinaria.Models;

public partial class Owner
{
    public int Id { get; set; }

    public string Dni { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string Email { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<Pet> Pets { get; set; } = new List<Pet>();
}
