using AutoMapper;
using DigisureERP.Application.DTOs;
using DigisureERP.Domain.Entities;

namespace DigisureERP.Application.Mappings;

public partial class MappingProfile
{
    partial void ConfigureSecurityMappings()
    {
        CreateMap<User, UserDto>()
    .ForMember(d => d.RoleName, o => o.MapFrom(s => s.Role != null ? s.Role.Name : string.Empty));

        CreateMap<Role, RoleDto>();
        CreateMap<CreateRoleDto, Role>()
            .ForMember(d => d.CreatedAt, o => o.Ignore());

        CreateMap<Permission, PermissionDto>()
            .ForMember(d => d.PermissionCode, o => o.MapFrom(s => s.PermissionCode))
            .ForMember(d => d.PermissionName, o => o.MapFrom(s => s.PermissionName))
            .ForMember(d => d.MenuParentId, o => o.MapFrom(s => s.MenuParentId))
            .ForMember(d => d.Url, o => o.MapFrom(s => s.Url))
            .ForMember(d => d.Icon, o => o.MapFrom(s => s.Icon))
            .ForMember(d => d.OrderIndex, o => o.MapFrom(s => s.OrderIndex));


        CreateMap<Greeting, GreetingDto>();
        CreateMap<EmailTemplate, EmailTemplateDto>();
    }
}