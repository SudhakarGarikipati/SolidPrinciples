
namespace SingleResponsibilityPrinciple
{
    public class StudentRepo
    {
        private readonly List<Student> students;
        private readonly ErrorLogger errorLoger;

        public StudentRepo() {
            students = [];
            errorLoger = new ErrorLogger();
        }

        public void AddStudent(Student student)
        {
            // Code to add student to database
            try
            {
                students.Add(student);
            }
            catch (Exception ex)
            {
                errorLoger.LogError(student.Id,"creation", ex);
                return;
            }

        }

        public void DeleteStudent(int studentId)
        {
            // Code to delete student from database
            try
            {
                students.RemoveAll(s => s.Id == studentId);
            }
            catch (InvalidOperationException ex)
            {
                // Handle the case where the student is not found
                errorLoger.LogError(studentId, "deletion", ex);
                return;
            }
        }

        public List<Student> GetAllStudents() {
            // Code to get all students from database
            return students;
        }

    }
}
