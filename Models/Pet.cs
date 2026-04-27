using System;
using System.Collections.Generic;

namespace Veterinaria.Models;

public partial class Pet
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int Age { get; set; }

    public decimal  Weight { get; set; }

    public string Sex { get; set; } = null!;

    public int BreedId { get; set; }

    public int OwnerId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual Breed Breed { get; set; } = null!;

    public virtual Owner Owner { get; set; } = null!;
}
