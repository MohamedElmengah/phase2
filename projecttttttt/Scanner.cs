using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace MiniLCompiler2
{
   
    public static class Scanner
    {
       
        private static readonly string PatKeywords    = @"\b(num|text|check|otherwise|until|repeat|then)\b";
        private static readonly string PatStrLiteral  = @"""[^""]*""";
        private static readonly string PatNumber      = @"\b\d+(\.\d+)?\b";
        private static readonly string PatIdentifier  = @"\b[a-zA-Z][a-zA-Z0-9_]*\b";
        private static readonly string PatOperator    = @":=|==|!=|[+\-*/<>]";
        private static readonly string PatSymbol      = @"[;{}()]";

        private static readonly string MasterPattern =
            $"{PatKeywords}|{PatStrLiteral}|{PatNumber}|{PatOperator}|{PatSymbol}|{PatIdentifier}";

        
        public static List<TokenUnit> Tokenize(string source)
        {
            var result  = new List<TokenUnit>();
            var matches = Regex.Matches(source, MasterPattern);

            foreach (Match m in matches)
            {
                string lex = m.Value;
                string tag = Classify(lex);
                result.Add(new TokenUnit(lex, tag));
            }

            return result;
        }

        private static string Classify(string lex)
        {
            if (Regex.IsMatch(lex, $"^({PatKeywords})$")) return "Keyword";
            if (Regex.IsMatch(lex, $@"^\d+(\.\d+)?$"))   return "Number";
            if (lex.StartsWith("\""))                     return "String";

            switch (lex)
            {
                case ":=": return "Assignment_Op";
                case "==": return "Equal_Op";
                case "!=": return "NotEqual_Op";
                case "+":  return "Plus_Op";
                case "-":  return "Minus_Op";
                case "*":  return "Multiply_Op";
                case "/":  return "Divide_Op";
                case ">":  return "Greater_Op";
                case "<":  return "Less_Op";
                case ";":  return "Semicolon";
                case "(":  return "LParen";
                case ")":  return "RParen";
                case "{":  return "LBrace";
                case "}":  return "RBrace";
            }

            if (Regex.IsMatch(lex, $"^{PatIdentifier}$")) return "Identifier";
            return "Unknown";
        }
    }
}
