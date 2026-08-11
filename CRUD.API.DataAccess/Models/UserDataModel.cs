namespace CRUD.API.DataAccess.Repositories;

public partial class UserRepository
{
    private class UserDataModel
    {
        public Guid Id { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public DateTime Dob { get; set; }
    }
}
