using InstitutoApp.Common.Interfaces;
using InstitutoApp.Data;
using InstitutoApp.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace InstitutoApp.Repository
{
    public class EstudianteRepository : IGenericRepository<Estudiante>
    {
        private readonly ApplicationDbContext _context;

        public EstudianteRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<Estudiante>> ObtenerTodosAsync()
        {
            return await _context.Estudiantes
                .AsNoTracking()
                .Where(e => e.Estado == true)
                .ToListAsync();
        }
        public async Task<Estudiante> ObtenerPorIdAsync(int id)
        {
            return await _context.Estudiantes
                .Where(e => e.Id == id && e.Estado == true)
                .SingleAsync();
        }
        public async Task<Estudiante> CrearAsync(Estudiante entity)
        {
            try
            {
                _context.Estudiantes.Add(entity);
                await _context.SaveChangesAsync();
                return entity;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public async Task<Estudiante> ActualizarAsync(Estudiante entity) 
        {
            try
            {
                _context.Estudiantes.Update(entity);
                await _context.SaveChangesAsync();
                return entity;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<bool> EliminarAsync(int id)
        {
            try
            {
                var estudiante = await _context.Estudiantes
                    .Where(e => e.Id == id && e.Estado == true)
                    .SingleOrDefaultAsync();

                if (estudiante == null)
                    return false;

                estudiante.Estado = false;
                _context.Estudiantes.Update(estudiante);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
