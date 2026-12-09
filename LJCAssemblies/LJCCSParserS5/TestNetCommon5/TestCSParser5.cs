// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// TestCSParser5.cs
using LJCGenCommentXML5;
using LJCNetCommon5;

using CSParser = LJCCSParser5.LJCCSParser;

namespace TestLJCCSParser5
{
  // Provides LJCCSParser test methods.
  internal class TestCSParser5
  {
    #region Static Methods

    // Creates the begin lines.
    private static List<string> BeginLines(string typeName)
    {
      // Create test source lines.
      var retLines = new List<string>()
      {
        " ",
        $"  // This is the {typeName} summary",
        "  // and more text here.",
        "  /// <include file='Doc/LJCCSParser.xml'",
        $"  ///  path='members/Some{typeName}/*'/>",
      };
      return retLines;
    }

    // Skips output for known invalid declares.
    private static string SkipKnownInvalid(string compare, int[] indexes, int index
      , ref string? result)
    {
      var retCompare = compare;

      if (indexes.Contains(index))
      {
        result = "";
        retCompare = "No Result";
      }
      return retCompare;
    }

    // Creates the source lines.
    private static string[] SourceLines(List<string> beginLines
      , string declaration)
    {
      string[] retLines;

      // Add test declaration lines.
      var lines = new List<string>(beginLines);
      var declareLines = LJCNetString.Split(declaration, "\r\n");
      if (LJC.HasArrayElements(declareLines))
      {
        foreach (string line in declareLines)
        {
          lines.Add(line);
        }
      }
      //retLines = lines.ToArray();
      retLines = [.. lines];
      return retLines;
    }

    private static void OutputMethodHTML(string? name, string? syntax, string? summary
      , List<string>? parms = null, string? returns = null)
    {
      if (LJC.HasText(name))
      {
        var attributes = new LJCAttributes();
        string text;

        var hb = new LJCHTMLBuilder2(0);
        string[] copyright =
        [
          "Copyright (c) Lester J. Clark and Contributors",
          "Licensed under the MIT license.",
        ];
        var fileName = $"{name}.html";
        hb.HTMLBegin(copyright, fileName);
        hb.Create("title", name);
        hb.Link("../../../CSS/CodeDoc.css");
        hb.End("head");
        hb.Begin("body");

        // Begin page.
        Reset(attributes, "class", "page");
        hb.Begin("div", attributes);

        // Namespace
        hb.Text("<br />");
        Reset(attributes, "id", "Title");
        hb.Create("div", $"Namespace - {name}", attributes);

        // Header
        hb.Text("<br />");
        Reset(attributes, "id", "Header");
        hb.Begin("div", attributes);
        Reset(attributes, "id", "Title");
        hb.Create("div", $"Method {name}", attributes);
        hb.End("div");

        // Params
        if (LJC.HasListItems(parms))
        {
          hb.Line();
          hb.Text("<br />");
          Reset(attributes, "id", "Title");
          hb.Create("div", "Parameters", attributes);
          Reset(attributes, "class", "Text");
          foreach (var param in parms)
          {
            hb.Create("div", $"{param} - ", attributes);
          }
        }

        // Returns
        //if (LJC.HasText(returns))
        //{
        hb.Line();
        hb.Text("<br />");
        Reset(attributes, "class", "Text");
        hb.Create("div", "Returns", attributes);
        hb.Text("<br />");
        hb.Begin("div", attributes);
        hb.Text($"{returns}");
        hb.End("div");
        //}

        // Syntax
        if (LJC.HasText(syntax))
        {
          hb.Line();
          hb.Text("<br />");
          Reset(attributes, "class", "Text");
          hb.Create("div", "Syntax", attributes);

          hb.Text("<br />");
          //<div class="SectionContainer">
          Reset(attributes, "class", "SectionContainer");
          hb.Begin("div");
          // <table class="CodeTable">
          Reset(attributes, "class", "CodeTable");
          hb.Begin("table", attributes);
          //   <tbody">
          hb.Begin("tbody");

          //     <tr><th class="CodeTable">C#</th></tr>
          hb.AddLine();
          text = hb.GetBegin("tr");
          hb.AddText(text);
          text = hb.GetCreate("th", "C#", attributes, false);
          hb.AddText(text);
          text = hb.GetEnd("tr", addIndent: false);
          hb.AddText(text);

          //     <tr class="CodeTable"> 
          hb.Begin("tr", attributes);
          //       <td class="CodeTable"> 
          hb.Begin("td", attributes);
          //         Syntax()
          hb.Text(syntax);
          //       </td> 
          hb.End("td");
          //   </tr> 
          hb.End("tr");
          // </tbody> 
          hb.End("tbody");
          hb.End("table");
          hb.End("div");
        }

        // Summary
        if (LJC.HasText(summary))
        {
          hb.Text("<br />");
          Reset(attributes, "class", "Text");
          hb.Begin("div", attributes);
          hb.Text(summary);
          hb.End("div");
        }

        // Copyright
        hb.Text("<br />");
        Reset(attributes, "class", "SmallText");
        hb.Begin("div", attributes);
        hb.Text("Copyright &copy Lester J.Clark and Contributors.<br />");
        hb.Text("Licensed under the MIT License.");
        hb.End("div");

        // End page.
        hb.End("div");

        //hb.AddLine(); //?
        text = hb.GetHTMLEnd();
        hb.AddText(text);
        if (LJC.HasListItems(parms))
        {
          File.WriteAllText("Test.html", hb.ToString());
        }
      }
    }

