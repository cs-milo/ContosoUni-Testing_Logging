using ContosoUniversity.Services;
using Xunit;

namespace ContosoUniversity.Tests
{
    public class StudentNameServiceTests
    {
        [Fact]
        public void FormatFullName_Joins_First_And_Last()
        {
            var svc = new StudentNameService();
            Assert.Equal("Ada Lovelace", svc.FormatFullName("Ada", "Lovelace"));
        }

        [Fact]
        public void LooksValid_Rejects_Invalid_Chars()
        {
            var svc = new StudentNameService();
            Assert.False(svc.LooksValid("R2-D2!"));
            Assert.True(svc.LooksValid("Mary-Jane O'Neil"));
        }
    }
}
