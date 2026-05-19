using AutoMapper;
using CMG_Retail_ERP_Service.Models;
using CMG_Retail_ERP_Service.Repositories.Role.Dto;
using CMG_Retail_ERP_Service.Repositories.User.Dto;

public class UserMapper : Profile
{
    public UserMapper()
    {
        AllowNullDestinationValues = null;

        CreateMap<Role, RoleReadDto>();

        CreateMap<UserMaster, UserReadDto>()
            .ForMember(dest => dest.Roles,
                opt => opt.MapFrom(src => src.Roles));  // <-- map list to list

        

        // For write/update
        CreateMap<UserWriteDto, UserMaster>();
        CreateMap<UserUpdateDto, UserMaster>();
        CreateMap<UserIdentityWriteDto, UserMaster>();

        CreateMap<EnumType, EnumTypeReadDto>().ReverseMap();
    }
}
