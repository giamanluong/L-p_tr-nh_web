using SV22T1020664.DataLayers.Interfaces;
using SV22T1020664.DataLayers.SQLServer;
using SV22T1020664.Models.DataDictionary;
using System.Threading.Tasks;

namespace SV22T1020664.BusinessLayers
{
   
    public static class DictionaryDataService
    {
        private static IDataDictionaryRepository<Province> provinceDB
            => new ProvinceRepository(Configuration.ConnectionString);
       
        public static async Task<List<Province>> ListProvincesAsync()
        {
            return await provinceDB.ListAsync();
        }
    }
}
