using BookHive.DTO.Loan;
using BookHive.Models;
using BookHive.Repositories;
using FastEndpoints;

namespace BookHive.Endpoints.Loans;

public class CreateLoanEndpoint(
    LoansRepository loansRepository,
    AutoMapper.IMapper mapper) : Endpoint<CreateLoanDto>
{
    public override void Configure()
    {
        Post("/loans");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CreateLoanDto req, CancellationToken ct)
    {
        Loan loan = mapper.Map<Loan>(req);

        await loansRepository.AddAsync(loan, ct);

        await Send.NoContentAsync(ct);

    }
}