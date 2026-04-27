using Microsoft.AspNetCore.Mvc;
using Veterinaria.Models;
using Veterinaria.Services;

namespace Veterinaria.Controllers;

public class OwnersController : Controller
{
    private readonly OwnersService _ownersService;

    public OwnersController(OwnersService ownersService)
    {
        _ownersService = ownersService;
    }

    // Listar los Owners
    public async Task<IActionResult> Index()
    {
        var owners = await _ownersService.GetAllOwners();
        return View(owners.Data);
    }

    // Validar el DNI, sin recargar la página
    [HttpGet]
    public async Task<IActionResult> ValidateDni(string dni)
    {
        bool exists = await _ownersService.ExistsDni(dni);
        return Json(new { exists });
    }

    // Validar el email, sin recargar la página
    [HttpGet]
    public async Task<IActionResult> ValidateEmail(string email)
    {
        bool exists = await _ownersService.ExistsEmail(email);
        return Json(new { exists });
    }

    // Crear el owner por medio de ajax, para enviar datos sin recargar la web
    [HttpPost]
    public async Task<IActionResult> CreateAjax([FromBody] Owner owner)
    {
        var result = await _ownersService.CreateOwner(owner);
        return Json(new
        {
            success = result.Success,
            data = result.Data,
            message = result.Message
        });
    }

    // Eliminar owner con ajax
    [HttpDelete]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _ownersService.DeleteOwner(id);
        return Json(result);
    }
    
    //Obtener por Id
    [HttpGet]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _ownersService.GetById(id);
        return Json(result);
    }
    
    // Editar owner con ajax
    [HttpPut]
    public async Task<IActionResult> EditAjax(int id, [FromBody] Owner owner)
    {
        var result = await _ownersService.UpdateOwner(id, owner);
        return Json(result);
    }
}