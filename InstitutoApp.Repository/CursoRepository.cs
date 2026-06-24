using InstitutoApp.Common.Interfaces;
using InstitutoApp.Data;
using InstitutoApp.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace InstitutoApp.Repository
{
    public class CursoRepository : IGenericRepository<Curso>
    {
        private readonly ApplicationDbContext _context;

        public CursoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Curso>> ObtenerTodosAsync()
        {
            return await _context.Cursos
                .AsNoTracking()
                .Where(c => c.Estado == true)
                .ToListAsync();
        }
        public async Task<Curso> ObtenerPorIdAsync(int id)
        {
            return await _context.Cursos
                .Where(c => c.Id == id && c.Estado == true)
                .SingleAsync();
        }
        public async Task<Curso> CrearAsync(Curso entity)
        {
            try
            {
                _context.Cursos.Add(entity);
                await _context.SaveChangesAsync();
                return entity;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<Curso> ActualizarAsync(Curso entity)
        {
            try
            {
                _context.Cursos.Update(entity);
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
                var curso = await _context.Cursos
                    .Where(c => c.Id == id && c.Estado == true)
                    .SingleOrDefaultAsync();

                if (curso == null)
                    return false;

                curso.Estado = false;
                _context.Cursos.Update(curso);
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
