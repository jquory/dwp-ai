using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dwp_ai.Entities;

[Table("ActivityLogs")]
public class ActivityLogs
{
    [Key]
    public long Id { get; set; }
        
    // What happened
    [Required] 
    [MaxLength(500)] 
    public string Action { get; set; } = null!;
        
    [Required]
    [MaxLength(50)]
    public string EntityType { get; set; } = "System";
        
    [Required]
    public Guid EntityId { get; set; } = Guid.NewGuid();
        
    // Who did it
    [Required] 
    [MaxLength(450)] 
    public string UserId { get; set; } = "DummyId";
        
    [MaxLength(256)]
    public string UserName { get; set; } = "DummyUserName";
        
    [MaxLength(256)]
    public string UserEmail { get; set; } = "DummyEmail";
        
    // When
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        
    // Details
    [MaxLength(1000)] 
    public string Description { get; set; } = null!;

    [MaxLength(2000)] 
    public string OldValue { get; set; } = "OldValue"; // JSON

    [MaxLength(2000)] 
    public string NewValue { get; set; } = "NewValue";// JSON
        
    // Context
    [MaxLength(50)]
    public string IpAddress { get; set; } = "111.111.111";
        
    [MaxLength(500)]
    public string UserAgent { get; set; } = "DummyAgent";

    [MaxLength(100)] 
    public string SessionId { get; set; } = null!;
}