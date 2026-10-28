using System.Linq.Expressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Presentation.Common.Constants;
using Presentation.Context.DTOs.Pagination;
using Presentation.Context.DTOs.Voucher;
using Presentation.Context.ViewModels;
using Presentation.Models;
using Presentation.Services;
using Presentation.Services.Interfaces;
using Presentation.SystemManagement.API.Controllers;
using Xunit;

namespace Presentation.SystemManagement.API.Tests;

public sealed class VoucherGrantCampaignResultControllerTests
{
    [Fact]
    public void GetById_ReturnsResultWithUserAndCampaignGrant()
    {
        var campaign = new VoucherGrantCampaign { Id = 7, VoucherId = 9, Status = GeneralStatus.Active };
        var result = new VoucherGrantCampaignResult
        {
            CampaignId = 7,
            UserId = "user-1",
            Status = VoucherGrantCampaignResultStatus.Granted,
            GrantedAt = DateTime.UtcNow,
            ProcessedAt = DateTime.UtcNow
        };
        var user = new ApplicationUser
        {
            Id = "user-1",
            UserName = "student",
            Email = "student@example.com",
            FullName = "Student"
        };
        var grant = new UserVoucher
        {
            UserId = "user-1",
            VoucherId = 9,
            GrantCampaignId = 7,
            GrantSource = VoucherGrantSource.Campaign
        };

        var controller = CreateController(
            Read<IVoucherGrantCampaignResultService, VoucherGrantCampaignResult>(new[] { result }.AsQueryable()),
            Read<IVoucherGrantCampaignService, VoucherGrantCampaign>(new[] { campaign }.AsQueryable()),
            Read<IUserService, ApplicationUser>(new[] { user }.AsQueryable()),
            Read<IUserVoucherService, UserVoucher>(new[] { grant }.AsQueryable()));

        var response = Assert.IsType<OkObjectResult>(controller.GetById(7, "user-1"));
        var view = Assert.IsType<VoucherGrantCampaignResultVM>(response.Value);

        Assert.Equal(7, view.CampaignId);
        Assert.Equal("user-1", view.UserId);
        Assert.Equal("student@example.com", view.User!.Email);
        Assert.Equal(7, view.UserVoucher!.GrantCampaignId);
    }

    [Fact]
    public void Pagination_FiltersByStatusAndKeywordAndMapsNullableLinks()
    {
        var campaign = new VoucherGrantCampaign { Id = 7, Status = GeneralStatus.Active };
        var results = new[]
        {
            new VoucherGrantCampaignResult
            {
                CampaignId = 7,
                UserId = "user-1",
                Status = VoucherGrantCampaignResultStatus.Granted,
                ReasonCode = "granted"
            },
            new VoucherGrantCampaignResult
            {
                CampaignId = 7,
                UserId = "user-2",
                Status = VoucherGrantCampaignResultStatus.Skipped,
                ReasonCode = "grant_rule_not_matched"
            }
        };
        var user = new ApplicationUser
        {
            Id = "user-1",
            Email = "student@example.com",
            FullName = "Student"
        };

        var controller = CreateController(
            Read<IVoucherGrantCampaignResultService, VoucherGrantCampaignResult>(results.AsQueryable()),
            Read<IVoucherGrantCampaignService, VoucherGrantCampaign>(new[] { campaign }.AsQueryable()),
            Read<IUserService, ApplicationUser>(new[] { user }.AsQueryable()),
            Read<IUserVoucherService, UserVoucher>(Array.Empty<UserVoucher>().AsQueryable()));

        var response = Assert.IsType<OkObjectResult>(controller.Pagination(new VoucherGrantCampaignResultPagingRequest
        {
            CampaignId = 7,
            Status = VoucherGrantCampaignResultStatus.Granted,
            Keyword = "student",
            PageSize = 10
        }));
        var page = Assert.IsType<PagingResponse<VoucherGrantCampaignResultVM>>(response.Value);

        Assert.Equal(1, page.TotalRecords);
        var view = Assert.Single(page.Records!);
        Assert.Equal("user-1", view.UserId);
        Assert.Null(view.UserVoucher);
    }

