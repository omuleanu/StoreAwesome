using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;

namespace Omu.StoreAwesome.WebUI.Core.Data.Mongo
{
    public class MongoDbFactory(MongoClient client, MongoDatabaseSettings dbSettings)
    {

        public IMongoCollection<T> GetCollection<T>()
        {
            return GetDatabase().GetCollection<T>(typeof(T).Name + "s");
        }

        public IMongoDatabase GetDatabase()
        {
            return client.GetDatabase(dbSettings.DatabaseName);
        }

        public DbContextOptions<MongoDbContext> GetOptions()
        {
            var db = client.GetDatabase(dbSettings.DatabaseName);
            return new DbContextOptionsBuilder<MongoDbContext>()
                .UseMongoDB(db.Client, db.DatabaseNamespace.DatabaseName)
                .EnableSensitiveDataLogging(false)
                .Options;
        }

        public MongoDbContext GetContext()
        {
            var db = client.GetDatabase(dbSettings.DatabaseName);
            return new MongoDbContext(
                new DbContextOptionsBuilder<MongoDbContext>()
                    .UseMongoDB(db.Client, db.DatabaseNamespace.DatabaseName)
                    .Options
            );
        }
    }
}