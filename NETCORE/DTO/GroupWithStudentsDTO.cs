namespace NETCORE.DTO
{
    public class GroupWithStudentsDTO
    {
        public int GroupId { get; set; }
        public string Name { get; set; }
        public List<StudentDTO> Students { get; set; }
    }

    public class StudentDTO
    {
        public int StudentId { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public int Age { get; set; }

    }

    public class StudentWithGroupRequest
    {
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public int Age { get; set; }
        public string GroupName { get; set; }
    }
}
