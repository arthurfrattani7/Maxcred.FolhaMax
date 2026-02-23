using AutoMapper;
using Maxcred.FolhaMax.Application.DTO.DTO;
using Maxcred.FolhaMax.Domain.Models;

namespace Maxcred.FolhaMax.Infrastructure.CrossCutting.Adapter.Map;

public class UserMappingProfile : Profile
{
    public UserMappingProfile()
    {
        CreateMap<User, UserDTO>().ReverseMap();
    }
}
