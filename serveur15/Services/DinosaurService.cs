using Microsoft.EntityFrameworkCore;
using serveur15.Data;
using serveur15.Models;

namespace serveur15.Services
{
    public class DinosaurService
    {
        private readonly serveur15Context _context;

        public DinosaurService(serveur15Context context)
        {
            _context = context;
        }
        private bool IsContextValid() => _context != null && _context.Zookeeper != null;

        public async Task<List<Dinosaur>?> GetAll()
        {
            if (!IsContextValid()) return null;

            return await _context.Dinosaur.ToListAsync();
        }

        public async Task<Dinosaur?> Create(Dinosaur dinosaur)
        {
            if (!IsContextValid()) return null;

            _context.Dinosaur.Add(dinosaur);
            await _context.SaveChangesAsync();

            return dinosaur;
        }

        public async Task<Dinosaur?> Get(int id)
        {
            if (!IsContextValid()) return null;

            return await _context.Dinosaur.FindAsync(id);
        }

        public async Task<bool> Delete(int id)
        {
            if (!IsContextValid()) return false;
            Dinosaur? dinosaur = await _context.Dinosaur.FindAsync(id);

            if (dinosaur == null) return false;

            _context.Dinosaur.Remove(dinosaur);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
