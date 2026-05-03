using FinalCompilerProject;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace CompilerProject
{
    public class LL1Parser
    {
        private List<Token> _tokens;
        private int _pos;

        private Token Current => _tokens[_pos];

        public LL1Parser(List<Token> tokens)
        {
            _tokens = tokens;
            _pos = 0;
        }

        private Token Check(TokenType expected)
        {
            if (Current.Type == expected)
                return _tokens[_pos++];

            throw new Exception($"Syntax Error: expected {expected} but found {Current.Value}");
        }

        public Node ParseProgram()
        {
            Node root = new Node("program");

            root.Add(ParseDeclList());
            root.Add(ParseStmtList());

            Check(TokenType.EOF);
            return root;
        }

        private Node ParseDeclList()
        {
            Node node = new Node("decl_list");

            while (Current.Type == TokenType.VAR)
                node.Add(ParseDecl());

            return node;
        }

        private Node ParseDecl()
        {
            Node node = new Node("decl");

            Check(TokenType.VAR);
            node.Add(new Node("ID", Check(TokenType.ID)));
            Check(TokenType.COLON);
            node.Add(ParseType());
            Check(TokenType.SEMI);

            return node;
        }

        private Node ParseType()
        {
            if (Current.Type == TokenType.INT_TYPE)
                return new Node("type", Check(TokenType.INT_TYPE));

            if (Current.Type == TokenType.REAL_TYPE)
                return new Node("type", Check(TokenType.REAL_TYPE));

            throw new Exception("Unknown type");
        }

        private Node ParseStmtList()
        {
            Node node = new Node("stmt_list");

            while (Current.Type == TokenType.ID ||
                   Current.Type == TokenType.IF ||
                   Current.Type == TokenType.WHILE ||
                   Current.Type == TokenType.FOR ||
                   Current.Type == TokenType.READ ||
                   Current.Type == TokenType.PRINT ||
                   Current.Type == TokenType.BEGIN)
            {
                node.Add(ParseStmt());
            }

            return node;
        }

        private Node ParseStmt()
        {
            Node node = new Node("stmt");

            if (Current.Type == TokenType.ID)
            {
                node.Add(new Node("ID", Check(TokenType.ID)));
                Check(TokenType.ASSIGN);
                node.Add(ParseExpr());
                Check(TokenType.SEMI);
            }

            else if (Current.Type == TokenType.IF)
            {
                Check(TokenType.IF);
                node.Add(ParseCondition());
                Check(TokenType.THEN);
                node.Add(ParseStmt());

                if (Current.Type == TokenType.ELSE)
                {
                    Check(TokenType.ELSE);
                    node.Add(ParseStmt());
                }
            }

            else if (Current.Type == TokenType.WHILE)
            {
                Check(TokenType.WHILE);
                node.Add(ParseCondition());
                Check(TokenType.DO);
                node.Add(ParseStmt());
            }

            else if (Current.Type == TokenType.FOR)
            {
                Check(TokenType.FOR);
                node.Add(new Node("ID", Check(TokenType.ID)));
                Check(TokenType.ASSIGN);
                node.Add(ParseExpr());
                Check(TokenType.TO);
                node.Add(ParseExpr());
                Check(TokenType.DO);
                node.Add(ParseStmt());
            }

            else if (Current.Type == TokenType.READ)
            {
                Check(TokenType.READ);
                Check(TokenType.LPAREN);
                node.Add(new Node("ID", Check(TokenType.ID)));
                Check(TokenType.RPAREN);
                Check(TokenType.SEMI);
            }

            else if (Current.Type == TokenType.PRINT)
            {
                Check(TokenType.PRINT);
                Check(TokenType.LPAREN);
                node.Add(ParseExpr());
                Check(TokenType.RPAREN);
                Check(TokenType.SEMI);
            }

            else if (Current.Type == TokenType.BEGIN)
            {
                Check(TokenType.BEGIN);
                node.Add(ParseStmtList());
                Check(TokenType.END);
            }
            else
            {
                throw new Exception("Invalid statement");
            }

            return node;
        }

        private Node ParseCondition()
        {
            Node node = new Node("condition");

            node.Add(ParseExpr());
            node.Add(ParseRelop());
            node.Add(ParseExpr());

            return node;
        }

        private Node ParseRelop()
        {
            TokenType t = Current.Type;

            if (t == TokenType.EQ || t == TokenType.LT || t == TokenType.GT)
                return new Node("relop", Check(t));

            throw new Exception("Invalid relop");
        }

        private Node ParseExpr()
        {
            Node node = new Node("expr");

            node.Add(ParseTerm());

            while (Current.Type == TokenType.PLUS || Current.Type == TokenType.MINUS)
            {
                node.Add(new Node("op", Check(Current.Type)));
                node.Add(ParseTerm());
            }

            return node;
        }

        private Node ParseTerm()
        {
            Node node = new Node("term");

            node.Add(ParseFactor());

            while (Current.Type == TokenType.STAR || Current.Type == TokenType.SLASH)
            {
                node.Add(new Node("op", Check(Current.Type)));
                node.Add(ParseFactor());
            }

            return node;
        }

        private Node ParseFactor()
        {
            if (Current.Type == TokenType.ID)
                return new Node("ID", Check(TokenType.ID));

            if (Current.Type == TokenType.INTEGER ||
                Current.Type == TokenType.REAL)
                return new Node("NUM", Check(Current.Type));

            if (Current.Type == TokenType.STRING)
                return new Node("STRING", Check(TokenType.STRING));

            if (Current.Type == TokenType.LPAREN)
            {
                Check(TokenType.LPAREN);
                Node node = ParseExpr();
                Check(TokenType.RPAREN);
                return node;
            }

            throw new Exception("Invalid factor");
        }
    }
}
//< program >    ::= < decl_list > < stmt_list > EOF

//< decl_list >  ::= { < decl > }
//< decl >       ::= VAR ID: < type > ;
//< type >       ::= INT | REAL

//< stmt_list >  ::= { < stmt > }

//< stmt >       ::= ID := < expr > ;
//               | IF < condition > THEN<stmt>[ELSE<stmt>]
//               | WHILE < condition > DO<stmt>
//               | FOR ID:= < expr > TO < expr > DO<stmt>
//               | READ(ID);
//               | PRINT( < expr > );
//               | BEGIN < stmt_list > END

//< condition >  ::= < expr > < relop > < expr >
//< relop >      ::= = | < | >

//< expr >       ::= < term > { (+| -) < term > }
//< term >       ::= < factor > { (*|/) < factor > }

//< factor >     ::= ID
//               | INTEGER
//               | REAL
//               | STRING
//               | ( < expr > )