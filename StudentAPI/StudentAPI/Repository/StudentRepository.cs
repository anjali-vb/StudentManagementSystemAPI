using StudentAPI.Models;

namespace StudentAPI.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private List<Student> students;

        public StudentRepository()
        {
            students = new List<Student>();
            Student s1 = new Student { Id = 1, Name = "Anjali", Age = 25, Marks = 95 };
            Student s2 = new Student { Id = 2, Name = "Vivek", Age = 30, Marks = 88 };
            students.Add(s1);
            students.Add(s2);
        }

        public void AddStudent(Student student)
        {
            // Validation
            if (student.Age < 0 || student.Age > 100)
                throw new ArgumentException("Age must be between 0 and 100.");
            if (student.Marks < 0 || student.Marks > 100)
                throw new ArgumentException("Marks must be between 0 and 100.");

            // Auto-increment ID
            student.Id = students.Count + 1;
            students.Add(student);
        }

        public bool DeleteStudent(int id)
        {
            Student existingStudent = students.Find(s => s.Id == id);
            if (existingStudent != null)
            {
                students.Remove(existingStudent);
                return true;
            }
            return false;
        }

        public List<Student> GetAllStudents()
        {
            return students;
        }

        public Student GetStudentById(int id)
        {
            return students.Find(s => s.Id == id);
        }

    }
}