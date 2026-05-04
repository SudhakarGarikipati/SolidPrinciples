namespace SingleResponsibilityPrinciple
{
    public class ValidateService
    {
        private readonly Student _student;

        public ValidateService(Student student) {
            _student = student;
        }

        public bool Validate(Student student) {
            // Code to validate student data
            if (student.Id <= 0)
            {
                throw new ArgumentException("Student ID must be greater than zero.");
            }
            if (string.IsNullOrEmpty(student.Name))
            {
                throw new ArgumentException("Student name cannot be empty.");
            }
            if (string.IsNullOrEmpty(student.Address))
            {
                throw new ArgumentException("Student address cannot be empty.");
            }
            if (string.IsNullOrEmpty(student.Email))
            {
                throw new ArgumentException("Student age must be greater than zero.");
            }
            return true;
        }
    }
}
