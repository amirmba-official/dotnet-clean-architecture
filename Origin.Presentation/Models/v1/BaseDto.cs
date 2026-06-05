namespace Origin.Presentation.Models.v1;

public abstract class BaseDto
{
    public string? Id { get; set; }
    public string? CreatedAt { get; set; }
    public string? ModifiedAt { get; set; }
}
