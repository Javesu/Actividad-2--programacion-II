using Spectre.Console;

decimal monto = AnsiConsole.Ask<decimal>("Monto del préstamo:");
decimal interesAnual = AnsiConsole.Ask<decimal>("Interés anual (%):");
int meses = AnsiConsole.Ask<int>("Plazo en meses:");

decimal tasaMensual = interesAnual / 12 / 100;

decimal cuota = Math.Round(
    monto * tasaMensual /
    (decimal)(1 - 1 / Math.Pow((double)(1 + tasaMensual), meses)),
    2);

decimal saldo = monto;

var tabla = new Table();

tabla.AddColumn("Cuota");
tabla.AddColumn("Pago");
tabla.AddColumn("Interés");
tabla.AddColumn("Capital");
tabla.AddColumn("Saldo");

for (int cuotaNum = 1; cuotaNum <= meses; cuotaNum++)
{
    decimal interes = Math.Round(saldo * tasaMensual, 2);
    decimal capital = Math.Round(cuota - interes, 2);

    saldo -= capital;

    if (saldo < 0)
        saldo = 0;

    tabla.AddRow(
        cuotaNum.ToString(),
        cuota.ToString("N2"),
        interes.ToString("N2"),
        capital.ToString("N2"),
        saldo.ToString("N2")
    );
}

AnsiConsole.Write(tabla);