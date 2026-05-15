using AutoMapper;
using SmartClinic.Application.Interfaces.Repositories;
using SmartClinic.Application.Interfaces.Services.Base;

namespace SmartClinic.Application.Services.Base;

public class BaseService<TEntity, TDto, TCreateDto, TUpdateDto, TKey>
    : IBaseService<TDto, TCreateDto, TUpdateDto, TKey>
    where TEntity : class
    where TDto : class
    where TCreateDto : class
    where TUpdateDto : class
{
    protected readonly IUnitOfWork _unitOfWork;
    protected readonly IGenericRepository<TEntity, TKey> _repository;
    protected readonly IMapper _mapper;

    public BaseService(
        IUnitOfWork unitOfWork,
        IGenericRepository<TEntity, TKey> repository,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _repository = repository;
        _mapper = mapper;
    }

    public virtual async Task<IEnumerable<TDto>> GetAllAsync()
    {
        var data = await _repository.GetAllAsync();

        return _mapper.Map<IEnumerable<TDto>>(data);
    }

    public virtual async Task<TDto?> GetByIdAsync(TKey id)
    {
        var entity = await _repository.GetByIdAsync(id);

        if (entity == null)
            return null;

        return _mapper.Map<TDto>(entity);
    }

    public virtual async Task<TDto> AddAsync(TCreateDto dto)
    {
        var entity = _mapper.Map<TEntity>(dto);

        await _repository.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<TDto>(entity);
    }

    public virtual async Task<TDto?> UpdateAsync(TKey id, TUpdateDto dto)
    {
        var entity = await _repository.GetByIdAsync(id);

        if (entity == null)
            return null;

        _mapper.Map(dto, entity);

        _repository.Update(entity);

        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<TDto>(entity);
    }

    public virtual async Task<bool> DeleteAsync(TKey id)
    {
        var entity = await _repository.GetByIdAsync(id);

        if (entity == null)
            return false;

        _repository.Delete(entity);

        await _unitOfWork.SaveChangesAsync();

        return true;
    }
}