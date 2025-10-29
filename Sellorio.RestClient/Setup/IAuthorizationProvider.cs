using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace Sellorio.RestClient.Setup;

public interface IAuthorizationProvider
{
    Task<AuthenticationHeaderValue?> GetAuthorizationAsync();
}
