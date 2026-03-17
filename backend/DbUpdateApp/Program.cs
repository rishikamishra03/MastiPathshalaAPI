using System;
using MySqlConnector;

using System.Security.Cryptography;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;

namespace DbUpdateApp
{
    public class PasswordHasher
    {
        public string Hash(string password)
        {
            var salt = RandomNumberGenerator.GetBytes(16);
            var hash = KeyDerivation.Pbkdf2(password, salt, KeyDerivationPrf.HMACSHA256, 100_000, 32);
            return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            string connectionString = "Server=localhost;Port=3306;Database=MastiPatshalaDb;User=root;Password=Ucer@2023;";

            try
            {
                using var connection = new MySqlConnection(connectionString);
                connection.Open();
                Console.WriteLine("Connected to database.");

                // 1. Repair Courses table schema
                string[] columnsToAdd = {
                    "Category VARCHAR(100) DEFAULT 'General' AFTER Title",
                    "IsPublished TINYINT(1) DEFAULT 1",
                    "RecommendedAgeMin TINYINT UNSIGNED NULL",
                    "RecommendedAgeMax TINYINT UNSIGNED NULL"
                };

                foreach (var col in columnsToAdd) {
                    try {
                        using var cmd = new MySqlCommand($"ALTER TABLE Courses ADD COLUMN {col};", connection);
                        cmd.ExecuteNonQuery();
                        Console.WriteLine($"Ensured column exists: {col.Split(' ')[0]}");
                    } catch (MySqlException ex) when (ex.Message.Contains("Duplicate column name")) {
                        // All good
                    }
                }

                // 2. Repair Lessons table schema
                string[] lessonCols = {
                    "CourseId CHAR(36) NOT NULL",
                    "Title VARCHAR(255) NOT NULL",
                    "ContentUrl VARCHAR(512) NULL",
                    "Position INT NOT NULL",
                    "CreatedAt DATETIME",
                    "UpdatedAt DATETIME"
                };

                foreach (var col in lessonCols) {
                    string colName = col.Split(' ')[0];
                    try {
                        using var cmd = new MySqlCommand($"ALTER TABLE Lessons ADD COLUMN {col};", connection);
                        cmd.ExecuteNonQuery();
                        Console.WriteLine($"Ensured column exists in Lessons: {colName}");
                    } catch (MySqlException ex) when (ex.Message.Contains("Duplicate column name")) {
                        // Check if we need to rename from snake_case
                    }
                }

                // Try to handle snake_case to PascalCase mapping if needed
                TryRenameColumn(connection, "Lessons", "course_id", "CourseId", "CHAR(36)");
                TryRenameColumn(connection, "Lessons", "content_url", "ContentUrl", "VARCHAR(512)");

                // 3. Seed Courses
                Guid alphabetCourseId = Guid.NewGuid();
                Guid numberCourseId = Guid.NewGuid();
                Guid storyCourseId = Guid.NewGuid();
                Guid rhymeCourseId = Guid.NewGuid();
                Guid mathsCourseId = Guid.NewGuid();
                Guid physicsCourseId = Guid.NewGuid();

                SeedCourse(connection, alphabetCourseId, "Learning Alphabets", "Fun way to learn ABCs!", "Alphabets");
                SeedCourse(connection, numberCourseId, "Fun with Numbers", "Count 1 to 10 with us!", "Numbers");
                SeedCourse(connection, storyCourseId, "Magic Stories", "Animated moral stories for kids.", "Stories");
                SeedCourse(connection, rhymeCourseId, "Nursery Rhymes", "Sing along with your favorite rhymes!", "Rhymes");
                SeedCourse(connection, mathsCourseId, "Fun Maths", "Learn shapes and simple addition!", "Maths");
                SeedCourse(connection, physicsCourseId, "Mini Physics", "Explore the world around you!", "Physics");

                // 3. Seed Lessons for Alphabets
                SeedLesson(connection, alphabetCourseId, "Letter A", "https://img.icons8.com/color/96/000000/alphabet-a.png", 1);
                SeedLesson(connection, alphabetCourseId, "Letter B", "https://img.icons8.com/color/96/000000/alphabet-b.png", 2);
                SeedLesson(connection, alphabetCourseId, "Letter C", "https://img.icons8.com/color/96/000000/alphabet-c.png", 3);

                // 4. Seed Lessons for Numbers
                SeedLesson(connection, numberCourseId, "Number 1", "https://img.icons8.com/color/96/000000/1.png", 1);
                SeedLesson(connection, numberCourseId, "Number 2", "https://img.icons8.com/color/96/000000/2.png", 2);
                SeedLesson(connection, numberCourseId, "Number 3", "https://img.icons8.com/color/96/000000/3.png", 3);

                // 5. Seed Stories
                SeedLesson(connection, storyCourseId, "The Lion and the Mouse", "https://www.youtube.com/embed/GxcGVCEEdcU", 1);
                SeedLesson(connection, storyCourseId, "The Greedy Dog", "https://www.youtube.com/embed/Z0XW9IisJ_Q", 2);

                // 6. Seed Rhymes
                SeedLesson(connection, rhymeCourseId, "Twinkle Twinkle Little Star", "https://www.youtube.com/embed/yCjJyiqpAuU", 1);
                SeedLesson(connection, rhymeCourseId, "Johny Johny Yes Papa", "https://www.youtube.com/embed/F4tHL8reOTs", 2);

                // 7. Seed Maths
                SeedLesson(connection, mathsCourseId, "Circle Shape", "https://img.icons8.com/color/96/000000/circle.png", 1);
                SeedLesson(connection, mathsCourseId, "Square Shape", "https://img.icons8.com/color/96/000000/square.png", 2);
                SeedLesson(connection, mathsCourseId, "Simple Addition: 1 + 1", "https://img.icons8.com/color/96/000000/sum.png", 3);

                // 8. Seed Physics
                SeedLesson(connection, physicsCourseId, "Float or Sink?", "https://www.youtube.com/embed/nSjJpYfC_f8", 1);
                SeedLesson(connection, physicsCourseId, "Magnets: Push and Pull", "https://www.youtube.com/embed/jk-JvS_jI-s", 2);
                SeedLesson(connection, physicsCourseId, "Light and Shadows", "https://www.youtube.com/embed/3MvshI0YnE0", 3);

                // 4. Seed Quizzes
                Guid abcQuizId = Guid.NewGuid();
                Guid mathsQuizId = Guid.NewGuid();
                Guid physicsQuizId = Guid.NewGuid();

                SeedQuiz(connection, abcQuizId, alphabetCourseId, "ABC Fun Quiz", "How well do you know your letters?", 1);
                SeedQuiz(connection, mathsQuizId, mathsCourseId, "Shapes & Numbers Quiz", "Show off your math skills!", 1);
                SeedQuiz(connection, physicsQuizId, physicsCourseId, "Little Scientist Quiz", "Explore the world of science!", 1);

                // 5. Seed Questions for ABC Quiz
                SeedQuestion(connection, abcQuizId, "Which letter comes after A?", 1, "[\"B\", \"C\", \"D\", \"E\"]", "B", 1);
                SeedQuestion(connection, abcQuizId, "What is the first letter of 'Apple'?", 1, "[\"A\", \"B\", \"C\", \"D\"]", "A", 2);

                // 6. Seed Questions for Maths Quiz
                SeedQuestion(connection, mathsQuizId, "Which shape is round like a ball?", 1, "[\"Circle\", \"Square\", \"Triangle\", \"Rectangle\"]", "Circle", 1);
                SeedQuestion(connection, mathsQuizId, "How many sides does a square have?", 1, "[\"3\", \"4\", \"5\", \"0\"]", "4", 2);
                SeedQuestion(connection, mathsQuizId, "What is 1 + 1?", 1, "[\"1\", \"2\", \"3\", \"4\"]", "2", 3);

                // 7. Seed Questions for Physics Quiz
                SeedQuestion(connection, physicsQuizId, "Does a heavy rock sink or float in water?", 1, "[\"Sink\", \"Float\"]", "Sink", 1);
                SeedQuestion(connection, physicsQuizId, "What do magnets do to each other when they are the same?", 1, "[\"Push away\", \"Pull together\"]", "Push away", 2);

                // 8. Create a test user
                var hasher = new PasswordHasher();
                string testEmail = "parent@masti.com";
                string testHash = hasher.Hash("Parent@123");
                using (var cmd = new MySqlCommand(@"INSERT INTO Users (Email, FullName, PasswordHash, Role) 
                                                  VALUES (@email, 'Test Parent', @hash, 1) 
                                                  ON DUPLICATE KEY UPDATE PasswordHash=@hash;", connection)) {
                    cmd.Parameters.AddWithValue("@email", testEmail);
                    cmd.Parameters.AddWithValue("@hash", testHash);
                    cmd.ExecuteNonQuery();
                    Console.WriteLine($"Created/Updated test user: {testEmail} with password 'Parent@123'");
                }

                Console.WriteLine("Database update completed successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        static void TryRenameColumn(MySqlConnection conn, string table, string oldName, string newName, string type)
        {
            try {
                using var cmd = new MySqlCommand($"ALTER TABLE {table} CHANGE {oldName} {newName} {type};", conn);
                cmd.ExecuteNonQuery();
                Console.WriteLine($"Renamed {table}.{oldName} to {newName}");
            } catch { }
        }

        static void SeedCourse(MySqlConnection conn, Guid id, string title, string desc, string category)
        {
            string sql = @"INSERT INTO Courses (Id, Title, Category, Description, IsPublished, CreatedAt, UpdatedAt) 
                           VALUES (@id, @title, @category, @desc, 1, NOW(), NOW())
                           ON DUPLICATE KEY UPDATE Title=@title, Category=@category, Description=@desc, UpdatedAt=NOW();";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id.ToString());
            cmd.Parameters.AddWithValue("@title", title);
            cmd.Parameters.AddWithValue("@category", category);
            cmd.Parameters.AddWithValue("@desc", desc);
            cmd.ExecuteNonQuery();
            Console.WriteLine($"Seeded Course: {title}");
        }

        static void SeedLesson(MySqlConnection conn, Guid courseId, string title, string url, int pos)
        {
            string sql = @"INSERT INTO Lessons (Id, CourseId, Title, ContentUrl, Position, CreatedAt, UpdatedAt) 
                           VALUES (@id, @courseId, @title, @url, @pos, NOW(), NOW())
                           ON DUPLICATE KEY UPDATE Title=@title, ContentUrl=@url, UpdatedAt=NOW();";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", Guid.NewGuid().ToString());
            cmd.Parameters.AddWithValue("@courseId", courseId.ToString());
            cmd.Parameters.AddWithValue("@title", title);
            cmd.Parameters.AddWithValue("@url", url);
            cmd.Parameters.AddWithValue("@pos", pos);
            cmd.ExecuteNonQuery();
            Console.WriteLine($"Seeded Lesson: {title}");
        }

        static void SeedQuiz(MySqlConnection conn, Guid id, Guid courseId, string title, string desc, int quizType)
        {
            string sql = @"INSERT INTO Quizzes (Id, CourseId, Title, Description, QuizType, IsActive, CreatedAt, UpdatedAt) 
                           VALUES (@id, @courseId, @title, @desc, @quizType, 1, NOW(), NOW())
                           ON DUPLICATE KEY UPDATE Title=@title, Description=@desc, UpdatedAt=NOW();";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id.ToString());
            cmd.Parameters.AddWithValue("@courseId", courseId.ToString());
            cmd.Parameters.AddWithValue("@title", title);
            cmd.Parameters.AddWithValue("@desc", desc);
            cmd.Parameters.AddWithValue("@quizType", quizType);
            cmd.ExecuteNonQuery();
            Console.WriteLine($"Seeded Quiz: {title}");
        }

        static void SeedQuestion(MySqlConnection conn, Guid quizId, string text, int type, string options, string correct, int pos)
        {
            string sql = @"INSERT INTO QuizQuestions (Id, QuizId, QuestionText, QuestionType, OptionsJson, CorrectAnswer, Position, CreatedAt, UpdatedAt) 
                           VALUES (@id, @quizId, @text, @type, @options, @correct, @pos, NOW(), NOW())
                           ON DUPLICATE KEY UPDATE QuestionText=@text, OptionsJson=@options, CorrectAnswer=@correct, UpdatedAt=NOW();";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", Guid.NewGuid().ToString());
            cmd.Parameters.AddWithValue("@quizId", quizId.ToString());
            cmd.Parameters.AddWithValue("@text", text);
            cmd.Parameters.AddWithValue("@type", type);
            cmd.Parameters.AddWithValue("@options", options);
            cmd.Parameters.AddWithValue("@correct", correct);
            cmd.Parameters.AddWithValue("@pos", pos);
            cmd.ExecuteNonQuery();
            Console.WriteLine($"Seeded Question: {text}");
        }
    }
}
