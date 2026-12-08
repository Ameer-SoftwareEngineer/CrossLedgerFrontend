using Blazored.LocalStorage;
using Blazored.SessionStorage;
using CrossLedgerFrontend;
using CrossLedgerFrontend.Admin;
using CrossLedgerFrontend.Api;
using CrossLedgerFrontend.Auth;
using CrossLedgerFrontend.Cards;
using CrossLedgerFrontend.Fx;
using CrossLedgerFrontend.Otc;
using CrossLedgerFrontend.Payments;
using CrossLedgerFrontend.Profile;
using CrossLedgerFrontend.Security;
using CrossLedgerFrontend.Transfers;
using CrossLedgerFrontend.Wallets;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

ApiConfig.BaseAddress = builder.Configuration["Api:BaseAddress"] ?? ApiConfig.BaseAddress;
var apiBaseAddress = ApiConfig.BaseAddress;

builder.Services.AddMudServices();
builder.Services.AddBlazoredLocalStorage();
builder.Services.AddBlazoredSessionStorage();

builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<CrossLedgerAuthenticationStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<CrossLedgerAuthenticationStateProvider>());
builder.Services.AddScoped<TokenStore>();
builder.Services.AddScoped<AuthorizationMessageHandler>();

// Two named clients: "Anonymous" for register/login (must never carry a stale token),
// "Authenticated" for everything else (AuthorizationMessageHandler attaches the current
// one automatically, so feature pages never touch the Authorization header themselves).
builder.Services.AddHttpClient("Anonymous", client => client.BaseAddress = new Uri(apiBaseAddress));
builder.Services.AddHttpClient("Authenticated", client => client.BaseAddress = new Uri(apiBaseAddress))
    .AddHttpMessageHandler<AuthorizationMessageHandler>();

builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("Authenticated"));

builder.Services.AddScoped<AuthApiClient>(sp => new AuthApiClient(
    sp.GetRequiredService<IHttpClientFactory>().CreateClient("Anonymous"),
    sp.GetRequiredService<TokenStore>(),
    sp.GetRequiredService<CrossLedgerAuthenticationStateProvider>()));

builder.Services.AddScoped<WalletApiClient>();
builder.Services.AddScoped<WalletChangeNotifier>();
builder.Services.AddScoped<QuoteApiClient>();
builder.Services.AddScoped<TransferApiClient>();
builder.Services.AddScoped<TwoFactorApiClient>();
builder.Services.AddScoped<FxRatesApiClient>();
builder.Services.AddScoped<OtcApiClient>();
builder.Services.AddScoped<CardApiClient>();
builder.Services.AddScoped<PayoutApiClient>();
builder.Services.AddScoped<AdminApiClient>();
builder.Services.AddScoped<ProfileApiClient>();
builder.Services.AddScoped<WebAuthnApiClient>();
builder.Services.AddScoped<WebAuthnInterop>();

await builder.Build().RunAsync();
