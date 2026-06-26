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
    public class GuestController : ControllerBase
    {
        private readonly GuestRepo _GuestRepo;
        private readonly IMapper _mapper;
        private readonly StaffRepo _StaffRepo;
        public GuestController(GuestRepo GuestRepo, IMapper mapper, StaffRepo StuffRepo)
        {
            _GuestRepo = GuestRepo;
            _mapper = mapper;
            _StaffRepo = StuffRepo;
        }


        //Get
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ReturnGuestDTO>>> GetGuests()
        {
            var Guests = await _GuestRepo.GetAll();
            var result = _mapper.Map<IEnumerable<ReturnGuestDTO>>(Guests);
            return Ok(result);
        }

        //Delete
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteGuest(int id)
        {
            var Guest = await _GuestRepo.Delete(id);
            if (Guest == false)
                return NotFound(new { message = "Guest not found" });

            return Ok(new { message = "You Delete Guest" });
        }

        //post
        [HttpPost]
        public async Task<ActionResult> AddGuest(AddGuestDTO GuestDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            var result = _mapper.Map<Guest>(GuestDTO);

            // []
            if (GuestDTO.StuffsId != null)
            {
                foreach (int ID in GuestDTO.StuffsId)
                {
                    var Staff = await _StaffRepo.GEtById(ID);

                    if (Staff == null)
                        return NotFound(new { message = "Staff Not found" });

                    result.Staffs.Add(Staff);
                }
            }

            await _GuestRepo.Add(result);
            return Ok(new { message = "You add new Guest" });

        }

        //put
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdatePatient(AddGuestDTO GuestDTO, int id)
        {
            var Guest = await _GuestRepo.GEtById(id);

            if (Guest == null)
                return NotFound(new { message = "Guest not found" });

            //update patient data
            Guest.Name = GuestDTO.Name;
            Guest.Email = GuestDTO.Email;

            //uupdate device data
            if (GuestDTO.Room != null)
                Guest.Room.RoomNumber = GuestDTO.Room.RoomNumber;


            //update teacher id 

            if (GuestDTO.StuffsId != null)
            {
                Guest.Staffs.Clear();
                foreach (var ID in GuestDTO.StuffsId)
                {
                    var Staff = await _StaffRepo.GEtById(ID);
                    if (Staff == null)
                        return NotFound(new { message = "Staff not found" });
                    Guest.Staffs.Add(Staff);
                }
            }


            //updat
            await _GuestRepo.update(Guest);
            return Ok(new { message = "you update new Guest" });
        }


    }
}
