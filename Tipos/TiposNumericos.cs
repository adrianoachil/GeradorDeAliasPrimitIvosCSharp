namespace TiposNumericos
{
    using Inteiro1 = System.Int16;
    using Inteiro2 = System.Int32;
    using Inteiro3 = System.Int64;

    public static class Alias
    {
        public static Inteiro1 Curto(short valor) => valor;
        public static Inteiro2 Medio(int valor) => valor;
        public static Inteiro3 Longo(long valor) => valor;
    }
}