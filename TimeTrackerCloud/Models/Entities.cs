using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TimeTrackerCloud.Models
{
    [Table("Sessions")]
    public class Session
    {
        [Key]
        public Guid Id { get; set; }
        public Guid ProcessId { get; set; }
        public string WindowTitle { get; set; }
        public DateTime StartTimeUTC { get; set; }
        public DateTime EndTimeUTC { get; set; }
        
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int DurationInSeconds { get; set; }
    }

    [Table("Apps")]
    public class App
    {
        [Key]
        public Guid Id { get; set; }
        public string DisplayName { get; set; }
        public Guid? CategoryId { get; set; }
        public string IconBase64 { get; set; }
        public DateTime UpdatedAtUTC { get; set; }
    }

    [Table("Processes")]
    public class TrackedProcess
    {
        [Key]
        public Guid Id { get; set; }
        public string ProcessName { get; set; }
        public Guid AppId { get; set; }
        public DateTime UpdatedAtUTC { get; set; }
    }

    [Table("Categories")]
    public class Category
    {
        [Key]
        public Guid Id { get; set; }
        public string CategoryName { get; set; }
        public string HexColor { get; set; }
        public bool IsProductive { get; set; }
        public DateTime UpdatedAtUTC { get; set; }
    }

    [Table("IgnoredProcesses")]
    public class IgnoredProcess
    {
        [Key]
        public string ProcessName { get; set; }
        public bool IsDeleted { get; set; }
    }

}
