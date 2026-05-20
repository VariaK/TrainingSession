using LibraryManagement.Models;
using LibraryManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MembersController : ControllerBase
    {
        private readonly IMemberService _service;

        public MembersController(IMemberService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult AddMember(Member member)
        {
            try
            {
                _service.AddMember(member);

                return Ok(new
                {
                    Message = "Member added successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public IActionResult GetAllMembers()
        {
            return Ok(_service.GetAllMembers());
        }

        [HttpGet("{id}")]
        public IActionResult GetMemberById(int id)
        {
            var member = _service.GetMemberById(id);

            if (member == null)
                return NotFound();
            return Ok(member);
        }
    }
}