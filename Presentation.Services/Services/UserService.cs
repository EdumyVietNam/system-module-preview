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
                var courses = await _context.Set<Course>()
                    .Where(c => c.CreatedBy == userId && c.Status != GeneralStatus.Deleted)
                    .ToListAsync();
                foreach (var course in courses)
                {
                    course.Status = GeneralStatus.InActive;

                    var sections = await _context.Set<CourseSection>()
                        .Where(s => s.CourseId == course.Id && s.Status != GeneralStatus.Deleted)
                        .ToListAsync();
                    foreach (var section in sections)
                    {
                        section.Status = GeneralStatus.InActive;

                        var lessons = await _context.Set<Lesson>()
                            .Where(l => l.SectionId == section.Id && l.Status != GeneralStatus.Deleted)
                            .ToListAsync();
                        foreach (var lesson in lessons)
                        {
                            lesson.Status = GeneralStatus.InActive;

                            var resources = await _context.Set<Resource>()
                                .Where(r => r.LessonId == lesson.Id && r.Status != GeneralStatus.Deleted)
                                .ToListAsync();
                            resources.ForEach(r => r.Status = GeneralStatus.InActive);

                            var videos = await _context.Set<Video>()
                                .Where(v => v.LessonId == lesson.Id && v.Status != GeneralStatus.Deleted)
                                .ToListAsync();
                            videos.ForEach(v => v.Status = GeneralStatus.InActive);
                        }
                    }
                }

                var exams = await _context.Set<Exam>()
                    .Where(e => e.CreatedBy == userId && e.Status != GeneralStatus.Deleted)
                    .ToListAsync();
                foreach (var exam in exams)
                {
                    exam.Status = GeneralStatus.InActive;

                    var attempts = await _context.Set<ExamAttempt>()
                        .Where(a => a.ExamId == exam.Id && a.Status != GeneralStatus.Deleted)
                        .ToListAsync();
                    attempts.ForEach(a => a.Status = GeneralStatus.InActive);
                }

                var userAttempts = await _context.Set<ExamAttempt>()
                    .Where(a => a.CreatedBy == userId && a.Status != GeneralStatus.Deleted)
                    .ToListAsync();
                foreach (var attempt in userAttempts)
                {
                    attempt.Status = GeneralStatus.InActive;

                    var attemptQuestions = await _context.Set<AttemptQuestion>()
                        .Where(aq => aq.AttemptId == attempt.Id && aq.Status != GeneralStatus.Deleted)
                        .ToListAsync();
                    attemptQuestions.ForEach(aq => aq.Status = GeneralStatus.InActive);

                    var attemptAnswers = await _context.Set<AttemptAnswer>()
                        .Where(aa => aa.AttemptId == attempt.Id && aa.Status != GeneralStatus.Deleted)
                        .ToListAsync();
                    attemptAnswers.ForEach(aa => aa.Status = GeneralStatus.InActive);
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
                var courses = await _context.Set<Course>()
                    .Where(c => c.CreatedBy == userId && c.Status == GeneralStatus.InActive)
                    .ToListAsync();
                foreach (var course in courses)
                {
                    course.Status = GeneralStatus.Active;

                    var sections = await _context.Set<CourseSection>()
                        .Where(s => s.CourseId == course.Id && s.Status == GeneralStatus.InActive)
                        .ToListAsync();
                    foreach (var section in sections)
                    {
                        section.Status = GeneralStatus.Active;

                        var lessons = await _context.Set<Lesson>()
                            .Where(l => l.SectionId == section.Id && l.Status == GeneralStatus.InActive)
                            .ToListAsync();
                        foreach (var lesson in lessons)
                        {
                            lesson.Status = GeneralStatus.Active;

                            var resources = await _context.Set<Resource>()
                                .Where(r => r.LessonId == lesson.Id && r.Status == GeneralStatus.InActive)
                                .ToListAsync();
                            resources.ForEach(r => r.Status = GeneralStatus.Active);

                            var videos = await _context.Set<Video>()
                                .Where(v => v.LessonId == lesson.Id && v.Status == GeneralStatus.InActive)
                                .ToListAsync();
                            videos.ForEach(v => v.Status = GeneralStatus.Active);
                        }
                    }
                }

                var exams = await _context.Set<Exam>()
                    .Where(e => e.CreatedBy == userId && e.Status == GeneralStatus.InActive)
                    .ToListAsync();
                foreach (var exam in exams)
                {
                    exam.Status = GeneralStatus.Active;

                    var attempts = await _context.Set<ExamAttempt>()
                        .Where(a => a.ExamId == exam.Id && a.Status == GeneralStatus.InActive)
                        .ToListAsync();
                    attempts.ForEach(a => a.Status = GeneralStatus.Active);
                }

                var userAttempts = await _context.Set<ExamAttempt>()
                    .Where(a => a.CreatedBy == userId && a.Status == GeneralStatus.InActive)
                    .ToListAsync();
                foreach (var attempt in userAttempts)
                {
                    attempt.Status = GeneralStatus.Active;

                    var attemptQuestions = await _context.Set<AttemptQuestion>()
                        .Where(aq => aq.AttemptId == attempt.Id && aq.Status == GeneralStatus.InActive)
                        .ToListAsync();
                    attemptQuestions.ForEach(aq => aq.Status = GeneralStatus.Active);

                    var attemptAnswers = await _context.Set<AttemptAnswer>()
                        .Where(aa => aa.AttemptId == attempt.Id && aa.Status == GeneralStatus.InActive)
                        .ToListAsync();
                    attemptAnswers.ForEach(aa => aa.Status = GeneralStatus.Active);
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