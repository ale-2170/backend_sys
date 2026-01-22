using backend_sys.DTOs;
using backend_sys.Interface;
using backend_sys.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace backend_sys.Service
{
    public class SnapshotService : ISnapshot
    {
        private readonly TempSysContext _context;
        public SnapshotService(TempSysContext _context)
        {
            this._context = _context;
        }
        public async Task<List<Snapshot>> GetAllAsync()
        {
            var snapshots = await _context.Snapshots.ToListAsync();
            return snapshots;
        }
        public async Task<Snapshot?> GetByIdAsync(int id)
        {
            var snapshot = await _context.Snapshots.FindAsync(id);
            if (snapshot == null) return null;

            return snapshot;

        }
        public async Task<Snapshot> TempPorTiempo(int minutos)
        {
            try
            {
                DateTime objetivo = DateTime.UtcNow.AddMinutes(-minutos);

                var dato = await _context.Snapshots
                    .OrderBy(t => Math.Abs(EF.Functions.DateDiffSecond(t.FechaHora, objetivo)))
                    .FirstOrDefaultAsync();

                return dato;
            }
            catch(Exception ex)
            {
                return null;
            } 
        }
        public async Task<string> CreateAsync(SnapshotDTO dto)
        {
            try
            {
                var snapshot = new Snapshot
                {
                    FechaHora = dto.FechaHora,
                    Temperatura = dto.Temperatura,
                    HumedadPorcentaje = dto.HumedadPorcentaje
                };
                _context.Snapshots.Add(snapshot);
                await _context.SaveChangesAsync();

                return "Ok";

            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        public async Task<string> DeleteAsync(int id)
        {
            try
            {
                var snapshot = await _context.Snapshots.FindAsync(id);
                if (snapshot == null) return "No se encontro el snapshot";
                _context.Snapshots.Remove(snapshot);
                await _context.SaveChangesAsync();
                return "Ok";
            }
            catch(Exception ex)
            {
                return ex.Message;
            }
        }
        public async Task<Snapshot> GetTempNow()
        {
            var tempNow = await _context.Snapshots
                .OrderByDescending(t => t.FechaHora).
                FirstAsync();

            return tempNow;
        }
    }
}

