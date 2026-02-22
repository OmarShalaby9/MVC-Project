using System;
using AutoMapper;
using Demo.Bll.DataTransferObjects.Employees;
using Demo.DAL.Models;
using Demo.DAL.Repositories;

namespace Demo.Bll.Services;

public class EmployeeServive(IGenericRepository<Employee> repository,
    IMapper mapper) 
    : IEmployeeService
{
    private readonly IGenericRepository<Employee> _repository = repository;
    private readonly IMapper _mapper = mapper;

    //GetAll
    public IEnumerable<EmployeeResponse> GetAll(string? SearchValue)
    {
        // var employees = _repository.GetAll();
        // return _mapper.Map<IEnumerable<Employee> , IEnumerable<EmployeeResponse>>(employees);
        // var employee = _repository.GetAllQueryable().Select(e => new EmployeeResponse
        // {
        //     Id = e.Id,
        //     Age = e.Age,
        //     Email = e.Email,
        //     EmployeeType = e.EmployeeType.ToString(),
        //     Gender = e.Gender.ToString(),
        //     IsActive = e.IsActive,
        //     Name = e.Name,
        //     Salary = e.Salary
        // });

        if(string.IsNullOrWhiteSpace(SearchValue))
        return  _repository.GetAll(e => new EmployeeResponse
        {
            Id = e.Id,
            Age = e.Age,
            Email = e.Email,
            EmployeeType = e.EmployeeType.ToString(),
            Gender = e.Gender.ToString(),
            IsActive = e.IsActive,
            Name = e.Name,
            Salary = e.Salary,
            Department = e.Department.Name
        },
        e => !e.IsDeleted,
        e => e.Department);
        return  _repository.GetAll(e => new EmployeeResponse
        {
            Id = e.Id,
            Age = e.Age,
            Email = e.Email,
            EmployeeType = e.EmployeeType.ToString(),
            Gender = e.Gender.ToString(),
            IsActive = e.IsActive,
            Name = e.Name,
            Salary = e.Salary,
            Department = e.Department.Name
        },
        e => !e.IsDeleted && e.Name.ToLower().Contains(SearchValue.ToLower()),
         e => e.Department);
        // return employee;
    }

    //Get
    public EmployeeDetailsResponse? GetById(int id)
    {
        var employee = _repository.GetById(id);

        return employee is null ? null : _mapper.Map<Employee,EmployeeDetailsResponse>(employee) ;
    }

    //Add
    public int Add(EmployeeRequest request)
    {
        var employee = _mapper.Map<EmployeeRequest,Employee>(request);
        return _repository.Add(employee);
    }

    //Update
    public int Update(EmployeeUpdateRequest request)
    {
        var employee = _mapper.Map<EmployeeUpdateRequest,Employee>(request);
        return _repository.Update(employee);
    }

    //Delete
    public bool Delete(int id)
    {
        var employee = _repository.GetById(id);
        if (employee is null)
            return false;
            employee.IsDeleted = true;
        return _repository.Update(employee) > 0 ? true : false;
    }

   
}
