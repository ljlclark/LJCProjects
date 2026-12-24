// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// LJCCSParser.cs
using LJCNetCommon5;
using LJCTextDataReader5;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System;
using System.Reflection.Metadata;

namespace LJCCSParser5
{
  // Provides methods to parse a source line for class, method, property and
  // field definitions.
  /// <include file='Doc/LJCCSParser5.xml'
  ///  path='members/LJCCSParser/*'/>
  public class LJCCSParser
  {
    #region Static Methods

    // Creates a begin statement.
    /// <include file='Doc/LJCCSParser5.xml'
    ///  path='members/BeginStatement/*'/>
    public static string BeginStatement(string[]? lines, ref int index)
    {
      string retStatement = "";

      if (LJC.HasArrayElements(lines))
      {
        // Process each line until block begin or end of statement.
        for (int lineIndex = index; lineIndex < lines.Length; lineIndex++)
        {
          var line = lines[lineIndex].Trim();
          if (LJC.HasText(retStatement)
            && !line.StartsWith(','))
          {
            retStatement += " ";
          }
          retStatement += line;
          if (line.Contains('{')
            || line.Contains(';'))
          {
            index = lineIndex;
            break;
          }
          index = lineIndex;
        }
      }
      return retStatement;
    }

    // Sets the default find values.
    /// <include file='Doc/LJCCSParser5.xml'
    ///  path='members/CodeParams/*'/>
    public static LJCParams CodeParams(string fileSpec = "_CodeParams5.txt")
    {
      LJCParams retParams = [];
      var dataReader = new LJCTextDataReader();
      dataReader.LJCSetFile(fileSpec);
      while (dataReader.Read())
      {
        var name = dataReader.GetString("Name");
        var typeName = dataReader.GetString("TypeName");
        var text = dataReader.GetString("Text");
        retParams.Add(name, typeName, text);
      }
      retParams.Sort();
      return retParams;
    }

    // Checks if Class, Method or Property declaration.
    /// <include file='Doc/LJCCSParser5.xml'
    ///  path='members/IsDeclare/*'/>
    public static bool IsDeclaration(string line)
    {
      var retValue = false;

      // Get first token without empty entries.
      string[]? tokens = LJCNetString.Split(line, " ");
      bool hasFirstToken = false;
      string firstToken = "";
      if (LJC.HasArrayElements(tokens))
      {
        hasFirstToken = true;
        firstToken = tokens[0];
      }

      while (hasFirstToken)
      {
        //// Must not be a comment or XML comment and is "class".
        //if (!firstToken.StartsWith("//")
        //  && !firstToken.StartsWith('#')
        //  && firstToken.Contains("class "))
        //{
        //  retValue = true;
        //  break;
        //}

        // Or starts with modifier or data type.
        //if (IsModifier(firstToken)
        if ("public" == firstToken)
        //|| IsType(firstToken))
        {
          retValue = true;
        }
        break;
      }
      return retValue;
    }

    // Gets the param names.
    /// <include file='Doc/LJCCSParser5.xml'
    ///  path='members/Params/*'/>
    public static LJCParams Params(string? methodSyntax
      , LJCParams? codeParams = null)
    {
      var retParams = new LJCParams();

      while (true)
      {
        if (!LJC.HasText(methodSyntax))
        {
          break;
        }

        var parser = new LJCParser();
        var argString = parser.DelimitedString(methodSyntax, "(", ")");
        var values = LJCNetString.Split(argString, " ");
        if (!LJC.HasArrayElements(values))
        {
          break;
        }

        for (int index = 0; index < values.Length; index++)
        {
          var typeName = NextTypeName(values, ref index);
          if (!LJC.HasText(typeName))
          {
            break;
          }
          var retParam = new LJCParam
          {
            TypeName = typeName
          };

          if (!HasNextToken(values, index))
          {
            break;
          }
          index++;
          var paramName = values[index];
          paramName = paramName.Replace(",", "");
          retParam.Name = paramName;

          if (LJC.HasListItems(codeParams))
          {
            var foundParam = codeParams.GetUnique(paramName, typeName);
            if (foundParam != null)
            {
              retParam.Text = foundParam.Text;
            }
          }
          retParams.Add(retParam);
        }
        break;
      }
      return retParams;
    }

