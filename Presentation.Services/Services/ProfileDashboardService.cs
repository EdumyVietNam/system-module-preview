using Presentation.Common.Constants;
using Presentation.Context.ViewModels;
using Presentation.Models;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services;

public class ProfileDashboardService : IProfileDashboardService
{
    private readonly IEnrollmentService _enrollmentService;
    private readonly IExamEnrollmentService _examEnrollmentService;
    private readonly ICourseService _courseService;
    private readonly IExamService _examService;

    public ProfileDashboardService(
        IEnrollmentService enrollmentService,
        IExamEnrollmentService examEnrollmentService,
        ICourseService courseService,
        IExamService examService)
    {
        _enrollmentService = enrollmentService;
        _examEnrollmentService = examEnrollmentService;
        _courseService = courseService;
        _examService = examService;
    }

    public ProfileDashboardVM Get(string userId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);

        var courseEnrollments = _enrollmentService.GetMany(x =>
            x.UserId == userId && (x.Status == GeneralStatus.Active || x.Status == GeneralStatus.InActive))
            .ToList();
        var examEnrollments = _examEnrollmentService.GetMany(x =>
            x.UserId == userId && (x.Status == GeneralStatus.Active || x.Status == GeneralStatus.InActive))
            .ToList();

        var courseIds = courseEnrollments
            .Where(x => x.Status == GeneralStatus.Active)
            .Select(x => x.CourseId)
            .Distinct()
            .ToArray();
        var examIds = examEnrollments
            .Where(x => x.Status == GeneralStatus.Active)
            .Select(x => x.ExamId)
            .Distinct()
            .ToArray();

        var courses = courseIds.Length == 0
            ? new Dictionary<int, Course>()
            : _courseService.GetMany(x => courseIds.Contains(x.Id) && x.Status != GeneralStatus.Deleted)
                .ToDictionary(x => x.Id);
        var exams = examIds.Length == 0
            ? new Dictionary<int, Exam>()
            : _examService.GetMany(x => examIds.Contains(x.Id) && x.Status != GeneralStatus.Deleted)
                .ToDictionary(x => x.Id);

        return new ProfileDashboardVM
        {
            RegisteredCourseCount = courseEnrollments.Count(x => x.Status == GeneralStatus.Active),
            RegisteredExamCount = examEnrollments.Count(x => x.Status == GeneralStatus.Active),
            CartCourseCount = courseEnrollments.Count(x => x.Status == GeneralStatus.InActive),
            CartExamCount = examEnrollments.Count(x => x.Status == GeneralStatus.InActive),
            RecentCourses = courseEnrollments
                .Where(x => x.Status == GeneralStatus.Active && courses.ContainsKey(x.CourseId))
                .OrderByDescending(x => x.EnrolledAt)
                .ThenByDescending(x => x.CourseId)
                .Take(5)
                .Select(x => new RecentCourseEnrollmentVM
                {
                    CourseId = x.CourseId,
                    Title = courses[x.CourseId].Title,
                    ThumbnailUrl = courses[x.CourseId].ThumbnailUrl,
                    EnrolledAt = x.EnrolledAt,
                    Progress = x.Progress
                })
                .ToList(),
            RecentExams = examEnrollments
                .Where(x => x.Status == GeneralStatus.Active && exams.ContainsKey(x.ExamId))
                .OrderByDescending(x => x.EnrolledAt)
                .ThenByDescending(x => x.ExamId)
                .Take(5)
                .Select(x => new RecentExamEnrollmentVM
                {
                    ExamId = x.ExamId,
                    Title = exams[x.ExamId].Title,
                    ThumbnailUrl = exams[x.ExamId].ThumbnailUrl,
                    EnrolledAt = x.EnrolledAt,
                    DurationMinutes = exams[x.ExamId].DurationMinutes
                })
                .ToList()
        };
    }
}
