using BookHive.DTO.Loan;
using FastEndpoints;
using BookHive.Models;
using BookHive.Repositories;
using BookHive.Specifications.Loans;

namespace BookHive.Endpoints.Loans;

public class PatchLoanRequest
{
    public int? Id { get; set; }
    public DateOnly? ReturnDate { get; set; }
}

public class PatchLoanEndpoint(LoansRepository loansRepository) : Endpoint<PatchLoanRequest, GetLoanDto>
{
    public override void Configure()
    {
        Patch("/loans/{@Id}/return", x => new { x.Id});
        AllowAnonymous();
    }

    public override async Task HandleAsync(PatchLoanRequest req, CancellationToken ct)
    {
        Loan? loan = await loansRepository.FirstOrDefaultAsync(new GetLoanByIdSpec(req.Id),ct);
        
        if (loan == null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        loan.ReturnDate = req.ReturnDate;
        
        await loansRepository.UpdateAsync(loan, ct);

        await Send.NoContentAsync(ct);
    }
}