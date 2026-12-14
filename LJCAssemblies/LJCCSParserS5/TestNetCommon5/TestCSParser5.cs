// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// TestCSParser5.cs
using LJCCSParser5;
using LJCGenCommentXML5;
using LJCNetCommon5;
using LJCSourceXML5;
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
        $"  // This is the {typeName} summary with lots of text to",
        "  // demonstrate text wrapping within an element.",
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

    // Creates the HTML.
    private static void OutputMethodHTML(string? name, string? syntax, string? summary
      , List<string>? parms = null, string? returns = null)
    {
      if (LJC.HasText(name))
      {
        var attribs = new LJCAttributes();
        //string createText;
        string getText;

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
        attribs.Reset("class", "page");
        hb.Begin("div", attribs);

        // Namespace
        hb.Text("<br />");
        attribs.Reset("id", "Title");
        hb.Create("div", $"Namespace - {name}", attribs);

        // Header
        hb.Text("<br />");
        attribs.Reset("id", "Header");
        hb.Begin("div", attribs);
        attribs.Reset("id", "Title");
        hb.Create("div", $"Method {name}", attribs);
        hb.End("div");

        // Params
        if (LJC.HasListItems(parms))
        {
          hb.Line();
          hb.Text("<br />");
          attribs.Reset("id", "Title");
          hb.Create("div", "Parameters", attribs);
          attribs.Reset("class", "Text");
          foreach (var param in parms)
          {
            hb.Create("div", $"{param} - ", attribs);
          }
        }

        // Returns
        //if (LJC.HasText(returns))
        //{
        hb.Line();
        hb.Text("<br />");
        attribs.Reset("class", "Text");
        hb.Create("div", "Returns", attribs);
        hb.Text("<br />");
        hb.Begin("div", attribs);
        hb.Text($"{returns}");
        hb.End("div");
        //}

        // Syntax
        if (LJC.HasText(syntax))
        {
          hb.Line();
          hb.Text("<br />");
          attribs.Reset("class", "Text");
          hb.Create("div", "Syntax", attribs);

          hb.Text("<br />");
          //<div class="SectionContainer">
          attribs.Reset("class", "SectionContainer");
          hb.Begin("div");
          // <table class="CodeTable">
          attribs.Reset("class", "CodeTable");
          hb.Begin("table", attribs);
          //   <tbody">
          hb.Begin("tbody");

          //     <tr><th class="CodeTable">C#</th></tr>
          hb.AddLine();
          getText = hb.GetBegin("tr");
          hb.AddText(getText);
          getText = hb.GetCreate("th", "C#", attribs, false);
          hb.AddText(getText);
          getText = hb.GetEnd("tr");
          hb.AddText(getText);

          //     <tr class="CodeTable"> 
          hb.Begin("tr", attribs);
          //       <td class="CodeTable"> 
          hb.Begin("td", attribs);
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
          attribs.Reset("class", "Text");
          hb.Begin("div", attribs);
          hb.Text(summary);
          hb.End("div");
        }

        // Copyright
        hb.Text("<br />");
        attribs.Reset("class", "SmallText");
        hb.Begin("div", attribs);
        hb.Text("Copyright &copy Lester J.Clark and Contributors.<br />");
        hb.Text("Licensed under the MIT License.");
        hb.End("div");

        // End page.
        hb.End("div");

        //hb.AddLine(); //?
        getText = hb.GetHTMLEnd();
        hb.AddText(getText);
        if (LJC.HasListItems(parms))
        {
          File.WriteAllText("Test.html", hb.ToString());
        }
      }
    }

    // Use the values to exclude warnings.
    private static void OutputXML(LJCSourceValue value)
    {
      if (LJC.HasText(value.Name))
      {
        Console.WriteLine();
        var hb = new LJCHTMLBuilder2();
        hb.Begin(value.Name);

        if (LJC.HasText(value.Summary))
        {
          hb.Begin("summary");
          var wrapped = hb.GetWrapped(value.Summary);
          hb.Text(wrapped);
          hb.End("summary");
        }

        if (LJC.HasListItems(value.Parameters))
        {
          var attribs = new LJCAttributes();
          foreach (string param in value.Parameters)
          {
            attribs.Reset("name", param);
            hb.Create("param", null, attribs);
          }
        }

        if (LJC.HasText(value.Syntax))
        {
          hb.Begin("syntax");
          hb.Text(value.Syntax);
          hb.End("syntax");
        }

        hb.Create("returns", "");

        hb.End(value.Name);
        Console.WriteLine(hb.ToString());
      }
    }
    #endregion

    #region Properties

    // Gets or sets the TestCommon object.
    private LJCTestCommon TestCommon { get; set; } = null!;

    public LJCVarNames VarNames { get; set; } = null!;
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
            List<string> parameters = [];
            OutputMethodHTML(name, syntax, summary);
            var sourceValue = new LJCSourceValue(name, summary, syntax
              , parameters);
            OutputXML(sourceValue);

            var result = name;
            var compare = "ClassName";
            int[] indexes = [0];
            compare = SkipKnownInvalid(compare, indexes, declareIndex
              , ref result);
            TestCommon.Write($"{methodName}: CSParser, {declareIndex}", result, compare);

            // Get the name and syntax with Roslyn.
            name = CSParser.TreeClassName(beginStatement, out syntax);
            summary = CSParser.Summary(sourceLines, lineIndex);
            sourceValue = new LJCSourceValue(name, summary, syntax
              , parameters);
            OutputXML(sourceValue);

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
            var sourceValue = new LJCSourceValue(name, summary, syntax);
            OutputXML(sourceValue);

            var result = name;
            var compare = "FieldName";
            int[] indexes = [0, 1];
            compare = SkipKnownInvalid(compare, indexes, declareIndex
              , ref result);
            TestCommon.Write($"{methodName}:CSParser, {declareIndex}", result, compare);

            // Get the name, syntax and summary with Roslyn.
            name = CSParser.TreeFieldName(beginStatement, out syntax);
            summary = CSParser.Summary(sourceLines, lineIndex);
            sourceValue = new LJCSourceValue(name, summary, syntax);
            OutputXML(sourceValue);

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
            var parameters = csParser.Params(syntax);
            OutputMethodHTML(name, syntax, summary, parameters);
            var sourceValue = new LJCSourceValue(name, summary, syntax
              , parameters);
            var sourceXML = new LJCSourceXML();
            //OutputXML(sourceValue);
            var fileSpec = @"..\..\..\TestCSParser5.cs";
            var xmlFileString = sourceXML.CreateXML(fileSpec);
            Console.Write(xmlFileString);

            var result = name;
            var compare = "MethodName";
            int[] indexes = [0, 1];
            compare = SkipKnownInvalid(compare, indexes, declareIndex
              , ref result);
            TestCommon.Write($"{methodName}: CSParser, {declareIndex}", result, compare);

            // Get the name, syntax, summary and params with Roslyn.
            name = CSParser.TreeMethodName(beginStatement, out syntax);
            summary = CSParser.Summary(sourceLines, lineIndex);
            parameters = csParser.Params(syntax);
            sourceValue = new LJCSourceValue(name, summary, syntax
              , parameters);
            OutputXML(sourceValue);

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
            var sourceValue = new LJCSourceValue(name, summary, syntax);
            OutputXML(sourceValue);

            var result = name;
            var compare = "PropertyName";
            int[] indexes = [0, 1];
            compare = SkipKnownInvalid(compare, indexes, declareIndex
              , ref result);
            TestCommon.Write($"{methodName}: CSParser, {declareIndex}", result, compare);

            // Get the name, syntax and summary with Roslyn.
            name = CSParser.TreePropertyName(beginStatement, out syntax);
            summary = CSParser.Summary(sourceLines, lineIndex);
            sourceValue = new LJCSourceValue(name, summary, syntax);
            OutputXML(sourceValue);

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
      VarNames = new LJCVarNames()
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

  // Represents a collection of name usage items.
  /// <include file='Doc/TestCSParser.xml'
  ///  path='members/LJCVarNames/*'/>
  public class LJCVarNames : List<LJCVarName>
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

