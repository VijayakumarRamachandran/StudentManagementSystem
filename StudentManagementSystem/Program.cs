using System;
using System.Data;
using Microsoft.Data.SqlClient;

internal class Program
{
    // Database connection string
    private static readonly string connectionString = "Data Source=localhost,51609;Initial Catalog=StudentManagementSystem;Integrated Security=True;Encrypt=False";

    // Main function that serves as the entry point of the program.
    // It displays a menu of options to the user and performs the corresponding actions based on the user's choice.
    private static void Main()
    {
        char choice;
        do
        {
            int Equal = 15;
            Console.Clear();
            Console.WriteLine("Student Management System");
            Console.WriteLine("\n" + new string('=', Equal) + "MAIN MENU" + new string('=', Equal) + "\n");

            Console.WriteLine("1. Create Student");
            Console.WriteLine("2. Show Students");
            Console.WriteLine("3. Search Student");
            Console.WriteLine("4. Update Student");
            Console.WriteLine("5. Delete Student");
            Console.WriteLine("6. Assign course to student");
            Console.WriteLine("7. Insert Marks and Calculate GPA");
            Console.WriteLine("8. View courses");
            Console.WriteLine("9. View departments");
            Console.WriteLine("0. Exit");
            Console.WriteLine(new string('=', Equal * 3));
            Console.Write("Enter your choice: ");
            choice = Console.ReadKey().KeyChar;
            Console.Clear();

            switch (choice)
            {
                case '1':
                    CreateStudent();
                    break;
                case '2':
                    ShowStudents();
                    break;
                case '3':
                    SearchStudent();
                    break;
                case '4':
                    UpdateStudent();
                    break;
                case '5':
                    DeleteStudent();
                    break;
                case '6':
                    AddCourseToStudent();
                    break;
                case '7':
                    InsertMarksAndCalculateGPA();
                    break;
                case '8':
                    ShowAvailableCoursesAndInsertNewCourses();
                    break;
                case '9':
                    ShowAvailableDepartmentsAndInsertNewDepartments();
                    break;
                case '0':
                    Console.WriteLine("Exiting. Thank you!");
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        } while (choice != '0');
    }

    private static void CreateStudent()
    {
        Console.WriteLine("\nCreating a new student...");
        
        Console.Write("Enter ID: ");
        if (!int.TryParse(Console.ReadLine(), out int StudentID))
        {
            Console.WriteLine("Invalid ID. Please enter a valid number.");
            return;
        }

        Console.Write("Enter First Name: ");
        string firstName = Console.ReadLine();
        
        Console.Write("Enter Last Name: ");
        string lastName = Console.ReadLine();
        
        Console.Write("Enter Date of Birth (yyyy-MM-dd): ");
        string dateOfBirth = Console.ReadLine();
        
        Console.Write("Enter Department ID: ");
        if (!int.TryParse(Console.ReadLine(), out int departmentID))
        {
            Console.WriteLine("Invalid Department ID. Please enter a valid number.");
            return;
        }

        using var connection = new SqlConnection(connectionString);
        connection.Open();

        using SqlCommand cmd = new("INSERT INTO Student (StudentID, FirstName, LastName, DateOfBirth, DepartmentID) VALUES (@StudentID ,@FirstName, @LastName, @DateOfBirth, @DepartmentID)", connection);
        cmd.Parameters.Add(new SqlParameter("@StudentID", StudentID));
        cmd.Parameters.Add(new SqlParameter("@FirstName", firstName));
        cmd.Parameters.Add(new SqlParameter("@LastName", lastName));
        cmd.Parameters.Add(new SqlParameter("@DateOfBirth", dateOfBirth));
        cmd.Parameters.Add(new SqlParameter("@DepartmentID", departmentID));

        int rowsAffected = cmd.ExecuteNonQuery();
        if (rowsAffected > 0)
        {
            Console.WriteLine("Student created successfully.");
        }
        else
        {
            Console.WriteLine("Failed to create the student.");
        }

        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }

    private static void ShowStudents()
    {
        Console.WriteLine("\nReading students...");
        using var connection = new SqlConnection(connectionString);
        connection.Open();
        
        using SqlCommand cmd = new("SELECT StudentID, FirstName, LastName, DateOfBirth, DepartmentID FROM Student", connection);
        using SqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            int studentID = reader.GetInt32(0);
            string firstName = reader.GetString(1);
            string lastName = reader.GetString(2);
            DateTime dateOfBirth = reader.GetDateTime(3);
            int departmentID = reader.GetInt32(4);

            Console.WriteLine($"Student ID: {studentID}");
            Console.WriteLine($"Name: {firstName} {lastName}");
            Console.WriteLine($"Date of Birth: {dateOfBirth:dd-MM-yyyy}"); // Formatting the date
            Console.WriteLine($"Department ID: {departmentID}");
            Console.WriteLine("----------------------------");
        }
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }

