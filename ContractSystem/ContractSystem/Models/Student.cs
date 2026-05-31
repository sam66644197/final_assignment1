namespace ContractSystem.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string StudentNumber { get; set; } = string.Empty;

        public List<int> EnrolledCourseIds { get; set; } = new();

        // 學生本學期學分上限（預設 18）
        public int CreditLimit { get; set; } = 18;
        // 帳號與密碼（示範用，生產環境請使用安全的密碼儲存方式）
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}