    private static void Reset(LJCAttributes attributes, string name
      , string value)
    {
      attributes.Clear();
      attributes.Add(name, value);
    }

    // Use the values to exclude warnings.
    private static void OutputXML(string? name, string? syntax, string? summary
      , List<string>? parms = null)
    {
      LJC.HasText(syntax);

      if (LJC.HasText(name))
      {
        Console.WriteLine();
        var tb = new LJCTextBuilder();
        tb.Line($"<{name}>");
        tb.AddIndent();
        tb.Line($"<summary>");
        tb.AddIndent();
        tb.Line($"{summary}");
        tb.AddIndent(-1);
        tb.Line($"</summary>");
        if (LJC.HasListItems(parms))
        {
          foreach (string param in parms)
          {
            tb.Line($"<param name=\"{param}\"></param>");
          }
        }
        tb.Line("<returns></returns>");
        tb.AddIndent(-1);
        tb.Line($"</{name}>");
        Console.WriteLine(tb.ToString());
      }
    }
    #endregion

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

      //var sourceFileSpec = @"..\..\..\TestCSParser5.cs";
      var genCommentXML = new LJCGenCommentXML();
      //var commentXML = genCommentXML.GenXML(sourceFileSpec);
      //LJC.HasText(commentXML);

      // Method Test Methods
      ClassName();
      FieldName();
      MethodName();
      PropertyName();
    }
    #endregion

    #region Test Methods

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

      var csParser = new CSParser();
      var beginLines = BeginLines("Class");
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
          var sourceLines = SourceLines(beginLines, declaration);

