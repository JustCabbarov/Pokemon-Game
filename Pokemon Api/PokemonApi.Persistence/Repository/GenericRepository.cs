using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PokemonApi.Domain.Entities;
using PokemonApi.Domain.Repository;
using PokemonApi.Persistence.Data;

namespace PokemonApi.Persistence.Repository
{

    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity, new()
    {
        private readonly PokemonDbContext _context;
        private readonly DbSet<T> _dbSet;


        public GenericRepository(PokemonDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public async Task<T> AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
        
            return entity;

        }

        public async Task<T> DeleteAsync(int id)
        {
            var entity = await _dbSet.FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null)
                throw new Exception("Entity not found");



            entity.IsDeleted = true;
            _dbSet.Update(entity);
           
            return entity;
        }

        public async Task<List<T>> GetAllAsync()
        {
            var entities = await _dbSet.AsNoTracking().Where(e => !e.IsDeleted).ToListAsync();
            return entities;
        }

        public async Task<T> GetByIdAsync(int id)
        {
            var entity = await _dbSet.AsNoTracking().Where(e => !e.IsDeleted).FirstOrDefaultAsync(e => e.Id == id);
            if (entity == null)
            {
                throw new Exception("Entity not found");
            }
            return entity;
        }

        public async Task<T> UpdateAsync(T entity)
        {
            
                var existingEntity = await _dbSet.FindAsync(entity.Id); // ID-lə tapırsansa
                if (existingEntity == null)
                    throw new Exception("Entity tapılmadı");

                _context.Entry(existingEntity).CurrentValues.SetValues(entity);
                await _context.SaveChangesAsync();
            

            return existingEntity;
        }
    }
}
