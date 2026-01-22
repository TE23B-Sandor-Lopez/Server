WebApplication app = WebApplication.Create(args);

List<Teacher> teachers = [
    new() {Name = "Micke", Subject = "Prg",  Wage = 510000},
    new() {Name = "Martin", Subject = "Dig",  Wage = 48000},
    new() {Name = "Karim", Subject = "AI",  Wage = 75000},
];




app.MapGet("/", Hello);
app.MapGet("/Micke", Micke);
app.MapGet("/Teacher", GimmeTeacher);
app.MapGet("/Teacher/{n}", GimmeOneTeacher);

app.Run();


List<Teacher> GimmeTeacher()
{
     return teachers;
}

IResult GimmeOneTeacher(int n)
{
    if (n < 0 || n >= teachers.Count)
    {
    return Results.NotFound();
    }

    return Results.Ok(teachers[n]);
}


static string Hello()
{
    return "Hello TE23b";
}
static string Micke()
{
    return "Världen bästa lärare";
}