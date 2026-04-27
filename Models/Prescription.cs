using System;
using System.Collections.Generic;

namespace Veterinaria.Models;

public partial class Prescription
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Dosage { get; set; } = null!;

    public string Frequency { get; set; } = null!;

    public int TreatmentId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Treatment Treatment { get; set; } = null!;
}
