using Microsoft.EntityFrameworkCore; 
namespace RepoPattern
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext _context;
        public EmployeeRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task AddEmployeeAsync(Employee employee) // in that we can return any thing so it works 
        {
            await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync();
        }
        public async Task<IEnumerable<Employee>> GetAllAsync()
        {
            return await _context.Employees.ToListAsync();
        }

       
        public async Task<Employee?> GetEmpByIdAsync(int id) //Task<Employee?>  we used it because in that method we return some thing "Task"
                                                             // can not dirctly return something that why we used it.
        {

            return await _context.Employees.FindAsync(id); // await work is when we findout the emp in database the next processs should not be execuited 
                                                            // when the find processs is completed then it go forward
        }



    }
}
