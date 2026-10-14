using System.Linq.Expressions;
using Moq;
using Presentation.Common.Constants;
using Presentation.Models;
using Presentation.Services.Interfaces;
using Presentation.Services.Services;
using Xunit;

namespace Presentation.Services.Tests;

public class ProfileDashboardServiceTests
{
    [Fact]
    public void Get_UsesExistingServicesForCountsAndRecentItems()
    {
        var courseEnrollments = new[]
        {
            new Enrollment { UserId = "user-1", CourseId = 12, Status = GeneralStatus.Active,
                EnrolledAt = new DateTime(2026, 9, 1, 0, 0, 0, DateTimeKind.Utc), Progress = 35 },
            new Enrollment { UserId = "user-1", CourseId = 13, Status = GeneralStatus.InActive },
            new Enrollment { UserId = "user-2", CourseId = 14, Status = GeneralStatus.Active }
        };
        var examEnrollments = new[]
        {
            new ExamEnrollment { UserId = "user-1", ExamId = 7, Status = GeneralStatus.Active,
                EnrolledAt = new DateTime(2026, 9, 2, 0, 0, 0, DateTimeKind.Utc) },
            new ExamEnrollment { UserId = "user-1", ExamId = 8, Status = GeneralStatus.InActive },
            new ExamEnrollment { UserId = "user-2", ExamId = 9, Status = GeneralStatus.Active }
        };

        var enrollments = new Mock<IEnrollmentService>();
        enrollments.Setup(x => x.GetMany(
                It.IsAny<Expression<Func<Enrollment, bool>>>(),
                It.IsAny<Func<IQueryable<Enrollment>, IOrderedQueryable<Enrollment>>>()))
            .Returns((Expression<Func<Enrollment, bool>> where,
                Func<IQueryable<Enrollment>, IOrderedQueryable<Enrollment>> orderBy) =>
                courseEnrollments.AsQueryable().Where(where));

        var examEnrollmentService = new Mock<IExamEnrollmentService>();
        examEnrollmentService.Setup(x => x.GetMany(
                It.IsAny<Expression<Func<ExamEnrollment, bool>>>(),
                It.IsAny<Func<IQueryable<ExamEnrollment>, IOrderedQueryable<ExamEnrollment>>>()))
            .Returns((Expression<Func<ExamEnrollment, bool>> where,
                Func<IQueryable<ExamEnrollment>, IOrderedQueryable<ExamEnrollment>> orderBy) =>
                examEnrollments.AsQueryable().Where(where));

        var courses = new Mock<ICourseService>();
        courses.Setup(x => x.GetMany(
                It.IsAny<Expression<Func<Course, bool>>>(),
                It.IsAny<Func<IQueryable<Course>, IOrderedQueryable<Course>>>()))
            .Returns(new[] { new Course { Id = 12, Title = "Course A", ThumbnailUrl = "course.png" } }.AsQueryable());

        var exams = new Mock<IExamService>();
        exams.Setup(x => x.GetMany(
                It.IsAny<Expression<Func<Exam, bool>>>(),
                It.IsAny<Func<IQueryable<Exam>, IOrderedQueryable<Exam>>>()))
            .Returns(new[] { new Exam { Id = 7, Title = "Exam A", ThumbnailUrl = "exam.png", DurationMinutes = 90 } }.AsQueryable());

        var service = new ProfileDashboardService(
            enrollments.Object, examEnrollmentService.Object, courses.Object, exams.Object);
        var result = service.Get("user-1");

        Assert.Equal(1, result.RegisteredCourseCount);
        Assert.Equal(1, result.RegisteredExamCount);
        Assert.Equal(1, result.CartCourseCount);
        Assert.Equal(1, result.CartExamCount);
        Assert.Equal("Course A", Assert.Single(result.RecentCourses).Title);
        Assert.Equal(35, result.RecentCourses[0].Progress);
        Assert.Equal("Exam A", Assert.Single(result.RecentExams).Title);
        Assert.Equal(90, result.RecentExams[0].DurationMinutes);
        enrollments.Verify(x => x.GetMany(
            It.IsAny<Expression<Func<Enrollment, bool>>>(),
            It.IsAny<Func<IQueryable<Enrollment>, IOrderedQueryable<Enrollment>>>()), Times.Once);
        examEnrollmentService.Verify(x => x.GetMany(
            It.IsAny<Expression<Func<ExamEnrollment, bool>>>(),
            It.IsAny<Func<IQueryable<ExamEnrollment>, IOrderedQueryable<ExamEnrollment>>>()), Times.Once);
    }
}