          // Process source lines.
          for (int lineIndex = 0; lineIndex < sourceLines.Length; lineIndex++)
          {
            var sourceLine = sourceLines[lineIndex];
            if (!CSParser.IsDeclaration(sourceLine))
            {
              continue;
            }

            // Get the name, syntax and summary with CSParser.
            string beginStatement = CSParser.BeginStatement(sourceLines
              , ref lineIndex);
            string? name = csParser.ClassName(beginStatement, out string syntax);
            string? summary = CSParser.Summary(sourceLines, lineIndex);
            OutputMethodHTML(name, syntax, summary);
            OutputXML(name, syntax, summary);

            var result = name;
            var compare = "ClassName";
            int[] indexes = [0];
            compare = SkipKnownInvalid(compare, indexes, declareIndex
              , ref result);
            TestCommon.Write($"{methodName}: CSParser, {declareIndex}", result, compare);

            // Get the name and syntax with Roslyn.
            name = CSParser.TreeClassName(beginStatement, out syntax);
            summary = CSParser.Summary(sourceLines, lineIndex);
            OutputXML(name, syntax, summary);

            result = name;
            compare = "ClassName";
            compare = SkipKnownInvalid(compare, indexes, declareIndex
              , ref result);
            TestCommon.Write($"{methodName}: Roslyn, {declareIndex}", result, compare);
          }
        }
        break;
      }
    }

    // Attempts to parse a field name.
    private void FieldName()
    {
      var methodName = "FieldName()";

      var fieldList = new List<string>
      {
        "public int MethodName()\r\n{",
        "public int\r\nPropertyName\r\n{",
        "public string FieldName =",
        "public string? FieldName",
        "public string[] FieldName",
        "public string[]? FieldName",
      };

      var csParser = new CSParser();
      var beginLines = BeginLines("Field");
      while (true)
      {
        if (!LJC.HasListItems(fieldList))
        {
          break;
        }

        // Process test declarations.
        for (int declareIndex = 0; declareIndex < fieldList.Count
          ; declareIndex++)
        {
          // Add test declaration lines.
          var declaration = fieldList[declareIndex];
          var sourceLines = SourceLines(beginLines, declaration);

          // Process source lines.
          for (int lineIndex = 0; lineIndex < sourceLines.Length; lineIndex++)
          {
            var sourceLine = sourceLines[lineIndex];
            if (!CSParser.IsDeclaration(sourceLine))
            {
              continue;
            }

            // Get the name, syntax and summary with CSParser.
            string beginStatement = CSParser.BeginStatement(sourceLines
              , ref lineIndex);
            string? name = csParser.FieldName(beginStatement, out string syntax);
            string? summary = CSParser.Summary(sourceLines, lineIndex);
            OutputMethodHTML(name, syntax, summary);
            OutputXML(name, syntax, summary);

            var result = name;
            var compare = "FieldName";
            int[] indexes = [0, 1];
            compare = SkipKnownInvalid(compare, indexes, declareIndex
              , ref result);
            TestCommon.Write($"{methodName}:CSParser, {declareIndex}", result, compare);

            // Get the name, syntax and summary with Roslyn.
            name = CSParser.TreeFieldName(beginStatement, out syntax);
            summary = CSParser.Summary(sourceLines, lineIndex);
            OutputXML(name, syntax, summary);

            result = name;
            compare = "FieldName";
            compare = SkipKnownInvalid(compare, indexes, declareIndex
              , ref result);
            TestCommon.Write($"{methodName}:Roslyn, {declareIndex}", result, compare);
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

      var csParser = new CSParser();
      var beginLines = BeginLines("Method");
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
          var sourceLines = SourceLines(beginLines, declaration);

          // Process source lines.
          for (int lineIndex = 0; lineIndex < sourceLines.Length; lineIndex++)
          {
            var sourceLine = sourceLines[lineIndex];
            if (!CSParser.IsDeclaration(sourceLine))
            {
              continue;
            }

            // Get the name, syntax, summary and params with CSParser.
            string beginStatement = CSParser.BeginStatement(sourceLines
              , ref lineIndex);
            string? name = csParser.MethodName(beginStatement, out string syntax);
            string? summary = CSParser.Summary(sourceLines, lineIndex);
            var paramNames = csParser.Params(syntax);
            OutputMethodHTML(name, syntax, summary, paramNames);
            OutputXML(name, syntax, summary, paramNames);

            var result = name;
            var compare = "MethodName";
            int[] indexes = [0, 1];
            compare = SkipKnownInvalid(compare, indexes, declareIndex
              , ref result);
            TestCommon.Write($"{methodName}: CSParser, {declareIndex}", result, compare);

            // Get the name, syntax, summary and params with Roslyn.
            name = CSParser.TreeMethodName(beginStatement, out syntax);
            summary = CSParser.Summary(sourceLines, lineIndex);
            paramNames = csParser.Params(syntax);
            OutputXML(name, syntax, summary, paramNames);

            result = name;
            compare = "MethodName";
            compare = SkipKnownInvalid(compare, indexes, declareIndex
              , ref result);
            TestCommon.Write($"{methodName}: Roslyn, {declareIndex}", result, compare);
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

      var csParser = new CSParser();
      var beginLines = BeginLines("Property");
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
          var sourceLines = SourceLines(beginLines, declaration);

          // Process source lines.
          for (int lineIndex = 0; lineIndex < sourceLines.Length; lineIndex++)
          {
            var sourceLine = sourceLines[lineIndex];
            if (!CSParser.IsDeclaration(sourceLine))
            {
              continue;
            }

            // Get the name, syntax and summary with CSParser.
            string beginStatement = CSParser.BeginStatement(sourceLines
              , ref lineIndex);
            string? name = csParser.PropertyName(beginStatement, out string syntax);
            string? summary = CSParser.Summary(sourceLines, lineIndex);
            OutputMethodHTML(name, syntax, summary);
            OutputXML(name, syntax, summary);

            var result = name;
            var compare = "PropertyName";
            int[] indexes = [0, 1];
            compare = SkipKnownInvalid(compare, indexes, declareIndex
              , ref result);
            TestCommon.Write($"{methodName}: CSParser, {declareIndex}", result, compare);

            // Get the name, syntax and summary with Roslyn.
            name = CSParser.TreePropertyName(beginStatement, out syntax);
            summary = CSParser.Summary(sourceLines, lineIndex);
            OutputXML(name, syntax, summary);

            result = name;
            compare = "PropertyName";
            compare = SkipKnownInvalid(compare, indexes, declareIndex
              , ref result);
            TestCommon.Write($"{methodName}: Roslyn, {declareIndex}", result, compare);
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
        if (LJCNetString.CompareNotNullFinal == retValue)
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

