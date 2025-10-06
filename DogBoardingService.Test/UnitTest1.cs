using DogBoardingService.Web.Models;
using Xunit;

namespace DogBoardingService.Test
{
    public class UnitTest1
    {
        [Fact]
        public void DoesReturnClientID()
        {
            var expectedId = 1;
            var client = new ClientMock();
            client.GetClientId();
            var actualId = client.GetClientId();

            // Assert
            Assert.Equal(expectedId, actualId);

        }
    }
}