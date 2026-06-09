namespace BaraOferta.Service.Data.Interfaces
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(ApplicationUser applicationUser, IList<string> roles);
    }
}
