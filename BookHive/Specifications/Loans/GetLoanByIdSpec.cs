using Ardalis.Specification;
using BookHive.Models;
using Microsoft.EntityFrameworkCore;

namespace BookHive.Specifications.Loans;

public sealed class GetLoanByIdSpec : SingleResultSpecification<Loan>
{
    public  GetLoanByIdSpec(int? loanId)
    {
        Query
            .Where(x => x.Id == loanId);
    }
}