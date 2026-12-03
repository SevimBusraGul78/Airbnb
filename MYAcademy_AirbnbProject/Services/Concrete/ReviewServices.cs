using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.ReviewDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class ReviewServices : IReviewService
    {
        private readonly IMongoCollection<Review> _reviewCollection;
        private readonly IMapper _mapper;
        public ReviewServices(IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _reviewCollection = mongoDatabase.GetCollection<Review>(mongoDbSettings.Value.ReviewCollectionName);
            _mapper = mapper;
        }
        public async Task CreateReviewAsync(CreateReviewDto createReviewDto)
        {
            var value = _mapper.Map<Review>(createReviewDto);
            await _reviewCollection.InsertOneAsync(value);
        }
        public async Task DeleteReviewAsync(string id)
        {
            await _reviewCollection.DeleteOneAsync(x => x.ReviewId == id);
        }
        public async Task<List<ResultReviewDto>> GetAllReviewsAsync()
        {
            var values = await _reviewCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultReviewDto>>(values);
        }

        public async Task<double> GetAverageRatingAsync()
        {
            var values=await _reviewCollection.Find(x => x.IsActive == true && x.Status =="Onaylandı").ToListAsync();
            return Math.Round(values.Average(x => x.Rating),1);
        }

        public async Task<GetByIdReviewDto> GetByIdReviewAsync(string id)
        {
            var value = await _reviewCollection.Find(x => x.ReviewId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdReviewDto>(value);
        }

        public async Task<long> GetLast30DaysReviewCountAsync()
        {
            var last30Days=DateTime.UtcNow.AddDays(-30);
            return await _reviewCollection.CountDocumentsAsync(x => x.CreatedDate >= last30Days);
        }

        public async Task<long> GetPublishedReviewCountAsync()
        {
            return await _reviewCollection.CountDocumentsAsync(x => x.IsActive == true && x.Status == "Onaylandı");

        }

        public async Task<long> GetTotalReviewCountAsync()
        {
            return await _reviewCollection.CountDocumentsAsync(x => true);
        }

        public async Task UpdateReviewAsync(UpdateReviewDto updateReviewDto)
        {
            var value = _mapper.Map<Review>(updateReviewDto);
            await _reviewCollection.FindOneAndReplaceAsync(x => x.ReviewId == updateReviewDto.ReviewId, value);
        }
    }
}