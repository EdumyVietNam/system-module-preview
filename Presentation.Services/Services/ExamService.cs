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
                .Where(x => x.Status != GeneralStatus.Deleted)
                .Include(x => x.Course)
                .Include(x => x.ExamQuestions);

            var filteredItems = query.ToList();

            if (!string.IsNullOrWhiteSpace(request.Keyword))
            {
                filteredItems = filteredItems.Where(x =>
                    VietnameseStringHelper.ContainsNormalized(x.Title, request.Keyword)).ToList();
            }

            var totalRecord = filteredItems.Count;
            var items = filteredItems
                .OrderByDescending(x => x.CreatedAt)
                .ThenByDescending(x => x.Id)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            var examVms = _mapper.Map<List<ExamVM>>(items);
            foreach (var vm in examVms)
            {
                var entity = items.First(x => x.Id == vm.Id);
                vm.TotalQuestions = entity.ExamQuestions?.Count ?? 0;
                vm.CourseId = entity.CourseId;
                vm.CourseName = entity.Course?.Title;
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
