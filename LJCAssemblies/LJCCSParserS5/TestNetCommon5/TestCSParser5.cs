// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// TestCSParser5.cs
using LJCNetCommon5;
using CSParser = LJCCSParser5.LJCCSParser;

namespace TestLJCCSParser5
{
  // Provides LJCCSParser test methods.
  internal class TestCSParser5
  {
    #region Properties

    // Gets or sets the TestCommon object.
    private LJCTestCommon TestCommon { get; set; } = null!;

    public VarNames VarNames { get; set; } = null!;
    #endregion

    #region Constructor Methods

    // Initializes an object instance.
    public TestCSParser5()
    {
      TestCommon = new LJCTestCommon("LJCCSParser");
      Run();
    }

    // Runs the tests.
    private void Run()
    {
      SetVarNames();

      // Method Test Methods
      ClassName();
      MethodName();
      PropertyName();
    }
    #endregion

    #region Method Test Methods

    // Attempts to parse a class name.
    private void ClassName()
    {
      var methodName = "ClassName()";

      // Create test declarations.
      var classList = new List<string>
      {
        "public string MethodName() {",
        "public class\r\nClassName\r\n{",
        "public class ClassName\r\n{\r\n#region",
        "public class ClassName\r\n{",
        "public static class ClassName\r\n{",
      };

      // Create test source lines.
      var beginLines = new List<string>()
      {
        " ",
        "  // This is the class summary",
        "  // and more text here.",
        "  /// <include file='Doc/LJCCSParser.xml'",
        "  ///  path='members/SomeClass/*'/>",
      };

      var csParser = new CSParser();
      while (true)
      {
        if (!LJC.HasListItems(classList))
        {
          break;
        }

        // Process test declarations.
        for (int declareIndex = 0; declareIndex < classList.Count
          ; declareIndex++)
        {
          // Add test declaration lines.
          var declaration = classList[declareIndex];
          var lines = new List<string>(beginLines);
          var declareLines = LJCNetString.Split(declaration, "\r\n");
          if (LJC.HasArrayElements(declareLines))
          {
            foreach (string line in declareLines)
            {
              lines.Add(line);
            }
          }
          //sourceLines = lines.ToArray();
          string[] sourceLines = [.. lines];

          // Process source lines.
          for (int lineIndex = 0; lineIndex < sourceLines.Length; lineIndex++)
          {
            var sourceLine = sourceLines[lineIndex];
            if (!csParser.IsDeclaration(sourceLine))
            {
              continue;
            }

            string beginStatement = CSParser.BeginStatement(sourceLines
              , ref lineIndex);
            string? name;
            string? summary;

            // Get the name, syntax and summary with CSParser.
            name = csParser.ClassName(beginStatement, out string syntax);
            summary = CSParser.Summary(sourceLines, lineIndex);
            if (declareIndex != 0)
            {
              //WriteValues("CSParser", name, syntax, summary, null);
            }

            var result = name;
            var compare = "ClassName";

            // Skip known invalid statements
            if (0 == declareIndex
              && (!LJC.HasText(name)))
            {
              compare = "No Result";
            }
            TestCommon.Write($"{methodName}:{declareIndex}-1", result, compare);

            // Get the name and syntax with Roslyn.
            name = CSParser.TreeClassName(beginStatement, out syntax);
            summary = CSParser.Summary(sourceLines, lineIndex);
            if (declareIndex != 0)
            {
              //WriteValues("Roslyn", name, syntax, summary, null);
            }

            result = name;
            compare = "ClassName";

            // Skip known invalid statements
            if (0 == declareIndex
              && (!LJC.HasText(name)))
            {
              compare = "No Result";
            }
            TestCommon.Write($"{methodName}:{declareIndex}-2", result, compare);
          }
        }
        break;
      }
    }

