using AutoMapper;
using ECommerceApi.Models;
using ECommerceApi.DTOs.UserDto;

namespace ECommerceApi.Mappings
{
    public class UserProfile: Profile
    {
        public UserProfile()
        {
            CreateMap<User, LoginDto>();
            CreateMap<RegistrarUserDto, User>();
        }
    }
}
