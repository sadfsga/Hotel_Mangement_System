using AutoMapper;
using Hotel.DTOs;
using Hotel.Models;
using Hotel.Repo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Numerics;

namespace Hotel.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StaffController : ControllerBase
    {
        private readonly StaffRepo _StaffRepo;
        private readonly IMapper _mapper;
        private readonly IGeneric<Department> _generic;
        public StaffController(StaffRepo StaffRepo, IMapper mapper, IGeneric<Department> generic)
        {
            _StaffRepo = StaffRepo;
            _mapper = mapper;
            _generic = generic;
        }

        //Get By ID
        [HttpGet("{id}")]
        public async Task<ActionResult<ReturnStaffDTO>> GetStaffs(int id)
        {
            var Staff = await _StaffRepo.GEtById(id);
            if (Staff == null)
                return NotFound(new { message = "Staff Not Found" });

            var result = _mapper.Map<ReturnStaffDTO>(Staff);
            return Ok(result);

        }

        //post 
        [HttpPost]
        public async Task<ActionResult> AddDoctor(AddStuffDTO StaffDto)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            var Department = await _generic.GEtById(StaffDto.DepartmentId);
            if (Department == null)
                return NotFound(new { message = "Department not found" });

            var result = _mapper.Map<Staff>(StaffDto);
            await _StaffRepo.Add(result);
            return Ok(new { message = "You Add New Staff" });
        }
    }
}
