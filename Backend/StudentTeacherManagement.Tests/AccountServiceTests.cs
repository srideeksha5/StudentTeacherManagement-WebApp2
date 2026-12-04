using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using StudentTeacherManagement.API.Data;
using StudentTeacherManagement.API.DTOs;
using StudentTeacherManagement.API.DatabaseModels;
using StudentTeacherManagement.API.Services;
using Xunit;
namespace StudentTeacherManagement.Tests;
public class AccountServiceTests {
    private static AppDbContext Db() => new(new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
    [Fact] public async Task Register_ValidInput_CreatesHashedPassword() {
        using var db=Db(); var pw=new Mock<IPasswordService>(); pw.Setup(x=>x.Hash("Password123!")).Returns("HASH");
        var token=new Mock<ITokenService>(); token.Setup(x=>x.Create(It.IsAny<User>())).Returns(new AuthResponse("jwt",DateTime.UtcNow.AddHours(2),1,"Test","t@x.com","Student"));
        var svc=new AccountService(db,pw.Object,token.Object);
        var result=await svc.Register(new("Test",new DateOnly(2000,1,1),"Student","T@X.COM","Password123!"));
        Assert.True(result.Ok); Assert.Equal("HASH",(await db.Users.SingleAsync()).PasswordHash);
    }
    [Fact] public async Task Register_DuplicateEmail_ReturnsConflict() {
        using var db=Db(); db.Users.Add(new User{Name="A",Email="a@x.com",Role="Student",PasswordHash="x"}); await db.SaveChangesAsync();
        var pw=new Mock<IPasswordService>(); var token=new Mock<ITokenService>();
        var svc=new AccountService(db,pw.Object,token.Object);
        var result=await svc.Register(new("B",new DateOnly(2000,1,1),"Student","a@x.com","Password123!"));
        Assert.False(result.Ok); Assert.Equal(1,await db.Users.CountAsync());
    }
    [Fact] public async Task Register_FutureDob_IsRejected() {
        using var db=Db(); var svc=new AccountService(db,new Mock<IPasswordService>().Object,new Mock<ITokenService>().Object);
        var result=await svc.Register(new("A",DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)),"Student","a@x.com","Password123!"));
        Assert.False(result.Ok);
    }
    [Fact] public async Task Login_InvalidPassword_ReturnsNull() {
        using var db=Db(); db.Users.Add(new User{Name="A",Email="a@x.com",Role="Student",PasswordHash="hash"}); await db.SaveChangesAsync();
        var pw=new Mock<IPasswordService>(); pw.Setup(x=>x.Verify("hash","bad")).Returns(false);
        var svc=new AccountService(db,pw.Object,new Mock<ITokenService>().Object);
        Assert.Null(await svc.Login(new("a@x.com","bad")));
    }
    [Fact] public async Task Login_ValidPassword_ReturnsToken() {
        using var db=Db(); db.Users.Add(new User{UserId=1,Name="A",Email="a@x.com",Role="Teacher",PasswordHash="hash"}); await db.SaveChangesAsync();
        var pw=new Mock<IPasswordService>(); pw.Setup(x=>x.Verify("hash","good")).Returns(true);
        var token=new Mock<ITokenService>(); token.Setup(x=>x.Create(It.IsAny<User>())).Returns(new AuthResponse("jwt",DateTime.UtcNow.AddHours(1),1,"A","a@x.com","Teacher"));
        var svc=new AccountService(db,pw.Object,token.Object);
        Assert.NotNull(await svc.Login(new("a@x.com","good")));
    }
}
