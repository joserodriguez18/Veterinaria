using Microsoft.EntityFrameworkCore;
using Veterinaria.Data;
using Veterinaria.Models;
using Veterinaria.Responses;

namespace Veterinaria.Services;

public class PetsService
{
    private readonly MysqlDbContext _context;

    public PetsService(MysqlDbContext context)
    {
        _context = context;
    }

    public async Task<ServiceResponse<IEnumerable<Pet>>> GetAllPets()
    {
        var pets = await _context.pets
            .Include(p => p.Owner)
            .Include(p => p.Breed)
            .ThenInclude(b => b.Specie)
            .ToListAsync();

        return new ServiceResponse<IEnumerable<Pet>>
        {
            Success = true,
            Data = pets
        };
    }

    public async Task<ServiceResponse<Pet>> CreatePet(Pet pet)
    {
        await _context.pets.AddAsync(pet);
        var result = await _context.SaveChangesAsync();
        await _context.Entry(pet).Reference(x => x.Owner).LoadAsync();
        await _context.Entry(pet).Reference(x => x.Breed).LoadAsync();
        await _context.Entry(pet.Breed).Reference(x => x.Specie).LoadAsync();
        return new ServiceResponse<Pet>
        {
            Success = result > 0,
            Data = pet,
            Message = result > 0 ? "Mascota creada con éxito" : "Error al guardar"
        };
    }

    public async Task<ServiceResponse<Pet>> GetById(int id)
    {
        var pet = await _context.pets
            .Include(p => p.Breed)
            .ThenInclude(b => b.Specie)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pet == null)
            return new ServiceResponse<Pet>
            {
                Success = false,
                Message = "Mascota no encontrada"
            };

        return new ServiceResponse<Pet>
        {
            Success = true,
            Data = pet
        };
    }


    public async Task<ServiceResponse<Pet>> UpdatePet(int id, Pet model)
    {
        var pet = await _context.pets.FindAsync(id);

        if (pet == null)
            return new ServiceResponse<Pet>
            {
                Success = false,
                Message = "Mascota no encontrada"
            };

        pet.Name = model.Name;
        pet.Age = model.Age;
        pet.Weight = model.Weight;
        pet.Sex = model.Sex;
        pet.OwnerId = model.OwnerId;
        pet.BreedId = model.BreedId;

        await _context.SaveChangesAsync();

        return new ServiceResponse<Pet>
        {
            Success = true,
            Data = pet,
            Message = "Mascota actualizada"
        };
    }

    public async Task<ServiceResponse<Pet>> DeletePet(int id)
    {
        var pet = await _context.pets.FindAsync(id);

        if (pet == null)
            return new ServiceResponse<Pet>
            {
                Success = false,
                Message = "Mascota no encontrada"
            };

        _context.pets.Remove(pet);
        await _context.SaveChangesAsync();

        return new ServiceResponse<Pet>
        {
            Success = true,
            Message = "Mascota eliminada"
        };
    }

    public async Task<IEnumerable<Owner>> GetOwners()
    {
        return await _context.owners.ToListAsync();
    }

    public async Task<IEnumerable<Species>> GetSpecies()
    {
        return await _context.species.ToListAsync();
    }

    public async Task<IEnumerable<Breed>> GetBreedsBySpecies(int id)
    {
        return await _context.breeds
            .Where(b => b.SpecieId == id)
            .ToListAsync();
    }
}