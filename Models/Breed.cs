using System;
using System.Collections.Generic;

namespace Veterinaria.Models;

public partial class Breed
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int SpecieId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<Pet> Pets { get; set; } = new List<Pet>();

    public virtual Species Specie { get; set; } = null!;
}
