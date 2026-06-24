using InstitutoApp.Common.Interfaces;
using InstitutoApp.Data;
using InstitutoApp.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace InstitutoApp.Repository
{
    public class MatriculaRepository : IGenericRepository<Matricula>
    {
        private readonly ApplicationDbContext _context;

        public MatriculaRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Matricula>> ObtenerTodosAsync()
        {
            return await _context.Matriculas
                .Include(m => m.Estudiante)
                .Include(m => m.Curso)
                .AsNoTracking()
                .Where(m => m.Estado == true)
                .ToListAsync();
        }

        public async Task<Matricula> ObtenerPorIdAsync(int id)
        {
            return await _context.Matriculas
                .Include(m => m.Estudiante)
                .Include(m => m.Curso)
                .Where(m => m.Id == id && m.Estado == true)
                .SingleAsync();
        }

        public async Task<Matricula> CrearAsync(Matricula entity)
        {
            try
            {
                _context.Matriculas.Add(entity);
                await _context.SaveChangesAsync();
                return entity;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<Matricula> ActualizarAsync(Matricula entity)
        {
            try
            {
                _context.Matriculas.Update(entity);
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
                var matricula = await _context.Matriculas
                    .Where(m => m.Id == id && m.Estado == true)
                    .SingleOrDefaultAsync();
                if (matricula == null)
                    return false;
                matricula.Estado = false;
                _context.Matriculas.Update(matricula);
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