    private static void UpdateStudent()
    {
        Console.WriteLine("\nUpdating a student...");
        Console.Write("Enter Student ID to update: ");
        if (!int.TryParse(Console.ReadLine(), out int studentID))
        {
            Console.WriteLine("Invalid ID. Please enter a valid number.");
            return;
        }

        Console.Write("Enter new First Name: ");
        string firstName = Console.ReadLine();
        
        Console.Write("Enter new Last Name: ");
        string lastName = Console.ReadLine();
        
        Console.Write("Enter new Date of Birth (yyyy-MM-dd): ");
        string dateOfBirth = Console.ReadLine();
        
        Console.Write("Enter new Department ID: ");
        if (!int.TryParse(Console.ReadLine(), out int departmentID))
        {
            Console.WriteLine("Invalid Department ID. Please enter a valid number.");
            return;
        }

        using var connection = new SqlConnection(connectionString);
        connection.Open();
        
        using SqlCommand cmd = new("UPDATE Student SET FirstName = @FirstName, LastName = @LastName, DateOfBirth = @DateOfBirth, DepartmentID = @DepartmentID WHERE StudentID = @StudentID", connection);
        cmd.Parameters.Add(new SqlParameter("@StudentID", studentID));
        cmd.Parameters.Add(new SqlParameter("@FirstName", firstName));
        cmd.Parameters.Add(new SqlParameter("@LastName", lastName));
        cmd.Parameters.Add(new SqlParameter("@DateOfBirth", dateOfBirth));
        cmd.Parameters.Add(new SqlParameter("@DepartmentID", departmentID));

        int rowsAffected = cmd.ExecuteNonQuery();
        if (rowsAffected > 0)
        {
            Console.WriteLine("Student updated successfully.");
        }
        else
        {
            Console.WriteLine("No student found with the provided ID.");
        }

        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }

    private static void DeleteStudent()
    {
        Console.WriteLine("\nDeleting a student...");
        Console.Write("Enter Student ID to delete: ");
        if (!int.TryParse(Console.ReadLine(), out int studentID))
        {
            Console.WriteLine("Invalid ID. Please enter a valid number.");
            return;
        }

        using var connection = new SqlConnection(connectionString);
        connection.Open();
        
        using SqlCommand cmd = new("DELETE FROM Student WHERE StudentID = @StudentID", connection);
        cmd.Parameters.Add(new SqlParameter("@StudentID", studentID));

        int rowsAffected = cmd.ExecuteNonQuery();
        if (rowsAffected > 0)
        {
            Console.WriteLine("Student deleted successfully.");
        }
        else
        {
            Console.WriteLine("No student found with the provided ID.");
        }

        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }

    private static void AddCourseToStudent()
    {
        Console.WriteLine("\nAdding a course to a student...");
        Console.Write("Enter Student ID: ");
        if (!int.TryParse(Console.ReadLine(), out int studentID))
        {
            Console.WriteLine("Invalid Student ID. Please enter a valid number.");
            return;
        }

        // Display available courses
        using var connection = new SqlConnection(connectionString);
        connection.Open();
        
        using SqlCommand cmd = new("SELECT CourseID, CourseName FROM Course", connection);
        using SqlDataReader reader = cmd.ExecuteReader();
        Console.WriteLine("Available Courses:");
        while (reader.Read())
        {
            int availableCourseID = reader.GetInt32(0);
            string courseName = reader.GetString(1);
            Console.WriteLine($"{availableCourseID}: {courseName}");
        }

        Console.Write("Enter Course ID to add to the student: ");
        if (!int.TryParse(Console.ReadLine(), out int selectedCourseID))
        {
            Console.WriteLine("Invalid Course ID. Please enter a valid number.");
            return;
        }

        // Check if the student and course exist
        bool studentExists = CheckIfStudentExists(studentID);
        bool courseExists = CheckIfCourseExists(selectedCourseID);

        if (studentExists && courseExists)
        {
            using var insertConnection = new SqlConnection(connectionString);
            insertConnection.Open();
            using SqlCommand cmdInsert = new("INSERT INTO Enrollment (StudentID, CourseID) VALUES (@StudentID, @CourseID)", insertConnection);
            cmdInsert.Parameters.Add(new SqlParameter("@StudentID", studentID));
            cmdInsert.Parameters.Add(new SqlParameter("@CourseID", selectedCourseID));

            int rowsAffected = cmdInsert.ExecuteNonQuery();
            if (rowsAffected > 0)
            {
                Console.WriteLine("Course added to the student successfully.");
            }
            else
            {
                Console.WriteLine("Failed to add the course to the student.");
            }
        }
        else
        {
            Console.WriteLine("Student or course not found. Please check the IDs.");
        }

        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }

