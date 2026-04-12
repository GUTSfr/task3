var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/{email}", (string email, string? x, string? y) =>
{
    if (!long.TryParse(x, out long a) || !long.TryParse(y, out long b) || a < 0 || b < 0)
        return Results.Text("NaN");

    long gcd(long m, long n)
    {
        while (n != 0)
        {
            long temp = n;
            n = m % n;
            m = temp;
        }
        return m;
    }

    long lcm = (a == 0 || b == 0) ? 0 : Math.Abs(a * b) / gcd(a, b);

    return Results.Text(lcm.ToString());
});

app.Run();


