namespace PC212206.U202416903.Clerky.Platform.Shared.Domain.Model.ValueObjects;

public record ValidityPeriod(DateOnly StartDate, DateOnly EndDate)
{
    public ValidityPeriod() : this(DateOnly.MinValue, DateOnly.MaxValue)
    {
        if (StartDate > EndDate)
            throw new ArgumentException("StartDate cannot be greater than EndDate.");
    }

    Boolean IsExpired(DateOnly checkDate)
    {
        return (checkDate > EndDate);
    }
    
    public string periodStartDate => StartDate.ToString("yyyy-MM-dd");
    public string periodEndDate => EndDate.ToString("yyyy-MM-dd");
}
