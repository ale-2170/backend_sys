using backend_sys.DTOs;
using backend_sys.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface ISnapshot
{
    Task<List<Snapshot>> GetAllAsync();
    Task<Snapshot> GetTempNow();
    Task<Snapshot?> GetByIdAsync(int id);
    Task<string> CreateAsync(SnapshotDTO snapshot);
    //Task<string?> UpdateAsync(int id, SnapshotDTO snapshot);
    Task<Snapshot> TempPorTiempo(int minutos);
    Task<string> DeleteAsync(int id);
}