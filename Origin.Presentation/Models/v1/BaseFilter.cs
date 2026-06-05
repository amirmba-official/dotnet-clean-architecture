namespace Origin.Presentation.Models.v1;

public abstract record BaseFilter
{
    public string? Search { get; set; }
    public string? Order { get; set; } // asc or desc
    public string? StartDate { get; set; }
    public string? EndDate { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 15;
}
