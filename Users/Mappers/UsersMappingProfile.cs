using AutoMapper;
using System.Collections.Generic;
using bootdey_api.Users.Model;
using bootdey_api.Users.Dtos;


namespace bootdey_api.Users.Mappers
{
    public class UsersMappingProfile:Profile
    {

        public UsersMappingProfile()
        {

            CreateMap<UserRequest, User>();
            CreateMap<User, UserResponse>();
            CreateMap<UserUpdateRequest, User>();







        }






    }
}
