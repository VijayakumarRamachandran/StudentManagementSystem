using System;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

internal class Program
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<Program> _logger;
    private static readonly string connectionString;

    public Program(IConfiguration configuration, ILogger<Program> logger)
    {
        _configuration = configuration;
        _logger = logger;
        connectionString = _configuration.GetConnectionString("DefaultConnection");
    }

    private static async Task Main(string[] args)
    {
        var configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
        // Passing in a logger instance could be improved further.
        ILogger<Program> logger = null; // TODO(modernize): Consider using a dependency injection framework for logger.
        Program program = new Program(configuration, logger);
        await program.Run();
    }

    private async Task Run()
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
                    await CreateStudent();
                    break;
                case '2':
                    await ShowStudents();
                    break;
                case '3':
                    await SearchStudent();
                    break;
                case '4':
                    await UpdateStudent();
                    break;
                case '5':
                    await DeleteStudent();
                    break;
                case '6':
                    await AddCourseToStudent();
                    break;
                case '7':
                    await InsertMarksAndCalculateGPA();
                    break;
                case '8':
                    await ShowAvailableCoursesAndInsertNewCourses();
                    break;
                case '9':
                    await ShowAvailableDepartmentsAndInsertNewDepartments();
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

    private static async Task CreateStudent()
    {
        Console.WriteLine("\nCreating a new student...");
        Console.Write("Enter ID: ");
        if (!int.TryParse(Console.ReadLine(), out int studentID))
        {
            Console.WriteLine("Invalid ID format.");
            return;
        }

        Console.Write("Enter First Name: ");
        string firstName = Console.ReadLine() ?? string.Empty;
        Console.Write("Enter Last Name: ");
        string lastName = Console.ReadLine() ?? string.Empty;
        Console.Write("Enter Date of Birth (yyyy-MM-dd): ");
        string dateOfBirth = Console.ReadLine() ?? string.Empty;
        Console.Write("Enter Department ID: ");
        if (!int.TryParse(Console.ReadLine(), out int departmentID))
        {
            Console.WriteLine("Invalid Department ID format.");
            return;
        }

        try
        {
            using SqlConnection connection = new(connectionString);
            await connection.OpenAsync();

            using SqlCommand cmd = new("INSERT INTO Student (StudentID, FirstName, LastName, DateOfBirth, DepartmentID) VALUES (@StudentID ,@FirstName, @LastName, @DateOfBirth, @DepartmentID)", connection);
            cmd.Parameters.Add("@StudentID", SqlDbType.Int).Value = studentID;
            cmd.Parameters.Add("@FirstName", SqlDbType.NVarChar).Value = firstName;
            cmd.Parameters.Add("@LastName", SqlDbType.NVarChar).Value = lastName;
            cmd.Parameters.Add("@DateOfBirth", SqlDbType.Date).Value = DateTime.Parse(dateOfBirth);
            cmd.Parameters.Add("@DepartmentID", SqlDbType.Int).Value = departmentID;

            int rowsAffected = await cmd.ExecuteNonQueryAsync();
            Console.WriteLine(rowsAffected > 0 ? "Student created successfully." : "Failed to create the student.");
        }
        catch (Exception ex)
        {
            // Consider logging the error here
            Console.WriteLine($"Error occurred: {ex.Message}");
        }

        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }

    private static async Task ShowStudents()
    {
        Console.WriteLine("\nReading students...");
        try
        {
            using SqlConnection connection = new(connectionString);
            await connection.OpenAsync();
            using SqlCommand cmd = new("SELECT StudentID, FirstName, LastName, DateOfBirth, DepartmentID FROM Student", connection);
            using SqlDataReader reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                Console.WriteLine($"Student ID: {reader.GetInt32(0)}");
                Console.WriteLine($"Name: {reader.GetString(1)} {reader.GetString(2)}");
                Console.WriteLine($"Date of Birth: {reader.GetDateTime(3):dd-MM-yyyy}");
                Console.WriteLine($"Department ID: {reader.GetInt32(4)}");
                Console.WriteLine("----------------------------");
            }
        }
        catch (Exception ex)
        {
            // Consider logging the error here
            Console.WriteLine($"Error occurred: {ex.Message}");
        }

        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }

    private static async Task UpdateStudent()
    {
        Console.WriteLine("\nUpdating a student...");
        Console.Write("Enter Student ID to update: ");
        if (!int.TryParse(Console.ReadLine(), out int studentID))
        {
            Console.WriteLine("Invalid ID format.");
            return;
        }

        Console.Write("Enter new First Name: ");
        string firstName = Console.ReadLine() ?? string.Empty;
        Console.Write("Enter new Last Name: ");
        string lastName = Console.ReadLine() ?? string.Empty;
        Console.Write("Enter new Date of Birth (yyyy-MM-dd): ");
        string dateOfBirth = Console.ReadLine() ?? string.Empty;
        Console.Write("Enter new Department ID: ");
        if (!int.TryParse(Console.ReadLine(), out int departmentID))
        {
            Console.WriteLine("Invalid Department ID format.");
            return;
        }

        try
        {
            using SqlConnection connection = new(connectionString);
            await connection.OpenAsync();
            using SqlCommand cmd = new("UPDATE Student SET FirstName = @FirstName, LastName = @LastName, DateOfBirth = @DateOfBirth, DepartmentID = @DepartmentID WHERE StudentID = @StudentID", connection);
            cmd.Parameters.Add("@StudentID", SqlDbType.Int).Value = studentID;
            cmd.Parameters.Add("@FirstName", SqlDbType.NVarChar).Value = firstName;
            cmd.Parameters.Add("@LastName", SqlDbType.NVarChar).Value = lastName;
            cmd.Parameters.Add("@DateOfBirth", SqlDbType.Date).Value = DateTime.Parse(dateOfBirth);
            cmd.Parameters.Add("@DepartmentID", SqlDbType.Int).Value = departmentID;

            int rowsAffected = await cmd.ExecuteNonQueryAsync();
            Console.WriteLine(rowsAffected > 0 ? "Student updated successfully." : "No student found with the provided ID.");
        }
        catch (Exception ex)
        {
            // Consider logging the error here
            Console.WriteLine($"Error occurred: {ex.Message}");
        }

        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }

    private static async Task DeleteStudent()
    {
        Console.WriteLine("\nDeleting a student...");
        Console.Write("Enter Student ID to delete: ");
        if (!int.TryParse(Console.ReadLine(), out int studentID))
        {
            Console.WriteLine("Invalid ID format.");
            return;
        }

        try
        {
            using SqlConnection connection = new(connectionString);
            await connection.OpenAsync();
            using SqlCommand cmd = new("DELETE FROM Student WHERE StudentID = @StudentID", connection);
            cmd.Parameters.Add("@StudentID", SqlDbType.Int).Value = studentID;

            int rowsAffected = await cmd.ExecuteNonQueryAsync();
            Console.WriteLine(rowsAffected > 0 ? "Student deleted successfully." : "No student found with the provided ID.");
        }
        catch (Exception ex)
        {
            // Consider logging the error here
            Console.WriteLine($"Error occurred: {ex.Message}");
        }

        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }

    private static async Task AddCourseToStudent()
    {
        Console.WriteLine("\nAdding a course to a student...");
        Console.Write("Enter Student ID: ");
        if (!int.TryParse(Console.ReadLine(), out int studentID))
        {
            Console.WriteLine("Invalid ID format.");
            return;
        }

        // Display available courses
        try
        {
            using SqlConnection connection = new(connectionString);
            await connection.OpenAsync();
            using SqlCommand cmd = new("SELECT CourseID, CourseName FROM Course", connection);
            using SqlDataReader reader = await cmd.ExecuteReaderAsync();
            Console.WriteLine("Available Courses:");
            while (await reader.ReadAsync())
            {
                Console.WriteLine($"{reader.GetInt32(0)}: {reader.GetString(1)}");
            }
        }
        catch (Exception ex)
        {
            // Consider logging the error here
            Console.WriteLine($"Error occurred: {ex.Message}");
        }

        Console.Write("Enter Course ID to add to the student: ");
        if (!int.TryParse(Console.ReadLine(), out int selectedCourseID))
        {
            Console.WriteLine("Invalid Course ID format.");
            return;
        }

        try
        {
            bool studentExists = await CheckIfStudentExists(studentID);
            bool courseExists = await CheckIfCourseExists(selectedCourseID);

            if (studentExists && courseExists)
            {
                using SqlConnection connection = new(connectionString);
                await connection.OpenAsync();
                using SqlCommand cmd = new("INSERT INTO Enrollment (StudentID, CourseID) VALUES (@StudentID, @CourseID)", connection);
                cmd.Parameters.Add("@StudentID", SqlDbType.Int).Value = studentID;
                cmd.Parameters.Add("@CourseID", SqlDbType.Int).Value = selectedCourseID;

                int rowsAffected = await cmd.ExecuteNonQueryAsync();
                Console.WriteLine(rowsAffected > 0 ? "Course added to the student successfully." : "Failed to add the course to the student.");
            }
            else
            {
                Console.WriteLine("Student or course not found. Please check the IDs.");
            }
        }
        catch (Exception ex)
        {
            // Consider logging the error here
            Console.WriteLine($"Error occurred: {ex.Message}");
        }

        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }

    private static async Task<bool> CheckIfStudentExists(int studentID)
    {
        try
        {
            using SqlConnection connection = new(connectionString);
            await connection.OpenAsync();
            using SqlCommand cmd = new("SELECT COUNT(*) FROM Student WHERE StudentID = @StudentID", connection);
            cmd.Parameters.Add("@StudentID", SqlDbType.Int).Value = studentID;

            return ((int)await cmd.ExecuteScalarAsync()) > 0;
        }
        catch (Exception ex)
        {
            // Consider logging the error here
            Console.WriteLine($"Error checking student existence: {ex.Message}");
            return false;
        }
    }

    private static async Task<bool> CheckIfCourseExists(int courseID)
    {
        try
        {
            using SqlConnection connection = new(connectionString);
            await connection.OpenAsync();
            using SqlCommand cmd = new("SELECT COUNT(*) FROM Course WHERE CourseID = @CourseID", connection);
            cmd.Parameters.Add("@CourseID", SqlDbType.Int).Value = courseID;

            return ((int)await cmd.ExecuteScalarAsync()) > 0;
        }
        catch (Exception ex)
        {
            // Consider logging the error here
            Console.WriteLine($"Error checking course existence: {ex.Message}");
            return false;
        }
    }

    private static async Task InsertMarksAndCalculateGPA()
    {
        Console.WriteLine("\nInserting Marks and Calculating GPA...");
        Console.Write("Enter Student ID: ");
        if (!int.TryParse(Console.ReadLine(), out int studentID))
        {
            Console.WriteLine("Invalid Student ID format.");
            return;
        }
        Console.Write("Enter Course ID: ");
        if (!int.TryParse(Console.ReadLine(), out int courseID))
        {
            Console.WriteLine("Invalid Course ID format.");
            return;
        }
        Console.Write("Enter Marks: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal marks))
        {
            Console.WriteLine("Invalid Marks format.");
            return;
        }

        try
        {
            using SqlConnection connection = new(connectionString);
            await connection.OpenAsync();
            using SqlCommand cmd = new("UPDATE Enrollment SET Grade = @Marks WHERE StudentID = @StudentID AND CourseID = @CourseID", connection);
            cmd.Parameters.Add("@StudentID", SqlDbType.Int).Value = studentID;
            cmd.Parameters.Add("@CourseID", SqlDbType.Int).Value = courseID;
            cmd.Parameters.Add("@Marks", SqlDbType.Decimal).Value = marks;

            int rowsAffected = await cmd.ExecuteNonQueryAsync();
            if (rowsAffected > 0)
            {
                await CalculateAndSetGPA(connection, studentID, courseID);
                Console.WriteLine("Marks inserted and GPA calculated successfully.");
            }
            else
            {
                Console.WriteLine("No matching student or course found.");
            }
        }
        catch (Exception ex)
        {
            // Consider logging the error here
            Console.WriteLine($"Error occurred: {ex.Message}");
        }

        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }

    private static async Task CalculateAndSetGPA(SqlConnection connection, int studentID, int courseID)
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
        cmd.Parameters.Add("@StudentID", SqlDbType.Int).Value = studentID;
        cmd.Parameters.Add("@CourseID", SqlDbType.Int).Value = courseID;
        await cmd.ExecuteNonQueryAsync();
    }

    private static async Task SearchStudent()
    {
        Console.WriteLine("Enter Student ID to search for: ");
        if (!int.TryParse(Console.ReadLine(), out int studentID))
        {
            Console.WriteLine("Invalid Student ID format.");
            return;
        }

        try
        {
            using SqlConnection connection = new(connectionString);
            await connection.OpenAsync();
            using SqlCommand cmd = new("SELECT Student.StudentID, Student.FirstName, Student.LastName, Enrollment.CourseID, Course.CourseName, Enrollment.Grade " +
                                         "FROM Student " +
                                         "JOIN Enrollment ON Student.StudentID = Enrollment.StudentID " +
                                         "JOIN Course ON Enrollment.CourseID = Course.CourseID " +
                                         "WHERE Student.StudentID = @StudentID", connection);
            cmd.Parameters.Add("@StudentID", SqlDbType.Int).Value = studentID;

            using SqlDataReader reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                Console.WriteLine("Student Information:");
                Console.WriteLine($"Student ID: {reader.GetInt32(0)}");
                Console.WriteLine($"Name: {reader.GetString(1)} {reader.GetString(2)}");
                Console.WriteLine($"Course ID: {reader.GetInt32(3)}");
                Console.WriteLine($"Course Name: {reader.GetString(4)}");
                Console.WriteLine($"Grade: {reader.GetDecimal(5)}");
                Console.WriteLine("----------------------------");
            }
        }
        catch (Exception ex)
        {
            // Consider logging the error here
            Console.WriteLine($"Error occurred: {ex.Message}");
        }

        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }

    private static async Task ShowAvailableCoursesAndInsertNewCourses()
    {
        Console.WriteLine("Available Courses:");
        try
        {
            using SqlConnection connection = new(connectionString);
            await connection.OpenAsync();
            using SqlCommand cmd = new("SELECT CourseID, CourseName FROM Course", connection);
            using SqlDataReader reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                Console.WriteLine($"{reader.GetInt32(0)}: {reader.GetString(1)}");
            }
        }
        catch (Exception ex)
        {
            // Consider logging the error here
            Console.WriteLine($"Error occurred: {ex.Message}");
        }

        Console.WriteLine("\nOptions:");
        Console.WriteLine("1. Insert New Course");
        Console.WriteLine("0. Return to Main Menu");

        Console.Write("Enter your choice: ");
        char choice = Console.ReadKey().KeyChar;

        switch (choice)
        {
            case '1':
                await InsertNewCourse();
                break;
            case '0':
                break;
            default:
                Console.WriteLine("\nInvalid choice. Press any key to continue...");
                Console.ReadLine();
                break;
        }
    }

    private static async Task InsertNewCourse()
    {
        Console.WriteLine("\nInserting a New Course...");
        Console.Write("Enter Course ID: ");
        if (!int.TryParse(Console.ReadLine(), out int courseID))
        {
            Console.WriteLine("Invalid Course ID format.");
            return;
        }
        Console.Write("Enter Course Name: ");
        string courseName = Console.ReadLine() ?? string.Empty;
        Console.Write("Enter Department ID: ");
        if (!int.TryParse(Console.ReadLine(), out int departmentID))
        {
            Console.WriteLine("Invalid Department ID format.");
            return;
        }

        try
        {
            using SqlConnection connection = new(connectionString);
            await connection.OpenAsync();
            using SqlCommand cmd = new("INSERT INTO Course (CourseID, CourseName, DepartmentID) VALUES (@CourseID, @CourseName, @DepartmentID)", connection);
            cmd.Parameters.Add("@CourseID", SqlDbType.Int).Value = courseID;
            cmd.Parameters.Add("@CourseName", SqlDbType.NVarChar).Value = courseName;
            cmd.Parameters.Add("@DepartmentID", SqlDbType.Int).Value = departmentID;

            int rowsAffected = await cmd.ExecuteNonQueryAsync();
            Console.WriteLine(rowsAffected > 0 ? "New course inserted successfully." : "Failed to insert the course.");
        }
        catch (Exception ex)
        {
            // Consider logging the error here
            Console.WriteLine($"Error occurred: {ex.Message}");
        }

        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }

    private static async Task ShowAvailableDepartmentsAndInsertNewDepartments()
    {
        Console.WriteLine("Available Departments:");
        try
        {
            using SqlConnection connection = new(connectionString);
            await connection.OpenAsync();
            using SqlCommand cmd = new("SELECT DepartmentID, DepartmentName FROM Department", connection);
            using SqlDataReader reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                Console.WriteLine($"{reader.GetInt32(0)}: {reader.GetString(1)}");
            }
        }
        catch (Exception ex)
        {
            // Consider logging the error here
            Console.WriteLine($"Error occurred: {ex.Message}");
        }

        Console.WriteLine("\nOptions:");
        Console.WriteLine("1. Insert New Department");
        Console.WriteLine("0. Return to Main Menu");

        Console.Write("Enter your choice: ");
        char choice = Console.ReadKey().KeyChar;

        switch (choice)
        {
            case '1':
                await InsertNewDepartment();
                break;
            case '0':
                break;
            default:
                Console.WriteLine("Invalid choice. Please try again.");
                break;
        }
    }

    private static async Task InsertNewDepartment()
    {
        Console.WriteLine("\nInserting a New Department...");
        Console.Write("Enter Department ID: ");
        if (!int.TryParse(Console.ReadLine(), out int departmentID))
        {
            Console.WriteLine("Invalid Department ID format.");
            return;
        }
        Console.Write("Enter Department Name: ");
        string departmentName = Console.ReadLine() ?? string.Empty;

        try
        {
            using SqlConnection connection = new(connectionString);
            await connection.OpenAsync();
            using SqlCommand cmd = new("INSERT INTO Department (DepartmentID, DepartmentName) VALUES (@DepartmentID, @DepartmentName)", connection);
            cmd.Parameters.Add("@DepartmentID", SqlDbType.Int).Value = departmentID;
            cmd.Parameters.Add("@DepartmentName", SqlDbType.NVarChar).Value = departmentName;

            int rowsAffected = await cmd.ExecuteNonQueryAsync();
            Console.WriteLine(rowsAffected > 0 ? "New department inserted successfully." : "Failed to insert the department.");
        }
        catch (Exception ex)
        {
            // Consider logging the error here
            Console.WriteLine($"Error occurred: {ex.Message}");
        }

        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }
}
