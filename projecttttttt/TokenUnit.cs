namespace MiniLCompiler2
{
   
    public class TokenUnit
    {
        public string Lexeme { get; set; }   
        public string Tag    { get; set; }   

        public TokenUnit(string lexeme, string tag)
        {
            Lexeme = lexeme;
            Tag    = tag;
        }

        public override string ToString() => $"[{Tag}: {Lexeme}]";
    }
}
