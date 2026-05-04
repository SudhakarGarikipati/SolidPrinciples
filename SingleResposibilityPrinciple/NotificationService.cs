namespace SingleResponsibilityPrinciple
{
    public class NotificationService
    {
        public static void Notify(Student student) {
            // Code to send notification to student
             Console.WriteLine($"Notification sent to {student.Name} at {student.Address}");
        }
    }
}