    // Gets the summary.
    /// <include file='Doc/LJCCSParser5.xml'
    ///  path='members/Summary/*'/>
    public static string Summary(string[]? lines, int index)
    {
      string retSummary = "";

      if (LJC.HasArrayElements(lines))
      {
        var currentIndex = index - 1;

        if (currentIndex > 0)
        {
          // Move back until a comment line.
          for (int backIndex = currentIndex; backIndex >= 0; backIndex--)
          {
            var line = lines[backIndex].Trim();
            if (line.StartsWith("//"))
            {
              currentIndex = backIndex;
              break;
            }
          }

          // Move back until a non-comment line.
          for (int backIndex = currentIndex; backIndex >= 0; backIndex--)
          {
            var line = lines[backIndex].Trim();
            if (!line.StartsWith("//"))
            {
              currentIndex = backIndex;
              break;
            }
          }
        }

        // Build summary.
        currentIndex++;
        for (int nextIndex = currentIndex; nextIndex < lines.Length
          ; nextIndex++)
        {
          var line = lines[nextIndex].Trim();
          if (!line.StartsWith("//")
            || line.StartsWith("///"))
          {
            break;
          }
          if (LJC.HasText(retSummary))
          {
            //retSummary += "&lt;br /&gt;\r\n";
            retSummary += " ";
          }
          //retSummary += line.Substring(2).Trim();
          retSummary += line[2..].Trim();
        }
      }
      return retSummary;
    }

    // Creates a syntax string.
    /// <include file='Doc/LJCCSParser5.xml'
    ///  path='members/Syntax/*'/>
    public static string Syntax(string beginStatement)
    {
      var retSyntax = beginStatement;
      var endIndex = LJCNetString.IndexOf(beginStatement, "{");
      if (-1 == endIndex)
      {
        endIndex = LJCNetString.IndexOf(beginStatement, "=");
      }
      if (endIndex > -1)
      {
        //syntax = beginStatement.Substring(0, endIndex);
        retSyntax = beginStatement[..(endIndex)];
      }
      retSyntax = retSyntax.Trim();
      return retSyntax;
    }

    // Gets the class name and syntax with Roslyn.
    /// <include file='Doc/LJCCSParser5.xml'
    ///  path='members/TreeClassName/*'/>
    public static string? TreeClassName(string beginStatement
      , out string syntax)
    {
      string? retName = null;

      syntax = "";

      // Get the syntax and name with Roslyn.
      var tree = CSharpSyntaxTree.ParseText(beginStatement);
      var root = tree.GetRoot();
      var node = root.DescendantNodes().First();
      if (node != null
        && node.IsKind(SyntaxKind.ClassDeclaration))
      {
        var classNode = (ClassDeclarationSyntax)node;
        syntax = Syntax(classNode.ToString());
        retName = classNode.Identifier.ValueText;
      }
      return retName;
    }

    // Gets the field name and syntax with Roslyn.
    /// <include file='Doc/LJCCSParser5.xml'
    ///  path='members/TreeFieldName/*'/>
    public static string? TreeFieldName(string beginStatement
      , out string syntax)
    {
      string? retName = null;

      syntax = "";

      // Get the syntax and name with Roslyn.
      var node = SyntaxFactory.ParseMemberDeclaration(beginStatement);
      if (node != null
        && node.IsKind(SyntaxKind.FieldDeclaration))
      {
        var fieldNode = (FieldDeclarationSyntax)node;
        syntax = Syntax(fieldNode.ToString());
        var value = fieldNode.Declaration.Variables[0];
        retName = value.Identifier.ValueText;
      }
      return retName;
    }

    // Gets the class name and syntax with Roslyn.
    /// <include file='Doc/LJCCSParser5.xml'
    ///  path='members/TreeMethodName/*'/>
    public static string? TreeMethodName(string beginStatement
      , out string syntax, out bool hasReturn)
    {
      string? retName = null;

      syntax = "";
      hasReturn = false;

      // Get the syntax and name with Roslyn.
      var node = SyntaxFactory.ParseMemberDeclaration(beginStatement);
      if (node != null
        && node.IsKind(SyntaxKind.MethodDeclaration))
      {
        var methodNode = (MethodDeclarationSyntax)node;
        syntax = Syntax(methodNode.ToString());
        if (methodNode.ReturnType is PredefinedTypeSyntax predefinedType
          && !predefinedType.Keyword.IsKind(SyntaxKind.VoidKeyword))
        {
          hasReturn = true;
        }
        retName = methodNode.Identifier.ValueText;
      }
      return retName;
    }

    // Gets the class name and syntax with Roslyn.
    /// <include file='Doc/LJCCSParser5.xml'
    ///  path='members/TreePropertyName/*'/>
    public static string? TreePropertyName(string beginStatement
      , out string syntax)
    {
      string? retName = null;

      syntax = "";

      // Get the syntax and name with Roslyn.
      var node = SyntaxFactory.ParseMemberDeclaration(beginStatement);
      if (node != null
        && node.IsKind(SyntaxKind.PropertyDeclaration))
      {
        var propertyNode = (PropertyDeclarationSyntax)node;
        syntax = Syntax(propertyNode.ToString());
        retName = propertyNode.Identifier.ValueText;
      }
      return retName;
    }

