using RestauranteAPI.Models;

namespace RestauranteAPI.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;

        public UserRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("RestauranteDB") ?? "Not found";
        }

        public void Add(UserDtoIn user)
        {
            throw new NotImplementedException("Not implemented yet");
        }
        public IEnumerable<UserDTOOut> GetAll()
        {
            throw new NotImplementedException("Not implemented yet");
        }
        public UserDTOOut Get(int id)
        {
            throw new NotImplementedException("Not implemented yet");
        }
        public void Update(UserDtoIn user)
        {
            throw new NotImplementedException("Not implemented yet");
        }
        public void Delete(int id)
        {
            throw new NotImplementedException("Not implemented yet");
        }
        public void SaveChanges()
        {
            throw new NotImplementedException("Not implemented yet");
        }

        public UserDTOOut AddUserFromCredentials(UserDtoIn userDtoIn)
        {
            var userId = 1; //fake userID 
            var user = new UserDTOOut { UserId = userId, UserName = userDtoIn.UserName, Email = userDtoIn.Email, Role = Roles.User };
            if (user == null)
            {
                //Simulating register failed
                throw new KeyNotFoundException("User not created.");
            }
            return user;
        }

        public UserDTOOut GetUserFromCredentials(LoginDtoIn loginDtoIn)
        {
            if ((loginDtoIn.Email != "agimenezg@svalero.com") && (loginDtoIn.Password != "1234"))
            {
                //Simulating login failed
                throw new KeyNotFoundException("User not found.");
            }
            else
            {
                var user = new UserDTOOut { UserId = 1, UserName = "agimenez", Email = "agimenezg@svalero.com", Role = Roles.Admin };
                return user;
            }
        }

    }

}
