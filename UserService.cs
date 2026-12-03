using LernWebBro.Repository;
using LernWebBro.UsersDTO;

namespace LernWebBro
{
    public class UserService
    {
        private readonly IUserRepository _repository;

        public UserService(IUserRepository repository)
        {
            _repository = repository;
        }

        public async Task<UserResponseDTO?> CreateUserAsync(CreateUserDTO dto)
        {
            bool isEmailAvaiable = await _repository.IsEmailAvailable(dto.Email);
            if (!isEmailAvaiable) return null;
            Guid guid = Guid.NewGuid();
            var user = new User
            (
                name: dto.Name,
                age: dto.Age,
                email: dto.Email,
                password: dto.Password,
                id: guid.ToString()
            );

            await _repository.AddAsync(user);

            return new UserResponseDTO(
                user.Name,
                user.Age,
                user.Email,
                user.Id
            );
        }

        public async Task<UserResponseDTO?> GetByIdAsync(string id)
        {
            var user = await _repository.GetByIdAsync(id);

            if (user == null)
                return null;

            return new UserResponseDTO(
                user.Name,
                user.Age,
                user.Email,
                user.Id
            );
        }

        public async Task<bool> UpdateAsync(string id, string newName)
        {
            var user = await _repository.GetByIdAsync(id);

            if (user == null)
                return false;

            user.Name = newName;

            await _repository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var user = await _repository.GetByIdAsync(id);

            if (user == null)
                return false;

            await _repository.DeleteAsync(user);

            return true;
        }
    }
}
