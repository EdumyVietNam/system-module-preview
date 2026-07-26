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
                var deletedStatus = (GeneralStatus)(-1);

                var courses = await _context.Set<Course>()
                    .Where(c => c.CreatedBy == userId && c.Status != deletedStatus)
                    .ToListAsync();
                foreach (var course in courses)
                {
                    course.Status = disableStatus;

                    var sections = await _context.Set<CourseSection>()
                        .Where(s => s.CourseId == course.Id && s.Status != deletedStatus)
                        .ToListAsync();
                    foreach (var section in sections)
                    {
                        section.Status = disableStatus;

                        var lessons = await _context.Set<Lesson>()
                            .Where(l => l.SectionId == section.Id && l.Status != deletedStatus)
                            .ToListAsync();
                        foreach (var lesson in lessons)
                        {
                            lesson.Status = disableStatus;

                            var resources = await _context.Set<Resource>()
                                .Where(r => r.LessonId == lesson.Id && r.Status != deletedStatus)
                                .ToListAsync();
                            resources.ForEach(r => r.Status = disableStatus);

                            var videos = await _context.Set<Video>()
                                .Where(v => v.LessonId == lesson.Id && v.Status != deletedStatus)
                                .ToListAsync();
                            videos.ForEach(v => v.Status = disableStatus);
                        }
                    }
                }

                var exams = await _context.Set<Exam>()
                    .Where(e => e.CreatedBy == userId && e.Status != deletedStatus)
                    .ToListAsync();
                foreach (var exam in exams)
                {
                    exam.Status = disableStatus;

                    var attempts = await _context.Set<ExamAttempt>()
                        .Where(a => a.ExamId == exam.Id && a.Status != deletedStatus)
                        .ToListAsync();
                    attempts.ForEach(a => a.Status = disableStatus);
                }

                var userAttempts = await _context.Set<ExamAttempt>()
                    .Where(a => a.CreatedBy == userId && a.Status != deletedStatus)
                    .ToListAsync();
                foreach (var attempt in userAttempts)
                {
                    attempt.Status = disableStatus;

                    var attemptQuestions = await _context.Set<AttemptQuestion>()
                        .Where(aq => aq.AttemptId == attempt.Id && aq.Status != deletedStatus)
                        .ToListAsync();
                    attemptQuestions.ForEach(aq => aq.Status = disableStatus);

                    var attemptAnswers = await _context.Set<AttemptAnswer>()
                        .Where(aa => aa.AttemptId == attempt.Id && aa.Status != deletedStatus)
                        .ToListAsync();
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

        public async Task<bool> RestoreReferences(string userId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var activeStatus = (GeneralStatus)1;
                var disableStatus = (GeneralStatus)0;

                var courses = await _context.Set<Course>()
                    .Where(c => c.CreatedBy == userId && c.Status == disableStatus)
                    .ToListAsync();
                foreach (var course in courses)
                {
                    course.Status = activeStatus;

                    var sections = await _context.Set<CourseSection>()
                        .Where(s => s.CourseId == course.Id && s.Status == disableStatus)
                        .ToListAsync();
                    foreach (var section in sections)
                    {
                        section.Status = activeStatus;

                        var lessons = await _context.Set<Lesson>()
                            .Where(l => l.SectionId == section.Id && l.Status == disableStatus)
                            .ToListAsync();
                        foreach (var lesson in lessons)
                        {
                            lesson.Status = activeStatus;

                            var resources = await _context.Set<Resource>()
                                .Where(r => r.LessonId == lesson.Id && r.Status == disableStatus)
                                .ToListAsync();
                            resources.ForEach(r => r.Status = activeStatus);

                            var videos = await _context.Set<Video>()
                                .Where(v => v.LessonId == lesson.Id && v.Status == disableStatus)
                                .ToListAsync();
                            videos.ForEach(v => v.Status = activeStatus);
                        }
                    }
                }

                var exams = await _context.Set<Exam>()
                    .Where(e => e.CreatedBy == userId && e.Status == disableStatus)
                    .ToListAsync();
                foreach (var exam in exams)
                {
                    exam.Status = activeStatus;

                    var attempts = await _context.Set<ExamAttempt>()
                        .Where(a => a.ExamId == exam.Id && a.Status == disableStatus)
                        .ToListAsync();
                    attempts.ForEach(a => a.Status = activeStatus);
                }

                var userAttempts = await _context.Set<ExamAttempt>()
                    .Where(a => a.CreatedBy == userId && a.Status == disableStatus)
                    .ToListAsync();
                foreach (var attempt in userAttempts)
                {
                    attempt.Status = activeStatus;

                    var attemptQuestions = await _context.Set<AttemptQuestion>()
                        .Where(aq => aq.AttemptId == attempt.Id && aq.Status == disableStatus)
                        .ToListAsync();
                    attemptQuestions.ForEach(aq => aq.Status = activeStatus);

                    var attemptAnswers = await _context.Set<AttemptAnswer>()
                        .Where(aa => aa.AttemptId == attempt.Id && aa.Status == disableStatus)
                        .ToListAsync();
                    attemptAnswers.ForEach(aa => aa.Status = activeStatus);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "An error occurred while restoring references for user {UserId}", userId);
                return false;
            }
        }
    }
}