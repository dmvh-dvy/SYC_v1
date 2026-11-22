using System.ComponentModel.DataAnnotations;

namespace SYC.Data.Models
{
    public abstract class _baseModel
    {
        /// <summary>
        /// Unique identifier in DB
        /// </summary>
        [Key] public Guid Id { get; set; }
        
        /// <summary>
        /// Unique identifier in Presentation Layer. 
        /// Normally used for human readable navigation
        /// </summary>
        public Guid? Nfu { get; set; }
    }
}
