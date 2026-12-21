// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// TestCSParser5.cs
using LJCCodeXMLLib5;
using LJCCSParser5;
using LJCGenCommentXML5;
using LJCNetCommon5;
using CSParser = LJCCSParser5.LJCCSParser;

namespace TestLJCCSParser5
{
  // Provides LJCCSParser test methods.
  internal class TestCSParser
  {
    #region Static Methods

    // Creates the initial XML.
    private static string? CreateXML(LJCSourceValue value)
    {
      string? retXML = null;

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
          foreach (LJCParamValue param in value.Parameters)
          {
            if (LJC.HasText(param.ParamName))
            {
              attribs.Reset("name", param.ParamName);
              hb.Create("param", null, attribs);
            }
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
        retXML = hb.ToString();
      }
      return retXML;
    }

    // Creates the HTML.
    private static string? MethodHTML(string? name, string? syntax, string? summary
      , LJCParamValues? parms = null, string? returns = null)
    {
      string? retHTML = null;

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
          foreach (var parm in parms)
          {
            hb.Create("div", $"{parm.ParamName} - ", attribs);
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

        getText = hb.GetHTMLEnd();
        hb.AddText(getText);
        retHTML = hb.ToString();
        if (LJC.HasListItems(parms))
        {
          LJCNetFile.CreateFolder(@"HTML\");
          var outputName = $@"HTML\{fileName}";
          //outputName = LJCNetFile.IncrementFileIndex(outputName);
          File.WriteAllText(outputName, retHTML);
        }
      }
      return retHTML;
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

    // Creates source lines for a declaration.
    private static string[] SourceLines(string declaration
      , string declarationName)
    {
      var beginLines = new List<string>()
      {
        " ",
        $"  // This is the {declarationName} summary with lots of text to",
        "  // demonstrate text wrapping within an element.",
        "  /// <include file='Doc/LJCCSParser.xml'",
        $"  ///  path='members/Some{declarationName}/*'/>",
      };

      // Create lines to clone combined beginLines and declareLines.
      var lines = new List<string>(beginLines);
      var declareLines = LJCNetString.Split(declaration, "\r\n");
      if (LJC.HasArrayElements(declareLines))
      {
        foreach (string line in declareLines)
        {
          lines.Add(line);
        }
      }
      string[] retLines = [.. lines];
      return retLines;
    }
    #endregion

    #region Properties

    // Gets or sets the TestCommon object.
    private LJCTestCommon TestCommon { get; set; } = null!;

    public LJCParamValues VarNames { get; set; } = null!;
    #endregion

    #region Constructor Methods

    // Initializes an object instance.
    public TestCSParser()
    {
      TestCommon = new LJCTestCommon("LJCCSParser");
      Run();
    }

    // Runs the tests.
    private void Run()
    {
      //var sourceFileSpec = @"..\..\..\TestCSParser5.cs";
      var genCommentXML = new LJCGenCommentXML();
      //var commentXML = genCommentXML.GenXML(sourceFileSpec);
      //LJC.HasText(commentXML);

      // Method Test Methods
      ClassName();
      ClassNameRoslyn();
      FieldName();
      FieldNameRoslyn();
      MethodName();
      MethodNameRoslyn();
      PropertyName();
      PropertyNameRoslyn();
    }
    #endregion

    #region Test Methods

    // Attempts to parse a class name with CSParser.
    private void ClassName()
    {
      var methodName = "ClassName()";

      // Create test declarations.
      var classList = new List<string>
      {
        // Invalid: Method is not Class.
        "public string MethodName() {",
        "public class\r\nClassName\r\n{",
        "public class ClassName\r\n{\r\n#region",
        "public class ClassName\r\n{",
        "public static class ClassName\r\n{",
      };

      // Process test declarations.
      for (int declareIndex = 0; declareIndex < classList.Count
        ; declareIndex++)
      {
        // Add test declaration lines.
        var declaration = classList[declareIndex];
        var sourceLines = SourceLines(declaration, "Class");

        // Process source lines.
        // Similar to live code.
        var csParser = new CSParser();
        for (int lineIndex = 0; lineIndex < sourceLines.Length; lineIndex++)
        {
          var sourceLine = sourceLines[lineIndex];
          if (!CSParser.IsDeclaration(sourceLine))
          {
            continue;
          }
          string beginStatement = CSParser.BeginStatement(sourceLines
            , ref lineIndex);

          // Test Methods
          // Get the name, syntax and summary with CSParser.
          var name = csParser.ClassName(beginStatement, out string syntax);
          var summary = CSParser.Summary(sourceLines, lineIndex);

          var sourceValue = new LJCSourceValue(name, summary, syntax);
          var xml = CreateXML(sourceValue);
          Console.WriteLine(xml);

          var result = name;
          var compare = "ClassName";
          int[] indexes = [0];
          compare = SkipKnownInvalid(compare, indexes, declareIndex
            , ref result);
          TestCommon.Write($"{methodName}: CSParser, {declareIndex}", result, compare);
        }
      }
    }

    // Attempts to parse a class name with Roslyn.
    private void ClassNameRoslyn()
    {
      var methodName = "ClassNameRoslyn()";

      // Create test declarations.
      var classList = new List<string>
      {
        // Invalid: Method is not Class.
        "public string MethodName() {",
        "public class\r\nClassName\r\n{",
        "public class ClassName\r\n{\r\n#region",
        "public class ClassName\r\n{",
        "public static class ClassName\r\n{",
      };

      // Process test declarations.
      for (int declareIndex = 0; declareIndex < classList.Count
        ; declareIndex++)
      {
        // Add test declaration lines.
        var declaration = classList[declareIndex];
        var sourceLines = SourceLines(declaration, "Class");

        // Process source lines.
        // Similar to live code.
        for (int lineIndex = 0; lineIndex < sourceLines.Length; lineIndex++)
        {
          var sourceLine = sourceLines[lineIndex];
          if (!CSParser.IsDeclaration(sourceLine))
          {
            continue;
          }
          string beginStatement = CSParser.BeginStatement(sourceLines
            , ref lineIndex);

          // Test Methods
          // Get the name and syntax with Roslyn.
          var name = CSParser.TreeClassName(beginStatement, out string syntax);
          var summary = CSParser.Summary(sourceLines, lineIndex);

          var sourceValue = new LJCSourceValue(name, summary, syntax);
          var xml = CreateXML(sourceValue);
          Console.WriteLine(xml);

          var result = name;
          var compare = "ClassName";
          int[] indexes = [0];
          compare = SkipKnownInvalid(compare, indexes, declareIndex
            , ref result);
          TestCommon.Write($"{methodName}: Roslyn, {declareIndex}", result, compare);
        }
      }
    }

    // Attempts to parse a field name with CSParser.
    private void FieldName()
    {
      var methodName = "FieldName()";

      // Create test declarations.
      var fieldList = new List<string>
      {
        // Invalid: Method is not Field.
        "public int MethodName()\r\n{",
        // Invalid: Property is not Field.
        "public int\r\nPropertyName\r\n{",
        "public string FieldName =",
        "public string? FieldName",
        "public string[] FieldName",
        "public string[]? FieldName",
      };

      // Process test declarations.
      for (int declareIndex = 0; declareIndex < fieldList.Count
        ; declareIndex++)
      {
        // Add test declaration lines.
        var declaration = fieldList[declareIndex];
        var sourceLines = SourceLines(declaration, "Field");

        // Process source lines.
        // Similar to live code.
        var csParser = new CSParser();
        for (int lineIndex = 0; lineIndex < sourceLines.Length; lineIndex++)
        {
          var sourceLine = sourceLines[lineIndex];
          if (!CSParser.IsDeclaration(sourceLine))
          {
            continue;
          }
          string beginStatement = CSParser.BeginStatement(sourceLines
            , ref lineIndex);

          // Test Methods            
          // Get the name, syntax and summary with CSParser.
          var name = csParser.FieldName(beginStatement, out string syntax);
          var summary = CSParser.Summary(sourceLines, lineIndex);

          var sourceValue = new LJCSourceValue(name, summary, syntax);
          var xml = CreateXML(sourceValue);
          Console.WriteLine(xml);

          var result = name;
          var compare = "FieldName";
          int[] indexes = [0, 1];
          compare = SkipKnownInvalid(compare, indexes, declareIndex
            , ref result);
          TestCommon.Write($"{methodName}:CSParser, {declareIndex}", result, compare);
        }
      }
    }

    // Attempts to parse a field name with Roslyn.
    private void FieldNameRoslyn()
    {
      var methodName = "FieldNameRoslyn()";

      // Create test declarations.
      var fieldList = new List<string>
      {
        // Invalid: Method is not Field.
        "public int MethodName()\r\n{",
        // Invalid: Property is not Field.
        "public int\r\nPropertyName\r\n{",
        "public string FieldName =",
        "public string? FieldName",
        "public string[] FieldName",
        "public string[]? FieldName",
      };

      // Process test declarations.
      for (int declareIndex = 0; declareIndex < fieldList.Count
        ; declareIndex++)
      {
        // Add test declaration lines.
        var declaration = fieldList[declareIndex];
        var sourceLines = SourceLines(declaration, "Field");

        // Process source lines.
        // Similar to live code.
        for (int lineIndex = 0; lineIndex < sourceLines.Length; lineIndex++)
        {
          var sourceLine = sourceLines[lineIndex];
          if (!CSParser.IsDeclaration(sourceLine))
          {
            continue;
          }
          string beginStatement = CSParser.BeginStatement(sourceLines
            , ref lineIndex);

          // Test Methods
          // Get the name, syntax and summary with Roslyn.
          var name = CSParser.TreeFieldName(beginStatement, out string syntax);
          var summary = CSParser.Summary(sourceLines, lineIndex);

          var sourceValue = new LJCSourceValue(name, summary, syntax);
          var xml = CreateXML(sourceValue);
          Console.WriteLine(xml);

          var result = name;
          var compare = "FieldName";
          int[] indexes = [0, 1];
          compare = SkipKnownInvalid(compare, indexes, declareIndex
            , ref result);
          TestCommon.Write($"{methodName}:Roslyn, {declareIndex}", result, compare);
        }
      }
    }

    // Attempts to parse a method name CSParser.
    private void MethodName()
    {
      var methodName = "MethodName()";

      // Create test declarations.
      var methodList = new List<string>
      {
        // Invalid: "if" is not Method.
        "if (true)\r\n{",
        // Invalid: Property is not Method.
        "public int PropertyName\r\n{",
        "public string? MethodName()\r\n{",
        "public string[] MethodName()\r\n{",
        "public string[]? MethodName()\r\n{",
        "public string MethodName()\r\n{\r\n  var x = null;",
        "public string\r\n MethodName(string name, int index)\r\n{",
        "public static string MethodName()\r\n{",
        "public override sealed string MethodName()\r\n{",
      };

      // Process test declarations.
      for (int declareIndex = 0; declareIndex < methodList.Count
        ; declareIndex++)
      {
        // Add test declaration lines.
        var declaration = methodList[declareIndex];
        var sourceLines = SourceLines(declaration, "Method");

        // Process source lines.
        // Similar to live code.
        var csParser = new CSParser();
        for (int lineIndex = 0; lineIndex < sourceLines.Length; lineIndex++)
        {
          var sourceLine = sourceLines[lineIndex];
          if (!CSParser.IsDeclaration(sourceLine))
          {
            continue;
          }
          string beginStatement = CSParser.BeginStatement(sourceLines
            , ref lineIndex);

          // Test Methods            
          // Get the name, syntax, summary and params with CSParser.
          var name = csParser.MethodName(beginStatement, out string syntax);
          var summary = CSParser.Summary(sourceLines, lineIndex);
          var parameters = csParser.Params(syntax);

          MethodHTML(name, syntax, summary, parameters);
          var sourceValue = new LJCSourceValue(name, summary, syntax
            , parameters);
          var xml = CreateXML(sourceValue);
          Console.WriteLine(xml);

          // *** Begin *** Other Testing
          var codeXML = new LJCCodeXMLLib();
          var fileSpec = @"..\..\..\..\LJCCSParser5\LJCCSParser5.cs";
          var xmlFileString = codeXML.CreateXML(fileSpec);
          File.WriteAllText("LJCCSParser.xml", xmlFileString);
          // *** End ***

          var result = name;
          var compare = "MethodName";
          int[] indexes = [0, 1];
          compare = SkipKnownInvalid(compare, indexes, declareIndex
            , ref result);
          TestCommon.Write($"{methodName}: CSParser, {declareIndex}", result, compare);
        }
      }
    }

    // Attempts to parse a method name with Roslyn.
    private void MethodNameRoslyn()
    {
      var methodName = "MethodNameRoslyn()";

      // Create test declarations.
      var methodList = new List<string>
      {
        // Invalid: "if" is not Method.
        "if (true)\r\n{",
        // Invalid: Property is not Method.
        "public int PropertyName\r\n{",
        "public string? MethodName()\r\n{",
        "public string[] MethodName()\r\n{",
        "public string[]? MethodName()\r\n{",
        "public string MethodName()\r\n{\r\n  var x = null;",
        "public string\r\n MethodName(string name, int index)\r\n{",
        "public static string MethodName()\r\n{",
        "public override sealed string MethodName()\r\n{",
      };

      // Process test declarations.
      for (int declareIndex = 0; declareIndex < methodList.Count
        ; declareIndex++)
      {
        // Add test declaration lines.
        var declaration = methodList[declareIndex];
        var sourceLines = SourceLines(declaration, "Method");

        // Process source lines.
        // Similar to live code.
        var csParser = new CSParser();
        for (int lineIndex = 0; lineIndex < sourceLines.Length; lineIndex++)
        {
          var sourceLine = sourceLines[lineIndex];
          if (!CSParser.IsDeclaration(sourceLine))
          {
            continue;
          }
          string beginStatement = CSParser.BeginStatement(sourceLines
            , ref lineIndex);

          // Test Methods            
          // Get the name, syntax, summary and params with Roslyn.
          var name = CSParser.TreeMethodName(beginStatement, out string syntax);
          var summary = CSParser.Summary(sourceLines, lineIndex);
          var parameters = csParser.Params(syntax);

          var sourceValue = new LJCSourceValue(name, summary, syntax
            , parameters);
          var xml = CreateXML(sourceValue);
          Console.WriteLine(xml);

          var result = name;
          var compare = "MethodName";
          int[] indexes = [0, 1];
          compare = SkipKnownInvalid(compare, indexes, declareIndex
            , ref result);
          TestCommon.Write($"{methodName}: Roslyn, {declareIndex}", result, compare);
        }
      }
    }

    // Attempts to parse a property name with CSParser.
    private void PropertyName()
    {
      var methodName = "PropertyName()";

      // Create test declarations.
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

      // Process test declarations.
      for (int declareIndex = 0; declareIndex < propertyList.Count
        ; declareIndex++)
      {
        // Add test declaration lines.
        var declaration = propertyList[declareIndex];
        var sourceLines = SourceLines(declaration, "Property");

        // Process source lines.
        // Similar to live code.
        var csParser = new CSParser();
        for (int lineIndex = 0; lineIndex < sourceLines.Length; lineIndex++)
        {
          var sourceLine = sourceLines[lineIndex];
          if (!CSParser.IsDeclaration(sourceLine))
          {
            continue;
          }
          string beginStatement = CSParser.BeginStatement(sourceLines
            , ref lineIndex);

          // Test Methods
          // Get the name, syntax and summary with CSParser.
          var name = csParser.PropertyName(beginStatement, out string syntax);
          var summary = CSParser.Summary(sourceLines, lineIndex);

          var sourceValue = new LJCSourceValue(name, summary, syntax);
          var xml = CreateXML(sourceValue);
          Console.WriteLine(xml);

          var result = name;
          var compare = "PropertyName";
          int[] indexes = [0, 1];
          compare = SkipKnownInvalid(compare, indexes, declareIndex
            , ref result);
          TestCommon.Write($"{methodName}: CSParser, {declareIndex}", result, compare);

          // Test Methods
          // Get the name, syntax and summary with Roslyn.
          name = CSParser.TreePropertyName(beginStatement, out syntax);
          summary = CSParser.Summary(sourceLines, lineIndex);

          sourceValue = new LJCSourceValue(name, summary, syntax);
          xml = CreateXML(sourceValue);
          Console.WriteLine(xml);

          result = name;
          compare = "PropertyName";
          compare = SkipKnownInvalid(compare, indexes, declareIndex
            , ref result);
          TestCommon.Write($"{methodName}: Roslyn, {declareIndex}", result, compare);
        }
      }
    }

    // Attempts to parse a property name with Roslyn.
    private void PropertyNameRoslyn()
    {
      var methodName = "PropertyName()";

      // Create test declarations.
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

      // Process test declarations.
      for (int declareIndex = 0; declareIndex < propertyList.Count
        ; declareIndex++)
      {
        // Add test declaration lines.
        var declaration = propertyList[declareIndex];
        var sourceLines = SourceLines(declaration, "Property");

        // Process source lines.
        // Similar to live code.
        for (int lineIndex = 0; lineIndex < sourceLines.Length; lineIndex++)
        {
          var sourceLine = sourceLines[lineIndex];
          if (!CSParser.IsDeclaration(sourceLine))
          {
            continue;
          }
          string beginStatement = CSParser.BeginStatement(sourceLines
            , ref lineIndex);

          // Test Methods
          // Get the name, syntax and summary with Roslyn.
          var name = CSParser.TreePropertyName(beginStatement
            , out string syntax);
          var summary = CSParser.Summary(sourceLines, lineIndex);

          var sourceValue = new LJCSourceValue(name, summary, syntax);
          var xml = CreateXML(sourceValue);
          Console.WriteLine(xml);

          var result = name;
          var compare = "PropertyName";
          int[] indexes = [0, 1];
          compare = SkipKnownInvalid(compare, indexes, declareIndex
            , ref result);
          TestCommon.Write($"{methodName}: Roslyn, {declareIndex}", result, compare);
        }
      }
    }
    #endregion
  }
}

