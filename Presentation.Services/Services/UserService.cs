using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Presentation.Common.Constants;
using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<UserService> _logger;

        public UserService(ApplicationDbContext context, ILogger<UserService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<bool> HandleReferences(string userId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var disableStatus = (GeneralStatus)0;

                var courses = await _context.Set<Course>().Where(c => c.CreatedBy == userId).ToListAsync();
                foreach (var course in courses)
                {
                    course.Status = disableStatus;

                    var sections = await _context.Set<CourseSection>().Where(s => s.CourseId == course.Id).ToListAsync();
                    foreach (var section in sections)
                    {
                        section.Status = disableStatus;

                        var lessons = await _context.Set<Lesson>().Where(l => l.SectionId == section.Id).ToListAsync();
                        foreach (var lesson in lessons)
                        {
                            lesson.Status = disableStatus;

                            var resources = await _context.Set<Resource>().Where(r => r.LessonId == lesson.Id).ToListAsync();
                            resources.ForEach(r => r.Status = disableStatus);

                            var videos = await _context.Set<Video>().Where(v => v.LessonId == lesson.Id).ToListAsync();
                            videos.ForEach(v => v.Status = disableStatus);
                        }
                    }
                }

                var exams = await _context.Set<Exam>().Where(e => e.CreatedBy == userId).ToListAsync();
                foreach (var exam in exams)
                {
                    exam.Status = disableStatus;

                    var attempts = await _context.Set<ExamAttempt>().Where(a => a.ExamId == exam.Id).ToListAsync();
                    attempts.ForEach(a => a.Status = disableStatus);
                }

                var userAttempts = await _context.Set<ExamAttempt>().Where(a => a.CreatedBy == userId).ToListAsync();
                foreach (var attempt in userAttempts)
                {
                    attempt.Status = disableStatus;

                    var attemptQuestions = await _context.Set<AttemptQuestion>().Where(aq => aq.AttemptId == attempt.Id).ToListAsync();
                    attemptQuestions.ForEach(aq => aq.Status = disableStatus);

                    var attemptAnswers = await _context.Set<AttemptAnswer>().Where(aa => aa.AttemptId == attempt.Id).ToListAsync();
                    attemptAnswers.ForEach(aa => aa.Status = disableStatus);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "An error occurred while handling references for user {UserId}", userId);
                return false;
            }
        }
    }
}