using AutoMapper;
using Hotel.DTOs;
using Hotel.Models;
using System.Numerics;

namespace Hotel.Heper
{
    public class ProfileMapping : Profile
    {
        public ProfileMapping()
        {
            //Add Department
            CreateMap<AddDepartmentDTO, Department>();

            //Return Doctor 
            CreateMap<Staff, ReturnStaffDTO>();

            CreateMap<Department, DepartmentDetailsDTO>();

            //Add Doctor
            CreateMap<AddStuffDTO, Staff>();


            //Return patient
            CreateMap<Guest, ReturnGuestDTO>();
            CreateMap<Staff, StuffDetails>();
            CreateMap<Room, RoomDetails>();

            //Add Patient
            CreateMap<AddGuestDTO, Guest>();
            CreateMap<AddRoomDetailsDTO, Room>();
        }
    }
}
