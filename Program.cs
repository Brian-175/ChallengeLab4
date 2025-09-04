//List was messing me up

class Program
{
    static void Main(string[] args)
    {

    }
}

class StudentData
{
    public static void SData()
    {
        Console.WriteLine("Input Student ID:");
        int studentId = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Input Student First Name:");
        string firstName = Console.ReadLine();
        Console.WriteLine("Input Student Last Name:");
        string lastName = Console.ReadLine();
        Console.WriteLine("Input Student Grades (comma separated scores):");
        string gradesInput = Console.ReadLine() ?? string.Empty;
        List<Grade> Grades = new List<Grade>();
        foreach (var scoreStr in gradesInput.Split(',', StringSplitOptions.RemoveEmptyEntries))
        {
            if (int.TryParse(scoreStr.Trim(), out int score))
            {
                Grades.Add(new Grade { GradeScore = score });
            }
        }

        List<string> letterGrades = new List<string>();

        foreach (Grade grade in Grades)
        {
            letterGrades.Add(grade.GetLetterGrade().ToString());
        }

        
    }
}

class Student
{
    public int StudentId { get; set; }
    public required string LastName { get; set; }
    public required string FirstName { get; set; }
    public List<Grade> Grades { get; set; }

    int studentId;
    string lastName;
    string firstName;



    public Student()
    {
        studentId = StudentId;
        lastName = LastName ?? "Unknown";
        firstName = FirstName ?? "Unknown";
        Grades = new List<Grade>();        
    }

    public string StudentReport(int studentId, string lastName)
    {
        return $"Student: \n{studentId}\n{FirstName}\n{lastName} Grades: \n {Grades}";
    }
   

}

class Grade
{
    public int GradeId { get; set; }
    public int StudentId { get; set; }
    public int GradeScore {  get; set; }
    public DateTime DateAssiged { get; set; }

    int gradeId;
    int studentId;
    decimal gradeScore;
    DateTime dateAssigned;

    public char GetLetterGrade()
    {
        if (gradeScore > 89) return 'A';
        else if (gradeScore > 79) return 'B';
        else if (gradeScore > 69) return 'C';
        else if (gradeScore > 59) return 'D';
        else return 'F';
    }

}