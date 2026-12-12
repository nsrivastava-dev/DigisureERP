using DigisureERP.Application.DTOs;
using DigisureERP.Application.Interfaces;
using DigisureERP.Domain.Entities;
using DigisureERP.Domain.Exceptions;

namespace DigisureERP.Application.Services;

public class EmailEventsService
{
    private readonly IEmailEventsRepository _repo;

    public EmailEventsService(IEmailEventsRepository repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<EmailEventsDto>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(Map);

    public async Task<EmailEventsDto> GetByKeyAsync(string key)
    {
        var t = await _repo.GetByKeyAsync(key)
            ?? throw new NotFoundException("EmailTemplate", key);
        return Map(t);
    }

    public async Task UpdateAsync(string key, UpdateEmailEventsDto dto)
    {
        var t = await _repo.GetByKeyAsync(key)
            ?? throw new NotFoundException("EmailEvents", key);

        t.Recipients = dto.Recipients;
        t.CC_Recipients = dto.CC_Recipients;
        t.BCC_Recipients = dto.BCC_Recipients;
        t.EmailSubject = dto.EmailSubject;
        t.EmailBody = dto.EmailBody;

        await _repo.UpdateAsync(t);
    }

  

    private static EmailEventsDto Map(EmailEvents t) => new()
    {
        EmailEventID = t.EmailEventID,
        Event_Code = t.Event_Code,
        Recipients = t.Recipients,
        CC_Recipients = t.CC_Recipients,
        BCC_Recipients = t.BCC_Recipients,
        EmailSubject = t.EmailSubject,
        EmailBody = t.EmailBody
    };
}
