using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMG_Retail_ERP_Service.Repositories.Authentication.Dto;
using CMG_Retail_ERP_Service.Repositories.Response;
using CMG_Retail_ERP_Service.Repositories.User.Dto;

namespace CMG_Retail_ERP_Service.Repositories.Authentication
{
    public interface IAuthRepository
    {

        Task<AuthResponseDto> LoginIdentity(LoginIdentityDto loginMobileDto);

        Task<AuthResponseDto> LoginSystem(LoginDto loginDto);

        Task<BaseResponse<string>> ResetPasswordAsync(ResetPasswordDto dto);

        Task<AuthResponseDto> Login(LoginDto loginDto);

    }
}
