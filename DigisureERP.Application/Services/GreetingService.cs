using DigisureERP.Application.DTOs;
using DigisureERP.Application.Interfaces;
using DigisureERP.Domain.Entities;

namespace DigisureERP.Application.Services;

public class GreetingService
{
    private readonly IUnitOfWork _uow;

    public GreetingService(IUnitOfWork uow) => _uow = uow;

    public async Task<IEnumerable<GreetingDto>> GetAllAsync()
    {
        var rows = await _uow.Greetings.GetAllAsync();
        return rows.Select(x => new GreetingDto
        {
            Id = x.Id,
            Message = x.Message,
            IsActive = x.IsActive,
            CreatedAt = x.CreatedAt
        });
    }

    public async Task<GreetingDto> CreateAsync(CreateGreetingDto dto, string createdBy)
    {
        var entity = new Greeting
        {
            Message = dto.Message.Trim(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = createdBy
        };

        entity.Id = await _uow.Greetings.AddAsync(entity);

        return new GreetingDto
        {
            Id = entity.Id,
            Message = entity.Message,
            IsActive = entity.IsActive,
            CreatedAt = entity.CreatedAt
        };
    }
}
