using BookHive.Models;

namespace BookHive.Repositories;

public class ReviewsRepository(BookHiveDbContext bookHiveDbContext, AutoMapper.IMapper mapper) : BookHiveRepository<Review>( bookHiveDbContext, mapper);