    // Attempts to parse a method name.
    private void MethodName()
    {
      var methodName = "MethodName()";

      // Create test declarations.
      var methodList = new List<string>
      {
        "if (true)\r\n{",
        "public int PropertyName\r\n{",
        "public string? MethodName()\r\n{",
        "public string[] MethodName()\r\n{",
        "public string[]? MethodName()\r\n{",
        "public string MethodName()\r\n{\r\n  var x = null;",
        "public string\r\n MethodName(string name, int index)\r\n{",
        "public static string MethodName()\r\n{",
        "public override sealed string MethodName()\r\n{",
      };

      // Create test source lines.
      var beginLines = new List<string>()
      {
        " ",
        "  // This is the method summary",
        "  // and more text here.",
        "  /// <include file='Doc/LJCCSParser.xml'",
        "  ///  path='members/SomeMethod/*'/>",
      };

      var csParser = new CSParser();
      while (true)
      {
        if (!LJC.HasListItems(methodList))
        {
          break;
        }

        // Process test declarations.
        for (int declareIndex = 0; declareIndex < methodList.Count
          ; declareIndex++)
        {
          // Add test declaration lines.
          var declaration = methodList[declareIndex];
          var lines = new List<string>(beginLines);
          var declareLines = LJCNetString.Split(declaration, "\r\n");
          if (LJC.HasArrayElements(declareLines))
          {
            foreach (string line in declareLines)
            {
              lines.Add(line);
            }
          }
          //sourceLines = lines.ToArray();
          string[] sourceLines = [.. lines];

          // Process source lines.
          for (int lineIndex = 0; lineIndex < sourceLines.Length; lineIndex++)
          {
            var sourceLine = sourceLines[lineIndex];
            if (!csParser.IsDeclaration(sourceLine))
            {
              continue;
            }

            string beginStatement = CSParser.BeginStatement(sourceLines
              , ref lineIndex);
            string? name;
            string? summary;

            // Get the name, syntax, summary and params with CSParser.
            name = csParser.MethodName(beginStatement, out string syntax);
            summary = CSParser.Summary(sourceLines, lineIndex);
            var paramNames = csParser.Params(syntax);
            if (declareIndex != 0
              && declareIndex != 1)
            {
              //WriteValues("CSParser", name, syntax, summary, paramNames);
            }

            var result = name;
            var compare = "MethodName";

            // Skip known invalid statements
            if (0 == declareIndex
              || 1 == declareIndex
              && (!LJC.HasText(name)))
            {
              compare = "No Result";
            }
            TestCommon.Write($"{methodName}:{declareIndex}-1", result, compare);

            // Get the name, syntax, summary and params with Roslyn.
            name = CSParser.TreeMethodName(beginStatement, out syntax);
            summary = CSParser.Summary(sourceLines, lineIndex);
            paramNames = csParser.Params(syntax);
            if (declareIndex != 0
              && declareIndex != 1)
            {
              //WriteValues("Roslyn", name, syntax, summary, paramNames);
            }

            result = name;
            compare = "MethodName";

            // Skip know invalid statements
            if (0 == declareIndex
              || 1 == declareIndex
              && (!LJC.HasText(name)))
            {
              compare = "No Result";
            }
            TestCommon.Write($"{methodName}:{declareIndex}-2", result, compare);
          }
        }
        break;
      }
    }

    // Attempts to parse a property name.
    private void PropertyName()
    {
      var methodName = "PropertyName()";

      var propertyList = new List<string>
      {
        "if (true)\r\n{",
        "public int MethodName()\r\n{",
        "public void\r\nPropertyName\r\n{",
        "public string? PropertyName\r\n{",
        "public string[] PropertyName\r\n{",
        "public string[]? PropertyName\r\n{",
        "public void PropertyName\r\n{",
      };

      // Create test source lines.
      var beginLines = new List<string>()
      {
        " ",
        "  // This is the property summary",
        "  // and more text here.",
        "  /// <include file='Doc/LJCCSParser.xml'",
        "  ///  path='members/SomeProperty/*'/>",
      };

      var csParser = new CSParser();
      while (true)
      {
        if (!LJC.HasListItems(propertyList))
        {
          break;
        }

        // Process test declarations.
        for (int declareIndex = 0; declareIndex < propertyList.Count
          ; declareIndex++)
        {
          // Add test declaration lines.
          var declaration = propertyList[declareIndex];
          var lines = new List<string>(beginLines);
          var declareLines = LJCNetString.Split(declaration, "\r\n");
          if (LJC.HasArrayElements(declareLines))
          {
            foreach (string line in declareLines)
            {
              lines.Add(line);
            }
          }
          //sourceLines = lines.ToArray();
          string[] sourceLines = [.. lines];

          // Process source lines.
          for (int lineIndex = 0; lineIndex < sourceLines.Length; lineIndex++)
          {
            var sourceLine = sourceLines[lineIndex];
            if (!csParser.IsDeclaration(sourceLine))
            {
              continue;
            }

            string beginStatement = CSParser.BeginStatement(sourceLines
              , ref lineIndex);
            string? name;
            string? summary;

            // Get the name, syntax and summary with CSParser.
            name = csParser.PropertyName(beginStatement, out string syntax);
            LJC.HasText(syntax); // Testing
            summary = CSParser.Summary(sourceLines, lineIndex);
            LJC.HasText(summary); // Testing
            if (declareIndex != 0
              && declareIndex != 1)
            {
              //WriteValues("CSParser", name, syntax, summary);
            }

            var result = name;
            var compare = "PropertyName";

            // Skip know invalid statements
            if (0 == declareIndex
              || 1 == declareIndex
              && (!LJC.HasText(name)))
            {
              compare = "No Result";
            }
            TestCommon.Write($"{methodName}:{declareIndex}-1", result, compare);

            // Get the name, syntax and summary with Roslyn.
            name = CSParser.TreePropertyName(beginStatement, out syntax);
            summary = CSParser.Summary(sourceLines, lineIndex);
            if (declareIndex != 0
              && declareIndex != 1)
            {
              //WriteValues("Roslyn", name, syntax, summary);
            }

            result = name;
            compare = "PropertyName";

            // Skip know invalid statements
            if (0 == declareIndex
              || 1 == declareIndex
              && (!LJC.HasText(name)))
            {
              compare = "No Result";
            }
            TestCommon.Write($"{methodName}:{declareIndex}-2", result, compare);
          }
        }
        break;
      }
    }