    // Checks if the next token is available.
    private static bool HasNextToken(string[] tokens, int index)
    {
      bool retValue = true;

      // Next value is not available.
      if (index + 1 >= tokens.Length)
      {
        retValue = false;
      }
      return retValue;
    }

    // Gets the next type name.
    private static string? NextTypeName(string[] tokens, ref int index)
    {
      string? retName = null;

      string[] invalid = [",", "ref", "out"];
      while (true)
      {
        if (!LJC.HasArrayElements(tokens))
        {
          break;
        }

        retName = tokens[index];
        while (invalid.Contains(retName))
        {
          if (!HasNextToken(tokens, index))
          {
            break;
          }
          index++;
          retName = tokens[index];
        }
        break;
      }
      return retName;
    }

    // Gets the method name.
    private static string? ScrubMethodName(string token)
    {
      string? retValue = null;

      var index = token.IndexOf('(');
      if (index >= 0)
      {
        var length = token.Length;
        length -= length - index;
        //retValue = token.Substring(0, length);
        retValue = token[..length];
      }
      return retValue;
    }

    // Trims array and nullable characters.
    private static string TrimType(string token)
    {
      string retValue = token;

      if (retValue.EndsWith('?'))
      {
        var length = retValue.Length;
        //retValue = retValue.Substring(0, length - 1);
        retValue = retValue[..(length - 1)];
      }
      var index = token.IndexOf('[');
      if (index > -1)
      {
        var length = token.Length;
        //retValue = retValue.Substring(0, length - (length - index));
        retValue = retValue[..(length - (length - index))];
      }
      return retValue;
    }
    #endregion

    #region Properties

    // Gets or sets the data types.
    /// <include file='Doc/LJCCSParser5.xml'
    ///  path='members/DataType/*'/>
    public string[]? DataTypes { get; set; }

    // Gets or sets the modifier values.
    /// <include file='Doc/LJCCSParser5.xml'
    ///  path='members/AllModifiers/*'/>
    public string[]? Modifiers { get; private set; }
    #endregion

    #region Constructor Methods

    // Initializes an object instance.
    /// <include file='Doc/LJCCSParser5.xml'
    ///  path='members/Constructor/*'/>
    public LJCCSParser()
    {
      SetPropertyValues();
    }
    #endregion

    #region Methods

    // Attempts to parse a class name.
    /// <include file='Doc/LJCCSParser5.xml'
    ///  path='members/ClassName/*'/>
    public string? ClassName(string beginStatement, out string syntax)
    {
      string? retName = null;

      syntax = "";

      string[]? tokens = LJCNetString.Split(beginStatement, " ");
      while (true)
      {
        // Must be a declaration.
        if (!LJC.HasArrayElements(tokens)
          || !IsDeclaration(beginStatement))
        {
          break;
        }

        // Skip modifiers.
        var currentIndex = 0;
        string token = "";
        for (int index = 0; index < tokens.Length; index++)
        {
          token = tokens[index];

          if (IsModifier(token))
          {
            continue;
          }
          currentIndex = index;
          break;
        }

        // Next token must be "class".
        if (token != "class")
        {
          break;
        }

        // Next token must be the class name.
        if (currentIndex < tokens.Length - 1)
        {
          currentIndex++;
          token = tokens[currentIndex];
          syntax = Syntax(beginStatement);
          retName = token;
        }
        break;
      }
      return retName;
    }

    // Attempts to parse a field name.
    /// <include file='Doc/LJCCSParser5.xml'
    ///  path='members/FieldName/*'/>
    public string? FieldName(string beginStatement, out string syntax)
    {
      string? retName = null;

      syntax = "";

      string[]? tokens = LJCNetString.Split(beginStatement, " ");
      while (true)
      {
        // Must be a declaration.
        if (!LJC.HasArrayElements(tokens)
          || !IsDeclaration(beginStatement))
        {
          break;
        }

        // Skip modifiers.
        var currentIndex = 0;
        string token;
        for (int index = 0; index < tokens.Length; index++)
        {
          token = tokens[index];

          if (IsModifier(token))
          {
            continue;
          }
          currentIndex = index;
          break;
        }

        // Assume Next token is a type.
        //if (!IsType(token))
        //{
        //  break;
        //}

        // A constructor has no return type.
        // Must not be a constructor.
        token = tokens[currentIndex];
        if (token.Contains('('))
        {
          break;
        }

        // Next token must be the field name.
        if (currentIndex < tokens.Length - 1)
        {
          currentIndex++;
          token = tokens[currentIndex];

          // Must not be a method.
          if (token.Contains('('))
          {
            break;
          }
          syntax = Syntax(beginStatement);
          retName = token;
        }

        // Next token may be an assignment.
        if (currentIndex < tokens.Length - 1)
        {
          currentIndex++;
          token = tokens[currentIndex];

          // Must not be a property or constructor.
          if (token.Contains('{')
            || token.Contains(':'))
          {
            syntax = "";
            retName = "";
          }
        }
        break;
      }
      return retName;
    }

