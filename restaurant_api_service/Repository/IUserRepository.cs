using RestauranteAPI.Models;

namespace RestauranteAPI.Repositories
{
    public interface IUserRepository
    {

        public void Add(UserDtoIn user);
        public IEnumerable<UserDTOOut> GetAll();
        public UserDTOOut Get(int id);
        public void Update(UserDtoIn user);
        public void Delete(int id);
        public void SaveChanges();
        public UserDTOOut AddUserFromCredentials(UserDtoIn userDtoIn);
        public UserDTOOut GetUserFromCredentials(LoginDtoIn loginDtoIn);

    }
}


