using System;
using System.Collections.Generic;

namespace Veterinaria.Models;

public partial class Veterinarian
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string LicenseNumber { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual ICollection<VeterinarianSchedule> VeterinarianSchedules { get; set; } = new List<VeterinarianSchedule>();

    public virtual ICollection<Specialty> Specialties { get; set; } = new List<Specialty>();
}
