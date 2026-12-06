using Microsoft.AspNetCore.Authorization;
using StudentTeacherManagement.API.Controllers;
using Xunit;
namespace StudentTeacherManagement.Tests;
public class AuthorizationMetadataTests
{
 [Fact] public void ControllerRequiresAuthentication() => Assert.NotNull(typeof(RecordsController).GetCustomAttributes(typeof(AuthorizeAttribute),true).Single());
 [Theory][InlineData("Create")][InlineData("Update")][InlineData("Delete")]
 public void WritesRequireTeacher(string method) => Assert.Equal("Teacher",((AuthorizeAttribute)typeof(RecordsController).GetMethod(method)!.GetCustomAttributes(typeof(AuthorizeAttribute),true).Single()).Roles);
 [Theory][InlineData("Get")][InlineData("GetAll")]
 public void ReadsHaveNoTeacherRestriction(string method) => Assert.Empty(typeof(RecordsController).GetMethod(method)!.GetCustomAttributes(typeof(AuthorizeAttribute),true));
}