    // Attempts to parse a method name.
    /// <include file='Doc/LJCCSParser5.xml'
    ///  path='members/MethodName/*'/>
    public string? MethodName(string beginStatement, out string syntax
      , out bool hasReturn)
    {
      string? retName = null;

      syntax = "";
      hasReturn = false;

      string[]? tokens = LJCNetString.Split(beginStatement, " ");
      while (true)
      {
        // Must be a declaration.
        if (!LJC.HasArrayElements(tokens)
          || !IsDeclaration(beginStatement))
        {
          break;
        }

        // Skip modifiers.
        var currentIndex = 0;
        string token;
        for (int index = 0; index < tokens.Length; index++)
        {
          token = tokens[index];

          if (IsModifier(token))
          {
            continue;
          }
          currentIndex = index;
          break;
        }

        // A constructor has no return type.
        var isConstructor = false;
        token = tokens[currentIndex];
        if (token.Contains('('))
        {
          isConstructor = true;
          currentIndex--;
        }

        if (!isConstructor
          && token != "void")
        {
          hasReturn = true;
        }

        // Next token must be the method name.
        if (currentIndex < tokens.Length - 1)
        {
          currentIndex++;
          token = tokens[currentIndex];
          if (token.Contains('('))
          {
            syntax = Syntax(beginStatement);
            var name = ScrubMethodName(token);
            if (isConstructor)
            {
              var parms = Params(syntax);
              name = "Constructor";
              if (LJC.HasListItems(parms))
              {
                name = "ParamConstructor";
                if ("item" == name
                  || "items" == name)
                {
                  name = "CopyConstructor";
                }
              }
            }
            retName = name;
          }
        }
        break;
      }
      return retName;
    }

    // Attempts to parse a property name.
    /// <include file='Doc/LJCCSParser5.xml'
    ///  path='members/PropertyName/*'/>
    public string? PropertyName(string beginStatement, out string syntax)
    {
      string? retName = null;

      syntax = "";

      string[]? tokens = LJCNetString.Split(beginStatement, " ");
      while (true)
      {
        // Must be a declaration.
        if (!LJC.HasArrayElements(tokens)
          || !IsDeclaration(beginStatement))
        {
          break;
        }

        // Skip modifiers.
        var currentIndex = 0;
        string token;
        for (int index = 0; index < tokens.Length; index++)
        {
          token = tokens[index];

          if (IsModifier(token))
          {
            continue;
          }
          currentIndex = index;
          break;
        }

        // Assume Next token is a type.
        //if (!IsType(token))
        //{
        //  break;
        //}

        // Next token must not be a method name.
        if (currentIndex < tokens.Length - 1)
        {
          currentIndex++;
          token = tokens[currentIndex];
          if (token.Contains('('))
          {
            break;
          }
        }

        // Next token contain "{".
        if (currentIndex < tokens.Length - 1)
        {
          currentIndex++;
          token = tokens[currentIndex];
          if (token.Contains('{'))
          {
            syntax = Syntax(beginStatement);
            retName = tokens[currentIndex - 1];
          }
        }
        break;
      }
      return retName;
    }

    // Checks if the token is any Modifier.
    private bool IsModifier(string token)
    {
      var retValue = false;

      if (LJC.HasArrayElements(Modifiers))
      {
        int index = Array.BinarySearch(Modifiers, token);
        if (index > -1)
        {
          retValue = true;
        }
      }
      return retValue;
    }

    // Checks if the token is a data type.
    private bool IsType(string token)
    {
      var retValue = false;

      if (LJC.HasArrayElements(DataTypes))
      {
        token = TrimType(token);
        int index = Array.BinarySearch(DataTypes, token);
        if (index > -1)
        {
          retValue = true;
        }
      }
      return retValue;
    }

    // Sets the modifier and type properties.
    private void SetPropertyValues()
    {
      DataTypes =
      [
        "bool",
        "Boolean",
        "byte",
        "Byte",
        "char",
        "Char",
        "DateTime",
        "decimal",
        "Decimal",
        "double",
        "Double",
        "enum",
        "float",
        "int",
        "Int32",
        "Int64",
        "Int16",
        "long",
        "sbyte",
        "SByte",
        "short",
        "Single",
        "string",
        "String",
        "struct",
        "uint",
        "UInt16",
        "UInt32",
        "UInt64",
        "ulong",
        "ushort",
        "void",
      ];
      Array.Sort(DataTypes);

      Modifiers =
      [
        "abstract",
        "internal",
        "override",
        "private",
        "protected",
        "public",
        "sealed",
        "static",
        "virtual",
      ];
      Array.Sort(Modifiers);
    }
    #endregion
  }
}
