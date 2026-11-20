using System.ComponentModel.DataAnnotations;

namespace SYC.Data.Models
{
    public abstract class _baseModel
    {
        [Key] public Guid Id { get; set; }
        
        public Guid? Nfu { get; set; }
    }
}
