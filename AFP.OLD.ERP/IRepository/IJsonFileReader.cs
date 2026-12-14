namespace AFP.OLD.ERP.IRepository
{
    public interface IJsonFileReader
    {
        public Task<List<T>?> ReadJsonFileAsync<T>(string fileName) where T : class;
    }
}
