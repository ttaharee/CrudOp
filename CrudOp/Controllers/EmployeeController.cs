using CrudOp.Data;
using CrudOp.Models;
using Microsoft.AspNetCore.Mvc;

namespace CrudOp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly EmployeeRepository _repository;

        public EmployeeController(EmployeeRepository repository)
        {
            _repository = repository;
        }

        // GET: api/Employee
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_repository.GetAll());
        }

        // GET: api/Employee/1
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var employee = _repository.GetById(id);

            if (employee == null)
                return NotFound();

            return Ok(employee);
        }

        // POST: api/Employee
        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            var created = _repository.Add(employee);

            return CreatedAtAction(nameof(GetById),
                new { id = created.Id },
                created);
        }

        // PUT: api/Employee/1
        [HttpPut("{id}")]
        public IActionResult Update(int id, Employee employee)
        {
            var updated = _repository.Update(id, employee);

            if (!updated)
                return NotFound();

            return NoContent();
        }

        // DELETE: api/Employee/1
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var deleted = _repository.Delete(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}