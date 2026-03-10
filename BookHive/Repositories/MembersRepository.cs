using BookHive.Models;

namespace BookHive.Repositories;

public class MembersRepository(BookHiveDbContext bookHiveDbContext, AutoMapper.IMapper mapper) : BookHiveRepository<Member>( bookHiveDbContext, mapper);