    // Sets mVarList.
    private void SetVarNames()
    {
      VarNames = new VarNames()
      {
        // TypeName, NameValue, ShortName, ParamText.
        { "LJCCSParser" },
        { "int", "index" },
        { "string", "name" },
        { "string", "text" },
      };
      VarNames.Sort();
    }

    // Writes the parsed values.
    private static void WriteValues(string parserType, string? name, string? syntax
      , string? summary, List<string>? paramNames = null)
    {
      Console.WriteLine(parserType);
      if (LJC.HasText(name))
      {
        Console.WriteLine($"Name: {name}");
      }
      if (LJC.HasText(syntax))
      {
        Console.WriteLine($"Syntax: {syntax}");
      }
      if (LJC.HasText(summary))
      {
        Console.WriteLine($"Summary: {summary}");
      }
      if (LJC.HasListItems(paramNames))
      {
        var names = string.Join(", ", paramNames);
        Console.WriteLine($"Params: {names}");
      }
      Console.WriteLine();
    }
    #endregion
  }

  public class VarNames : List<LJCVarName>
  {
    public LJCVarName? Add(string typeName, string? nameValue = null
      , string? shortName = null, string? paramText = null)
    {
      LJCVarName? retName;

      if (!LJC.HasText(shortName))
      {
        shortName = null;
        if (typeName.StartsWith("LJC"))
        {
          shortName = typeName[3..];
        }
      }
      if (!LJC.HasText(nameValue))
      {
        nameValue = "";
        var remainderIndex = 0;
        if (LJC.HasText(shortName))
        {
          for (int index = 0; index < shortName.Length; index++)
          {
            if (index < shortName.Length - 1)
            {
              if (!char.IsUpper(shortName[index + 1]))
              {
                remainderIndex = index;
                break;
              }
              nameValue += shortName[index].ToString().ToLower();
            }
          }
          nameValue += shortName[remainderIndex..];
        }
      }
      if (!LJC.HasText(paramText))
      {
        paramText = $"The {shortName} value";
      }

      retName = new LJCVarName()
      {
        TypeName = typeName,
        ShortName = shortName,
        NameValue = nameValue,
        ParamText = paramText,
      };

      var searchIndex = BinarySearch(retName);
      if (searchIndex < 0)
      {
        searchIndex = ~searchIndex;
        Insert(searchIndex, retName);
      }
      return retName;
    }
  }


  // Represents variable name usage data.
  /// <include file='Doc/TestCSParser.xml'
  ///  path='members/LJCVarName/*'/>
  public class LJCVarName : IComparable<LJCVarName>
  {
    #region Data Properties

    // The variable name value.
    /// <include file='Doc/TestCSParser.xml'
    ///  path='members/NameValue/*'/>
    public string? NameValue { get; set; }

    // The variable name value.
    /// <include file='Doc/TestCSParser.xml'
    ///  path='members/ParamText/*'/>
    public string? ParamText { get; set; }

    // The variable name value.
    /// <include file='Doc/TestCSParser.xml'
    ///  path='members/ShortName/*'/>
    public string? ShortName { get; set; }

    // The variable name value.
    /// <include file='Doc/TestCSParser.xml'
    ///  path='members/TypeName/*'/>
    public string? TypeName { get; set; }
    #endregion

    #region Data Class Methods

    // The default sort and search method.
    /// <include file='Doc/TestCSParser.xml'
    ///  path='members/CompareTo/*'/>
    public int CompareTo(LJCVarName? other)
    {
      int retValue;

      if (null == other)
      {
        retValue = LJCNetString.CompareGreater;
      }
      else
      {
        retValue = LJC.CompareNull(NameValue, other.NameValue);
        if (LJCNetString.CompareNotNullOrEqual == retValue)
        {
          // Not case sensitive.
          retValue = string.Compare(NameValue, other.NameValue, true);
        }
      }
      return retValue;
    }
    #endregion
  }
}

