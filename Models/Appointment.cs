using System;
using System.Collections.Generic;

namespace Veterinaria.Models;

public partial class Appointment
{
    public int Id { get; set; }

    public DateOnly AppointmentDate { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public int PetId { get; set; }

    public int VeterinarianId { get; set; }

    public int StatusId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Pet Pet { get; set; } = null!;

    public virtual AppointmentStatus Status { get; set; } = null!;

    public virtual Treatment? Treatment { get; set; }

    public virtual Veterinarian Veterinarian { get; set; } = null!;
}
