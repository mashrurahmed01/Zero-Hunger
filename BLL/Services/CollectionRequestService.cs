using AutoMapper;
using BLL.DTOs;
using DAL.EF.Tables;
using DAL.Repos;
using System;
using System.Collections.Generic;

namespace BLL.Services
{
    public class CollectionRequestService
    {
        CollectionRequestRepo collectionRequestRepo;
        EmployeeRepo employeeRepo;
        DistributionRepo distributionRepo;
        IMapper mapper;

        public CollectionRequestService(
            CollectionRequestRepo collectionRequestRepo,
            EmployeeRepo employeeRepo,
            DistributionRepo distributionRepo,
            IMapper mapper)
        {
            this.collectionRequestRepo = collectionRequestRepo;
            this.employeeRepo = employeeRepo;
            this.distributionRepo = distributionRepo;
            this.mapper = mapper;
        }

        public bool Create(CreateCollectionRequestDTO dto, int restaurantId)
        {
            if (dto.PreserveUntil <= DateTime.Now)
                throw new Exception("PreserveUntil must be a future time");

            var request = mapper.Map<CollectionRequest>(dto);
            request.RestaurantId = restaurantId;
            request.EmployeeId = null;
            request.Status = "Pending";
            request.CreatedAt = DateTime.Now;

            return collectionRequestRepo.Add(request);
        }

        public List<CollectionRequestDTO> GetAll()
        {
            var list = collectionRequestRepo.GetAll();
            return mapper.Map<List<CollectionRequestDTO>>(list);
        }

        public List<CollectionRequestDTO> GetByRestaurant(int restaurantId)
        {
            var list = collectionRequestRepo.GetByRestaurantId(restaurantId);
            return mapper.Map<List<CollectionRequestDTO>>(list);
        }

        public List<CollectionRequestDTO> GetByEmployee(int employeeId)
        {
            var list = collectionRequestRepo.GetByEmployeeId(employeeId);
            return mapper.Map<List<CollectionRequestDTO>>(list);
        }

        public CollectionRequestDTO GetById(int id)
        {
            var request = collectionRequestRepo.GetByIdWithDetails(id);
            if (request == null) return null;
            return mapper.Map<CollectionRequestDTO>(request);
        }

        public List<CollectionRequestDTO> GetForUser(string role, int userId)
        {
            if (role == "Admin") return GetAll();
            if (role == "Restaurant") return GetByRestaurant(userId);
            if (role == "Employee") return GetByEmployee(userId);
            throw new Exception("Invalid role");
        }

        public bool Accept(int requestId, int employeeId)
        {
            var request = collectionRequestRepo.GetById(requestId);
            if (request == null)
                throw new Exception("Collection request not found");

            if (request.Status != "Pending")
                throw new Exception("Only pending requests can be accepted");

            var employee = employeeRepo.GetById(employeeId);
            if (employee == null)
                throw new Exception("Employee not found");

            if (!employee.IsAvailable)
                throw new Exception("Employee is not available");

            request.EmployeeId = employeeId;
            request.Status = "Accepted";
            request.AcceptedAt = DateTime.Now;

            employee.IsAvailable = false;

            var requestOk = collectionRequestRepo.Update(request);
            var employeeOk = employeeRepo.Update(employee);
            return requestOk && employeeOk;
        }

        public bool Collect(int requestId, int employeeId)
        {
            var request = collectionRequestRepo.GetById(requestId);
            if (request == null)
                throw new Exception("Collection request not found");

            if (request.Status != "Accepted")
                throw new Exception("Request must be Accepted before collecting");

            if (request.EmployeeId != employeeId)
                throw new Exception("This request is not assigned to you");

            request.Status = "Collected";
            request.CollectedAt = DateTime.Now;
            return collectionRequestRepo.Update(request);
        }

        public bool Complete(int requestId, int employeeId, CompleteRequestDTO dto)
        {
            var request = collectionRequestRepo.GetById(requestId);
            if (request == null)
                throw new Exception("Collection request not found");

            if (request.Status != "Collected")
                throw new Exception("Request must be Collected before completing");

            if (request.EmployeeId != employeeId)
                throw new Exception("This request is not assigned to you");

            request.Status = "Completed";
            request.CompletedAt = DateTime.Now;

            var distribution = new Distribution
            {
                CollectRequestId = request.Id,
                Location = dto.Location,
                Notes = dto.Notes ?? string.Empty,
                DistributedAt = DateTime.Now
            };

            var requestOk = collectionRequestRepo.Update(request);
            var distOk = distributionRepo.Add(distribution);

            var employee = employeeRepo.GetById(employeeId);
            if (employee != null)
            {
                employee.IsAvailable = true;
                employeeRepo.Update(employee);
            }

            return requestOk && distOk;
        }
    }
}