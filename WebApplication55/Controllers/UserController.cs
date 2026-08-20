using Azure.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApplication55.dto;
using WebApplication55.Interface;
using WebApplication55.model;

namespace WebApplication55.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {

        private readonly IUserServices _service;

        public UserController(IUserServices service)
        {
            _service = service;
        }
        //[HttpPost("Add")]
        //public IActionResult AddUser()
        //{
        //    return Ok("User Controller Working");
        //}

    
        [HttpPost]
        [Route("AddRegister")]
        public async Task<IActionResult> AddUser(UserRegister userdto)
        {
            try
            {
               
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }


                var newUser = await _service.AddUser(userdto);

                return Ok(new { message = "User Add Successfully"});
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("AddLogin")]
        public async Task<IActionResult> AddUserLogin(UserLogin userdto)
        {
            try
            {

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }


              var addlogin=  await _service.AddLogin(userdto);

                return Ok(addlogin);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
