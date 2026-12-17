
using System.Numerics;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/{email}", (string email, string? x, string? y) =>
{
    if (!BigInteger.TryParse(x, NumberStyles.None,
            CultureInfo.InvariantCulture, out BigInteger a) ||
        !BigInteger.TryParse(y, NumberStyles.None,
            CultureInfo.InvariantCulture, out BigInteger b) ||
        a <= 0 || b <= 0)
    {
        return Results.Text("NaN");
    }

    BigInteger gcd = BigInteger.GreatestCommonDivisor(a, b);
    BigInteger lcm = (a / gcd) * b;

    return Results.Text(lcm.ToString(CultureInfo.InvariantCulture));
});

app.Run();
