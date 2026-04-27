using Microsoft.EntityFrameworkCore;
using Veterinaria.Data;
using Veterinaria.Models;
using Veterinaria.Responses;

namespace Veterinaria.Services;

public class OwnersService
{
    private readonly MysqlDbContext _context;
    private readonly EmailService _emailService;

    public OwnersService(MysqlDbContext context, EmailService emailService)
    {
        _context = context;
        _emailService = emailService;
    }

    // Método para traer lo datos de la tabla en la bd
    public async Task<ServiceResponse<IEnumerable<Owner>>> GetAllOwners()
    {
        var owners = await _context.owners.ToListAsync();
        return new ServiceResponse<IEnumerable<Owner>>()
        {
            Success = true,
            Data = owners
        };
    }

    // Método para crear el owner validando que su DNI y email sean únicos
    public async Task<ServiceResponse<Owner>> CreateOwner(Owner ownerCreate)
    {
        bool dni = await _context.owners.AnyAsync(oc => oc.Dni == ownerCreate.Dni);
        if (dni)
        {
            return new ServiceResponse<Owner>
            {
                Success = false,
                Message = "Ya existe ese número de documento"
            };
        }

        bool email = await _context.owners.AnyAsync(oc => oc.Email == ownerCreate.Email);
        if (email)
        {
            return new ServiceResponse<Owner>
            {
                Success = false,
                Message = "Ya existe ese correo"
            };
        }

        await _context.owners.AddAsync(ownerCreate);

        var result = await _context.SaveChangesAsync();

        bool emailSent = await _emailService.SendAsync(
            ownerCreate.Email,
            "Registro exitoso en Veterinaria",
            $"Hola {ownerCreate.Name}, tu registro fue exitoso."
        );

        if (emailSent)
        {
            return new ServiceResponse<Owner>
            {
                Success = true,
                Data = ownerCreate,
                Message = "Dueño creado y correo enviado correctamente"
            };
        }
        else
        {
            return new ServiceResponse<Owner>
            {
                Success = true,
                Data = ownerCreate,
                Message = "Dueño creado, pero no se pudo enviar correo"
            };
        }

        // return new ServiceResponse<Owner>
        // {
        //     Success = result > 0,
        //     Data = ownerCreate,
        //     Message = result > 0
        //         ? "Dueño creado con éxito"
        //         : "Problemas internos al guardar"
        // };
    }

    // Preguntar si ya existe el dni
    public async Task<bool> ExistsDni(string dni)
    {
        return await _context.owners.AnyAsync(o => o.Dni == dni);
    }

    // Preguntar si ya existe el email
    public async Task<bool> ExistsEmail(string email)
    {
        return await _context.owners.AnyAsync(o => o.Email == email);
    }

    // Método para eliminar el owner
    public async Task<ServiceResponse<Owner>> DeleteOwner(int id)
    {
        Owner owner = await _context.owners.FirstOrDefaultAsync(oc => oc.Id == id);
        if (owner == null)
        {
            return new ServiceResponse<Owner>()
            {
                Success = false,
                Message = "Ese dueño no existe"
            };
        }

        _context.Remove(owner);
        var result = await _context.SaveChangesAsync();
        if (result > 0)
        {
            return new ServiceResponse<Owner>()
            {
                Success = true,
                Message = "Dueño eliminado con éxito"
            };
        }

        return new ServiceResponse<Owner>()
        {
            Success = false,
            Message = "Problemas al eliminar"
        };
    }

    // Método para buscar el owner
    public async Task<ServiceResponse<Owner>> GetById(int id)
    {
        var owner = await _context.owners
            .FirstOrDefaultAsync(o => o.Id == id);

        if (owner == null)
        {
            return new ServiceResponse<Owner>
            {
                Success = false,
                Message = "Propietario no encontrado"
            };
        }

        return new ServiceResponse<Owner>
        {
            Success = true,
            Data = owner
        };
    }

    // Método para editar el owner
    public async Task<ServiceResponse<Owner>> UpdateOwner(int id, Owner ownerEdit)
    {
        var owner = await _context.owners
            .FirstOrDefaultAsync(o => o.Id == id);

        if (owner == null)
        {
            return new ServiceResponse<Owner>
            {
                Success = false,
                Message = "Propietario no existe"
            };
        }

        bool dniExists = await _context.owners.AnyAsync(o =>
            o.Dni == ownerEdit.Dni && o.Id != id);

        if (dniExists)
        {
            return new ServiceResponse<Owner>
            {
                Success = false,
                Message = "Ese DNI ya está registrado"
            };
        }

        bool emailExists = await _context.owners.AnyAsync(o =>
            o.Email == ownerEdit.Email && o.Id != id);

        if (emailExists)
        {
            return new ServiceResponse<Owner>
            {
                Success = false,
                Message = "Ese correo ya está registrado"
            };
        }

        owner.Name = ownerEdit.Name;
        owner.Dni = ownerEdit.Dni;
        owner.Phone = ownerEdit.Phone;
        owner.Email = ownerEdit.Email;

        await _context.SaveChangesAsync();

        return new ServiceResponse<Owner>
        {
            Success = true,
            Data = owner,
            Message = "Propietario actualizado"
        };
    }
}