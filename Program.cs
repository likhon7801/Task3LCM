
var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/{email}", (string email, string? x, string? y) =>
{
    if (!IsNaturalNumber(x) || !IsNaturalNumber(y))
        return Results.Text("NaN");

    long a = long.Parse(x!);
    long b = long.Parse(y!);

    long gcd = GCD(a, b);
    long lcm = (a / gcd) * b;

    return Results.Text(lcm.ToString());
});

app.Run();

static bool IsNaturalNumber(string? value)
{
    return long.TryParse(value, out long number)
           && number > 0;
}

static long GCD(long a, long b)
{
    while (b != 0)
    {
        long temp = b;
        b = a % b;
        a = temp;
    }

    return a;
}
