using Microsoft.AspNetCore.Mvc;
using ProductApi.Models;
using ProductApi.Services;

namespace ProductApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class USERSController : ControllerBase
    {
        private readonly IUserService _service;

        public USERSController(IUserService service)
        {
            _service = service;
        }

        // GET: api/users
        [HttpGet]
        public ActionResult<IEnumerable<USERS>> GetAll()
        {
            return Ok(_service.GetAll());
        }

        // GET: api/users/5
        [HttpGet("{id}")]
        public ActionResult<USERS> GetById(int id)
        {
            var user = _service.GetById(id);
            if (user is null) return NotFound();
            return Ok(user);
        }

        // POST: api/users
        [HttpPost]
        public ActionResult<USERS> Create(USERS user)
        {
            var created = _service.Create(user);
            return CreatedAtAction(nameof(GetById), new { id = created.user_id }, created);
        }

        // PUT: api/users/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, USERS user)
        {
            var success = _service.Update(id, user);
            if (!success) return NotFound();
            return NoContent();
        }

        // DELETE: api/users/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var success = _service.Delete(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}