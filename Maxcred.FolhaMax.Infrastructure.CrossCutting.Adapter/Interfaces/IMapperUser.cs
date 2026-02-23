using Maxcred.FolhaMax.Application.DTO.DTO;
using Maxcred.FolhaMax.Domain.Models;

namespace Maxcred.FolhaMax.Infrastructure.CrossCutting.Adapter.Interfaces;

public interface IMapperUser
{
    #region Mappers

    User MapperToEntity(UserDTO userDto);

    IEnumerable<UserDTO> MapperListUsers(IEnumerable<User> users);

    UserDTO MapperToDTO(User User);

    #endregion
}