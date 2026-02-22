using System;

namespace Demo.DAL.Repositories;

public class EmployeeRepostitory 
    :GenaricRepository<Employee>,
    IEmployeeRepostitory
{
    public EmployeeRepostitory(ApplicationDbContext context) : base(context)
    {  
    }
    
    public  IEnumerable<Employee> GetAll(string name)
    {
        throw new NotImplementedException();
    }
}
