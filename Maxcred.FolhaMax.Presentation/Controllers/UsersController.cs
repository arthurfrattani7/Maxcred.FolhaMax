using Maxcred.FolhaMax.Application.DTO.DTO;
using Maxcred.FolhaMax.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Maxcred.FolhaMax.Presentation.Controllers;

[Route("[controller]")]
[ApiController]
public class UsersController : ControllerBase
{
            private readonly IApplicationServiceUser _applicationServiceUser;


        public UsersController(IApplicationServiceUser ApplicationServiceUser)
        {
            _applicationServiceUser = ApplicationServiceUser;
        }
        // GET api/values
        [HttpGet]
        public ActionResult<IEnumerable<string>> Get()
        {
            return Ok(_applicationServiceUser.GetAll());
        }

        // GET api/values/5
        [HttpGet("{id}")]
        public ActionResult<string> Get(int id)
        {
            return Ok(_applicationServiceUser.GetById(id));
        }

        // POST api/values
        [HttpPost]
        public ActionResult Post([FromBody] UserDTO userDto)
        {
            try
            {
                if (userDto == null)
                    return NotFound();

                _applicationServiceUser.Add(userDto);
                return Ok("Usuário cadastrado com sucesso!");
            }
            catch (Exception ex)
            {

                throw ex;
            }


        }

        // PUT api/values/5
        [HttpPut]
        public ActionResult Put([FromBody] UserDTO userDto)
        {
            try
            {
                if (userDto == null)
                    return NotFound();

                _applicationServiceUser.Update(userDto);
                return Ok("Usuário atualizado com sucesso!");
            }
            catch (Exception)
            {

                throw;
            }
        }

        // DELETE api/values/5
        [HttpDelete()]
        public ActionResult Delete([FromBody] UserDTO userDto)
        {
            try
            {
                if (userDto == null)
                    return NotFound();

                _applicationServiceUser.Remove(userDto);
                return Ok("Usuário removido com sucesso!");
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }
}