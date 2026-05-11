using System.ComponentModel.DataAnnotations;

namespace CrudOperationWithSerilog.Modules
{
    public class product
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
    }
}
