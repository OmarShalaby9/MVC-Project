using System;
using Demo.DAL.Models;

namespace Demo.Bll.DataTransferObjects;

public static class DepartmentFactory
{
    public static DepartmentResponse ToResponse(this Department department) => new()
    {
        Id = department.Id,
        Name = department.Name,
        CreatedOn = DateOnly.FromDateTime(department.CreatedOn),
        Description = department.Description,
        Code = department.Code
    };

    public static DepartmentDetailsResponse ToDetailsResponse(this Department department) => new()
    {
        Id = department.Id,
        Code = department.Code,
        Name = department.Name,
        CreatedOn = department.CreatedOn,
        CreatedBy = department.CreatedBy,
        IsDeleted = department.IsDeleted,
        LastModifiedOn = department.LastModifiedOn,
        LastModifiedBy = department.LastModifiedBy,
        Description = department.Description
    };

    public static Department ToEntity(this DepartmentRequest departmentRequest) => new()
    {
        Name = departmentRequest.Name,
        Code = departmentRequest.Code,
        Description = departmentRequest.Description,
        CreatedOn = departmentRequest.CreatedOn
    };

    public static Department ToEntity(this DepartmentUpdateRequest departmentRequest) => new()
    {
        Id = departmentRequest.Id,
        Name = departmentRequest.Name,
        Code = departmentRequest.Code,
        Description = departmentRequest.Description,
    };

    public static DepartmentUpdateRequest ToUpdateRequest(this DepartmentDetailsResponse department) => new()
    {
        Id = department.Id,
        Name = department.Name,
        Code = department.Code,
        Description = department.Description,
        CreatedOn = department.CreatedOn

    };


    public static DepartmentRequest ToRequest(this DepartmentUpdateRequest departmentRequest) => new()
    {
        Name = departmentRequest.Name,
        Code = departmentRequest.Code,
        Description = departmentRequest.Description,
        

    };
}
