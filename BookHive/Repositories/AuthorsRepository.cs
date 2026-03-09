using BookHive.Models;

namespace BookHive.Repositories;

public class AuthorsRepository(BookHiveDbContext bookHiveDbContext, AutoMapper.IMapper mapper) : BookHiveRepository<Author>( bookHiveDbContext, mapper);