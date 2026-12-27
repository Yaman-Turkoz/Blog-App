using CORE.Domain;
using System.ComponentModel;

namespace APP.Models
{
    // Response properties are created according to the data shown in views.
    public class BlogResponse : Record
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public decimal? Rating { get; set; }
        public DateTime PublishDate { get; set; }
        public bool IsArchived { get; set; }

        public int? UserId { get; set; }

        // Custom and formatted response properties end with R.
        [DisplayName("Rating")]
        public string RatingR { get; set; }

        [DisplayName("Publish Date")]
        public string PublishDateR { get; set; }

        [DisplayName("Archived")]
        public string IsArchivedR { get; set; }

        // Way 1:
        [DisplayName("User")]
        public string UserNameR { get; set; }

        // Way 2:
        [DisplayName("User")]
        public UserResponse UserR { get; set; }

        // Way 1:
        [DisplayName("Tags")]
        public string TagNamesR { get; set; }

        // Way 2:
        [DisplayName("Tags")]
        public List<TagResponse> TagsR { get; set; }
    }
}