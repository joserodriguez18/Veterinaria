using System;
using System.Collections.Generic;

namespace Veterinaria.Models;

public partial class Treatment
{
    public int Id { get; set; }

    public string Diagnosis { get; set; } = null!;

    public string Observations { get; set; } = null!;

    public int AppointmentId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Appointment Appointment { get; set; } = null!;

    public virtual ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
}
