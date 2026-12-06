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
        "string MethodName() {",
        "class ClassName {",
        "public class ClassName\r\n{",
        "public static class ClassName\r\n{",
        "public class\r\nClassName\r\n{",
        "public class ClassName\r\n{\r\n#region",
      };

      // Create test source lines.
      var beginLines = new List<string>()
      {
        " ",
        "  // This is the summary",
        "  // and more.",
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
          //lines = lines.ToArray();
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

            // Get the syntax and name with CSParser.
            name = csParser.ClassName(beginStatement, out string syntax);
            LJC.HasText(syntax); // Testing
            if (LJC.HasText(name))
            {
              summary = CSParser.Summary(sourceLines, lineIndex);
              LJC.HasText(summary); // Testing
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

            // Get the syntax and name with Roslyn.
            name = CSParser.TreeClassName(beginStatement, out syntax);
            LJC.HasText(syntax); // Testing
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

      var methodList = new List<string>
      {
        // Other Statements
        "if (true)\r\n{",
        "private int PropertyName\r\n{",
        // Methods
        "string? MethodName()\r\n{",
        "string[] MethodName()\r\n{",
        "string[]? MethodName()\r\n{",
        "string MethodName()\r\n{\r\n  var x = null;",
        // One Modifier
        "public string\r\n MethodName(string name, int index)\r\n{",
        "public string MethodName()\r\n{",
        // Two Modifiers
        "public static string MethodName()\r\n{",
        // Three Modifiers
        "public override sealed string MethodName()\r\n{",
      };

      while (true)
      {
        if (!LJC.HasListItems(methodList))
        {
          break;
        }

        for (int index = 0; index < methodList.Count; index++)
        {
          var item = methodList[index];

          // Create the statement beginning.
          var lines = LJCNetString.Split(item, "\r\n");
          var lineIndex = 0;
          var beginStatement = CSParser.BeginStatement(lines, ref lineIndex);

          string? name;

          // Get the syntax and name with CSParser.
          var csParser = new CSParser();
          name = csParser.MethodName(beginStatement, out string syntax);
          var paramNames = csParser.Params(syntax);
          if (LJC.HasListItems(paramNames))
          {
            LJC.HasText(paramNames[0]); // Testing
          }
          var result = name;
          var compare = "MethodName";

          // Skip know invalid statements
          if (0 == index
            || 1 == index
            && (!LJC.HasText(name)))
          {
            compare = "No Result";
          }
          TestCommon.Write($"{methodName}:{index}-1", result, compare);

          // Get the syntax and name with Roslyn.
          name = CSParser.TreeMethodName(beginStatement, out syntax);
          paramNames = csParser.Params(syntax);
          if (LJC.HasListItems(paramNames))
          {
            LJC.HasText(paramNames[0]); // Testing
          }
          result = name;
          compare = "MethodName";

          // Skip know invalid statements
          if (0 == index
            || 1 == index
            && (!LJC.HasText(name)))
          {
            compare = "No Result";
          }
          TestCommon.Write($"{methodName}:{index}-2", result, compare);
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
        // Other Statements
        "if (true)\r\n{",
        "private int MethodName()\r\n{",
        // No Modifier
        "string? PropertyName\r\n{",
        "string[] PropertyName\r\n{",
        "string[]? PropertyName\r\n{",
        // One Modifier
        "public void\r\nPropertyName\r\n{",
        "public void PropertyName\r\n{",
      };

      while (true)
      {
        if (!LJC.HasListItems(propertyList))
        {
          break;
        }

        for (int index = 0; index < propertyList.Count; index++)
        {
          var item = propertyList[index];

          // Create the statement beginning.
          var lines = LJCNetString.Split(item, "\r\n");
          var lineIndex = 0;
          var beginStatement = CSParser.BeginStatement(lines, ref lineIndex);

          var csParser = new CSParser();
          var name = csParser.PropertyName(beginStatement, out string syntax);
          LJC.HasText(syntax); // Testing
          var result = name;
          var compare = "PropertyName";

          // Skip know invalid statements
          if (0 == index
            || 1 == index
            && (!LJC.HasText(name)))
          {
            compare = "No Result";
          }
          TestCommon.Write($"{methodName}{index}-1", result, compare);

          // Get the syntax and name with Roslyn.
          name = CSParser.TreePropertyName(beginStatement, out syntax);
          LJC.HasText(syntax); // Testing
          result = name;
          compare = "PropertyName";

          // Skip know invalid statements
          if (0 == index
            || 1 == index
            && (!LJC.HasText(name)))
          {
            compare = "No Result";
          }
          TestCommon.Write($"{methodName}:{index}-2", result, compare);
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

