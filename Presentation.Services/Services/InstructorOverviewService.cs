using Microsoft.EntityFrameworkCore;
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
    private readonly IEnrollmentService _enrollmentService;
    private readonly IExamEnrollmentService _examEnrollmentService;
    private readonly ICourseCommentService _courseCommentService;
    private readonly IExamCommentService _examCommentService;
    private readonly ICatOccupationService _occupationService;
    private readonly ICatLevelService _levelService;
    private readonly UserManager<ApplicationUser> _userManager;

    public InstructorOverviewService(
        IUserService userService,
        ICourseService courseService,
        IExamService examService,
        IEnrollmentService enrollmentService,
        IExamEnrollmentService examEnrollmentService,
        ICourseCommentService courseCommentService,
        IExamCommentService examCommentService,
        ICatOccupationService occupationService,
        ICatLevelService levelService,
        UserManager<ApplicationUser> userManager)
    {
        _userService = userService;
        _courseService = courseService;
        _examService = examService;
        _enrollmentService = enrollmentService;
        _examEnrollmentService = examEnrollmentService;
        _courseCommentService = courseCommentService;
        _examCommentService = examCommentService;
        _occupationService = occupationService;
        _levelService = levelService;
        _userManager = userManager;
    }

    public async Task<InstructorOverviewResponse?> GetAsync(
        string instructorId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var instructor = _userService.GetMany(user =>
            user.Id == instructorId && user.Status == GeneralStatus.Active).AsNoTracking().SingleOrDefault();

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
        var eligibleCourseIds = _courseService.GetMany(course =>
            course.CreatorId == instructorId && course.Status == GeneralStatus.Active
                && course.BusinessStatus == BusinessStatus.Published)
            .Select(course => course.Id);
        cancellationToken.ThrowIfCancellationRequested();
        var eligibleExamIds = _examService.GetMany(exam =>
            exam.CreatorId == instructorId && exam.Status == GeneralStatus.Active
                && exam.BusinessStatus == BusinessStatus.Published
                && !exam.CourseId.HasValue && !exam.LessonId.HasValue)
            .Select(exam => exam.Id);
        cancellationToken.ThrowIfCancellationRequested();

        // Distinct learners with an active enrollment, independent of viewer.
        var courseStudentIds = _enrollmentService.GetMany(enrollment =>
            enrollment.Status == GeneralStatus.Active && eligibleCourseIds.Contains(enrollment.CourseId))
            .Select(enrollment => enrollment.UserId);
        cancellationToken.ThrowIfCancellationRequested();
        var examStudentIds = _examEnrollmentService.GetMany(enrollment =>
            enrollment.Status == GeneralStatus.Active && eligibleExamIds.Contains(enrollment.ExamId))
            .Select(enrollment => enrollment.UserId);
        cancellationToken.ThrowIfCancellationRequested();
        var totalStudents = courseStudentIds.Concat(examStudentIds).Distinct().Count();
        cancellationToken.ThrowIfCancellationRequested();

        // Root ratings only: replies, missing/out-of-range ratings and deleted comments are excluded.
        var courseReviewCount = _courseCommentService.GetMany(comment =>
            comment.Status != GeneralStatus.Deleted && comment.ParentCommentId == null
                && comment.Rating.HasValue && comment.Rating >= 1 && comment.Rating <= 5
                && eligibleCourseIds.Contains(comment.CourseId));
        cancellationToken.ThrowIfCancellationRequested();
        var examReviewCount = _examCommentService.GetMany(comment =>
            comment.Status != GeneralStatus.Deleted && comment.ParentCommentId == null
                && comment.Rating.HasValue && comment.Rating >= 1 && comment.Rating <= 5
                && eligibleExamIds.Contains(comment.ExamId));

        var courseRatings = courseReviewCount.GroupBy(comment => 1)
            .Select(group => new { Count = group.Count(), Sum = group.Sum(comment => comment.Rating!.Value) })
            .SingleOrDefault();
        var examRatings = examReviewCount.GroupBy(comment => 1)
            .Select(group => new { Count = group.Count(), Sum = group.Sum(comment => comment.Rating!.Value) })
            .SingleOrDefault();
        var totalReviews = (courseRatings?.Count ?? 0) + (examRatings?.Count ?? 0);
        var averageRating = totalReviews > 0
            ? ((double)(courseRatings?.Sum ?? 0) + (examRatings?.Sum ?? 0)) / totalReviews
            : 0.0;

        cancellationToken.ThrowIfCancellationRequested();

        return new InstructorOverviewResponse
        {
            Id = instructor.Id,
            FullName = instructor.FullName,
            AvatarUrl = instructor.AvatarUrl,
            Job = job,
            level = level,
            Description = instructor.Description,
            CourseCount = eligibleCourseIds.Count(),
            ExamCount = eligibleExamIds.Count(),
            TotalStudents = totalStudents,
            TotalReviews = totalReviews,
            AverageRating = double.Round(averageRating, 2)
        };
    }
}
