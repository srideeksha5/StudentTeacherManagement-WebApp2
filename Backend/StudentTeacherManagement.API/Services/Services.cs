
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StudentTeacherManagement.API.Data;
using StudentTeacherManagement.API.DTOs;
using UserEntity = StudentTeacherManagement.API.DatabaseModels.User;
using RecordEntity = StudentTeacherManagement.API.DatabaseModels.Record;

namespace StudentTeacherManagement.API.Services;

public interface IPasswordService
{
    string Hash(string password);
    bool Verify(string hash, string password);
}

public class PasswordService : IPasswordService
{
    private readonly PasswordHasher<string> _hasher = new();

    public string Hash(string password) =>
        _hasher.HashPassword("account", password);

    public bool Verify(string hash, string password) =>
        _hasher.VerifyHashedPassword("account", hash, password)
        != PasswordVerificationResult.Failed;
}

public interface ITokenService
{
    AuthResponse Create(UserEntity user);
}

public class TokenService(IConfiguration configuration) : ITokenService
{
    public AuthResponse Create(UserEntity user)
    {
        var section = configuration.GetSection("Jwt");
        var expiry = DateTime.UtcNow.AddHours(2);
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(section["Key"]!));

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Name, user.Name),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var token = new JwtSecurityToken(
            section["Issuer"],
            section["Audience"],
            claims,
            expires: expiry,
            signingCredentials: new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256));

        return new AuthResponse(
            new JwtSecurityTokenHandler().WriteToken(token),
            expiry,
            user.UserId,
            user.Name,
            user.Email,
            user.Role);
    }
}

public interface IAccountService
{
    Task<(bool Ok, string Message, AuthResponse? Data)> Register(RegisterRequest request);
    Task<AuthResponse?> Login(LoginRequest request);
}

public class AccountService(
    AppDbContext db,
    IPasswordService passwords,
    ITokenService tokens) : IAccountService
{
    public async Task<(bool Ok, string Message, AuthResponse? Data)> Register(RegisterRequest r)
    {
        if (r.DateOfBirth > DateOnly.FromDateTime(DateTime.UtcNow))
            return (false, "Date of birth cannot be in the future.", null);

        var email = r.Email.Trim().ToLowerInvariant();

        if (await db.Users.AnyAsync(x => x.Email == email))
            return (false, "Email is already registered.", null);

        var user = new UserEntity
        {
            Name = r.Name.Trim(),
            DateOfBirth = r.DateOfBirth,
            Role = r.Designation,
            Email = email,
            PasswordHash = passwords.Hash(r.Password),
            CreatedAtUtc = DateTime.UtcNow
        };

        db.Users.Add(user);
        await db.SaveChangesAsync();

        return (true, "Account created.", tokens.Create(user));
    }

    public async Task<AuthResponse?> Login(LoginRequest r)
    {
        var user = await db.Users.SingleOrDefaultAsync(
            x => x.Email == r.Email.Trim().ToLowerInvariant());

        return user is not null && passwords.Verify(user.PasswordHash, r.Password)
            ? tokens.Create(user)
            : null;
    }
}

public interface IRecordService
{
    Task<List<RecordResponse>> GetAll();
    Task<RecordResponse?> Get(int id);
    Task<RecordResponse> Create(CreateRecordRequest request, int userId);
    Task<RecordResponse?> Update(int id, UpdateRecordRequest request);
    Task<bool> Delete(int id);
}

public class RecordService(AppDbContext db) : IRecordService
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
