using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Veterinaria.Data;
using Veterinaria.Models;

namespace Veterinaria.Controllers;

public class HomeController : Controller
{
    private readonly MysqlDbContext _context;

    public HomeController(MysqlDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        ViewBag.TotalOwners = _context.owners.Count();
        ViewBag.TotalPets = _context.pets.Count();
        ViewBag.TotalVeterinarians = _context.veterinarians.Count();

        var today = DateOnly.FromDateTime(DateTime.Now);

        ViewBag.TodayAppointments =
            _context.appointments.Count(a => a.AppointmentDate == today);

        return View();
    }
}
