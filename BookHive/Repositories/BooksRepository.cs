using BookHive.Models;

namespace BookHive.Repositories;

public class BooksRepository(BookHiveDbContext bookHiveDbContext, AutoMapper.IMapper mapper) : BookHiveRepository<Author>( bookHiveDbContext, mapper);