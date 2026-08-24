using AutoMapper;
using BLL.DTOs;
using DAL.EF.Tables;
using DAL.Repos;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BLL.Services
{
    public class AuthService
    {
        AdminRepo adminRepo;
        RestaurantRepo restaurantRepo;
        EmployeeRepo employeeRepo;
        IMapper mapper;

        // Move this to appsettings in STEP 6 if you want
        string jwtKey = "ZeroHungerSecretKeyMustBeAtLeast32Chars!!";

        public AuthService(
            AdminRepo adminRepo,
            RestaurantRepo restaurantRepo,
            EmployeeRepo employeeRepo,
            IMapper mapper)
        {
            this.adminRepo = adminRepo;
            this.restaurantRepo = restaurantRepo;
            this.employeeRepo = employeeRepo;
            this.mapper = mapper;
        }

        public LoginResponseDTO Login(LoginDTO dto)
        {
            var admin = adminRepo.GetByEmail(dto.Email);
            if (admin != null && admin.PasswordHash == dto.Password)
            {
                return new LoginResponseDTO
                {
                    Id = admin.Id,
                    Name = admin.Name,
                    Email = admin.Email,
                    Role = "Admin",
                    Token = CreateToken(admin.Id, admin.Email, "Admin")
                };
            }

            var restaurant = restaurantRepo.GetByEmail(dto.Email);
            if (restaurant != null && restaurant.PasswordHash == dto.Password)
            {
                return new LoginResponseDTO
                {
                    Id = restaurant.Id,
                    Name = restaurant.Name,
                    Email = restaurant.Email,
                    Role = "Restaurant",
                    Token = CreateToken(restaurant.Id, restaurant.Email, "Restaurant")
                };
            }

            var employee = employeeRepo.GetByEmail(dto.Email);
            if (employee != null && employee.PasswordHash == dto.Password)
            {
                return new LoginResponseDTO
                {
                    Id = employee.Id,
                    Name = employee.Name,
                    Email = employee.Email,
                    Role = "Employee",
                    Token = CreateToken(employee.Id, employee.Email, "Employee")
                };
            }

            return null;
        }

        public bool RegisterRestaurant(RegisterRestaurantDTO dto)
        {
            if (restaurantRepo.GetByEmail(dto.Email) != null)
                throw new Exception("Email already registered");

            if (employeeRepo.GetByEmail(dto.Email) != null || adminRepo.GetByEmail(dto.Email) != null)
                throw new Exception("Email already registered");

            var restaurant = mapper.Map<Restaurant>(dto);
            restaurant.PasswordHash = dto.Password;
            return restaurantRepo.Add(restaurant);
        }

        public bool RegisterEmployee(RegisterEmployeeDTO dto)
        {
            if (employeeRepo.GetByEmail(dto.Email) != null)
                throw new Exception("Email already registered");

            if (restaurantRepo.GetByEmail(dto.Email) != null || adminRepo.GetByEmail(dto.Email) != null)
                throw new Exception("Email already registered");

            var employee = mapper.Map<Employee>(dto);
            employee.PasswordHash = dto.Password;
            employee.IsAvailable = true;
            return employeeRepo.Add(employee);
        }

        string CreateToken(int id, string email, string role)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, id.ToString()),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Role, role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: "ZeroHunger",
                audience: "ZeroHungerUsers",
                claims: claims,
                expires: DateTime.Now.AddHours(6),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}