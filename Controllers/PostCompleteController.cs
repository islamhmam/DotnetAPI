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
    public class PostCompleteController : ControllerBase
    {
        private readonly DataContextDapper _dapper;
        public PostCompleteController(IConfiguration config)
        {
            _dapper = new DataContextDapper(config);
        }                                                                       

        [HttpGet("GetPosts/{postId}/{UserId}/{searchParam}")]
        public IEnumerable<Post> GetPosts(int postId , int userId , string searchParam = "None")
        {
            string sql = @"EXEC TutorialAppSchema.spPosts_Get";
            string parameters = "";
            if (postId != 0)
            {
                parameters += ", @PostId = " + postId.ToString();
            }
            if (userId != 0)
            {
                parameters += ", @UserId = " + userId.ToString();
            }
            if (searchParam.ToLower() != "None")
            {
                parameters += ", @SearchValue = '" + searchParam + "'";
            }
            if(parameters.Length > 0)
            {
                sql += parameters.Substring(1); // Remove the first comma and space
            }

            return _dapper.LoadData<Post>(sql);                                                                  
        }

        [HttpGet("MyPosts")]
        public IEnumerable<Post> GetMyPosts()
        {
            string sql = @"EXEC TutorialAppSchema.spPosts_Get @UserId = " +
             this.User.FindFirst("userId")?.Value;
            return _dapper.LoadData<Post>(sql);                                                                  
        }

        [HttpPut("UpsertPost")]
        public IActionResult UpsertPost(Post post)
        {
            string sql = @"EXEC TutorialAppSchema.spPosts_Upsert
                    @UserId = " + this.User.FindFirst("userId")?.Value
                    + ", @PostTitle = '" + post.PostTitle
                    + "', @PostContent = '" + post.PostContent +"'";

                    if (post.PostId > 0)
                    {
                        sql += ", @PostId = " + post.PostId.ToString();
                    }
                   
           if (_dapper.ExecuteSql(sql))
            {
                return Ok();
            }
            throw new Exception("Failed to create new post!");
        }


        [HttpDelete("DeletePost/{postId}")]
        public IActionResult DeletePost(int postId)
        {
            string sql = @"EXEC TutorialAppSchema.spPosts_Delete
                    @PostId = " + postId.ToString()
                    + ", @UserId = " + this.User.FindFirst("userId")?.Value;
                    

           if (_dapper.ExecuteSql(sql))
            {
                return Ok();
            }
            throw new Exception("Failed to delete post!");
        }


    }
}