public sealed class ColeccionGenerica<T> where T : class
{
    private readonly IReadOnlyList<T> _elementos;

    public ColeccionGenerica(IEnumerable<T> elementos)
    {
        _elementos = elementos.ToList();
    }

    public IEnumerable<T> FiltrarPor<TValor>(
        Func<T, TValor> selector,
        TValor valor,
        IEqualityComparer<TValor>? comparador = null)
    {
        comparador ??= EqualityComparer<TValor>.Default;
        return _elementos.Where(elemento => comparador.Equals(selector(elemento), valor));
    }
}
