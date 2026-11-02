using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using Presentation.Extensions.AutoMapper;
using Presentation.Context.ViewModels;
using Presentation.Models;
using Xunit;

public class EssaySubmissionDisplayTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void MapsDisplayFieldsWithoutReplacingIds(bool hasRelations)
    {
        var mapper = new MapperConfiguration(c => c.AddProfile<AutoMapperConfiguration>(), NullLoggerFactory.Instance).CreateMapper();
        var submission = new CourseEssaySubmission
        {
            Id = 7, StudentId = "student-id", AssignmentId = 8,
            Student = hasRelations ? new ApplicationUser { FullName = "Student Name", Email = "student@example.test" } : null,
            Assignment = hasRelations ? new CourseEssayAssignment { Name = "Final essay" } : null
        };
        var result = mapper.Map<CourseEssaySubmissionVM>(submission);
        Assert.Equal(hasRelations ? "Student Name" : null, result.StudentName);
        Assert.Equal(hasRelations ? "student@example.test" : null, result.StudentEmail);
        Assert.Equal(hasRelations ? "Final essay" : null, result.AssignmentName);
        Assert.Equal("student-id", result.StudentId);
        Assert.Equal(8, result.AssignmentId);
        Assert.Equal(7, result.Id);
    }
}
