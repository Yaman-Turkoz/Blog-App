using APP.Models;
using CORE.Services;
using CORE.Session.Services;

namespace APP.Services
{
    /// <summary>
    /// Concrete class for managing blog session data.
    /// Provides methods to add, remove, retrieve, and
    /// clear blog session data.
    /// Implemented as a concrete class because the behaviors
    /// of this class are standard and are not expected to change.
    /// </summary>
    public class BlogSessionService
    {
        // Constant key value to store and retrieve blog session
        // data in the session.
        // Default private if no accessibility modifier is specified.
        const string KEY = "BlogSession";

        // Services to be injected for blog session data management.
        private readonly SessionService _sessionService;
        private readonly IService<BlogRequest, BlogResponse> _blogService;

        public BlogSessionService(SessionService sessionService,
            IService<BlogRequest, BlogResponse> blogService)
        {
            _sessionService = sessionService;
            _blogService = blogService;
        }

        /// <summary>
        /// Retrieves the list of blog session data for the specified
        /// authenticated user. Then calculates the minimum, maximum
        /// and average ratings of the blogs if there is at least one
        /// blog. Finally adds a calculation summary item to the list
        /// before returning it.
        /// </summary>
        /// <returns>List of blog session response items including
        /// a summary item. If no blogs data is found in the session,
        /// returns an empty list.</returns>
        public List<BlogSessionResponse> Get()
        {
            var sessionBlogs = _sessionService
                .Get<List<BlogSessionResponse>>(KEY);
            if (sessionBlogs is not null)
            {
                sessionBlogs = sessionBlogs.Where(
                    sb => sb.AuthenticatedUserId
                        == _sessionService.AuthenticatedUserId)
                            .ToList();
                if (sessionBlogs.Count > 0)
                {
                    var minimumRatingText = sessionBlogs
                        .Min(sb => sb.Rating).ToString("N1");
                    var maximumRatingText = sessionBlogs
                        .Max(sb => sb.Rating).ToString("N1");
                    var averageRatingText = sessionBlogs
                        .Average(sb => sb.Rating).ToString("N1");
                    sessionBlogs.Add(new BlogSessionResponse
                    {
                        RatingText = $"<b>Minimum Rating:</b> {minimumRatingText}, " +
                                     $"<b>Maximum Rating:</b> {maximumRatingText}, " +
                                     $"<b>Average Rating:</b> {averageRatingText}"
                    });
                }
                return sessionBlogs;
            }
            return new List<BlogSessionResponse>();
        }

        /// <summary>
        /// Adds the blog retrieved from the Blogs database table by
        /// the specified blog ID parameter value if found and hasn't been
        /// added to blogs session before. Then sets the updated blog list
        /// in the authenticated user's session.
        /// </summary>
        /// <param name="blogId">Blog ID to get the blog from the
        /// Blogs database table.</param>
        public void Add(int blogId)
        {
            var blog = _blogService.Single(blogId);
            if (blog is not null)
            {
                var sessionBlogs = Get();
                if (!sessionBlogs.Any(sb => sb.BlogId == blog.Id
                    && sb.AuthenticatedUserId == _sessionService.AuthenticatedUserId))
                {
                    var rating = blog.Rating ?? 0;
                    sessionBlogs.Add(new BlogSessionResponse
                    {
                        AuthenticatedUserId = _sessionService.AuthenticatedUserId,
                        BlogId = blog.Id,
                        Title = blog.Title,
                        Rating = rating,
                        RatingText = rating.ToString("N1")
                    });
                    _sessionService.Set(KEY, sessionBlogs);
                }
            }
        }

        /// <summary>
        /// Removes the blog from the authenticated user's session
        /// then updates the blog list in the session.
        /// </summary>
        /// <param name="blogId">Blog ID to remove from the session.</param>
        public void Remove(int blogId)
        {
            var sessionBlogs = Get();
            var sessionBlog = sessionBlogs
                .FirstOrDefault(sb => sb.BlogId == blogId
                    && sb.AuthenticatedUserId == _sessionService.AuthenticatedUserId);
            if (sessionBlog is not null)
            {
                sessionBlogs.Remove(sessionBlog);
                _sessionService.Set(KEY, sessionBlogs);
            }
        }

        /// <summary>
        /// Removes all blogs from the authenticated user's session
        /// then updates the blog list in the session.
        /// </summary>
        public void Clear()
        {
            var sessionBlogs = Get();
            sessionBlogs.RemoveAll(
                sb => sb.AuthenticatedUserId == _sessionService.AuthenticatedUserId);
            _sessionService.Set(KEY, sessionBlogs);
        }
    }
}
