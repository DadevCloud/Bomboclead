using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace Bomboclead.App.Models;

[Table("menstrual_cycles")]
public class MenstrualCycle : BaseModel
{
    [PrimaryKey("id", false)]
    public Guid Id { get; set; }

    [Column("user_id")]
    public Guid UserId { get; set; }

    [Column("start_date")]
    public DateTime StartDate { get; set; }

    [Column("end_date")]
    public DateTime EndDate { get; set; }

    [Column("cycle_length")]
    public int CycleLength { get; set; }

    [Column("main_symptom")]
    public string MainSymptom { get; set; } = string.Empty;

    [Column("notes")]
    public string Notes { get; set; } = string.Empty;

    [Column("next_period_date")]
    public DateTime? NextPeriodDate { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; }
}