using AutoMapper;
using Maxcred.FolhaMax.Application.DTO.DTO;
using Maxcred.FolhaMax.Domain.Models;
using Maxcred.FolhaMax.Infrastructure.CrossCutting.Adapter.Interfaces;

namespace Maxcred.FolhaMax.Infrastructure.CrossCutting.Adapter.Map;

public class MapperUser : IMapperUser
{
    private readonly IMapper _mapper;

    public MapperUser(IMapper mapper)
    {
        _mapper = mapper;
    }

    #region methods

    public User MapperToEntity(UserDTO userDto)
    {
        return _mapper.Map<User>(userDto);
    }

    public IEnumerable<UserDTO> MapperListUsers(IEnumerable<User> users)
    {
        return _mapper.Map<IEnumerable<UserDTO>>(users);
    }

    public UserDTO MapperToDTO(User user)
    {
        return _mapper.Map<UserDTO>(user);
    }

    #endregion
}