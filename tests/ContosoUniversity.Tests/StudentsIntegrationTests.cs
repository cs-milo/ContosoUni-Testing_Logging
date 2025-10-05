using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ContosoUniversity;          // Program (requires Program.Visible.cs in web app)
using ContosoUniversity.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace ContosoUniversity.Tests
{
    public class StudentsIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public StudentsIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory.WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");

                builder.ConfigureServices(services =>
                {
                    // Remove any existing SQL Server registrations
                    var descriptors = services
                        .Where(d => d.ServiceType == typeof(DbContextOptions<SchoolContext>) ||
                                    d.ServiceType == typeof(SchoolContext))
                        .ToList();

                    foreach (var d in descriptors)
                    {
                        services.Remove(d);
                    }

                    // Add InMemory EF Core for tests
                    services.AddDbContext<SchoolContext>(o => o.UseInMemoryDatabase("TestDb"));
                });
            });
        }

        [Fact]
        public async Task CreateStudent_Redirects_And_Persists()
        {
            var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

            // 1) GET form to get anti-forgery cookie + hidden field
            var get = await client.GetAsync("/Students/Create");
            get.EnsureSuccessStatusCode();
            var html = await get.Content.ReadAsStringAsync();
            var token = ExtractRequestVerificationToken(html);
            Assert.False(string.IsNullOrEmpty(token));

            // 2) POST with valid form data + token
            var form = new Dictionary<string, string>
            {
                ["LastName"] = "Doe",
                ["FirstMidName"] = "Jane",
                ["EnrollmentDate"] = DateTime.Today.ToString("yyyy-MM-dd"),
                ["__RequestVerificationToken"] = token
            };

            var post = await client.PostAsync("/Students/Create", new FormUrlEncodedContent(form));

            Assert.Equal(HttpStatusCode.Redirect, post.StatusCode);
            Assert.Equal("/Students", post.Headers.Location?.ToString());

            // 3) Verify persisted in test DB
            using var scope = _factory.Services.CreateScope();
            var ctx = scope.ServiceProvider.GetRequiredService<SchoolContext>();
            var exists = ctx.Students.Any(s => s.LastName == "Doe" && s.FirstMidName == "Jane");
            Assert.True(exists);
        }

        private static string ExtractRequestVerificationToken(string html)
        {
            // <input name="__RequestVerificationToken" type="hidden" value="XYZ" />
            var m = Regex.Match(
                html,
                "<input name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"",
                RegexOptions.IgnoreCase);

            return m.Success ? m.Groups[1].Value : string.Empty;
        }
    }
}
