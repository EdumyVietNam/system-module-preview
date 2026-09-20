using Microsoft.Extensions.Logging;
using Presentation.Common.Constants;
using Presentation.Models;
using Presentation.Repository;
using Presentation.Repository.Interface;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class UserService : EntityServices<ApplicationUser>, IUserService
    {
        private readonly ILogger<UserService> _logger;
        private readonly ICourseService _courseService;
        private readonly ICourseSectionService _sectionService;
        private readonly ILessonService _lessonService;
        private readonly IResourceService _resourceService;
        private readonly IExamService _examService;
        private readonly IRepository<Video> _videoRepository;
        private readonly IRepository<ExamAttempt> _examAttemptRepository;
        private readonly IRepository<AttemptQuestion> _attemptQuestionRepository;
        private readonly IRepository<AttemptAnswer> _attemptAnswerRepository;

        public UserService(
            ILogger<UserService> logger,
            ICourseService courseService,
            ICourseSectionService sectionService,
            ILessonService lessonService,
            IResourceService resourceService,
            IUserRepository userRepository,
            IExamService examService,
            IRepository<Video> videoRepository,
            IRepository<ExamAttempt> examAttemptRepository,
            IRepository<AttemptQuestion> attemptQuestionRepository,
            IRepository<AttemptAnswer> attemptAnswerRepository) : base(userRepository)
        {
            _logger = logger;
            _courseService = courseService;
            _sectionService = sectionService;
            _lessonService = lessonService;
            _resourceService = resourceService;
            _examService = examService;
            _videoRepository = videoRepository;
            _examAttemptRepository = examAttemptRepository;
            _attemptQuestionRepository = attemptQuestionRepository;
            _attemptAnswerRepository = attemptAnswerRepository;
        }

        public bool HandleReferences(string userId)
        {
            try
            {
                UpdateCourseTree(userId, GeneralStatus.InActive, restoring: false);
                UpdateExamTree(userId, GeneralStatus.InActive, restoring: false);
                _courseService.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while handling references for user {UserId}", userId);
                return false;
            }
        }

        public bool RestoreReferences(string userId)
        {
            try
            {
                UpdateCourseTree(userId, GeneralStatus.Active, restoring: true);
                UpdateExamTree(userId, GeneralStatus.Active, restoring: true);
                _courseService.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while restoring references for user {UserId}", userId);
                return false;
            }
        }

        private void UpdateCourseTree(string userId, GeneralStatus newStatus, bool restoring)
        {
            var courses = _courseService
                .GetMany(c => c.CreatedBy == userId && (restoring ? c.Status == GeneralStatus.InActive : c.Status != GeneralStatus.Deleted))
                .ToList();
            if (courses.Count == 0) return;

            var courseIds = courses.Select(c => c.Id).ToList();

            var sections = _sectionService
                .GetMany(s => courseIds.Contains(s.CourseId) && (restoring ? s.Status == GeneralStatus.InActive : s.Status != GeneralStatus.Deleted))
                .ToList();
            var sectionIds = sections.Select(s => s.Id).ToList();

            var lessons = _lessonService
                .GetMany(l => sectionIds.Contains(l.SectionId) && (restoring ? l.Status == GeneralStatus.InActive : l.Status != GeneralStatus.Deleted))
                .ToList();
            var lessonIds = lessons.Select(l => l.Id).ToList();

            var resources = _resourceService
                .GetMany(r => lessonIds.Contains(r.LessonId) && (restoring ? r.Status == GeneralStatus.InActive : r.Status != GeneralStatus.Deleted))
                .ToList();
            var videos = _videoRepository
                .GetMany(v => lessonIds.Contains(v.LessonId) && (restoring ? v.Status == GeneralStatus.InActive : v.Status != GeneralStatus.Deleted))
                .ToList();

            courses.ForEach(c => c.Status = newStatus);
            sections.ForEach(s => s.Status = newStatus);
            lessons.ForEach(l => l.Status = newStatus);
            resources.ForEach(r => r.Status = newStatus);
            videos.ForEach(v => v.Status = newStatus);
        }

        private void UpdateExamTree(string userId, GeneralStatus newStatus, bool restoring)
        {
            var exams = _examService
                .GetMany(e => e.CreatedBy == userId && (restoring ? e.Status == GeneralStatus.InActive : e.Status != GeneralStatus.Deleted))
                .ToList();
            var examIds = exams.Select(e => e.Id).ToList();

            var examAttempts = _examAttemptRepository
                .GetMany(a => examIds.Contains(a.ExamId) && (restoring ? a.Status == GeneralStatus.InActive : a.Status != GeneralStatus.Deleted))
                .ToList();

            var userAttempts = _examAttemptRepository
                .GetMany(a => a.CreatedBy == userId && (restoring ? a.Status == GeneralStatus.InActive : a.Status != GeneralStatus.Deleted))
                .ToList();
            var userAttemptIds = userAttempts.Select(a => a.Id).ToList();

            var attemptQuestions = _attemptQuestionRepository
                .GetMany(aq => userAttemptIds.Contains(aq.AttemptId) && (restoring ? aq.Status == GeneralStatus.InActive : aq.Status != GeneralStatus.Deleted))
                .ToList();
            var attemptAnswers = _attemptAnswerRepository
                .GetMany(aa => userAttemptIds.Contains(aa.AttemptId) && (restoring ? aa.Status == GeneralStatus.InActive : aa.Status != GeneralStatus.Deleted))
                .ToList();

            exams.ForEach(e => e.Status = newStatus);
            examAttempts.ForEach(a => a.Status = newStatus);
            userAttempts.ForEach(a => a.Status = newStatus);
            attemptQuestions.ForEach(aq => aq.Status = newStatus);
            attemptAnswers.ForEach(aa => aa.Status = newStatus);
        }
    }
}
