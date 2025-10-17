using VideoLibrary.MVC.Models;

namespace VideoLibrary.Models
{
    public static class Repository
    {
        private static List<VideoRequest> requests = new List<VideoRequest>();
        public static IEnumerable<VideoRequest> Requests => requests;
        public static void AddRequest(VideoRequest request)
        {
            Console.WriteLine(request);
            requests.Add(request);
        }
    }
}