using Maxcred.FolhaMax.Application.DTO.DTO;

namespace Maxcred.FolhaMax.Application.Interfaces;

public interface IApplicationServiceUser
{
    void Add(UserDTO obj);

    UserDTO GetById(int id);

    IEnumerable<UserDTO> GetAll();

    void Update(UserDTO obj);

    void Remove(UserDTO obj);

    void Dispose();

}