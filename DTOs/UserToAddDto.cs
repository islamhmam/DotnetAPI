namespace DotnetAPI.Dtos
{
    public partial class UserToAddDto
    {
        private const bool V = false;

        public string FirstName {get;set;}
        public string LastName {get; set;}
        public string Email {get;set;}
        public string Gender {get;set;}
        public bool Active {get;set;}

        public UserToAddDto()
        {
            FirstName??="";
            LastName??="";
            Email??="";
            Gender??="";
        }


    }

}