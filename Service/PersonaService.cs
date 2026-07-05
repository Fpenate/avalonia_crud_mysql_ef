using System.Collections.Generic;
using System.Linq;
using crud_persona.Data;
using crud_persona.Models;
using Microsoft.EntityFrameworkCore;

namespace crud_persona.Service;

public class PersonaService
{
    private readonly AppDbContext _db =  new AppDbContext();

    public List<Persona> ObtenerPersonas()
    {
        return _db.Personas.AsNoTracking().ToList();
    }
    
    public void AgregaPersona(Persona persona)
    {
        _db.Personas.Add(persona);
        _db.SaveChanges();
    }

    public void ActualizaPersona(Persona persona)
    {
        using var context = new AppDbContext();
        context.Attach(persona);
        context.Entry(persona).State = EntityState.Modified;
        context.SaveChanges();
    }

    public void EliminaPersona(Persona persona)
    {
         var entidad = _db.Personas.FirstOrDefault(p => p.Id == persona.Id)
         ??_db.Personas.Find(persona.Id);

         if (entidad != null)
         {
             _db.Personas.Remove(entidad);
             _db.SaveChanges();
         }
    }
    
    
    
}