using System;
using System.Collections.Generic;

namespace Veterinaria.Models;

public partial class Species
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<Breed> Breeds { get; set; } = new List<Breed>();
}
