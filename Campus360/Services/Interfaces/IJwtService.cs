namespace Campus360.Services.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(
            int userId,
            string email,
            string userName,
            IList<string> roles);
    }
}