using Microsoft.EntityFrameworkCore;
using serveur15.Data;
using serveur15.Models;

namespace serveur15.Services
{
    public class ZookeeperService
    {
        private readonly serveur15Context _context;

        public ZookeeperService(serveur15Context context)
        {
            _context = context;
        }
        private bool IsContextValid() => _context != null && _context.Zookeeper != null;



        public async Task<List<Zookeeper>?> GetAll()
        {
            if (!IsContextValid()) return null;

            return await _context.Zookeeper.ToListAsync();
        }

        public async Task<Zookeeper?> Create(Zookeeper zookeeper)
        {
            if (!IsContextValid()) return null;

            _context.Zookeeper.Add(zookeeper);
            await _context.SaveChangesAsync();

            return zookeeper;
        }

        public async Task<bool> Delete(int id)
        {
            if (!IsContextValid()) return false;
            Zookeeper? zookeeper = await _context.Zookeeper.FindAsync(id);

            if (zookeeper == null) return false;

            _context.Zookeeper.Remove(zookeeper);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<Zookeeper?> Get(int id)
        {
            if (!IsContextValid()) return null;

            return await _context.Zookeeper.FindAsync(id);
        }
    }
}
