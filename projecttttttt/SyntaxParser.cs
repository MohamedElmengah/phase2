using System;
using System.Collections.Generic;

namespace MiniLCompiler2
{
    public class SyntaxParser
    {
        private readonly List<TokenUnit> _tokens;
        private int _pos = 0;

        
        private TokenUnit Current =>
            _pos < _tokens.Count ? _tokens[_pos] : new TokenUnit("EOF", "EOF");

        public SyntaxParser(List<TokenUnit> tokens)
        {
            _tokens = tokens;
        }

        
        public void Run()
        {
            ParseStmtList();

            if (Current.Tag != "EOF")
                Fail($"Unexpected '{Current.Lexeme}' after end of program");
        }

       
        private void ParseStmtList()
        {
            ParseStmt();

            while (Current.Tag == "Semicolon")
            {
                Consume("Semicolon");

               
                if (Current.Tag == "EOF"   ||
                    Current.Lexeme == "}"  ||
                    Current.Lexeme == "until")
                    break;

                ParseStmt();
            }
        }

  
        private void ParseStmt()
        {
            if (Current.Tag == "EOF") return;

            switch (Current.Lexeme)
            {
                case "num":
                case "text":
                    ParseDeclaration();
                    break;

                case "check":
                    ParseCheck();
                    break;

                case "repeat":
                    ParseRepeat();
                    break;

                case "{":
                    ParseBlock();
                    break;

                default:
                    if (Current.Tag == "Identifier")
                        ParseAssignment();
                    else
                        Fail($"A statement cannot begin with '{Current.Lexeme}' (type: {Current.Tag})");
                    break;
            }
        }

      
        private void ParseDeclaration()
        {
            Consume("Keyword");     
            ParseAssignment();
        }

     
        private void ParseAssignment()
        {
            if (Current.Tag != "Identifier")
                Fail($"Expected an identifier, but got '{Current.Lexeme}' ({Current.Tag})");

            Consume("Identifier");
            Consume(":=");
            ParseExpr();
        }

        private void ParseCheck()
        {
            Consume("check");
            Consume("(");
            ParseCondition();
            Consume(")");
            ParseBlock();

            if (Current.Lexeme == "otherwise")
            {
                Consume("otherwise");
                ParseBlock();
            }
        }

        
        private void ParseRepeat()
        {
            Consume("repeat");
            ParseBlock();
            Consume("until");
            Consume("(");
            ParseCondition();
            Consume(")");
        }

       
        private void ParseBlock()
        {
            if (Current.Lexeme == "{")
            {
                Consume("{");
                if (Current.Lexeme != "}")
                    ParseStmtList();
                Consume("}");
            }
            else
            {
                ParseStmt();
            }
        }

        private void ParseCondition()
        {
            ParseExpr();

            if (Current.Lexeme == "<"  || Current.Lexeme == ">" ||
                Current.Lexeme == "==" || Current.Lexeme == "!=")
                Consume(Current.Lexeme);
            else
                Fail($"Expected a relational operator (<, >, ==, !=) but got '{Current.Lexeme}'");

            ParseExpr();
        }

     
        private void ParseExpr()
        {
            ParseTerm();

            while (Current.Lexeme == "+" || Current.Lexeme == "-")
            {
                Consume(Current.Lexeme);
                ParseTerm();
            }
        }

       
        private void ParseTerm()
        {
            ParseFactor();

            while (Current.Lexeme == "*" || Current.Lexeme == "/")
            {
                Consume(Current.Lexeme);
                ParseFactor();
            }
        }

      
        private void ParseFactor()
        {
            switch (Current.Tag)
            {
                case "Identifier": Consume("Identifier"); break;
                case "Number":     Consume("Number");     break;
                case "String":     Consume("String");     break;
                case "LParen":
                    Consume("(");
                    ParseExpr();
                    Consume(")");
                    break;
                default:
                    Fail($"Expected a value (identifier, number, or expression) but got '{Current.Lexeme}'");
                    break;
            }
        }

       
        private void Consume(string expected)
        {
            if (Current.Lexeme == expected || Current.Tag == expected)
                _pos++;
            else
                Fail($"Expected '{expected}' but found '{Current.Lexeme}' ({Current.Tag})");
        }

        private static void Fail(string message)
        {
            throw new Exception("Syntax Error: " + message);
        }
    }
}
