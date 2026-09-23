using System.Linq.Expressions;
using Moq;
using Presentation.Common.Constants;
using Presentation.Context.DTOs.Pagination;
using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;
using Presentation.Services.interfaces;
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

        var service = new InstructorRequestService(
            requestRepository.Object,
            userRepository.Object,
            Mock.Of<IUserDocumentService>(),
            Mock.Of<IProvinceService>(),
            Mock.Of<ICatOccupationService>(),
            Mock.Of<ICatLevelService>(),
            Mock.Of<ICatInstructorApplicationRequirementService>());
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

    [Fact]
    public void GetPagination_ReturnsCatalogObjectsAndNonDeletedDocumentsFromServices()
    {
        var requestRepository = CreateRepositoryMock(new[]
        {
            new InstructorRequest
            {
                Id = 10,
                Code = "REQ-10",
                UserId = "user-1",
                Status = GeneralStatus.Active,
                CreatedAt = DateTime.UtcNow
            }
        });
        var userRepository = CreateRepositoryMock(new[]
        {
            new ApplicationUser
            {
                Id = "user-1",
                FullName = "Applicant",
                ProvinceId = 1,
                OccupationId = 2,
                LevelId = 3,
                Status = GeneralStatus.Active
            }
        });
        var documentService = CreateServiceMock(new[]
        {
            new UserDocument
            {
                Id = 20,
                UserId = "user-1",
                ApplicationTypeId = 4,
                FileName = "degree.pdf",
                FileUrl = "users/user-1/degree.pdf",
                Status = GeneralStatus.Active,
                UploadedAt = DateTime.UtcNow
            },
            new UserDocument
            {
                Id = 21,
                UserId = "user-1",
                ApplicationTypeId = 4,
                FileUrl = "users/user-1/deleted.pdf",
                Status = GeneralStatus.Deleted
            }
        });
        var provinceService = CreateServiceMock(new[]
        {
            new CAT_Province { Id = 1, Code = "P01", Name = "Province" }
        });
        var occupationService = CreateServiceMock(new[]
        {
            new CAT_Occupation { Id = 2, Code = "O02", Name = "Teacher" }
        });
        var levelService = CreateServiceMock(new[]
        {
            new CAT_Level { Id = 3, Code = "L03", Name = "Bachelor" }
        });
        var requirementService = CreateServiceMock(new[]
        {
            new CAT_InstructorApplicationRequirement { Id = 4, Code = "DEGREE", Name = "Degree" }
        });

        var service = new InstructorRequestService(
            requestRepository.Object,
            userRepository.Object,
            documentService.Object,
            provinceService.Object,
            occupationService.Object,
            levelService.Object,
            requirementService.Object);

        var result = service.GetPagination(new PagingRequest { PageNumber = 1, PageSize = 10 });

        var record = Assert.Single(result.Records!);
        Assert.NotNull(record.User);
        Assert.Equal("Province", record.User!.Province?.Name);
        Assert.Equal("Teacher", record.User.Occupation?.Name);
        Assert.Equal("Bachelor", record.User.Level?.Name);
        var document = Assert.Single(record.User.Documents);
        Assert.Equal("users/user-1/degree.pdf", document.FileUrl);
        Assert.Equal("Degree", document.ApplicationType?.Name);

        provinceService.Verify(x => x.GetMany(
            It.IsAny<Expression<Func<CAT_Province, bool>>>(),
            It.IsAny<Func<IQueryable<CAT_Province>, IOrderedQueryable<CAT_Province>>>()), Times.Once);
        occupationService.Verify(x => x.GetMany(
            It.IsAny<Expression<Func<CAT_Occupation, bool>>>(),
            It.IsAny<Func<IQueryable<CAT_Occupation>, IOrderedQueryable<CAT_Occupation>>>()), Times.Once);
        levelService.Verify(x => x.GetMany(
            It.IsAny<Expression<Func<CAT_Level, bool>>>(),
            It.IsAny<Func<IQueryable<CAT_Level>, IOrderedQueryable<CAT_Level>>>()), Times.Once);
        requirementService.Verify(x => x.GetMany(
            It.IsAny<Expression<Func<CAT_InstructorApplicationRequirement, bool>>>(),
            It.IsAny<Func<IQueryable<CAT_InstructorApplicationRequirement>, IOrderedQueryable<CAT_InstructorApplicationRequirement>>>()), Times.Once);
    }

    [Fact]
    public void GetPagination_SearchesBusinessTextWithoutVietnameseDiacritics()
    {
        var requestRepository = CreateRepositoryMock(new[]
        {
            new InstructorRequest
            {
                Id = 1,
                Code = "YÊU CẦU-01",
                Name = "Đăng ký giảng viên",
                UserId = "user-1",
                Status = GeneralStatus.Active
            },
            new InstructorRequest
            {
                Id = 2,
                Code = "REQ-02",
                Name = "Other request",
                UserId = "user-2",
                Status = GeneralStatus.Active
            }
        });
        var userRepository = CreateRepositoryMock(new[]
        {
            new ApplicationUser { Id = "user-1", FullName = "Nguyễn Văn An", Email = "an@example.com" },
            new ApplicationUser { Id = "user-2", FullName = "Other User", Email = "other@example.com" }
        });
        var service = new InstructorRequestService(
            requestRepository.Object,
            userRepository.Object,
            CreateServiceMock(Array.Empty<UserDocument>()).Object,
            CreateServiceMock(Array.Empty<CAT_Province>()).Object,
            CreateServiceMock(Array.Empty<CAT_Occupation>()).Object,
            CreateServiceMock(Array.Empty<CAT_Level>()).Object,
            CreateServiceMock(Array.Empty<CAT_InstructorApplicationRequirement>()).Object);

        var result = service.GetPagination(new PagingRequest
        {
            PageNumber = 1,
            PageSize = 10,
            Keyword = "  nguyen   van "
        });

        var record = Assert.Single(result.Records!);
        Assert.Equal(1, record.Id);
        Assert.Equal(1, result.TotalRecords);
    }

    private static Mock<TRepository> CreateRepositoryMock<TEntity, TRepository>(IEnumerable<TEntity> values)
        where TEntity : class
        where TRepository : class, Presentation.Repository.IRepository<TEntity>
    {
        var items = values.ToList();
        var mock = new Mock<TRepository>();
        mock.Setup(x => x.GetMany(
                It.IsAny<Expression<Func<TEntity, bool>>>(),
                It.IsAny<Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>>()))
            .Returns((Expression<Func<TEntity, bool>> predicate,
                Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy) =>
                items.Where(predicate.Compile()).ToList());
        return mock;
    }

    private static Mock<IApplicationUserRepository> CreateRepositoryMock(IEnumerable<ApplicationUser> values)
        => CreateRepositoryMock<ApplicationUser, IApplicationUserRepository>(values);

    private static Mock<IInstructorRequestRepository> CreateRepositoryMock(IEnumerable<InstructorRequest> values)
        => CreateRepositoryMock<InstructorRequest, IInstructorRequestRepository>(values);

    private static Mock<TService> CreateServiceMock<TEntity, TService>(IEnumerable<TEntity> values)
        where TEntity : class
        where TService : class, Presentation.Services.IEntityServices<TEntity>
    {
        var items = values.ToList();
        var mock = new Mock<TService>();
        mock.Setup(x => x.GetMany(
                It.IsAny<Expression<Func<TEntity, bool>>>(),
                It.IsAny<Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>>()))
            .Returns((Expression<Func<TEntity, bool>> predicate,
                Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy) =>
                items.Where(predicate.Compile()).ToList());
        return mock;
    }

    private static Mock<IUserDocumentService> CreateServiceMock(IEnumerable<UserDocument> values)
        => CreateServiceMock<UserDocument, IUserDocumentService>(values);

    private static Mock<IProvinceService> CreateServiceMock(IEnumerable<CAT_Province> values)
        => CreateServiceMock<CAT_Province, IProvinceService>(values);

    private static Mock<ICatOccupationService> CreateServiceMock(IEnumerable<CAT_Occupation> values)
        => CreateServiceMock<CAT_Occupation, ICatOccupationService>(values);

    private static Mock<ICatLevelService> CreateServiceMock(IEnumerable<CAT_Level> values)
        => CreateServiceMock<CAT_Level, ICatLevelService>(values);

    private static Mock<ICatInstructorApplicationRequirementService> CreateServiceMock(
        IEnumerable<CAT_InstructorApplicationRequirement> values)
        => CreateServiceMock<CAT_InstructorApplicationRequirement, ICatInstructorApplicationRequirementService>(values);
}
