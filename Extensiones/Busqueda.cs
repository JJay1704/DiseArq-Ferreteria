public static class Busqueda
{

    public const int MaxLongitud = 100;

    public static string Limpiar(
        string? valor,
        int maximo = MaxLongitud)
    {
        if (maximo <= 0)
        {
            maximo = MaxLongitud;
        }

        string limpio = (valor ?? string.Empty).Trim();

        return limpio.Length <= maximo
            ? limpio
            : limpio[..maximo];
    }
}
