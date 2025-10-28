namespace TiposBasicos
{
    using UmaLetra = System.Char;
    using Texto = System.String;
    using Bit8 = System.Byte;
    using Logico = System.Boolean;
    using Coisas = System.Object;

    public static class Alias
    {
        public static UmaLetra LetraPadrao => 'A';
        public static Texto Mensagem(string texto) => texto;
        public static Bit8 ValorByte(byte valor) => valor;
        public static Logico Verdadeiro => true;
        public static Coisas Objeto(object o) => o;
    }
}