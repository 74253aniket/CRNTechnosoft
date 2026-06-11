using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Application.DTOs.Auth;
using Application.DTOs.Common;
using Application.DTOs.Items;
using Application.DTOs.Products;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Infrastructure.Data;

namespace API.Tests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
    {
        builder.UseSetting(Microsoft.AspNetCore.Hosting.WebHostDefaults.EnvironmentKey, "Development");

        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
            if (descriptor is not null)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseInMemoryDatabase("IntegrationTestsDb"));
        });
    }
}

public class IntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public IntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
    }

    [Fact]
    public async Task RegisterAndLogin_ReturnsTokens()
    {
        var email = $"user{Guid.NewGuid():N}@test.com";

        var registerResponse = await _client.PostAsJsonAsync("/api/v1/auth/register", new RegisterDto
        {
            Email = email,
            Password = "Test@12345",
            ConfirmPassword = "Test@12345",
            FirstName = "Test",
            LastName = "User"
        });

        registerResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var registerBody = await registerResponse.Content.ReadFromJsonAsync<ApiResponse<AuthResponseDto>>();
        registerBody!.Data!.AccessToken.Should().NotBeNullOrEmpty();

        var loginResponse = await _client.PostAsJsonAsync("/api/v1/auth/login", new LoginDto
        {
            Email = email,
            Password = "Test@12345"
        });

        loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task ProductCrud_WithAdminToken_Succeeds()
    {
        var token = await GetAdminTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var createResponse = await _client.PostAsJsonAsync("/api/v1/products", new CreateProductDto
        {
            ProductName = "Integration Laptop"
        });

        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = await createResponse.Content.ReadFromJsonAsync<ApiResponse<ProductDto>>();
        var productId = created!.Data!.Id;

        var getResponse = await _client.GetAsync($"/api/v1/products/{productId}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var updateResponse = await _client.PutAsJsonAsync($"/api/v1/products/{productId}", new UpdateProductDto
        {
            ProductName = "Updated Laptop"
        });
        updateResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var deleteResponse = await _client.DeleteAsync($"/api/v1/products/{productId}");
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task ItemCrud_WithAdminToken_Succeeds()
    {
        var token = await GetAdminTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var productResponse = await _client.PostAsJsonAsync("/api/v1/products", new CreateProductDto
        {
            ProductName = "Item Test Product"
        });
        var product = await productResponse.Content.ReadFromJsonAsync<ApiResponse<ProductDto>>();
        var productId = product!.Data!.Id;

        var createItemResponse = await _client.PostAsJsonAsync($"/api/v1/products/{productId}/items", new CreateItemDto
        {
            Quantity = 5
        });
        createItemResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var itemsResponse = await _client.GetAsync($"/api/v1/products/{productId}/items");
        itemsResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var items = await itemsResponse.Content.ReadFromJsonAsync<ApiResponse<List<ItemDto>>>();
        var itemId = items!.Data!.First().Id;

        var updateResponse = await _client.PutAsJsonAsync($"/api/v1/items/{itemId}", new UpdateItemDto { Quantity = 10 });
        updateResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var deleteResponse = await _client.DeleteAsync($"/api/v1/items/{itemId}");
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task CreateProduct_WithoutToken_ReturnsUnauthorized()
    {
        var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/v1/products", new CreateProductDto { ProductName = "Unauthorized" });
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    private async Task<string> GetAdminTokenAsync()
    {
        var response = await _client.PostAsJsonAsync("/api/v1/auth/login", new LoginDto
        {
            Email = "admin@productmanagement.com",
            Password = "Admin@12345"
        });

        var body = await response.Content.ReadFromJsonAsync<ApiResponse<AuthResponseDto>>();
        return body!.Data!.AccessToken;
    }
}
