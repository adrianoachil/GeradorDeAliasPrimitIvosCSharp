using System;
using System.IO;
using System.Text;

class GeradorAlias
{
    static void Main()
    {
        string baseDir = Path.Combine(Directory.GetCurrentDirectory(), "Tipos");

        // Cria a pasta Tipos se ainda não existir
        Directory.CreateDirectory(baseDir);

        // Conteúdo de TiposBasicos.cs
        string tiposBasicos = """
        namespace TiposBasicos
        {
            using Letra = System.Char;
            using Texto = System.String;
            using Bit8 = System.Byte;
            using Logico = System.Boolean;
            using Coisas = System.Object;

            public static class Alias
            {
                public static Letra LetraPadrao => 'A';
                public static Texto Mensagem(string texto) => texto;
                public static Bit8 ValorByte(byte valor) => valor;
                public static Logico Verdadeiro => true;
                public static Coisas Objeto(object o) => o;
            }
        }
        """;

        // Conteúdo de TiposNumericos.cs
        string tiposNumericos = """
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
        """;

        // Conteúdo de TiposDecimais.cs
        string tiposDecimais = """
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
        """;

        // Cria e grava os arquivos
        File.WriteAllText(Path.Combine(baseDir, "TiposBasicos.cs"), tiposBasicos, Encoding.UTF8);
        File.WriteAllText(Path.Combine(baseDir, "TiposNumericos.cs"), tiposNumericos, Encoding.UTF8);
        File.WriteAllText(Path.Combine(baseDir, "TiposDecimais.cs"), tiposDecimais, Encoding.UTF8);

        Console.WriteLine("✅ Arquivos de alias criados com sucesso na pasta 'Tipos'!");
    }
}

