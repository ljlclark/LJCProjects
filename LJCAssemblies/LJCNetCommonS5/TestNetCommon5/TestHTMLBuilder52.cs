// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// TestHTMLBuilder52.cs
using LJCNetCommon5;
using Builder2 = LJCNetCommon5.LJCHTMLBuilder2;

namespace TestNetCommon5
{
  // Provides LJCHTMLBuilder test methods.
  internal class TestHTMLBuilder2
  {
    #region Properties

    // Gets or sets the TestCommon object.
    private LJCTestCommon TestCommon { get; set; } = null!;
    #endregion

    #region Constructor Methods

    // Initializes an object instance.
    public TestHTMLBuilder2(bool showNotImplemented)
    {
      TestCommon = new LJCTestCommon("TestHTMLBuilder")
      {
        ShowNotImplemented = showNotImplemented,
      };
      Run();
    }

    // Runs the test methods.
    private void Run()
    {
      // Static Methods Test Methods
      Attribs();
      StartAttribs();
      StartXMLAttribs();
      TableAttribs();

      // Data Class Test Methods
      ToStringMethod();

      // Methods Test Methods
      AddIndent();
      ApplyChildIndent();
      EndsWithNewLine();
      HasText();
      IndentLength();
      StartWithNewLine();

      // Text Methods Test Methods
      AddLine();
      AddText();
      Line();
      Text();

      // Get Text Methods Test Methods
      GetAttribs();
      GetIndented();
      GetIndentString();
      GetLine();
      GetText();
      GetWrapped();

      // Element Methods Test Methods
      Begin();
      Create();
      End();

      // Get Element Methods Test Methods
      GetBegin();
      GetBeginSelector();
      GetCreate();
      GetEnd();

      // Create Element Methods Test Methods
      Link();
      Meta();
      Metas();
      Script();
      GetLink();
      GetMeta();
      GetMetas();
      GetScript();

      // HTML Methods Test Methods
      HTMLBegin();
      GetHTMLBegin();
      GetHTMLEnd();
      GetHTMLHead();
    }
    #endregion

    #region Static Methods Test Methods