    [Fact]
    public void Summary_ReturnsCountsForEveryResultStatus()
    {
        var campaign = new VoucherGrantCampaign { Id = 7, Status = GeneralStatus.Active };
        var results = Enum.GetValues<VoucherGrantCampaignResultStatus>()
            .Select(status => new VoucherGrantCampaignResult
            {
                CampaignId = 7,
                UserId = status.ToString(),
                Status = status
            })
            .ToArray();
        var controller = CreateController(
            Read<IVoucherGrantCampaignResultService, VoucherGrantCampaignResult>(results.AsQueryable()),
            Read<IVoucherGrantCampaignService, VoucherGrantCampaign>(new[] { campaign }.AsQueryable()),
            Read<IUserService, ApplicationUser>(Array.Empty<ApplicationUser>().AsQueryable()),
            Read<IUserVoucherService, UserVoucher>(Array.Empty<UserVoucher>().AsQueryable()));

        var response = Assert.IsType<OkObjectResult>(controller.Summary(7));
        var summary = Assert.IsType<VoucherGrantCampaignResultSummaryVM>(response.Value);

        Assert.Equal(5, summary.Total);
        Assert.Equal(1, summary.Pending);
        Assert.Equal(1, summary.Granted);
        Assert.Equal(1, summary.AlreadyGranted);
        Assert.Equal(1, summary.Skipped);
        Assert.Equal(1, summary.Failed);
    }

    [Fact]
    public void GetById_ReturnsNotFoundWhenCampaignIsDeleted()
    {
        var controller = CreateController(
            Read<IVoucherGrantCampaignResultService, VoucherGrantCampaignResult>(Array.Empty<VoucherGrantCampaignResult>().AsQueryable()),
            Read<IVoucherGrantCampaignService, VoucherGrantCampaign>(new[] {
                new VoucherGrantCampaign { Id = 7, Status = GeneralStatus.Deleted }
            }.AsQueryable()),
            Read<IUserService, ApplicationUser>(Array.Empty<ApplicationUser>().AsQueryable()),
            Read<IUserVoucherService, UserVoucher>(Array.Empty<UserVoucher>().AsQueryable()));

        var response = controller.GetById(7, "user-1");

        Assert.IsType<NotFoundObjectResult>(response);
    }

    private static VoucherGrantCampaignResultController CreateController(
        IVoucherGrantCampaignResultService resultService,
        IVoucherGrantCampaignService campaignService,
        IUserService userService,
        IUserVoucherService userVoucherService)
        => new(
            NullLogger<VoucherGrantCampaignResultController>.Instance,
            Localizers(),
            resultService,
            campaignService,
            userService,
            userVoucherService);

    private static IStringLocalizerFactory Localizers()
    {
        var localizer = new Mock<IStringLocalizer>();
        localizer
            .Setup(x => x[It.IsAny<string>()])
            .Returns((string key) => new LocalizedString(key, key));
        var factory = new Mock<IStringLocalizerFactory>();
        factory
            .Setup(x => x.Create(It.IsAny<string>(), It.IsAny<string>()))
            .Returns(localizer.Object);
        return factory.Object;
    }

    private static TService Read<TService, TEntity>(IQueryable<TEntity> query)
        where TService : class, IEntityServices<TEntity>
        where TEntity : class
    {
        var mock = new Mock<TService>();
        mock.Setup(x => x.GetMany(
                It.IsAny<Expression<Func<TEntity, bool>>>(),
                It.IsAny<Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>>()))
            .Returns((Expression<Func<TEntity, bool>> filter,
                Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? order) =>
                order == null ? query.Where(filter) : order(query.Where(filter)));
        return mock.Object;
    }
}
