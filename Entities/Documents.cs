using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dwp_ai.Entities;

[Table("Documents")]
public class Documents
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
        
    [Required]
    [MaxLength(500)]
    public string Title { get; set; }
        
    public string Content { get; set; }
        
    // Metadata
    [Required]
    [MaxLength(450)]
    public string CreatedBy { get; set; }
        
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
    [MaxLength(450)]
    public string UpdatedBy { get; set; }
        
    public DateTime? UpdatedAt { get; set; }
        
    // Soft delete
    public bool IsDeleted { get; set; } = false;
        
    [MaxLength(450)]
    public string DeletedBy { get; set; }
        
    public DateTime? DeletedAt { get; set; }
        
    // Additional fields
    [MaxLength(100)]
    public string Category { get; set; }
        
    [MaxLength(1000)]
    public string Tags { get; set; }
        
    public long? FileSize { get; set; }
        
    [MaxLength(50)]
    public string FileType { get; set; }
        
    // Versioning
    public int Version { get; set; } = 1;
        
    public Guid? ParentDocumentId { get; set; }
        
    [ForeignKey(nameof(ParentDocumentId))]
    public Documents ParentDocument { get; set; }
}