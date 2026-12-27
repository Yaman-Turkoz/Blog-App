using System.ComponentModel;

namespace APP.Models
{
    /// <summary>
    /// The model to be used with BlogSessionService to
    /// represent blog session data with minimum, maximum
    /// and average rating calculations.
    /// </summary>
    public class BlogSessionResponse
    {
        /// <summary>
        /// The user ID of the user who is logged in.
        /// </summary>
        public int AuthenticatedUserId { get; set; }

        /// <summary>
        /// The blog ID of the blog whose data is being retrieved.
        /// </summary>
        public int BlogId { get; set; }

        /// <summary>
        /// The title of the blog whose data is being retrieved.
        /// </summary>
        [DisplayName("Title")]
        public string Title { get; set; }

        /// <summary>
        /// The rating of the blog whose data is being retrieved.
        /// Will be used to calculate minimum, maximum and average
        /// ratings.
        /// </summary>
        public decimal Rating { get; set; }

        /// <summary>
        /// The rating text of the blog whose data is being retrieved.
        /// Also will be used to display minimum, maximum and average
        /// rating calculations.
        /// </summary>
        [DisplayName("Rating")]
        public string RatingText { get; set; }
    }
}
