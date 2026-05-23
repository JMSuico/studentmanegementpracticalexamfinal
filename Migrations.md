# Database Architecture & Entity Framework Core (ORM) Walkthrough

This document serves as a deep dive into the **`C:\StudentManagementSystem\StudentManagementSystem\Features\Data`** directory. It explains line-by-line how the application communicates with the MySQL database using an Object-Relational Mapper (ORM), how data models are structured, and what specific code syntax means.

---

## 1. Where is the ORM?

The **ORM** (Object-Relational Mapper) used in this project is **Entity Framework Core (EF Core)**. It is a Microsoft framework that allows developers to interact with a database using standard C# objects (Classes) rather than writing raw SQL queries.

The central hub of the ORM is the `AppDbContext.cs` file located in `Features\Data`.

---

## 2. Deep Dive: `AppDbContext.cs`

This file is the "bridge" between your C# code and the MySQL Database. Whenever a Service or Repository wants to read or write data, it asks the `AppDbContext` to do it.

### Code Breakdown

```csharp
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Features.Data.Models;
```
* **Imports (`using` statements)**: These tell C# where to find external tools. `Microsoft.EntityFrameworkCore` imports the ORM tools. `StudentManagementSystem.Features.Data.Models` imports our database tables (User, Student, Grade, etc.).

```csharp
public class AppDbContext : DbContext
```
* **Inheritance (`: DbContext`)**: This syntax means `AppDbContext` inherits all functionality from EF Core's built-in `DbContext` class. This is what makes it an ORM context.

```csharp
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
```
* **Constructor**: This is called when the application starts (specifically in `Program.cs`). It passes `options` (like the MySQL connection string) down to the base EF Core framework so it knows *where* the database is located.

```csharp
    public DbSet<User> Users { get; set; }
    public DbSet<Student> Students { get; set; }
    public DbSet<Enrollment> Enrollments { get; set; }
```
* **`DbSet<T>`**: A `DbSet` represents an actual Table in your database. 
    * `DbSet<User>` translates to a table named `Users`.
    * This is where services query data (e.g., `_context.Users.ToList()`).

```csharp
    protected override void OnModelCreating(ModelBuilder modelBuilder)
```
* **Fluent API**: This method runs once when the database is being built. It is used to explicitly define complex relationships (like Foreign Keys and Cascading Deletes) that simple annotations can't handle.

```csharp
        // Student -> User (One-to-One)
        modelBuilder.Entity<Student>()
            .HasOne(s => s.User)
            .WithOne()
            .HasForeignKey<Student>(s => s.UserId)
            .OnDelete(DeleteBehavior.Cascade);
```
* **Chain Flow Explanation**: 
    * `.Entity<Student>()`: We are configuring the `Student` table.
    * `.HasOne(s => s.User)`: A student has exactly one User account.
    * `.WithOne()`: A User account belongs to exactly one Student.
    * `.HasForeignKey<Student>(s => s.UserId)`: The column that links them is `UserId` inside the `Student` table.
    * `.OnDelete(DeleteBehavior.Cascade)`: If an Admin deletes a User, the linked Student record is automatically deleted so we don't leave orphaned data.

---

## 3. Deep Dive: The Data Models (Entities)

Inside `Features\Data\Models`, you will find C# classes that represent single rows in your database tables. Let's look at **`User.cs`** as an example.

### What are Data Annotations?
Data Annotations are special tags (written inside `[square brackets]`) placed directly above properties. They provide strict rules to the ORM about how the database columns should be built.

### Code Breakdown: `User.cs`

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
```
* **Imports**: These namespaces contain the Data Annotation tags.

```csharp
public class User
```
* **Class Definition**: This represents the `Users` table. Every property inside it becomes a column.

```csharp
    [Key]
    public int Id { get; set; }
```
* **`[Key]` Annotation**: This exact syntax tells EF Core that `Id` is the **Primary Key** for this table. The database will automatically auto-increment this number (1, 2, 3...) every time a new user is created.

```csharp
    [Required]
    [MaxLength(50)]
    public string FirstName { get; set; } = string.Empty;
```
* **`[Required]` Annotation**: Enforces `NOT NULL` in the database. A user *must* have a first name; it cannot be left blank.
* **`[MaxLength(50)]` Annotation**: Restricts the database column to `VARCHAR(50)`. It saves memory by preventing extremely long strings.
* **`= string.Empty;`**: A C# default value. It prevents pesky "Null Reference Exceptions" in the code before the object is saved to the database.

```csharp
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
```
* **`[EmailAddress]` Annotation**: A built-in validation rule. If a user tries to submit "hello-world" instead of "hello@world.com", the system will automatically reject it before it ever hits the database.

### Code Breakdown: Relationships in `Student.cs`

How do models talk to each other? Let's look at `Student.cs`:

```csharp
    // Foreign Key to the User account
    [Required]
    public int UserId { get; set; }

    [ForeignKey("UserId")]
    public User User { get; set; } = null!;
```
* **`UserId`**: This is the actual integer number saved in the database (e.g., `5`).
* **`[ForeignKey("UserId")]` Annotation**: Tells the ORM that `UserId` is pointing to the `Id` of the `User` table.
* **`public User User { get; set; }`**: This is called a **Navigation Property**. It isn't saved as a column in the database. Instead, EF Core uses it to let you write C# code like `student.User.FirstName`. The ORM automatically writes the complex `SQL JOIN` behind the scenes to fetch this data!

```csharp
    // Navigation property for Enrollments
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
```
* **`ICollection<T>`**: Because a student can have *many* enrollments, we use a Collection (List). If you query a student, EF Core can populate this list with all their enrolled subjects automatically.

---

## 4. Deep Dive: Enums (`Features\Data\Enums`)

Enums are custom types that restrict a variable to a specific set of predefined values.

### Code Breakdown: `EnrollmentStatus.cs`

```csharp
public enum EnrollmentStatus
{
    Pending,
    Approved,
    Rejected
}
```
* **Why is it used?** If we used a raw string like `"Pending"`, a developer might accidentally type `"Pnding"` or `"Wait"`, crashing the logic. Enums guarantee that only these three exact states can ever exist.
* **How does it map to the DB?** By default, EF Core saves Enums as integers in the database. `Pending` is `0`, `Approved` is `1`, and `Rejected` is `2`. This is highly efficient for database storage and searching.

---

## 5. The Chain Flow: How Data is Accessed

Here is the exact step-by-step flow of how these files are used by the rest of the application:

1. **The Database (MySQL)**: Holds the raw tables.
2. **`AppDbContext`**: (The ORM) connects to MySQL. It reads the configurations inside `OnModelCreating` and the Data Annotations inside `Student.cs` to understand the schema.
3. **The Repository Layer (`Features\Repositories`)**: Files like `StudentRepository.cs` inject the `AppDbContext`. They write LINQ code like `_context.Students.Include(s => s.User).ToList();`. The ORM translates this C# code into a raw SQL query (`SELECT * FROM Students INNER JOIN Users...`).
4. **The Service Layer (`Features\Services`)**: Files like `StudentService.cs` call the Repository to get the C# Objects. They apply business rules (like checking if an Enrollment is `Pending`).
5. **The UI (`Components\Pages`)**: Files like `SubjectManagement.razor` call the Service layer to get the data and display it to the user on the screen.

### Summary
The `Features\Data` folder is the bedrock of the entire application. It defines exactly what data exists (`Models`), enforces rules on that data (`Annotations`), defines the states the data can be in (`Enums`), and translates all of this into raw database commands (`AppDbContext`).
