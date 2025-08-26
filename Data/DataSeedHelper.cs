using System.Runtime.CompilerServices;

namespace EmployeeManagmentSystem.Data
{
    public class DataSeedHelper
    {
        private readonly AppDbContext dbContext;

        public DataSeedHelper(AppDbContext dbContext) 
        {
            this.dbContext=dbContext;
        }

        public void InsertData()
        {
            if(!dbContext.Employees.Any())
            {
                dbContext.Employees.Add(
                    new Entity.Employee {Name = "Sohel" });
                dbContext.Employees.Add(
                    new Entity.Employee { Name = "SohelD" });
            }
            dbContext.SaveChanges();
        }
    }
   
}
