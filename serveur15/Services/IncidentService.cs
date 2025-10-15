using serveur15.Data;
using serveur15.Models;

namespace serveur15.Services
{
    public class IncidentService
    {
        private readonly serveur15Context _context;

        public IncidentService(serveur15Context context)
        {
            _context = context;
        }

        private bool IsContextValid() => _context != null && _context.Zookeeper != null;

        public async Task<Incident?> Create(Incident incident)
        {
            if (!IsContextValid()) return null;

            _context.Incident.Add(incident);
            await _context.SaveChangesAsync();

            return incident;
        }
        public async Task<bool> Delete(int id)
        {
            if (!IsContextValid()) return false;
            Incident? incident = await _context.Incident.FindAsync(id);

            if (incident == null) return false;

            _context.Incident.Remove(incident);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
