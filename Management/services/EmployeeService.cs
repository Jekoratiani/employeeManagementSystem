using AutoMapper;
using Management.Models;
using Management.Models.Responses;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ProjectManagement.Models;
using ProjectManagement.Models.Exceptions;
using ProjectManagement.Models.request;
using ProjectManagement.Models.Requests;
using ProjectManagement.Models.Responses;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ProjectManagement.services
{
    public class EmployeeService(EmployeeManagementSystemContext context, IMapper mapper) : IEmployeeService
    {
        public async Task DeleteEmployee(Guid Id)
        {
            var user = await context.Employees.FindAsync(Id)
              ?? throw new ElementNotFoundException($"Employee with id {Id} not found");

            context.Employees.Remove(user);

            await context.SaveChangesAsync();
        }

        public async Task<List<EmployeeResponse>> GetAllEmployees()
        {
            var users = await context.Employees.ToListAsync();

            return mapper.Map<List<EmployeeResponse>>(users);
        }

        public async Task<string> LoginEmployee(AuthEmployeeRequest request)
        {
            var user = await context.Employees
              .Include(e => e.EmployeePositions)
      .ThenInclude(ep => ep.Position)
              .FirstOrDefaultAsync(x => x.Email == request.Email);

            if (user == null)
                throw new Exception("User not found");

            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(request.EmployeePassword, user.EmployeePassword);

            if (!isPasswordValid)
                throw new UnauthorizedAccessException("Email or Password is incorrect!");

            var roles = user.EmployeePositions
    .Select(ep => ep.Position.PositionName).ToList();

           




            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Email, user.Email)
    };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }
            ;

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("THIS_IS_MY_SUPER_SECRET_KEY_1234567890!!")
            );

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: "project-management",
                audience: "project-management",
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: creds
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            return tokenString;
        }



        public async Task<EmployeeResponse> RegisterEmployee(RegisterEmployeeRequest request)
        {
            if (request == null)
                throw new Exception(nameof(request));

            if (await context.Employees.AnyAsync(u => u.Email == request.Email))
                throw new ConflictException($"User with Email '{request.Email}' already exists");

            var user = mapper.Map<Employee>(request);

            user.EmployeePassword = BCrypt.Net.BCrypt.HashPassword(request.EmployeePassword);

           
           

            context.Employees.Add(user);
            await context.SaveChangesAsync();

            return mapper.Map<EmployeeResponse>(user);
        }

        public async Task<EmployeeResponse> UpdateEmployee(Guid Id, UpdateEmployeeRequest request)
        {
            var user = await context.Employees.FindAsync(Id)
                ?? throw new ElementNotFoundException($"Employee with id {Id} not found");

            mapper.Map(request, user);

            
            if (!string.IsNullOrEmpty(request.EmployeePassword))
            {
                user.EmployeePassword = BCrypt.Net.BCrypt.HashPassword(request.EmployeePassword);
            }

            await context.SaveChangesAsync();

            return mapper.Map<EmployeeResponse>(user);
        }

        public async Task<EmployeeResponse> GetEmployeeById(Guid id)
        {
            var user = await context.Employees
                .FirstOrDefaultAsync(e => e.Id == id)
                ?? throw new ElementNotFoundException($"Employee with id {id} not found");

            return mapper.Map<EmployeeResponse>(user);
        }

        public async Task<List<EmployeeResponse>> GetEmployeesByPosition(Guid positionId)
        {
            var users = await context.Employees
                .Where(e => e.EmployeePositions.Any(ep => ep.PositionId == positionId))
                .ToListAsync();

            return mapper.Map<List<EmployeeResponse>>(users);
        }
    }
}

