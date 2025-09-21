using ChatApp.Consts;
using ChatApp.Contracts.Account.Responses;
using ChatApp.Contracts.Auth.Requests;
using ChatApp.Models;
using Mapster;

namespace ChatApp.Mapping
{
    public class MappingConfigurations : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {

            // You Make Manual Mapping  Property Name Is Different

            config.NewConfig<RegisterRequest, ApplicationUser>()
                .Map(dest => dest.UserName, src => src.Email);

            config.NewConfig<ApplicationUser, UserProfileResponse>()
                .Map(dest => dest.HasPassword, src => src.PasswordHash != null);

            config.NewConfig<ApplicationUser, UserProfileResponse>()
                .Map(dest => dest.ImageProfileUrl,
                src => string.IsNullOrEmpty(src.ImageProfile) ? null : $"/{ImageProfileSettings.StoredFolderName}/{src.ImageProfile}");
        }
    }
}
