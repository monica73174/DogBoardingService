namespace DogBoardingService.Web.Models
{
    public class ClientMock : IClient
    {
        public int GetClientId()
        {
            return 1;
        }
    }
}
