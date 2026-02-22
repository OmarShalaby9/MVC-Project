using System;

namespace Demo.DAL.Repositories;

public interface IEmployeeRepostitory : IGenericRepository<Employee>
{
     public IEnumerable<Employee> GetAll(string name);
}
