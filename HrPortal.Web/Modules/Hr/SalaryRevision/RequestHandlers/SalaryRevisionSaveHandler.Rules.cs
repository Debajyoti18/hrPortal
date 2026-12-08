namespace HrPortal.Hr;

public partial class SalaryRevisionSaveHandler
{
    protected override async Task ValidateRequestAsync(CancellationToken cancellationToken = default)
    {
        if (Row.AnnualCtc is decimal ctc && (ctc <= 0 || ctc >= 10_000_000_000_000_000m || decimal.Round(ctc, 2) != ctc))
            throw new ValidationError("InvalidAnnualCtc", "Enter a positive annual CTC with no more than two decimal places.");

        await base.ValidateRequestAsync(cancellationToken);
    }
}
