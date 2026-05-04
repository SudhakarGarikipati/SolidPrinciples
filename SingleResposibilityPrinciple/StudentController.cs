namespace SingleResponsibilityPrinciple
{
    public class StudentController
    {
        readonly StudentRepo studentRepo;

        public StudentController() { 
            studentRepo = new StudentRepo();
        }

        public void CreateStudent(Student student)
        {
            studentRepo.AddStudent(student);
        }

        public void RemoveStudent(int studentId)
        {
            studentRepo.DeleteStudent(studentId);
        }

        public List<Student> GetStudents()
        {
            return studentRepo.GetAllStudents();
        }

    }
}
