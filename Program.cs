using Microsoft.EntityFrameworkCore;
using StudentMvcLab.Data;
using StudentMvcLab.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<SchoolContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("StudentMvcLab")));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SchoolContext>();
    db.Database.Migrate();
    if (!db.Departments.Any())
    {
        var departments = new[]
        {
            new Department { Name = "Information Technology" },
            new Department { Name = "Computer Science" },
            new Department { Name = "Engineering" }
        };
        db.Departments.AddRange(departments);
        db.SaveChanges();

        var courses = new[]
        {
            new Course { Title = "ADET", DepartmentId = departments[0].Id },
            new Course { Title = "OOP", DepartmentId = departments[0].Id },
            new Course { Title = "Database Systems", DepartmentId = departments[1].Id },
            new Course { Title = "Data Structures", DepartmentId = departments[1].Id },
            new Course { Title = "Circuit Analysis", DepartmentId = departments[2].Id },
            new Course { Title = "Computer Networks", DepartmentId = departments[0].Id }
        };
        db.Courses.AddRange(courses);
        db.Students.AddRange(
            new Student { Name = "Alex Rivera", Age = 19, Course = "BSIT" },
            new Student { Name = "Jamie Santos", Age = 20, Course = "BSCS" },
            new Student { Name = "Taylor Cruz", Age = 21, Course = "BSIT" },
            new Student { Name = "Morgan Reyes", Age = 19, Course = "BSCpE" },
            new Student { Name = "Casey Garcia", Age = 22, Course = "BSCS" });
        db.SaveChanges();

        var students = db.Students.OrderBy(s => s.Id).ToArray();
        var enrollments = new List<Enrollment>();
        for (var i = 0; i < students.Length; i++)
        {
            enrollments.Add(new Enrollment { StudentId = students[i].Id, CourseId = courses[i % courses.Length].Id });
            enrollments.Add(new Enrollment { StudentId = students[i].Id, CourseId = courses[(i + 1) % courses.Length].Id });
        }
        db.Enrollments.AddRange(enrollments);
        db.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Courses}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
