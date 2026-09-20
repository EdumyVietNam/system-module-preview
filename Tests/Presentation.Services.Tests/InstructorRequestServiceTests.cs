using System.Linq.Expressions;
using Moq;
using Presentation.Common.Constants;
using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Services;
using Xunit;

namespace Presentation.Services.Tests;

public class InstructorRequestServiceTests
{
    [Fact]
    public void GetByUserGroupedByStatus_UsesGenericRepositoryAndIncludesApplicantDetails()
    {
        var requests = new List<InstructorRequest>
        {
            new()
            {
                Id = 10,
                Code = "REQ-10",
                Description = "Teaching experience",
                UserId = "user-1",
                RequestStatus = 0,
                Status = GeneralStatus.Active
            },
            new() { Id = 9, UserId = "user-1", RequestStatus = 2, Note = "More documents needed" },
            new() { Id = 8, UserId = "user-2", RequestStatus = 1 }
        };
        var requestRepository = new Mock<IInstructorRequestRepository>();
        requestRepository.Setup(x => x.GetMany(
                It.IsAny<Expression<Func<InstructorRequest, bool>>>(),
                It.IsAny<Func<IQueryable<InstructorRequest>, IOrderedQueryable<InstructorRequest>>>()))
            .Returns((Expression<Func<InstructorRequest, bool>> predicate,
                Func<IQueryable<InstructorRequest>, IOrderedQueryable<InstructorRequest>>? orderBy) =>
                requests.Where(predicate.Compile()).ToList());

        var userRepository = new Mock<IApplicationUserRepository>();
        userRepository.Setup(x => x.GetMany(
                It.IsAny<Expression<Func<ApplicationUser, bool>>>(),
                It.IsAny<Func<IQueryable<ApplicationUser>, IOrderedQueryable<ApplicationUser>>>()))
            .Returns((Expression<Func<ApplicationUser, bool>> predicate,
                Func<IQueryable<ApplicationUser>, IOrderedQueryable<ApplicationUser>>? orderBy) =>
                new[] { new ApplicationUser { Id = "user-1", FullName = "Applicant", Email = "applicant@example.com" } }
                    .Where(predicate.Compile()).ToList());

        var service = new InstructorRequestService(requestRepository.Object, userRepository.Object);
        var result = service.GetByUserGroupedByStatus("user-1");

        Assert.Single(result.Pending);
        Assert.Empty(result.Approved);
        Assert.Single(result.Denied);
        Assert.Equal("REQ-10", result.Pending[0].Code);
        Assert.Equal("Teaching experience", result.Pending[0].Description);
        Assert.Equal("Applicant", result.Pending[0].UserFullName);
        Assert.Equal("applicant@example.com", result.Pending[0].UserEmail);
        Assert.Equal("More documents needed", result.Denied[0].Note);
    }
}
