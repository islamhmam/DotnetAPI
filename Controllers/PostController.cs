using DotnetAPI.Data;
using DotnetAPI.DTOs;
using DotnetAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DotnetApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("[controller]")]
    public class PostController : ControllerBase
    {
        private readonly DataContextDapper _dapper;
        public PostController(IConfiguration config)
        {
            _dapper = new DataContextDapper(config);
        }                                                                       

        [HttpGet("GetPosts")]
        public IEnumerable<Post> GetPosts()
        {
            string sql = @"SELECT [PostId],
                        [UserId],
                        [PostTitle],
                        [PostContent],
                        [PostCreated],
                        [PostUpdated]
                    FROM TutorialAppSchema.Posts";
            return _dapper.LoadData<Post>(sql);                                                                  
        }


        [HttpGet("GetPostSingle/{postId}")]
        public Post GetPostSingle(int postId)
        {
            string sql = @"SELECT [PostId],
                        [UserId],
                        [PostTitle],
                        [PostContent],
                        [PostCreated],
                        [PostUpdated]
                    FROM TutorialAppSchema.Posts
                    WHERE PostId = " + postId.ToString();
            return _dapper.LoadDataSingle<Post>(sql);                                                                  
        }


        [HttpGet("PostByUser/{UserId}")]
        public IEnumerable<Post> GetPostByUser(int userId)
        {
            string sql = @"SELECT [PostId],
                        [UserId],
                        [PostTitle],
                        [PostContent],
                        [PostCreated],
                        [PostUpdated]
                    FROM TutorialAppSchema.Posts
                    WHERE UserId = " + userId.ToString();
            return _dapper.LoadData<Post>(sql);                                                                  
        }

        [HttpGet("MyPosts")]
        public IEnumerable<Post> GetMyPosts()
        {
            string sql = @"SELECT [PostId],
                        [UserId],
                        [PostTitle],
                        [PostContent],
                        [PostCreated],
                        [PostUpdated]
                    FROM TutorialAppSchema.Posts
                    WHERE UserId = " + this.User.FindFirst("userId")?.Value;
            return _dapper.LoadData<Post>(sql);                                                                  
        }

        [HttpPost("AddPost")]
        public IActionResult AddPost(PostToAddDto post)
        {
            string sql = @"
            INSERT INTO TutorialAppSchema.Posts(
                [UserId],
                [PostTitle],
                [PostContent],
                [PostCreated],
                [PostUpdated]) VALUES (" + this.User.FindFirst("userId")?.Value
                + ",'" + post.PostTitle
                + "','" + post.PostContent
                + "', GETDATE(), GETDATE() )";
           if (_dapper.ExecuteSql(sql))
            {
                return Ok();
            }
            throw new Exception("Failed to create new post!");
        }

        [HttpPut("EditPost")]
        public IActionResult EditPost(PostToEditDto post)
        {
            string sql = @"UPDATE TutorialAppSchema.Posts
                    SET PostTitle = '" + post.PostTitle 
                    + "', PostContent = '" + post.PostContent 
                    + "', PostUpdated = GETDATE()"
                    + " WHERE PostId = " + post.PostId.ToString()+
                    " AND UserId = " + this.User.FindFirst("userId")?.Value;

           if (_dapper.ExecuteSql(sql))
            {
                return Ok();
            }
            throw new Exception("Failed to edit post!");
        }


        [HttpDelete("DeletePost/{postId}")]
        public IActionResult DeletePost(int postId)
        {
            string sql = @"DELETE FROM TutorialAppSchema.Posts
                    WHERE PostId = " + postId.ToString()
                    + " AND UserId = " + this.User.FindFirst("userId")?.Value;
                    

           if (_dapper.ExecuteSql(sql))
            {
                return Ok();
            }
            throw new Exception("Failed to delete post!");
        }


        [HttpGet("PostsBySearch/{searchTerm}")]
        public IEnumerable<Post> GetPostsBySearch(string searchTerm)
        {
            string sql = @"SELECT [PostId],
                        [UserId],
                        [PostTitle],
                        [PostContent],
                        [PostCreated],
                        [PostUpdated]
                    FROM TutorialAppSchema.Posts
                    WHERE PostTitle LIKE '%" + searchTerm 
                    + "%' OR PostContent LIKE '%" + searchTerm + "%'";
            return _dapper.LoadData<Post>(sql);
        }




    }
}