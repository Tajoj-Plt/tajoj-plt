
using Dapper;
using my_website.Models;
using System.Data;


namespace my_website.data ;
public class PersonalInfoRepository
{
  
private readonly DapperContext _context;

    public PersonalInfoRepository(DapperContext context)
    {
        _context = context;
    }

    // public async Task<IEnumerable<PersonalInfoModel>> GetAll()
    // {
    //     var query = "SELECT * FROM Personal_info";
    //     using var connection = _context.CreateConnection();
    //     return await connection.QueryAsync<PersonalInfoModel>(query);
    // }

      public IEnumerable<PersonalInfoModel> GetAll()
    {
        using var conn = _context.CreateConnection();;
        return conn.Query<PersonalInfoModel>("SELECT * FROM Personal_info");
    }

      public IEnumerable<PersonalInfoModel> GetAllServices()
    {
        using var conn = _context.CreateConnection();;
        return conn.Query<PersonalInfoModel>("SELECT * FROM Services");
    }



      public IEnumerable<PersonalInfoModel> GetAllCertifcate()
    {
        using var conn = _context.CreateConnection();;
        return conn.Query<PersonalInfoModel>("SELECT * FROM Certificates");
    }

      public IEnumerable<PersonalInfoModel> GetAllWorks()
    {
        using var conn = _context.CreateConnection();;
        return conn.Query<PersonalInfoModel>("SELECT * FROM previous_works");
    }

    

}