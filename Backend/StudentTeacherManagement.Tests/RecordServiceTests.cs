using Moq;
using Xunit;
using StudentTeacherManagement.API.Services;
using StudentTeacherManagement.API.DTOs;
namespace StudentTeacherManagement.Tests;
public class RecordServiceTests
{
    private readonly Mock<IRecordRepository> repo = new(MockBehavior.Strict);
    private static readonly RecordResponse Item = new(1,"Math",null,DateTime.UtcNow,null,"Teacher");
    private RecordService Service => new(repo.Object);
    [Fact] public async Task ReadAll() { repo.Setup(x=>x.GetAll()).ReturnsAsync(new List<RecordResponse>{Item}); Assert.Single(await Service.GetAll()); repo.Verify(x=>x.GetAll(),Times.Once); }
    [Fact] public async Task Empty() { repo.Setup(x=>x.GetAll()).ReturnsAsync(new List<RecordResponse>()); Assert.Empty(await Service.GetAll()); }
    [Fact] public async Task ReadOne() { repo.Setup(x=>x.Get(1)).ReturnsAsync(Item); Assert.Equal(Item,await Service.Get(1)); }
    [Fact] public async Task Missing() { repo.Setup(x=>x.Get(2)).ReturnsAsync((RecordResponse?)null); Assert.Null(await Service.Get(2)); }
    [Fact] public async Task InvalidId() { Assert.Null(await Service.Get(0)); Assert.False(await Service.Delete(-1)); repo.VerifyNoOtherCalls(); }
    [Fact] public async Task Create() { var r=new CreateRecordRequest("Math",null); repo.Setup(x=>x.Create(r,1)).ReturnsAsync(Item); Assert.Equal(Item,await Service.Create(r,1)); repo.Verify(x=>x.Create(r,1),Times.Once); }
    [Fact] public async Task NullCreate() { await Assert.ThrowsAsync<ArgumentNullException>(()=>Service.Create(null!,1)); repo.VerifyNoOtherCalls(); }
    [Theory][InlineData("")][InlineData(" ")][InlineData("a")] public async Task InvalidTitle(string title) { await Assert.ThrowsAsync<ArgumentException>(()=>Service.Create(new(title,null),1)); repo.VerifyNoOtherCalls(); }
    [Fact] public async Task Update() { var r=new UpdateRecordRequest("Math",null); repo.Setup(x=>x.Update(1,r)).ReturnsAsync(Item); Assert.Equal(Item,await Service.Update(1,r)); repo.Verify(x=>x.Update(1,r),Times.Once); }
    [Fact] public async Task UpdateMissing() { var r=new UpdateRecordRequest("Math",null); repo.Setup(x=>x.Update(2,r)).ReturnsAsync((RecordResponse?)null); Assert.Null(await Service.Update(2,r)); }
    [Fact] public async Task NullUpdate() { await Assert.ThrowsAsync<ArgumentNullException>(()=>Service.Update(1,null!)); }
    [Fact] public async Task Delete() { repo.Setup(x=>x.Delete(1)).ReturnsAsync(true); Assert.True(await Service.Delete(1)); repo.Verify(x=>x.Delete(1),Times.Once); }
    [Fact] public async Task DeleteMissing() { repo.Setup(x=>x.Delete(2)).ReturnsAsync(false); Assert.False(await Service.Delete(2)); }
    [Fact] public async Task ReadFailure() { repo.Setup(x=>x.GetAll()).ThrowsAsync(new InvalidOperationException()); await Assert.ThrowsAsync<InvalidOperationException>(()=>Service.GetAll()); }
    [Fact] public async Task CreateFailure() { var r=new CreateRecordRequest("Math",null); repo.Setup(x=>x.Create(r,1)).ThrowsAsync(new InvalidOperationException()); await Assert.ThrowsAsync<InvalidOperationException>(()=>Service.Create(r,1)); }
    [Fact] public async Task UpdateFailure() { var r=new UpdateRecordRequest("Math",null); repo.Setup(x=>x.Update(1,r)).ThrowsAsync(new InvalidOperationException()); await Assert.ThrowsAsync<InvalidOperationException>(()=>Service.Update(1,r)); }
    [Fact] public async Task DeleteFailure() { repo.Setup(x=>x.Delete(1)).ThrowsAsync(new InvalidOperationException()); await Assert.ThrowsAsync<InvalidOperationException>(()=>Service.Delete(1)); }
}
