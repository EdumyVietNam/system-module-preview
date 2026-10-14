using Presentation.Common.Constants;
using Presentation.Common.Helpers;
using Presentation.Context.DTOs.Pagination;
using Presentation.Context.DTOs.SubjectCategory;
using Presentation.Context.ViewModels;
using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class CatSubjectCategoryService : EntityServices<CAT_SubjectCategory>, ICatSubjectCategoryService
    {
        private readonly ISubjectCategoryRepository _repository;

        public CatSubjectCategoryService(ISubjectCategoryRepository repository) : base(repository)
        {
            _repository = repository;
        }

        private static CatSubjectCategoryVM ToView(CAT_SubjectCategory entity) => new()
        {
            Id = entity.Id,
            Code = entity.Code ?? "",
            Name = entity.Name ?? "",
            Description = entity.Description,
            ParentId = entity.ParentId,
            IsDefault = entity.IsDefault ?? false,
            SortOrder = entity.SortOrder ?? 0,
            Status = entity.Status,
            CreatedAt = entity.CreatedAt
        };

        private List<CAT_SubjectCategory> ReadItems(bool activeOnly = false) => _repository
            .GetMany(x => activeOnly ? x.Status == GeneralStatus.Active : x.Status != GeneralStatus.Deleted)
            .ToList();

        private static List<CatSubjectCategoryVM> BuildTree(List<CAT_SubjectCategory> items)
        {
            var children = items.Where(x => x.ParentId.HasValue).ToLookup(x => x.ParentId!.Value);
            return items.Where(x => x.ParentId == null)
                .OrderBy(x => x.SortOrder ?? 0).ThenBy(x => x.Id)
                .Select(x =>
                {
                    var view = ToView(x);
                    view.Children = children[x.Id].OrderBy(c => c.SortOrder ?? 0).ThenBy(c => c.Id)
                        .Select(ToView).ToList();
                    return view;
                }).ToList();
        }

        public List<CatSubjectCategoryVM> GetTree(bool activeOnly = false) => BuildTree(ReadItems(activeOnly));

        public List<CatSubjectCategoryVM> GetParents() => ReadItems()
            .Where(x => x.ParentId == null).OrderBy(x => x.SortOrder ?? 0).ThenBy(x => x.Id)
            .Select(ToView).ToList();

        private CAT_SubjectCategory RequireCategory(int id)
        {
            if (id <= 0) throw new ArgumentException("invalid_request");
            var entity = _repository.GetById(id);
            if (entity == null || entity.Status == GeneralStatus.Deleted)
                throw new KeyNotFoundException("subject_category_not_found");
            return entity;
        }

        public List<CatSubjectCategoryVM> GetChildren(int parentId)
        {
            var parent = RequireCategory(parentId);
            if (parent.ParentId.HasValue) throw new ArgumentException("subject_category_parent_invalid");
            return _repository.GetMany(x => x.ParentId == parentId && x.Status != GeneralStatus.Deleted)
                .OrderBy(x => x.SortOrder ?? 0).ThenBy(x => x.Id).AsEnumerable().Select(ToView).ToList();
        }

        public CatSubjectCategoryVM GetDetail(int id)
        {
            var entity = RequireCategory(id);
            var view = ToView(entity);
            if (entity.ParentId == null) view.Children = GetChildren(id);
            return view;
        }

        public PagingResponse<CatSubjectCategoryVM> GetPage(PagingRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);
            IEnumerable<CatSubjectCategoryVM> trees = GetTree();
            if (!string.IsNullOrWhiteSpace(request.Keyword))
                trees = trees.Where(x => VietnameseStringHelper.ContainsNormalized(x.Name, request.Keyword)
                    || x.Children!.Any(c => VietnameseStringHelper.ContainsNormalized(c.Name, request.Keyword)));
            var matched = trees.ToList();
            var sortBy = request.SortBy?.Trim().ToLowerInvariant();
            var descending = request.IsDescending == true;
            // Preserve the historical default ordering when no sort column is supplied.
            IEnumerable<CatSubjectCategoryVM> ordered = sortBy switch
            {
                null or "" => matched.OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id),
                "id" => Sort(matched, x => x.Id, descending),
                "code" => Sort(matched, x => x.Code, descending),
                "name" => Sort(matched, x => x.Name, descending),
                "sortorder" => Sort(matched, x => x.SortOrder, descending),
                "createdat" => Sort(matched, x => x.CreatedAt, descending),
                _ => throw new ArgumentException("invalid_request")
            };
            var page = Math.Max(1, request.PageNumber);
            var offset = ((long)page - 1) * request.PageSize;
            return new PagingResponse<CatSubjectCategoryVM>
            {
                PageNumber = page,
                TotalRecords = matched.Count,
                Records = offset >= matched.Count ? new() : ordered.Skip((int)offset).Take(request.PageSize).ToList()
            };
        }

        private static IOrderedEnumerable<CatSubjectCategoryVM> Sort<T>(IEnumerable<CatSubjectCategoryVM> items,
            Func<CatSubjectCategoryVM, T> key, bool descending) =>
            (descending ? items.OrderByDescending(key) : items.OrderBy(key)).ThenBy(x => x.Id);

        public override Task<bool> IsDuplicateCode(string code, int? id = null) => Task.FromResult(
            _repository.AsQueryable().Where(x => !id.HasValue || x.Id != id.Value).AsEnumerable()
                .Any(x => VietnameseStringHelper.EqualsNormalized(x.Code, code)));

        private async Task ValidateWrite(string? code, string? name, GeneralStatus status, int? parentId, int? id = null)
        {
            if (string.IsNullOrWhiteSpace(code) || code.Trim().Length > 50 || string.IsNullOrWhiteSpace(name)
                || name.Trim().Length > 255 || (status != GeneralStatus.Active && status != GeneralStatus.InActive))
                throw new ArgumentException("invalid_request");
            if (await IsDuplicateCode(code, id)) throw new ArgumentException("subject_category_code_duplicate");
            if (parentId.HasValue)
            {
                if (parentId <= 0 || parentId == id) throw new ArgumentException("subject_category_parent_invalid");
                var parent = _repository.GetById(parentId.Value);
                if (parent == null || parent.Status == GeneralStatus.Deleted || parent.ParentId.HasValue)
                    throw new ArgumentException("subject_category_parent_invalid");
                if (id.HasValue && _repository.AsQueryable().Any(x => x.ParentId == id.Value && x.Status != GeneralStatus.Deleted))
                    throw new ArgumentException("subject_category_has_children");
            }
        }

        public async Task<CatSubjectCategoryVM> CreateCategoryAsync(CatSubjectCategoryVM request)
        {
            ArgumentNullException.ThrowIfNull(request);
            await ValidateWrite(request.Code, request.Name, request.Status, request.ParentId);
            var entity = new CAT_SubjectCategory
            {
                Code = request.Code.Trim(),
                Name = request.Name.Trim(),
                Description = request.Description,
                ParentId = request.ParentId,
                IsDefault = request.IsDefault,
                SortOrder = request.SortOrder,
                Status = request.Status,
                CreatedAt = DateTime.UtcNow
            };
            _repository.Add(entity);
            _repository.SaveChanges();
            return ToView(entity);
        }

        public async Task<CatSubjectCategoryVM> UpdateCategoryAsync(int id, SubjectCategoryCreate request)
        {
            ArgumentNullException.ThrowIfNull(request);
            var entity = RequireCategory(id);
            await ValidateWrite(request.Code, request.Name, request.Status, request.ParentId, id);
            entity.Code = request.Code!.Trim();
            entity.Name = request.Name!.Trim();
            entity.Description = request.Description;
            entity.ParentId = request.ParentId;
            entity.IsDefault = request.IsDefault;
            entity.SortOrder = request.SortOrder;
            entity.Status = request.Status;
            entity.UpdatedAt = DateTime.UtcNow;
            _repository.Update(entity);
            _repository.SaveChanges();
            return ToView(entity);
        }

        public async Task DeleteCategoryAsync(int id)
        {
            var entity = RequireCategory(id);
            if (await _repository.HasLiveReferencesAsync(id)) throw new ArgumentException("subject_category_is_inuse");
            entity.Status = GeneralStatus.Deleted;
            entity.UpdatedAt = DateTime.UtcNow;
            _repository.Update(entity);
            _repository.SaveChanges();
        }
    }
}
