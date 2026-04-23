using System.Collections.Generic;

namespace AppMoviles.Models
{
    public class Video
    {
        public int Id { get; set; }
        public string YoutubeId { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public string Categoria { get; set; }
        public string Url { get; set; }
        public string Thumbnail { get; set; }
    }

    public class VideoResponse
    {
        public bool Success { get; set; }
        public List<Video> Data { get; set; }
        public string Message { get; set; }
    }
}
