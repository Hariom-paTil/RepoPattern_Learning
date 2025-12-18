namespace RepoPattern
{
    public interface IEmployeeRepository
    {
        Task AddEmployeeAsync(Employee employee); // Add a new employee asynchronously method that why we used "Task"
        Task<IEnumerable<Employee>> GetAllAsync(); // Get all employees asynchronously that why we used "Task<IEnumerable<Employee>>" : it returns a collection of employees
       Task<Employee?> GetEmpByIdAsync(int id); //<Employee?> it used the it will return emp or it will be null
    }
}
