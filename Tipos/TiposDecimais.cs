namespace TiposDecimais
{
    using Decimal1 = System.Single;
    using Decimal2 = System.Double;
    using Decimal3 = System.Decimal;

    public static class Alias
    {
        public static Decimal1 Flutuante(float valor) => valor;
        public static Decimal2 PrecisaoDupla(double valor) => valor;
        public static Decimal3 PrecisaoAlta(decimal valor) => valor;
    }
}