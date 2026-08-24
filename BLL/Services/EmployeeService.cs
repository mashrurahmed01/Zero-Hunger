using AutoMapper;
using BLL.DTOs;
using DAL.Repos;
using System.Collections.Generic;

namespace BLL.Services
{
    public class EmployeeService
    {
        EmployeeRepo employeeRepo;
        IMapper mapper;

        public EmployeeService(EmployeeRepo employeeRepo, IMapper mapper)
        {
            this.employeeRepo = employeeRepo;
            this.mapper = mapper;
        }

        public List<EmployeeDTO> GetAvailable()
        {
            var employees = employeeRepo.GetAvailable();
            return mapper.Map<List<EmployeeDTO>>(employees);
        }

        public List<EmployeeDTO> GetAll()
        {
            var employees = employeeRepo.GetAll();
            return mapper.Map<List<EmployeeDTO>>(employees);
        }
    }
}