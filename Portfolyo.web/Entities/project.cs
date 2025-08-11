namespace Portfolyo.web.Entities
{
    public class project
    {
        public int ProjectId { get; set; }
        public int ProjectName { get; set; }
        public string Description { get; set; }
        public int ImageUrl { get; set; }
        public string GitHubUrl { get; set; }
        //public int CategoryId { get; set; }
        public Category Category { get; set; }
    }
}
