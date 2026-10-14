using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Presentation.Common.Constants;
using Presentation.Common.Helpers;
using Presentation.Context.DTOs.Pagination;
using Presentation.Context.ViewModels;
using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class ExamService : EntityServices<Exam>, IExamService
    {
        private readonly IExamRepository _repository;
        private readonly IMapper _mapper;
        public ExamService(IExamRepository repository, IMapper mapper) : base(repository)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public PagingResponse<ExamVM> GetPaginationCustom(PagingRequest request)
        {

            var query = _repository.AsQueryable()
                .AsNoTracking()
                .Where(x => x.Status != GeneralStatus.Deleted);

            if (!string.IsNullOrWhiteSpace(request.Keyword))
            {
                // Only search fields are needed before the client-side normalization boundary.
                var matchingIds = query.Select(x => new { x.Id, x.Title }).AsEnumerable()
                    .Where(x => VietnameseStringHelper.ContainsNormalized(x.Title, request.Keyword))
                    .Select(x => x.Id).ToArray();
                query = query.Where(x => matchingIds.Contains(x.Id));
            }

            var totalRecord = query.Count();
            var page = query.OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id)
                .Skip((request.PageNumber - 1) * request.PageSize).Take(request.PageSize)
                .Select(x => new
                {
                    Entity = x,
                    TotalQuestions = x.ExamQuestions.Count(),
                    CourseName = x.Course != null ? x.Course.Title : null
                }).ToList();
            var examVms = _mapper.Map<List<ExamVM>>(page.Select(x => x.Entity).ToList());
            var details = page.ToDictionary(x => x.Entity.Id);
            foreach (var vm in examVms)
            {
                var detail = details[vm.Id];
                vm.TotalQuestions = detail.TotalQuestions;
                vm.CourseId = detail.Entity.CourseId;
                vm.CourseName = detail.CourseName;
                vm.Course = null;
            }

            return new PagingResponse<ExamVM>()
            {
                Records = examVms,
                TotalRecords = totalRecord,
                PageNumber = request.PageNumber
            };
        }

        public ExamVM GetByIdCustom(int id)
        {
            var entity = _repository.AsQueryable()
                .Include(x => x.Course)
                .Include(x => x.ExamQuestions)
                .FirstOrDefault(x => x.Id == id && x.Status != GeneralStatus.Deleted);

            if (entity == null)
            {
                return null;
            }

            var examVm = _mapper.Map<ExamVM>(entity);
            examVm.TotalQuestions = entity.ExamQuestions?.Count ?? 0;
            examVm.CourseId = entity.CourseId;
            examVm.CourseName = entity.Course?.Title;
            examVm.Course = null;

            return examVm;
        }
    }
}
