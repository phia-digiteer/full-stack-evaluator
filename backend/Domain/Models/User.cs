using task_manager_api.Common;
using task_manager_api.Common.helpers;


/***

    I created a simple immutable aggregate 
    in which it handles business rules and also apply invariants

    by: Kevin F. Macalalag

***/
namespace task_manager_api.Domain.Models
{
    public class User
    {
        public int Id { get; private set; }
        public string Email { get; private set; } = string.Empty;
        public string PasswordHash { get; private set; } = string.Empty;

        private readonly List<TaskItem> _tasks = [];

        public IReadOnlyCollection<TaskItem> Tasks => _tasks.AsReadOnly();

        public static Result<User> Create(string email, string password)
        {
            var emailResult = EmailValidator.Validate(email);
            if (!emailResult.IsSuccess)
                return Result<User>.Failure(emailResult.Error!);

            var passwordResult = PasswordValidator.Validate(password);

            if (!passwordResult.IsSuccess)
                return Result<User>.Failure(passwordResult.Error!);

            return Result<User>.Success(
                new User
                {
                    Email = emailResult.Data!,
                    PasswordHash = passwordResult.Data!.Hash()
                });
        }

        public static Result<User> UpdateEmail(User user, string email)
        {
            if (user == null)
                return Result<User>.Failure(
                    new Error("User.Empty", "User not found."));

            var emailResult = EmailValidator.Validate(email);
            if (!emailResult.IsSuccess)
                return Result<User>.Failure(emailResult.Error!);

            user.Email = email;
            return Result<User>.Success(user);
        }
    }
}