    private static bool CheckIfStudentExists(int studentID)
    {
        using var connection = new SqlConnection(connectionString);
        connection.Open();
        using SqlCommand cmd = new("SELECT COUNT(*) FROM Student WHERE StudentID = @StudentID", connection);
        cmd.Parameters.Add(new SqlParameter("@StudentID", studentID));

        int count = (int)cmd.ExecuteScalar();
        return count > 0;
    }

    private static bool CheckIfCourseExists(int courseID)
    {
        using var connection = new SqlConnection(connectionString);
        connection.Open();
        using SqlCommand cmd = new("SELECT COUNT(*) FROM Course WHERE CourseID = @CourseID", connection);
        cmd.Parameters.Add(new SqlParameter("@CourseID", courseID));

        int count = (int)cmd.ExecuteScalar();
        return count > 0;
    }

    private static void InsertMarksAndCalculateGPA()
    {
        Console.WriteLine("\nInserting Marks and Calculating GPA...");
        Console.Write("Enter Student ID: ");
        if (!int.TryParse(Console.ReadLine(), out int studentID))
        {
            Console.WriteLine("Invalid Student ID. Please enter a valid number.");
            return;
        }
        
        Console.Write("Enter Course ID: ");
        if (!int.TryParse(Console.ReadLine(), out int courseID))
        {
            Console.WriteLine("Invalid Course ID. Please enter a valid number.");
            return;
        }
        
        Console.Write("Enter Marks: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal marks))
        {
            Console.WriteLine("Invalid Marks. Please enter a valid number.");
            return;
        }

        using var connection = new SqlConnection(connectionString);
        connection.Open();
        using SqlCommand cmd = new("UPDATE Enrollment SET Grade = @Marks WHERE StudentID = @StudentID AND CourseID = @CourseID", connection);
        cmd.Parameters.Add(new SqlParameter("@StudentID", studentID));
        cmd.Parameters.Add(new SqlParameter("@CourseID", courseID));
        cmd.Parameters.Add(new SqlParameter("@Marks", marks));

        int rowsAffected = cmd.ExecuteNonQuery();

        if (rowsAffected > 0)
        {
            CalculateAndSetGPA(connection, studentID, courseID); // Pass both StudentID and CourseID
            Console.WriteLine("Marks inserted and GPA calculated successfully.");
        }
        else
        {
            Console.WriteLine("No matching student or course found.");
        }

        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }

    private static void CalculateAndSetGPA(SqlConnection connection, int studentID, int courseID)
    {
        using SqlCommand cmd = new("UPDATE Enrollment SET Grade = " +
            "CASE " +
            "WHEN Grade >= 80 THEN 4.0 " +
            "WHEN Grade >= 70 THEN 3.5 " +
            "WHEN Grade >= 60 THEN 3.0 " +
            "WHEN Grade >= 50 THEN 2.5 " +
            "WHEN Grade >= 40 THEN 2.0 " +
            "ELSE 0.0 " +
            "END " +
            "WHERE StudentID = @StudentID AND CourseID = @CourseID", connection);
        cmd.Parameters.Add(new SqlParameter("@StudentID", studentID));
        cmd.Parameters.Add(new SqlParameter("@CourseID", courseID)); // Add the CourseID parameter
        cmd.ExecuteNonQuery();
    }

    private static void SearchStudent()
    {
        Console.Write("Enter Student ID to search for: ");
        if (!int.TryParse(Console.ReadLine(), out int studentID))
        {
            Console.WriteLine("Invalid ID. Please enter a valid number.");
            return;
        }

        using var connection = new SqlConnection(connectionString);
        connection.Open();
        using SqlCommand cmd = new("SELECT Student.StudentID, Student.FirstName, Student.LastName, " +
            "Enrollment.CourseID, Course.CourseName, Enrollment.Grade " +
            "FROM Student " +
            "JOIN Enrollment ON Student.StudentID = Enrollment.StudentID " +
            "JOIN Course ON Enrollment.CourseID = Course.CourseID " +
            "WHERE Student.StudentID = @StudentID", connection);
        cmd.Parameters.Add(new SqlParameter("@StudentID", studentID));

        using SqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            int studentIdResult = reader.GetInt32(0);
            string firstName = reader.GetString(1);
            string lastName = reader.GetString(2);
            int courseId = reader.GetInt32(3);
            string courseName = reader.GetString(4);
            decimal grade = reader.GetDecimal(5);

            Console.WriteLine("Student Information:");
            Console.WriteLine($"Student ID: {studentIdResult}");
            Console.WriteLine($"Name: {firstName} {lastName}");
            Console.WriteLine($"Course ID: {courseId}");
            Console.WriteLine($"Course Name: {courseName}");
            Console.WriteLine($"Grade: {grade}");
            Console.WriteLine("----------------------------");
        }

        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }

    private static void ShowAvailableCoursesAndInsertNewCourses()
    {
        Console.WriteLine("Available Courses:");
        using var connection = new SqlConnection(connectionString);
        connection.Open();
        
        using SqlCommand cmd = new("SELECT CourseID, CourseName FROM Course", connection);
        using SqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            int availableCourseID = reader.GetInt32(0);
            string courseName = reader.GetString(1);
            Console.WriteLine($"{availableCourseID}: {courseName}");
        }

        Console.WriteLine("\nOptions:");
        Console.WriteLine("1. Insert New Course");
        Console.WriteLine("0. Return to Main Menu");

        Console.Write("Enter your choice: ");
        char choice = Console.ReadKey().KeyChar;

        switch (choice)
        {
            case '1':
                InsertNewCourse();
                break;
            case '0':
                // Return to the main menu
                break;
            default:
                Console.WriteLine("\nInvalid choice. Press any key to continue...");
                Console.ReadLine();
                break;
        }
    }

    private static void InsertNewCourse()
    {
        Console.WriteLine("\nInserting a New Course...");
        
        Console.Write("Enter Course ID: ");
        if (!int.TryParse(Console.ReadLine(), out int courseID))
        {
            Console.WriteLine("Invalid Course ID. Please enter a valid number.");
            return;
        }

        Console.Write("Enter Course Name: ");
        string courseName = Console.ReadLine();
        
        Console.Write("Enter Department ID: ");
        if (!int.TryParse(Console.ReadLine(), out int departmentID))
        {
            Console.WriteLine("Invalid Department ID. Please enter a valid number.");
            return;
        }

        using var connection = new SqlConnection(connectionString);
        connection.Open();
        
        using SqlCommand cmd = new("INSERT INTO Course (CourseID, CourseName, DepartmentID) VALUES (@CourseID, @CourseName, @DepartmentID)", connection);
        cmd.Parameters.Add(new SqlParameter("@CourseID", courseID));
        cmd.Parameters.Add(new SqlParameter("@CourseName", courseName));
        cmd.Parameters.Add(new SqlParameter("@DepartmentID", departmentID));

        int rowsAffected = cmd.ExecuteNonQuery();
        if (rowsAffected > 0)
        {
            Console.WriteLine("New course inserted successfully.");
        }
        else
        {
            Console.WriteLine("Failed to insert the course.");
        }

        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }

    private static void ShowAvailableDepartmentsAndInsertNewDepartments()
    {
        Console.WriteLine("Available Departments:");
        using var connection = new SqlConnection(connectionString);
        connection.Open();
        
        using SqlCommand cmd = new("SELECT DepartmentID, DepartmentName FROM Department", connection);
        using SqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            int availableDepartmentID = reader.GetInt32(0);
            string departmentName = reader.GetString(1);
            Console.WriteLine($"{availableDepartmentID}: {departmentName}");
        }

        Console.WriteLine("\nOptions:");
        Console.WriteLine("1. Insert New Department");
        Console.WriteLine("0. Return to Main Menu");
        Console.WriteLine("-------------------------------");
        Console.Write("Enter your choice: ");
        char choice = Console.ReadKey().KeyChar;

        switch (choice)
        {
            case '1':
                InsertNewDepartment();
                break;
            case '0':
                // Return to the main menu
                break;
            default:
                Console.WriteLine("Invalid choice. Please try again.");
                break;
        }
    }

    private static void InsertNewDepartment()
    {
        Console.WriteLine("\nInserting a New Department...");
        
        Console.Write("Enter Department ID: ");
        if (!int.TryParse(Console.ReadLine(), out int departmentID))
        {
            Console.WriteLine("Invalid Department ID. Please enter a valid number.");
            return;
        }

        Console.Write("Enter Department Name: ");
        string departmentName = Console.ReadLine();

        using var connection = new SqlConnection(connectionString);
        connection.Open();
        
        using SqlCommand cmd = new("INSERT INTO Department (DepartmentID, DepartmentName) VALUES (@DepartmentID, @DepartmentName)", connection);
        cmd.Parameters.Add(new SqlParameter("@DepartmentID", departmentID));
        cmd.Parameters.Add(new SqlParameter("@DepartmentName", departmentName));

        int rowsAffected = cmd.ExecuteNonQuery();
        if (rowsAffected > 0)
        {
            Console.WriteLine("New department inserted successfully.");
        }
        else
        {
            Console.WriteLine("Failed to insert the department.");
        }

        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }
}
