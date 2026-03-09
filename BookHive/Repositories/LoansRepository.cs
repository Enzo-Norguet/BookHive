using BookHive.Models;

namespace BookHive.Repositories;

public class LoansRepository(BookHiveDbContext bookHiveDbContext, AutoMapper.IMapper mapper) : BookHiveRepository<Author>( bookHiveDbContext, mapper);