    // Gets common element attributes.
    private void Attribs()
    {
      var methodName = "Attribs()";

      var hb = new Builder2(0);
      var attribs = Builder2.StartAttribs();
      hb.Begin("html", attribs);
      hb.AddIndent(-1);
      hb.Begin("body");

      // Test Method
      attribs = Builder2.Attribs("className", "idName");

      hb.Begin("div", attribs);
      var result = hb.ToString();
      var hb2 = new Builder2(0);
      hb2.Text("<html lang=\"en\">");
      hb2.Text("<body>");
      hb2.Text("  <div id=\"idName\" class=\"className\">");
      var compare = hb2.ToString();
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Creates the HTML element attributes.
    private void StartAttribs()
    {
      var methodName = "StartAttribs()";

      // Test Method
      var attribs = Builder2.StartAttribs();

      var result = attribs[0].Name;
      var compare = "lang";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Creates the XML start attributes.
    private void StartXMLAttribs()
    {
      var methodName = "StartXMLAttribs()";

      // Test Method
      var attribs = Builder2.StartXMLAttribs();

      var result = attribs[0].Name;
      var compare = "xmlns:xsd";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets common table attributes.
    private void TableAttribs()
    {
      var methodName = "TableAttribs()";

      // Test Method
      var attribs = Builder2.TableAttribs();

      var result = attribs[0].Name;
      var compare = "border";
      TestCommon.Show($"{methodName}", result, compare);
    }
    #endregion

    #region Data Class Test Methods

    // Retrieves the object text.
    private void ToStringMethod()
    {
      var methodName = "ToStringMethod()";

      var hb = new Builder2(0);
      var attribs = Builder2.StartAttribs();
      hb.Begin("html", attribs);

      // Test Method
      var result = hb.ToString();

      var compare = "<html lang=\"en\">";
      TestCommon.Show($"{methodName}-1", result, compare);
    }
    #endregion

    #region Methods Test Methods

    // Changes the IndentCount by the provided value.
    private void AddIndent()
    {
      var methodName = "AddIndent()";

      var hb = new Builder2(0);
      var attribs = Builder2.StartAttribs();
      hb.Begin("html", attribs);

      // Test Method
      // Prevent body from being indented.
      hb.AddIndent(-1);

      hb.Begin("body");
      hb.Begin("p");
      hb.Text("This is some paragraph text.");
      hb.AddIndent();
      hb.Text("A line of indented text.");
      hb.AddIndent(-1);
      hb.Text("Some regular text.");
      hb.End("p");
      hb.End("body");
      hb.End("html");
      var result = hb.ToString();

      var hb2 = new Builder2(0);
      hb2.Text("<html lang=\"en\">");
      hb2.Text("<body>");
      hb2.Text("  <p>");
      hb2.Text("    This is some paragraph text.");
      hb2.Text("      A line of indented text.");
      hb2.Text("    Some regular text.");
      hb2.Text("  </p>");
      hb2.Text("</body>");
      hb2.Text("</html>");
      var compare = hb2.ToString();
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Applies the new (child) indents.
    private void ApplyChildIndent()
    {
      var methodName = "ApplyChildIndent()";

      var hb = new Builder2(0);
      var attribs = Builder2.StartAttribs();

      // Do not automatically apply the child indent.
      var applyChildIndent = false;
      var createText = hb.Begin("html", attribs, applyChildIndent);

      // Add text before the child indent is applied.
      hb.Text("<!-- Text -->");

      // Test Method
      hb.ApplyChildIndent(createText);

      // Now the indent is applied.
      hb.Begin("head");

      var result = hb.ToString();
      var hb2 = new Builder2(0);
      hb2.Text("<html lang=\"en\">");
      hb2.Text("<!-- Text -->");
      hb2.Text("  <head>");
      var compare = hb2.ToString();
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Indicates if the builder text ends with a newline.
    private void EndsWithNewLine()
    {
      var methodName = "EndsWithNewLine()";

      var hb = new Builder2(0);
      var attribs = Builder2.StartAttribs();
      hb.Begin("html", attribs);
      hb.Line("body");

      // Test Method
      var value = hb.EndsWithNewLine();

      var result = value.ToString();
      var compare = "True";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Indicates if the builder has text.
    private void HasText()
    {
      var methodName = "HasText()";

      var hb = new Builder2(0);

      // Test Method
      var value = hb.HasText();

      var result = value.ToString();
      var compare = "False";
      TestCommon.Show($"{methodName}-1", result, compare);

      var attribs = Builder2.StartAttribs();
      hb.Begin("html", attribs);
      value = hb.HasText();
      result = value.ToString();
      compare = "True";
      TestCommon.Show($"{methodName}-2", result, compare);
    }

    // Gets the current indent length.
    private void IndentLength()
    {
      var methodName = "IndentLength()";

      var hb = new Builder2(0);

      // Test Method
      var value = hb.IndentLength();

      var result = value.ToString();
      var compare = "0";
      TestCommon.Show($"{methodName}-1", result, compare);

      var attribs = Builder2.StartAttribs();
      hb.Begin("html", attribs);
      value = hb.IndentLength();
      result = value.ToString();
      compare = "2";
      TestCommon.Show($"{methodName}-2", result, compare);
    }

    // Gets the current indent length.
    private void StartWithNewLine()
    {
      var methodName = "StartWithNewLine()";

      var hb = new Builder2(0);
      var attribs = Builder2.StartAttribs();
      hb.Begin("html", attribs);

      // Test Method
      var value = hb.StartWithNewLine(true);

      var result = value.ToString();
      var compare = "True";
      TestCommon.Show($"{methodName}-1", result, compare);

      hb.Line("A text line.");
      value = hb.StartWithNewLine(true);
      result = value.ToString();
      compare = "False";
      TestCommon.Show($"{methodName}-2", result, compare);
    }
    #endregion

    #region Text Methods Test Methods

    // Adds a text line without modification.
    private void AddLine()
    {
      var methodName = "AddLine()";

      var hb = new Builder2(0);

      // Test Method
      hb.AddLine("<!-- FileName.html -->");

      var attribs = Builder2.StartAttribs();
      hb.Begin("html", attribs);
      var result = hb.ToString();
      var hb2 = new Builder2(0);
      hb2.Text("<!-- FileName.html -->");
      hb2.Text("<html lang=\"en\">");
      var compare = hb2.ToString();
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Adds text without modification.
    private void AddText()
    {
      var methodName = "AddText()";

      var hb = new Builder2(0);

      // Test Method
      hb.AddText("<!--");
      hb.AddText(" FileName.html");
      hb.AddText(" -->");
      hb.AddLine();

      var attribs = Builder2.StartAttribs();
      hb.Begin("html", attribs);
      var result = hb.ToString();
      var hb2 = new Builder2(0);
      hb2.Text("<!-- FileName.html -->");
      hb2.Text("<html lang=\"en\">");
      var compare = hb2.ToString();
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Adds a potentially modified text line to the builder.
    private void Line()
    {
      var methodName = "Line()";

      var hb = new Builder2(0);
      var attribs = Builder2.StartAttribs();
      hb.Begin("html", attribs);

      // Test Method
      hb.Line("<!-- FileName.html -->");

      var result = hb.ToString();
      var hb2 = new Builder2(0);
      hb2.Text("<html lang=\"en\">");
      hb2.Line("  <!-- FileName.html -->");
      var compare = hb2.ToString();
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Adds potentially modified text to the builder.
    private void Text()
    {
      var methodName = "Text()";

      var hb = new Builder2(0);
      var attribs = Builder2.StartAttribs();
      hb.Begin("html", attribs);

      // Test Method
      hb.Text("<!-- FileName.html -->");

      var result = hb.ToString();
      var hb2 = new Builder2(0);
      hb2.Text("<html lang=\"en\">");
      hb2.Text("  <!-- FileName.html -->");
      var compare = hb2.ToString();
      TestCommon.Show($"{methodName}", result, compare);
    }
    #endregion

    #region Get Text Methods Test Methods

    // Gets the attributes text.
    private void GetAttribs()
    {
      var methodName = "GetAttribs()";

      var hb = new Builder2(0);
      var attribs = Builder2.StartAttribs();
      attribs.Add("another", "value");
      hb.Begin("html", attribs);
      attribs = Builder2.Attribs("className", "idName");

      // Test Method
      var text = hb.GetAttribs(attribs);

      var result = text;
      var compare = " id=\"idName\" class=\"className\"";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets a new potentially indented line.
    private void GetIndented()
    {
      var methodName = "GetIndented()";

      var hb = new Builder2(0);
      var attribs = Builder2.StartAttribs();
      hb.Begin("html", attribs);

      // Test Method
      var text = hb.GetIndented("<!-- FileName.html -->");
      hb.Text(text, false);

      var result = hb.ToString();
      var hb2 = new Builder2(0);
      hb2.Text("<html lang=\"en\">");
      hb2.Text("  <!-- FileName.html -->");
      var compare = hb2.ToString();
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Returns the current indent string.
    private void GetIndentString()
    {
      var methodName = "GetIndentString()";

      var hb = new Builder2(0);
      var attribs = Builder2.StartAttribs();
      hb.Begin("html", attribs);

      // Test Method
      var indent = hb.GetIndentString();
      var text = $"\r\n{indent}<!-- FileName.html -->";
      hb.AddText(text);

      var result = hb.ToString();
      var hb2 = new Builder2(0);
      hb2.Text("<html lang=\"en\">");
      hb2.Text("  <!-- FileName.html -->");
      var compare = hb2.ToString();
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets a modified text line.
    private void GetLine()
    {
      var methodName = "GetLine()";

      var hb = new Builder2(0);
      var attribs = Builder2.StartAttribs();
      hb.Begin("html", attribs);

      // Test Method
      var text = hb.GetLine("<!-- FileName.html -->");
      hb.Text(text, false);

      var result = hb.ToString();
      var hb2 = new Builder2(0);
      hb2.Text("<html lang=\"en\">");
      hb2.Line("  <!-- FileName.html -->");
      var compare = hb2.ToString();
      TestCommon.Show($"{methodName}", result, compare);

    }

    // Gets potentially indented and wrapped text.
    private void GetText()
    {
      var methodName = "GetText()";

      var hb = new Builder2(0);
      var attribs = Builder2.StartAttribs();
      hb.Begin("html", attribs);

      // Test Method
      var text = hb.GetText("<!-- FileName.html -->");
      hb.Text(text, false);

      var result = hb.ToString();
      var hb2 = new Builder2(0);
      hb2.Text("<html lang=\"en\">");
      hb2.Text("  <!-- FileName.html -->");
      var compare = hb2.ToString();
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Appends added text and new wrapped line if combined line > LineLimit.
    private void GetWrapped()
    {
      var methodName = "GetWrapped()";

      var hb = new Builder2();

      var text = "Now is the time for all good men to come to the aid of their";
      text += " country. Now is the time for all good men to come to the aid of";
      text += " their country. Now is the time for all good men to come to the";
      text += " aid of their country.";

      // Test Method
      var result = hb.GetWrapped(text);

      var hb2 = new Builder2(0);
      hb2.Text("Now is the time for all good men to come to the aid of their");
      hb2.AddText(" country. Now is the");
      hb2.Text("time for all good men to come to the aid of their country.");
      hb2.AddText(" Now is the time for");
      hb2.Text("all good men to come to the aid of their country.");
      var compare = hb2.ToString();
      TestCommon.Show($"{methodName}-1", result, compare);

      hb = new Builder2();
      hb.AddIndent(2);
      result = hb.GetWrapped(text);
      hb2 = new Builder2(0);
      hb2.AddText("    Now is the time for all good men to come to the aid of");
      hb2.AddLine(" their country. Now is");
      hb2.AddText("    the time for all good men to come to the aid of their");
      hb2.AddLine(" country. Now is the");
      hb2.AddText("    time for all good men to come to the aid of their country.");
      compare = hb2.ToString();
      TestCommon.Show($"{methodName}-2", result, compare);

      hb = new Builder2();
      hb.Begin("body");
      hb.Begin("p");
      var value = hb.GetWrapped(text);
      hb.Text(value, false);
      hb.End("p");
      hb.End("body");
      result = hb.ToString();
      hb2 = new Builder2(0);
      hb2.AddLine("<body>");
      hb2.AddLine("  <p>");
      hb2.AddText("    Now is the time for all good men to come to the aid of");
      hb2.AddLine(" their country. Now is");
      hb2.AddText("    the time for all good men to come to the aid of their");
      hb2.AddLine(" country. Now is the");
      hb2.AddLine("    time for all good men to come to the aid of their country.");
      hb2.AddLine("  </p>");
      hb2.AddText("</body>");
      compare = hb2.ToString();
      TestCommon.Show($"{methodName}-3", result, compare);
    }
    #endregion

    #region Element Methods Test Methods

    // Appends the element begin tag.
    private void Begin()
    {
      var methodName = "Begin()";

      var hb = new Builder2(0);
      var attribs = Builder2.StartAttribs();

      // Test Method
      hb.Begin("html", attribs);

      var result = hb.ToString();
      var hb2 = new Builder2(0);
      hb2.Text("<html lang=\"en\">");
      var compare = hb2.ToString();
      TestCommon.Show($"{methodName}-1", result, compare);

      // Do not use incremented indent for "head".
      hb.AddIndent(-1);
      hb.Begin("head");
      result = hb.ToString();
      hb2.Text("<head>");
      compare = hb2.ToString();
      TestCommon.Show($"{methodName}-2", result, compare);

      hb.Meta("title", "The Title");
      hb.End("head");
      result = hb.ToString();
      hb2.Text("  <meta name=\"title\" content=\"The Title\" />");
      hb2.Text("</head>");
      compare = hb2.ToString();
      TestCommon.Show($"{methodName}-3", result, compare);

      // Do not use incremented indent for "body".
      hb.AddIndent(-1);
      hb.Begin("body");
      attribs.Reset("class", "page");
      hb.Begin("div", attribs);
      hb.End("div");
      hb.End("body");
      hb.End("html");
      result = hb.ToString();
      hb2.Text("<body>");
      hb2.Text("  <div class=\"page\">");
      hb2.Text("  </div>");
      hb2.Text("</body>");
      hb2.Text("</html>");
      compare = hb2.ToString();
      TestCommon.Show($"{methodName}-4", result, compare);
    }

    // Appends an element.
    private void Create()
    {
      var methodName = "Create()";

      var hb = new Builder2(0);
      var attribs = Builder2.StartAttribs();
      hb.Begin("html", attribs);

      // Do not use incremented indent for "body".
      hb.AddIndent(-1);
      hb.Begin("body");

      // Test Method
      hb.Create("div", "Some Text");

      hb.End("body");
      hb.End("html");
      var result = hb.ToString();
      var hb2 = new Builder2(0);
      hb2.Text("<html lang=\"en\">");
      hb2.Text("<body>");
      hb2.Text("  <div>Some Text</div>");
      hb2.Text("</body>");
      hb2.Text("</html>");
      var compare = hb2.ToString();
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Appends the element end tag.
    private void End()
    {
      var methodName = "End()";

      var hb = new Builder2(0);
      var attribs = Builder2.StartAttribs();
      hb.Begin("html", attribs);

      // Do not use incremented indent for "body".
      hb.AddIndent(-1);
      hb.Begin("body");

      // Test Method
      hb.Create("div", "Some Text");

      hb.End("body");
      hb.End("html");
      var result = hb.ToString();
      var hb2 = new Builder2(0);
      hb2.Text("<html lang=\"en\">");
      hb2.Text("<body>");
      hb2.Text("  <div>Some Text</div>");
      hb2.Text("</body>");
      hb2.Text("</html>");
      var compare = hb2.ToString();
      TestCommon.Show($"{methodName}", result, compare);
    }
    #endregion

    #region Get Element Methods Test Methods

    // Gets the element begin tag.
    private void GetBegin()
    {
      var methodName = "GetBegin()";

      var hb = new Builder2(0);
      var attribs = Builder2.StartAttribs();

      // Test Method
      var text = hb.GetBegin("html", attribs);
      hb.Text(text, false);

      var result = hb.ToString();
      var compare = "<html lang=\"en\">";
      TestCommon.Show($"{methodName}-1", result, compare);

      // Do not use incremented indent for "head".
      hb.AddIndent(-1);
      text = hb.GetBegin("head");
      hb.Text(text, false);
      result = hb.ToString();
      var hb2 = new Builder2(0);
      hb2.Text("<html lang=\"en\">");
      hb2.Text("<head>");
      compare = hb2.ToString();
      TestCommon.Show($"{methodName}-2", result, compare);
    }

    // Gets beginning of style selector.
    private void GetBeginSelector()
    {
      var methodName = "GetBeginSelector()";

      var hb = new Builder2(0);

      // Test Method
      var text = hb.GetBeginSelector(".className");

      hb.Text(text, false);
      var result = hb.ToString();
      var compare = ".className {";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets the element text.
    private void GetCreate()
    {
      var methodName = "GetCreate()";

      var hb = new Builder2(0);
      var attribs = Builder2.StartAttribs();
      hb.Begin("html", attribs);

      // Do not use incremented indent for "body".
      hb.AddIndent(-1);
      hb.Begin("body");

      // Test Method
      var text = hb.GetCreate("div", "Some Text");
      hb.Text(text, false);

      hb.End("body");
      hb.End("html");
      var result = hb.ToString();
      var hb2 = new Builder2(0);
      hb2.Text("<html lang=\"en\">");
      hb2.Text("<body>");
      hb2.Text("  <div>Some Text</div>");
      hb2.Text("</body>");
      hb2.Text("</html>");
      var compare = hb2.ToString();
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets the element end tag.
    private void GetEnd()
    {
      var methodName = "GetEnd()";

      var hb = new Builder2(0);
      var attribs = Builder2.StartAttribs();
      hb.Begin("html", attribs);

      // Do not use incremented indent for "body".
      hb.AddIndent(-1);
      hb.Begin("body");

      // Test Method
      var text = hb.GetCreate("div", "Some Text");
      hb.Text(text, false);

      hb.End("body");
      hb.End("html");
      var result = hb.ToString();
      var hb2 = new Builder2(0);
      hb2.Text("<html lang=\"en\">");
      hb2.Text("<body>");
      hb2.Text("  <div>Some Text</div>");
      hb2.Text("</body>");
      hb2.Text("</html>");
      var compare = hb2.ToString();
      TestCommon.Show($"{methodName}", result, compare);
    }
    #endregion

    #region Create Element Methods Test Methods

    // Appends a <link> element for a style sheet.
    private void Link()
    {
      var methodName = "Link()";

      var hb = new Builder2(0);
      var attribs = Builder2.StartAttribs();
      hb.Begin("html", attribs);

      // Do not use incremented indent for "head".
      hb.AddIndent(-1);
      hb.Begin("head");
      hb.Meta("title", "The Title");
      attribs.Reset("charset", "utf-8");
      hb.Create("meta", "", attribs, isEmpty: true);

      // Test Method
      hb.Link("../../CSS/CodeDoc.css");

      hb.End("head");
      var result = hb.ToString();
      var hb2 = new Builder2(0);
      hb2.Text("<html lang=\"en\">");
      hb2.Text("<head>");
      hb2.Text("  <meta name=\"title\" content=\"The Title\" />");
      hb2.Text("  <meta charset=\"utf-8\" />");
      hb2.Text("  <link rel=\"stylesheet\" type=\"text/css\"");
      hb2.AddText(" href=\"../../CSS/CodeDoc.css\" />");
      hb2.Text("</head>");
      var compare = hb2.ToString();
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Appends a <meta> element.
    private void Meta()
    {
      var methodName = "Meta()";

      var hb = new Builder2(0);
      var attribs = Builder2.StartAttribs();
      hb.Begin("html", attribs);

      // Do not use incremented indent for "head".
      hb.AddIndent(-1);
      hb.Begin("head");

      // Test Method
      hb.Meta("title", "The Title");

      attribs.Reset("charset", "utf-8");
      hb.Create("meta", "", attribs, isEmpty: true);
      var result = hb.ToString();
      var hb2 = new Builder2(0);
      hb2.Text("<html lang=\"en\">");
      hb2.Text("<head>");
      hb2.Text("  <meta name=\"title\" content=\"The Title\" />");
      hb2.Text("  <meta charset=\"utf-8\" />");
      var compare = hb2.ToString();
      TestCommon.Show($"{methodName}-1", result, compare);

      var content = Builder2.ViewportContent();
      hb.Meta("viewport", content);
      hb.End("head");
      result = hb.ToString();
      hb2.Text($"  <meta name=\"viewport\" content=\"{content}\" />");
      hb2.Text("</head>");
      compare = hb2.ToString();
      TestCommon.Show($"{methodName}-2", result, compare);
    }

    // Appends common <meta> elements.
    private void Metas()
    {
      var methodName = "Metas()";

      var hb = new Builder2(0);
      var attribs = Builder2.StartAttribs();
      hb.Begin("html", attribs);

      // Do not use incremented indent for "head".
      hb.AddIndent(-1);
      hb.Begin("head");

      // Test Method
      hb.Metas("Author Name", "Description", "Keywords");

      hb.End("head");
      var result = hb.ToString();
      var hb2 = new Builder2(0);
      hb2.Text("<html lang=\"en\">");
      hb2.Text("<head>");
      hb2.Text("  <meta charset=\"utf-8\" />");
      hb2.Text("  <meta name=\"description\" content=\"Description\" />");
      hb2.Text("  <meta name=\"keywords\" content=\"Keywords\" />");
      hb2.Text("  <meta name=\"author\" content=\"Author Name\" />");
      var content = Builder2.ViewportContent();
      hb2.Text($"  <meta name=\"viewport\" content=\"{content}\" />");
      hb2.Text("</head>");
      var compare = hb2.ToString();
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Appends a <script> element for a script file.
    private void Script()
    {
      var methodName = "Script()";

      var hb = new Builder2(0);
      var attribs = Builder2.StartAttribs();
      hb.Begin("html", attribs);

      // Do not use incremented indent for "head".
      hb.AddIndent(-1);
      hb.Begin("head");

      // Test Method
      hb.Script("../../Script/Script.js");

      hb.End("head");
      var result = hb.ToString();
      var hb2 = new Builder2(0);
      hb2.Text("<html lang=\"en\">");
      hb2.Text("<head>");
      hb2.Text("  <script src=\"../../Script/Script.js\"></script>");
      hb2.Text("</head>");
      var compare = hb2.ToString();
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets the <link> element for a style sheet.
    private void GetLink()
    {
      var methodName = "GetLink()";

      var hb = new Builder2(0);
      var attribs = Builder2.StartAttribs();
      hb.Begin("html", attribs);

      // Do not use incremented indent for "head".
      hb.AddIndent(-1);
      hb.Begin("head");
      hb.Meta("title", "The Title");
      attribs.Reset("charset", "utf-8");
      hb.Create("meta", "", attribs, isEmpty: true);

      // Test Method
      var text = hb.GetLink("../../CSS/CodeDoc.css");
      hb.Text(text, false);

      hb.End("head");
      var result = hb.ToString();
      var hb2 = new Builder2(0);
      hb2.Text("<html lang=\"en\">");
      hb2.Text("<head>");
      hb2.Text("  <meta name=\"title\" content=\"The Title\" />");
      hb2.Text("  <meta charset=\"utf-8\" />");
      hb2.Text("  <link rel=\"stylesheet\" type=\"text/css\"");
      hb2.AddText(" href=\"../../CSS/CodeDoc.css\" />");
      hb2.Text("</head>");
      var compare = hb2.ToString();
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets a <meta> element.
    private void GetMeta()
    {
      var methodName = "GetMeta()";

      var hb = new Builder2(0);
      var attribs = Builder2.StartAttribs();
      hb.Begin("html", attribs);

      // Do not use incremented indent for "head".
      hb.AddIndent(-1);
      hb.Begin("head");

      // Test Method
      var text = hb.GetMeta("title", "The Title");
      hb.Text(text, false);

      attribs.Reset("charset", "utf-8");
      hb.Create("meta", "", attribs, isEmpty: true);
      var result = hb.ToString();
      var hb2 = new Builder2(0);
      hb2.Text("<html lang=\"en\">");
      hb2.Text("<head>");
      hb2.Text("  <meta name=\"title\" content=\"The Title\" />");
      hb2.Text("  <meta charset=\"utf-8\" />");
      var compare = hb2.ToString();
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets common <meta> elements.
    private void GetMetas()
    {
      var methodName = "GetMetas()";

      var hb = new Builder2(0);
      var attribs = Builder2.StartAttribs();
      hb.Begin("html", attribs);

      // Do not use incremented indent for "head".
      hb.AddIndent(-1);
      hb.Begin("head");

      // Test Method
      var text = hb.GetMetas("Author Name", "Description", "Keywords");
      hb.Text(text, false);

      hb.End("head");
      var result = hb.ToString();
      var hb2 = new Builder2(0);
      hb2.Text("<html lang=\"en\">");
      hb2.Text("<head>");
      hb2.Text("  <meta charset=\"utf-8\" />");
      hb2.Text("  <meta name=\"description\" content=\"Description\" />");
      hb2.Text("  <meta name=\"keywords\" content=\"Keywords\" />");
      hb2.Text("  <meta name=\"author\" content=\"Author Name\" />");
      var content = Builder2.ViewportContent();
      hb2.Text($"  <meta name=\"viewport\" content=\"{content}\" />");
      hb2.Text("</head>");
      var compare = hb2.ToString();
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets the <script> element.
    private void GetScript()
    {
      var methodName = "GetScript()";

      var hb = new Builder2(0);
      var attribs = Builder2.StartAttribs();
      hb.Begin("html", attribs);

      // Do not use incremented indent for "head".
      hb.AddIndent(-1);
      hb.Begin("head");

      // Test Method
      var text = hb.GetScript("../../Script/Script.js");
      hb.Text(text, false);

      hb.End("head");
      var result = hb.ToString();
      var hb2 = new Builder2(0);
      hb2.Text("<html lang=\"en\">");
      hb2.Text("<head>");
      hb2.Text("  <script src=\"../../Script/Script.js\"></script>");
      hb2.Text("</head>");
      var compare = hb2.ToString();
      TestCommon.Show($"{methodName}", result, compare);
    }
    #endregion

    #region HTML Methods Test Methods

    // Creates the HTML beginning up to and including <head>.
    private void HTMLBegin()
    {
      var methodName = "HTMLBegin()";

      var hb = new Builder2(0);

      string[] copyright =
      [
        "Copyright (c) Lester J. Clark and Contributors.",
        "Licensed under the MIT License.",
      ];

      // Test Method
      hb.HTMLBegin(copyright, "FileName.html");

      var result = hb.ToString();
      var hb2 = new Builder2();
      hb2.Text("<!DOCTYPE html>");
      hb2.Text("<!-- Copyright (c) Lester J. Clark and Contributors. -->");
      hb2.Text("<!-- Licensed under the MIT License. -->");
      hb2.Text("<!-- FileName.html -->");
      hb2.Text("<html lang=\"en\">");
      hb2.Text("  <head>");
      var compare = hb2.ToString();
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets the HTML beginning up to <head>.
    private void GetHTMLBegin()
    {
      var methodName = "GetHTMLBegin()";

      var hb = new Builder2(0);

      string[] copyright =
      [
        "Copyright (c) Lester J. Clark and Contributors.",
        "Licensed under the MIT License.",
      ];

      // Test Method
      var text = hb.GetHTMLBegin(copyright, "FileName.html");
      hb.Text(text, false);

      var result = hb.ToString();
      var hb2 = new Builder2();
      hb2.Text("<!DOCTYPE html>");
      hb2.Text("<!-- Copyright (c) Lester J. Clark and Contributors. -->");
      hb2.Text("<!-- Licensed under the MIT License. -->");
      hb2.Text("<!-- FileName.html -->");
      hb2.Text("<html lang=\"en\">");
      hb2.Text("  <head>");
      var compare = hb2.ToString();
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets the HTML end <body> and <html>.
    private void GetHTMLEnd()
    {
      var methodName = "GetHTMLEnd()";

      var hb = new Builder2(0);

      // Test Method
      var text = hb.GetHTMLEnd();
      hb.Text(text, false);

      var result = hb.ToString();
      var hb2 = new Builder2();
      hb2.Text("</body>");
      hb2.Text("</html>");
      var compare = hb2.ToString();
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets the main HTML Head elements.
    private void GetHTMLHead()
    {
      var methodName = "GetHTMLHead()";

      var hb = new Builder2(0);

      // Test Method
      var text = hb.GetHTMLHead("Title", "Author", "Description");
      hb.Text(text, false);

      var result = hb.ToString();
      var hb2 = new Builder2();
      hb2.Text("<title>Title</title>");
      hb2.Text("<meta charset=\"utf-8\" />");
      hb2.Text("<meta name=\"description\" content=\"Description\" />");
      hb2.Text("<meta name=\"author\" content=\"Author\" />");
      hb2.Text("<meta name=\"viewport\" content=\"width=device-width initial-scale=1\" />");
      var compare = hb2.ToString();
      TestCommon.Show($"{methodName}", result, compare);
    }
    #endregion
  }
}
