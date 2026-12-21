using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.Resend.ClientUtil.Abstract;
using Soenneker.Resend.Client.Abstract;
using Soenneker.Resend.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.Resend.ClientUtil;

/// <inheritdoc cref="IResendClientUtil" />
public sealed class ResendClientUtil : IResendClientUtil
{
    private static readonly AnonymousAuthenticationProvider _authenticationProvider = new();
    private readonly AsyncSingleton<ResendOpenApiClient> _client;

    public ResendClientUtil(IResendHttpClient httpClientUtil, IConfiguration _)
    {
        _client = new AsyncSingleton<ResendOpenApiClient>(httpClientUtil, CreateClient);
    }

    private static async ValueTask<ResendOpenApiClient> CreateClient(object state, CancellationToken token)
    {
        var httpClientUtil = (IResendHttpClient)state;
        HttpClient httpClient = await httpClientUtil.Get(token).NoSync();

        var requestAdapter = new HttpClientRequestAdapter(_authenticationProvider, httpClient: httpClient)
        {
            BaseUrl = httpClient.BaseAddress!.ToString().TrimEnd('/')
        };

        return new ResendOpenApiClient(requestAdapter);
    }

    public ValueTask<ResendOpenApiClient> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}
