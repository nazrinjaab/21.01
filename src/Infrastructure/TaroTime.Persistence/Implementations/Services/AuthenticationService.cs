using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TaroTime.Application.DTOs.AppUsers;
using TaroTime.Application.DTOs.Tokens;
using TaroTime.Application.Interfaces.Services;
using TaroTime.Domain.Entities;

namespace TaroTime.Persistence.Implementations.Services
{
    internal class AuthenticationService: IAuthenticationService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        private readonly ITokenService _tokenService;

        public AuthenticationService(UserManager<AppUser> userManager, 
            IMapper mapper,
            IConfiguration configuration,
            ITokenService tokenService)
        {
            _userManager = userManager;
            _mapper = mapper;
            _configuration = configuration;
            _tokenService = tokenService;
        }
        public async Task RegisterAsync(RegisterDto userDto)
        {
            IdentityResult result = await _userManager.CreateAsync(_mapper.Map<AppUser>(userDto), userDto.Password);

            if (!result.Succeeded)
            {
                StringBuilder sb = new();
                foreach (IdentityError error in result.Errors)
                {
                    sb.Append(error.Description);
                }
                throw new Exception(sb.ToString());
            }

        }

        public async Task<TokenResponseDto> LoginAsync(LoginDto userDto)
        {
            AppUser user= await _userManager.Users.FirstOrDefaultAsync(u=>u.UserName==userDto.UsernameOrEmail || u.Email==userDto.UsernameOrEmail);
            if (user==null)
            {
                throw new Exception("username,email or password is incorrect");
            }

            bool result = await _userManager.CheckPasswordAsync(user, userDto.Password);
            if (!result)
            {
                await _userManager.AccessFailedAsync(user);
                throw new Exception("username, email or password is incorrect");
            }

           return  _tokenService.CreateAccessToken(user, 15);
        }
    }
}
