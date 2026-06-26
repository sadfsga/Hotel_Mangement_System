using AutoMapper;
using Hotel.DTOs;
using Hotel.Models;
using Hotel.Repo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IGeneric<Department> _generic;
        private readonly IMapper _mapper;
        public DepartmentController(IGeneric<Department> generic, IMapper mapper)
        {
            _generic = generic;
            _mapper = mapper;
        }

        //post 
        [HttpPost]
        public async Task<ActionResult> AddDepatment(AddDepartmentDTO departmentDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            var result = _mapper.Map<Department>(departmentDTO);
            await _generic.Add(result);
            return Ok(new { message = "You Add New Department" });
        }
    }
}
