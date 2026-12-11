namespace ExpressionCalculator.Api.Services;

using ExpressionCalculator.Api.Exceptions;
using ExpressionCalculator.Api.Interfaces;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

/// <summary>
/// Expression evaluator using the Shunting Yard algorithm converted to postfix notation,
/// then evaluated using a single value stack.
/// 
/// Algorithm Overview:
/// 1. Tokenize the input expression into numbers and operators
/// 2. Convert to postfix notation using the Shunting Yard algorithm
/// 3. Evaluate the postfix expression using a stack
/// 
/// This approach naturally handles operator precedence and left-to-right evaluation.
/// </summary>
public class ExpressionEvaluator : IExpressionEvaluator
{
    private const char PlusChar = '+';
    private const char MinusChar = '-';
    private const char MultiplyChar = '*';
    private const char DivideChar = '/';

    /// <summary>
    /// Evaluates a mathematical expression and returns the result.
    /// </summary>
    /// <param name="expression">The mathematical expression to evaluate (e.g., "4+5*2")</param>
    /// <returns>The calculated result as a decimal</returns>
    /// <exception cref="ExpressionEvaluationException">Thrown when the expression is invalid or cannot be evaluated</exception>
    public decimal Evaluate(string expression)
    {
        if (string.IsNullOrWhiteSpace(expression))
        {
            throw new ExpressionEvaluationException("Expression cannot be empty or whitespace.");
        }

        try
        {
            // Tokenize the expression
            var tokens = Tokenize(expression);

            // Convert to postfix notation (Reverse Polish Notation)
            var postfixTokens = ConvertToPostfix(tokens);

            // Evaluate the postfix expression
            var result = EvaluatePostfix(postfixTokens);

            return result;
        }
        catch (ExpressionEvaluationException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new ExpressionEvaluationException($"Failed to evaluate expression: {expression}", ex);
        }
    }

    /// <summary>
    /// Tokenizes the input expression into numbers and operators.
    /// </summary>
    private List<string> Tokenize(string expression)
    {
        var tokens = new List<string>();
        var current = "";

        foreach (var ch in expression)
        {
            if (char.IsWhiteSpace(ch))
            {
                // Skip whitespace
                continue;
            }

            if (char.IsDigit(ch))
            {
                current += ch;
            }
            else if (IsOperator(ch))
            {
                if (!string.IsNullOrEmpty(current))
                {
                    tokens.Add(current);
                    current = "";
                }
                tokens.Add(ch.ToString());
            }
            else
            {
                throw new ExpressionEvaluationException($"Invalid character '{ch}' in expression.");
            }
        }

        if (!string.IsNullOrEmpty(current))
        {
            tokens.Add(current);
        }

        if (tokens.Count == 0)
        {
            throw new ExpressionEvaluationException("Expression contains no operands.");
        }

        ValidateTokenSequence(tokens);

        return tokens;
    }

    /// <summary>
    /// Validates that tokens follow a valid sequence (number, operator, number, ...).
    /// </summary>
    private void ValidateTokenSequence(List<string> tokens)
    {
        bool expectNumber = true;

        foreach (var token in tokens)
        {
            bool isNumber = IsNumber(token);
            bool isOperator = IsOperator(token[0]);

            if (expectNumber && !isNumber)
            {
                throw new ExpressionEvaluationException($"Expected a number but found '{token}'.");
            }

            if (!expectNumber && !isOperator)
            {
                throw new ExpressionEvaluationException($"Expected an operator but found '{token}'.");
            }

            expectNumber = !expectNumber;
        }

        // Should end with a number
        if (expectNumber)
        {
            throw new ExpressionEvaluationException("Expression cannot end with an operator.");
        }
    }

    /// <summary>
    /// Converts infix notation to postfix notation (Reverse Polish Notation) using the Shunting Yard algorithm.
    /// </summary>
    private List<string> ConvertToPostfix(List<string> infixTokens)
    {
        var output = new List<string>();
        var operatorStack = new Stack<char>();

        foreach (var token in infixTokens)
        {
            if (IsNumber(token))
            {
                output.Add(token);
            }
            else if (IsOperator(token[0]))
            {
                var op = token[0];
                while (operatorStack.Count > 0)
                {
                    var topOp = operatorStack.Peek();
                    if (ShouldPopOperator(op, topOp))
                    {
                        output.Add(operatorStack.Pop().ToString());
                    }
                    else
                    {
                        break;
                    }
                }
                operatorStack.Push(op);
            }
        }

        // Pop remaining operators
        while (operatorStack.Count > 0)
        {
            output.Add(operatorStack.Pop().ToString());
        }

        return output;
    }

    /// <summary>
    /// Determines if the current operator should cause the top operator to be popped.
    /// Uses operator precedence and associativity (left-to-right for all operators).
    /// </summary>
    private bool ShouldPopOperator(char current, char top)
    {
        int currentPrecedence = GetPrecedence(current);
        int topPrecedence = GetPrecedence(top);

        // Pop if top has higher precedence, or same precedence (left-associative)
        return topPrecedence >= currentPrecedence;
    }

    /// <summary>
    /// Gets the precedence of an operator (higher number = higher precedence).
    /// </summary>
    private int GetPrecedence(char op)
    {
        return op switch
        {
            PlusChar or MinusChar => 1,
            MultiplyChar or DivideChar => 2,
            _ => 0,
        };
    }

    /// <summary>
    /// Evaluates a postfix expression using a stack.
    /// </summary>
    private decimal EvaluatePostfix(List<string> postfixTokens)
    {
        var stack = new Stack<decimal>();

        foreach (var token in postfixTokens)
        {
            if (IsNumber(token))
            {
                if (!decimal.TryParse(token, NumberStyles.Number, CultureInfo.InvariantCulture, out var number))
                {
                    throw new ExpressionEvaluationException($"Invalid number: {token}");
                }
                stack.Push(number);
            }
            else if (IsOperator(token[0]))
            {
                if (stack.Count < 2)
                {
                    throw new ExpressionEvaluationException("Invalid expression: insufficient operands for operator.");
                }

                var right = stack.Pop();
                var left = stack.Pop();
                var op = token[0];

                decimal result = op switch
                {
                    PlusChar => left + right,
                    MinusChar => left - right,
                    MultiplyChar => left * right,
                    DivideChar => PerformDivision(left, right),
                    _ => throw new ExpressionEvaluationException($"Unknown operator: {op}"),
                };

                stack.Push(result);
            }
        }

        if (stack.Count != 1)
        {
            throw new ExpressionEvaluationException("Invalid expression: malformed postfix notation.");
        }

        return stack.Pop();
    }

    /// <summary>
    /// Performs division with zero-division check.
    /// </summary>
    private decimal PerformDivision(decimal left, decimal right)
    {
        if (right == 0)
        {
            throw new ExpressionEvaluationException("Division by zero is not allowed.");
        }

        return left / right;
    }

    /// <summary>
    /// Checks if a character is an operator.
    /// </summary>
    private bool IsOperator(char ch)
    {
        return ch == PlusChar || ch == MinusChar || ch == MultiplyChar || ch == DivideChar;
    }

    /// <summary>
    /// Checks if a token represents a number.
    /// </summary>
    private bool IsNumber(string token)
    {
        return !string.IsNullOrEmpty(token) && token.All(char.IsDigit);
    }
}
