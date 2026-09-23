using Moq;
using Presentation.Common.Constants;
using Presentation.Models;
using Presentation.Repository;
using Xunit;

namespace Presentation.Services.Tests;

public class EntityServicesTests
{
    [Fact]
    public async Task IsDuplicateCode_NormalizesCodeAndHonorsExclusions()
    {
        var entities = new List<CAT_Tag>
        {
            new() { Id = 1, Code = "Công Nghệ", Status = GeneralStatus.Active },
            new() { Id = 2, Code = "Kế Toán", Status = GeneralStatus.Deleted }
        };
        var repository = new Mock<IRepository<CAT_Tag>>();
        repository.Setup(x => x.AsQueryable()).Returns(entities.AsQueryable());
        var service = new EntityServices<CAT_Tag>(repository.Object);

        Assert.True(await service.IsDuplicateCode("  CONG   NGHE "));
        Assert.False(await service.IsDuplicateCode("cong nghe", 1));
        Assert.False(await service.IsDuplicateCode("ke toan"));
    }
}
