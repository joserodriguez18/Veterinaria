using Microsoft.AspNetCore.Mvc;
using Veterinaria.Models;
using Veterinaria.Services;

namespace Veterinaria.Controllers;

public class PetsController : Controller
{
    private readonly PetsService _petsService;

    public PetsController(PetsService petsService)
    {
        _petsService = petsService;
    }

    public async Task<IActionResult> Index()
    {
        var pets = await _petsService.GetAllPets();

        ViewBag.Owners = await _petsService.GetOwners();
        ViewBag.Species = await _petsService.GetSpecies();

        return View(pets.Data);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAjax([FromBody] Pet pet)
    {
        var result = await _petsService.CreatePet(pet);
        var data = result.Data;

        return Json(new
        {
            success = result.Success,
            message = result.Message,
            data = new
            {
                data.Id,
                data.Name,
                data.Age,
                data.Weight,
                data.Sex,
                OwnerName = data.Owner.Name,
                BreedName = data.Breed.Name,
                SpeciesName = data.Breed.Specie.Name
            }
        });
    }

    [HttpGet]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _petsService.GetById(id);

        if (!result.Success)
            return Json(result);

        var pet = result.Data;

        return Json(new
        {
            success = true,
            data = new
            {
                pet.Id,
                pet.Name,
                pet.Age,
                pet.Weight,
                pet.Sex,
                pet.OwnerId,
                pet.BreedId,
                SpeciesId = pet.Breed.SpecieId
            }
        });
    }

    [HttpPut]
    public async Task<IActionResult> EditAjax(int id, [FromBody] Pet pet)
    {
        var result = await _petsService.UpdatePet(id, pet);
        return Json(result);
    }

    [HttpDelete]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _petsService.DeletePet(id);
        return Json(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetBreeds(int id)
    {
        var breeds = await _petsService.GetBreedsBySpecies(id);
        return Json(breeds);
    }
}