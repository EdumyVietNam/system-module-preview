using AutoMapper;
using Moq;
using Presentation.Common.Constants;
using Presentation.Context.DTOs.Pagination;
using Presentation.Context.ViewModels;
using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Services;
using Xunit;

namespace Presentation.Services.Tests;

public class ExamServiceTests
{
    [Fact]
    public void GetPaginationCustom_FiltersWithoutDiacriticsBeforeCountingAndPaging()
    {
        var exams = new List<Exam>
        {
            new()
            {
                Id = 1,
                Title = "Lập trình căn bản",
                Status = GeneralStatus.Active,
                CreatedAt = new DateTime(2026, 1, 1)
            },
            new()
            {
                Id = 2,
                Title = "LẬP TRÌNH nâng cao",
                Status = GeneralStatus.Active,
                CreatedAt = new DateTime(2026, 2, 1)
            },
            new() { Id = 3, Title = "Ngoại ngữ", Status = GeneralStatus.Active },
            new() { Id = 4, Title = "Lập trình đã xóa", Status = GeneralStatus.Deleted }
        };
        var repository = new Mock<IExamRepository>();
        repository.Setup(x => x.AsQueryable()).Returns(exams.AsQueryable());
        var mapper = new Mock<IMapper>();
        mapper.Setup(x => x.Map<List<ExamVM>>(It.IsAny<object>()))
            .Returns((object source) => ((IEnumerable<Exam>)source)
                .Select(x => new ExamVM { Id = x.Id, Title = x.Title })
                .ToList());
        var service = new ExamService(repository.Object, mapper.Object);

        var result = service.GetPaginationCustom(new PagingRequest
        {
            PageNumber = 1,
            PageSize = 1,
            Keyword = " lap   trinh "
        });

        Assert.Equal(2, result.TotalRecords);
        var record = Assert.Single(result.Records!);
        Assert.Equal(2, record.Id);
    }
}
