using System;
namespace CRUDTemp.Models
{
	public class AddEmployeeViewModel
	{
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public long Salary { get; set; }
        public DateTime Date { get; set; }
        public string Department { get; set; }
    }
}

