using System.Data;
using Dapper;
using DotnetAPI.Data;
using DotnetAPI.Dtos;
using DotnetAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace DotnetAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class UserCompleteController : ControllerBase
{
    DataContextDapper _dapper;
    // Controller implementation
    public UserCompleteController(IConfiguration config)
    {
        _dapper = new DataContextDapper(config);
    }
    

   
    [HttpGet("GetUsers/{userId}/{isActive}")]
    public IEnumerable<UserComplete> GetUsers(int userId, bool isActive)
    {
        string sql = @"EXEC TutorialAppSchema.spUsers_Get";
        string stringParameters = "";
        DynamicParameters dapperParameters = new DynamicParameters();

        if (userId != 0)
        {
            stringParameters += ", @UserId = @UserIdParameter";
            dapperParameters.Add("@UserIdParameter", userId, DbType.Int32);
        }
        if (isActive)
        {
            stringParameters += ", @Active = @ActiveParameter";
            dapperParameters.Add("@ActiveParameter", isActive, DbType.Boolean);
        }
        if (stringParameters.Length > 0)
        {
            sql += stringParameters.Substring(1); // Remove the leading comma and space
        }
        IEnumerable<UserComplete> users = _dapper.LoadDataWithParameters<UserComplete>(sql, dapperParameters);
        return users;
    }
       

   

    [HttpPut("UpsertUser")]
    public IActionResult UpsertUser(UserComplete user)
    {

        string sql = $@" ExEC TutorialAppSchema.spUser_Upsert 
            @FirstName = @FirstNameParameter,
            @LastName = @LastNameParameter,
            @Email = @EmailParameter,
            @Gender = @GenderParameter,
            @JobTitle = @JobTitleParameter,
            @Department = @DepartmentParameter,
            @Salary = @SalaryParameter,
            @Active = @ActiveParameter,
            @UserId = @UserIdParameter";

        DynamicParameters dapperParameters = new DynamicParameters();
        dapperParameters.Add("@FirstNameParameter", user.FirstName, DbType.String);
        dapperParameters.Add("@LastNameParameter", user.LastName, DbType.String);
        dapperParameters.Add("@EmailParameter", user.Email, DbType.String);
        dapperParameters.Add("@GenderParameter", user.Gender, DbType.String);
        dapperParameters.Add("@JobTitleParameter", user.JobTitle, DbType.String);
        dapperParameters.Add("@DepartmentParameter", user.Department, DbType.String);
        dapperParameters.Add("@SalaryParameter", user.Salary, DbType.Decimal);
        dapperParameters.Add("@ActiveParameter", user.Active, DbType.Boolean);
        dapperParameters.Add("@UserIdParameter", user.UserId, DbType.Int32);

        if (_dapper.ExecuteSqlWithParameters(sql, dapperParameters))
        {
        return Ok();       
        }
        throw new Exception("Failed to upsert user");
        }
        

    [HttpPost("AddUser")]
    public IActionResult AddUser(UserToAddDto user)
    {
        string sql = $@"
        INSERT INTO TutorialAppSchema.Users ([FirstName], [LastName], [Email], [Gender], [Active])
        VALUES (@FirstNameParameter, @LastNameParameter, @EmailParameter, @GenderParameter, @ActiveParameter)";
        
        DynamicParameters dapperParameters = new DynamicParameters();
        dapperParameters.Add("@FirstNameParameter", user.FirstName, DbType.String);
        dapperParameters.Add("@LastNameParameter", user.LastName, DbType.String);   
        dapperParameters.Add("@EmailParameter", user.Email, DbType.String);
        dapperParameters.Add("@GenderParameter", user.Gender, DbType.String);
        dapperParameters.Add("@ActiveParameter", user.Active, DbType.Boolean);
        

        Console.WriteLine(sql);
        if (_dapper.ExecuteSqlWithParameters(sql, dapperParameters))
        {
            return Ok();
        }
        throw new Exception("Failed to add user");                                                                                                                                      
    }


    [HttpDelete("DeleteUser/{userId}")]
    public IActionResult DeleteUser(int userId)
    {
        string sql = $@"EXEC TutorialAppSchema.spUser_Delete
            @UserId = @UserIdParameter";

        DynamicParameters dapperParameters = new DynamicParameters();
        dapperParameters.Add("@UserIdParameter", userId, DbType.Int32);

        Console.WriteLine(sql);
        if (_dapper.ExecuteSqlWithParameters(sql, dapperParameters))
        {
            return Ok();
        }
        throw new Exception("Failed to delete user");
    }
}


