using System.Data;
using System.Security.Cryptography;
using Dapper;
using DotnetAPI.Data;
using DotnetAPI.DTOs;
using DotnetAPI.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace DotnetAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("[controller]")]
    public class AuthController : ControllerBase
    {
     
        private readonly DataContextDapper _dapper;
        private readonly AuthHelper _authHelper;

        public AuthController( IConfiguration configuration)
        {
            _dapper = new DataContextDapper(configuration);
            _authHelper = new AuthHelper(configuration);
        }


        [AllowAnonymous]
        [HttpPost("register")]
        public  IActionResult Register(UserForRegistrationDto userForRegistration)
        {
            if(userForRegistration.Password == userForRegistration.PasswordConfirm)
            {
                string sqlCheckUserExists = "SELECT Email FROM TutorialAppSchema.Auth WHERE Email = '"
                + userForRegistration.Email + "'";

                IEnumerable<string> existingUsers = _dapper.LoadData<string>(sqlCheckUserExists);
                if(!existingUsers.Any())
                {
                    UserForLoginDto userForSetPassword = new UserForLoginDto()
                    {
                        Email = userForRegistration.Email,
                        Password = userForRegistration.Password
                    };

                    if (_authHelper.SetPassword(userForSetPassword))
                    {
                                
                    string sqlAddUser = $@" ExEC TutorialAppSchema.spUser_Upsert 
                        @FirstName = '{userForRegistration.FirstName}',
                        @LastName = '{userForRegistration.LastName}',
                        @Email = '{userForRegistration.Email}',
                        @Gender = '{userForRegistration.Gender}',
                        @JobTitle = '{userForRegistration.JobTitle}',
                        @Department = '{userForRegistration.Department}',
                        @Salary = {userForRegistration.Salary},
                        @Active = 1";

            

                    if (_dapper.ExecuteSql(sqlAddUser))
                        {
                            return Ok();
                        }
                    throw new Exception("Failed to register user");

                    }
                        throw new Exception("Failed to register user");

                }
                throw new Exception("User already exists");
            }                   
             
            throw new Exception("Passwords do not match");
        }


        [HttpPut("ResetPassword")]
        public IActionResult ResetPassword(UserForLoginDto userForResetPassword)
        {
            if (_authHelper.SetPassword(userForResetPassword))
            {
                return Ok();
            }
            throw new Exception("Failed to reset password");
        } 




        [AllowAnonymous]
        [HttpPost("Login")]
        public IActionResult Login(UserForLoginDto userForLogin)
        {
            string sqlForHashAndSalt = @"EXEC TutorialAppSchema.spLoginConfirmation_Get 
            @Email = @EmailParam";

            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@EmailParam", userForLogin.Email, DbType.String);

            // SqlParameter emailParameter = new SqlParameter("@EmailParam", SqlDbType.VarChar);
            // emailParameter.Value = userForLogin.Email;
            // sqlParameters.Add(emailParameter);

            UserForLoginConfirmationDto userForConfirmation = _dapper
                .LoadDataSingleWithParameters<UserForLoginConfirmationDto>(sqlForHashAndSalt, dynamicParameters);

            byte[] passwordHash = _authHelper.GetPasswordHash(userForLogin.Password, userForConfirmation.PasswordSalt);

            // if (passwordHash == userForConfirmation.PasswordHash) // Won't work

            for (int index = 0; index < passwordHash.Length; index++)
            {
                if (passwordHash[index] != userForConfirmation.PasswordHash[index]){
                    return StatusCode(401, "Incorrect password!");
                }
            }

            string userIdSql = @"SELECT UserId FROM TutorialAppSchema.Users WHERE Email = '" +
                userForLogin.Email + "'";

            int userId = _dapper.LoadDataSingle<int>(userIdSql);


            return Ok(new Dictionary<string, string>()
            {
                {"token", _authHelper.CreateToken(userId) }
            });
        }



        [HttpGet("RefreshToken")]
        public IActionResult RefreshToken()
        {

        string userId = User.FindFirst("userId")?.Value + "";
        string userIdSql = @"SELECT UserId FROM TutorialAppSchema.Users WHERE UserId = " 
        + userId;      

        int userIdFromDb = _dapper.LoadDataSingle<int>(userIdSql);

        return Ok(new Dictionary<string, string>()
        {
            {"token", _authHelper.CreateToken(userIdFromDb) }
        });                                    

        }



    }
}