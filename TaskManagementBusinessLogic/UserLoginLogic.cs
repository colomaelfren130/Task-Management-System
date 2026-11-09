using TaskManagementDataLayer;

namespace TaskManagementBusinessLogic
{
    public class UserLoginLogic
    {
        private readonly UserRepository _repository;

       
        public UserLoginLogic() : this(new UserRepository())
        {
        }

        public UserLoginLogic(UserRepository repository)
        {
            _repository = repository;

           
            if (_repository.Count == 0)
            {
                RegisterUser("helix", "123");
            }
        }

        public bool IsLoginCorrect(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || password == null)
            {
                return false;
            }

            UserData user = _repository.GetByUsername(username.Trim());
            if (user == null)
            {
                return false;   
            }

            return user.Password == password;
        }

        public bool RegisterUser(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            {
                return false;
            }

            var record = new UserData
            {
                Username = username.Trim(),
                Password = password
            };

            return _repository.Add(record);
        }
    }
}