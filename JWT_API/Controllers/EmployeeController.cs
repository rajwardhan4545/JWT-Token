using JWT_API.Models;
using JWT_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JWT_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class EmployeeController : ControllerBase
    {

        IEmployeeService iemployee;

        public EmployeeController(IEmployeeService iemployee)
        {
            this.iemployee= iemployee;
        }
        //public IActionResult Index()
        //{
        //    return View();
        //}

        [HttpGet]
        [Authorize]
        public IEnumerable<Employee> Get()
        {
            return iemployee.GetAllEmployee();
        }

        [HttpGet("{id}")]
        public Employee? Get(int id)
        {
            return iemployee.GetEmployee(id);
        }

        [HttpPost]
        public ActionResult post([FromBody] Employee emp)
        {
            iemployee.Add(emp);

            return CreatedAtAction("Get", new { id = emp.Id }, emp);
        }

        [HttpPut("{id}")]
        public void Put(int id, [FromBody] Employee emp) 
        { 
            if(id!=emp.Id)
            {

            }
            Employee? e1 = iemployee.GetEmployee(id);

            if(e1!=null)
            {
                iemployee.Update(e1);
            }

        }

        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            Employee? e1 = iemployee.GetEmployee(id);
            if(e1!=null)
            {
                iemployee.Delete(id);
            }
        }
    }
}
