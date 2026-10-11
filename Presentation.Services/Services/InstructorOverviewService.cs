using Microsoft.AspNetCore.Identity;
using Presentation.Common.Constants;
using Presentation.Common.Extensions;
using Presentation.Context.DTOs.SystemDashboard;
using Presentation.Models;
using Presentation.Services.interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services;

/// <summary>Public overview using existing entity services, independent of viewer registrations.</summary>
public sealed class InstructorOverviewService : IInstructorOverviewService
{
    private readonly IUserService _userService;
    private readonly ICourseService _courseService;
    private readonly IExamService _examService;
    private readonly ICatOccupationService _occupationService;
    private readonly ICatLevelService _levelService;
    private readonly UserManager<ApplicationUser> _userManager;

    public InstructorOverviewService(
        IUserService userService,
        ICourseService courseService,
        IExamService examService,
        ICatOccupationService occupationService,
        ICatLevelService levelService,
        UserManager<ApplicationUser> userManager)
    {
        _userService = userService;
        _courseService = courseService;
        _examService = examService;
        _occupationService = occupationService;
        _levelService = levelService;
        _userManager = userManager;
    }

    public async Task<InstructorOverviewResponse?> GetAsync(
        string instructorId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var instructor = _userService.GetMany(user =>
            user.Id == instructorId && user.Status == GeneralStatus.Active).SingleOrDefault();

        if (instructor == null) return null;
        var isInstructor = await _userManager.IsInRoleAsync(instructor, SystemRole.Instructor.ToRoleName());
        cancellationToken.ThrowIfCancellationRequested();
        if (!isInstructor) return null;

        var job = instructor.OccupationId.HasValue
            ? _occupationService.GetMany(occupation => occupation.Id == instructor.OccupationId.Value)
                .Select(occupation => occupation.Name).SingleOrDefault()
            : null;
        var level = instructor.LevelId.HasValue
            ? _levelService.GetMany(item => item.Id == instructor.LevelId.Value)
                .Select(item => item.Name).SingleOrDefault()
            : null;

        // Match public catalog eligibility without personalization or period limits.
        cancellationToken.ThrowIfCancellationRequested();
        var courseCount = _courseService.GetMany(course =>
            course.CreatorId == instructorId && course.Status == GeneralStatus.Active
                && course.BusinessStatus == BusinessStatus.Published).Count();
        cancellationToken.ThrowIfCancellationRequested();
        var examCount = _examService.GetMany(exam =>
            exam.CreatorId == instructorId && exam.Status == GeneralStatus.Active
                && exam.BusinessStatus == BusinessStatus.Published
                && !exam.CourseId.HasValue && !exam.LessonId.HasValue).Count();
        cancellationToken.ThrowIfCancellationRequested();

        return new InstructorOverviewResponse
        {
            Id = instructor.Id,
            FullName = instructor.FullName,
            AvatarUrl = instructor.AvatarUrl,
            Job = job,
            level = level,
            Description = instructor.Description,
            CourseCount = courseCount,
            ExamCount = examCount
        };
    }
}
