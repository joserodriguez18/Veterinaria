using System;
using System.Collections.Generic;

namespace Veterinaria.Models;

public partial class VeterinarianSchedule
{
    public int Id { get; set; }

    public int VeterinarianId { get; set; }

    public string? DayOfWeek { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Veterinarian Veterinarian { get; set; } = null!;
}
