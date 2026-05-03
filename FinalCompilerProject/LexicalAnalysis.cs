using System;
using System.Collections.Generic;

namespace CompilerProject
{
    public enum TokenType
    {
        ID,
        INTEGER,
        REAL,
        STRING,
        VAR,
        INT_TYPE,
        REAL_TYPE,
        BEGIN,
        END,
        IF,
        THEN,
        ELSE,
        WHILE,
        DO,
        FOR,
        TO,
        READ,
        PRINT,
        ASSIGN,
        COLON,
        EQ,
        LT,
        LE,
        GT,
        GE,
        PLUS,
        MINUS,
        STAR,
        SLASH,
        SEMI,
        COMMA,
        LPAREN,
        RPAREN,
        EOF,
        ERROR
    }

    public class Token
    {
        public TokenType Type { get; set; }
        public string Value { get; set; }
        public int Position { get; set; }

        public override string ToString()
            => $"[{Type} | '{Value}' | pos={Position}]";
    }

   

    public class LexicalAnalysis
    {
        private readonly string _src;
        private int _pos;
        private Dictionary<string, TokenType> keywords = new Dictionary<string, TokenType>
        {
            { "VAR", TokenType.VAR },
            { "INT", TokenType.INT_TYPE },
            { "REAL", TokenType.REAL_TYPE },
            { "BEGIN", TokenType.BEGIN },
            { "END", TokenType.END },
            { "IF", TokenType.IF },
            { "THEN", TokenType.THEN },
            { "ELSE", TokenType.ELSE },
            { "WHILE", TokenType.WHILE },
            { "DO", TokenType.DO },
            { "FOR", TokenType.FOR },
            { "TO", TokenType.TO },
            { "READ", TokenType.READ },
            { "PRINT", TokenType.PRINT }
        };

        public LexicalAnalysis(string source)
        {
            _src = source.TrimEnd() + " ";
            _pos = 0;
        }

        private char Peek() => _pos < _src.Length ? _src[_pos] : '\0';
        private char Next() => _src[_pos++];

        public Token NextToken()
        {
            while (char.IsWhiteSpace(Peek()))
                Next();

            if (_pos >= _src.Length)
                return new Token { Type = TokenType.EOF, Value = "EOF", Position = _pos };

            int start = _pos;
            char c = Next();

            if (char.IsLetter(c))
            {
                while (char.IsLetterOrDigit(Peek()))
                    Next();

                string lex = _src.Substring(start, _pos - start);

                TokenType type;

                if (keywords.TryGetValue(lex, out TokenType kwType))
                {
                    type = kwType;
                }
                else
                {
                    type = TokenType.ID;

                    
                }

                return new Token
                {
                    Type = type,
                    Value = lex,
                    Position = start
                };
            }
            if (char.IsDigit(c))
            {
                bool isReal = false;

                while (char.IsDigit(Peek()))
                    Next();

                if (Peek() == '.')
                {
                    isReal = true;
                    Next();

                    while (char.IsDigit(Peek()))
                        Next();
                }

                string lex = _src.Substring(start, _pos - start);

                return new Token
                {
                    Type = isReal ? TokenType.REAL : TokenType.INTEGER,
                    Value = lex,
                    Position = start
                };
            }

            if (c == '"')
            {
                while (Peek() != '"' && Peek() != '\0')
                    Next();

                Next(); // closing "

                string lex = _src.Substring(start + 1, _pos - start - 2);

                return new Token
                {
                    Type = TokenType.STRING,
                    Value = lex,
                    Position = start
                };
            }

            if (c == ':')
            {
                if (Peek() == '=')
                {
                    Next();
                    return new Token { Type = TokenType.ASSIGN, Value = ":=", Position = start };
                }
                return new Token { Type = TokenType.COLON, Value = ":", Position = start };
            }

            if (c == '=') return new Token { Type = TokenType.EQ, Value = "=", Position = start };
            if (c == '<') return new Token { Type = TokenType.LT, Value = "<", Position = start };
            if (c == '>') return new Token { Type = TokenType.GT, Value = ">", Position = start };

            if (c == '+') return new Token { Type = TokenType.PLUS, Value = "+", Position = start };
            if (c == '-') return new Token { Type = TokenType.MINUS, Value = "-", Position = start };
            if (c == '*') return new Token { Type = TokenType.STAR, Value = "*", Position = start };
            if (c == '/') return new Token { Type = TokenType.SLASH, Value = "/", Position = start };

            if (c == ';') return new Token { Type = TokenType.SEMI, Value = ";", Position = start };
            if (c == ',') return new Token { Type = TokenType.COMMA, Value = ",", Position = start };
            if (c == '(') return new Token { Type = TokenType.LPAREN, Value = "(", Position = start };
            if (c == ')') return new Token { Type = TokenType.RPAREN, Value = ")", Position = start };

            return new Token
            {
                Type = TokenType.ERROR,
                Value = c.ToString(),
                Position = start
            };
        }

        public List<Token> Tokenize()
        {
            var tokens = new List<Token>();
            Token t;

            do
            {
                t = NextToken();
                tokens.Add(t);
            }
            while (t.Type != TokenType.EOF);

            return tokens;
        }

        
    }
}