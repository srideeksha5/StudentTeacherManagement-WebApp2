using Microsoft.EntityFrameworkCore;
using StudentTeacherManagement.API.Data;
using StudentTeacherManagement.API.DTOs;
using RecordEntity = StudentTeacherManagement.API.DatabaseModels.Record;
namespace StudentTeacherManagement.API.Services;
public interface IRecordRepository
{
    Task<List<RecordResponse>> GetAll();
    Task<RecordResponse?> Get(int id);
    Task<RecordResponse> Create(CreateRecordRequest request, int userId);
    Task<RecordResponse?> Update(int id, UpdateRecordRequest request);
    Task<bool> Delete(int id);
}

public class RecordRepository(AppDbContext db) : IRecordRepository
{
    public async Task<List<RecordResponse>> GetAll() =>
        await db.Records
            .Include(x => x.CreatedByUser)
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new RecordResponse(
                x.RecordId,
                x.Title,
                x.Description,
                x.CreatedAtUtc,
                x.UpdatedAtUtc,
                x.CreatedByUser!.Name))
            .ToListAsync();

    public async Task<RecordResponse?> Get(int id) =>
        await db.Records
            .Include(x => x.CreatedByUser)
            .Where(x => x.RecordId == id)
            .Select(x => new RecordResponse(
                x.RecordId,
                x.Title,
                x.Description,
                x.CreatedAtUtc,
                x.UpdatedAtUtc,
                x.CreatedByUser!.Name))
            .SingleOrDefaultAsync();

    public async Task<RecordResponse> Create(CreateRecordRequest r, int userId)
    {
        var entity = new RecordEntity
        {
            Title = r.Title.Trim(),
            Description = r.Description?.Trim(),
            CreatedByUserId = userId,
            CreatedAtUtc = DateTime.UtcNow
        };

        db.Records.Add(entity);
        await db.SaveChangesAsync();

        await db.Entry(entity)
            .Reference(x => x.CreatedByUser)
            .LoadAsync();

        return new RecordResponse(
            entity.RecordId,
            entity.Title,
            entity.Description,
            entity.CreatedAtUtc,
            entity.UpdatedAtUtc,
            entity.CreatedByUser!.Name);
    }

    public async Task<RecordResponse?> Update(int id, UpdateRecordRequest r)
    {
        var entity = await db.Records
            .Include(x => x.CreatedByUser)
            .SingleOrDefaultAsync(x => x.RecordId == id);

        if (entity is null)
            return null;

        entity.Title = r.Title.Trim();
        entity.Description = r.Description?.Trim();
        entity.UpdatedAtUtc = DateTime.UtcNow;

        await db.SaveChangesAsync();

        return new RecordResponse(
            entity.RecordId,
            entity.Title,
            entity.Description,
            entity.CreatedAtUtc,
            entity.UpdatedAtUtc,
            entity.CreatedByUser!.Name);
    }

    public async Task<bool> Delete(int id)
    {
        var entity = await db.Records.FindAsync(id);

        if (entity is null)
            return false;

        db.Records.Remove(entity);
        await db.SaveChangesAsync();

        return true;
    }
}
