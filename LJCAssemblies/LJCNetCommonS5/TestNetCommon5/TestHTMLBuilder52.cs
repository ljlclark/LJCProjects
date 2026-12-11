// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// TestHTMLBuilder52.cs
using LJCNetCommon5;
using System.Runtime.InteropServices;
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
    public TestHTMLBuilder2()
    {
      TestCommon = new LJCTestCommon("TestHTMLBuilder")
      {
        ShowNotImplemented = false,
      };
      Run();
    }

    // Runs the test methods.
    private void Run()
    {
      // Data Class Test Methods
      ToStringMethod();

      // Methods Test Methods
      AddChildIndent();
      AddIndent();
      EndsWithNewLine();
      HasText();
      IndentLength();
      StartsWithNewLine();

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

      // Get Attribs Methods Test Methods
      Attribs();
      StartAttribs();
      StartXMLAttribs();
      TableAttribs();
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

    // AddChildIndent()
    // AddIndent()
    // EndsWithNewLine()
    // HasText()
    // IndentLength()
    // StartsWithNewLine()

    #region Methods Test Methods

    // Adds the new (child) indents.
    // Use AddChildIndent after beginning an element.
    private void AddChildIndent()
    {
      var methodName = "AddChildIndent()";

      var result = "";
      var compare = "Not Implemented";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Changes the IndentCount by the provided value.
    private void AddIndent()
    {
      var methodName = "AddIndent()";

      var result = "";
      var compare = "Not Implemented";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Indicates if the builder text ends with a newline.
    private void EndsWithNewLine()
    {
      var methodName = "EndsWithNewLine()";

      var result = "";
      var compare = "Not Implemented";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Indicates if the builder has text.
    private void HasText()
    {
      var methodName = "HasText()";

      var result = "";
      var compare = "Not Implemented";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets the current indent length.
    private void IndentLength()
    {
      var methodName = "IndentLength()";

      var result = "";
      var compare = "Not Implemented";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets the current indent length.
    private void StartsWithNewLine()
    {
      var methodName = "StartsWithNewLine()";

      var result = "";
      var compare = "Not Implemented";
      TestCommon.Show($"{methodName}", result, compare);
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
      var compare = "<!-- FileName.html -->";
      compare += "\r\n<html lang=\"en\">";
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
      var compare = "<!-- FileName.html -->";
      compare += "\r\n<html lang=\"en\">";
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
      var compare = "<html lang=\"en\">";
      compare += "\r\n  <!-- FileName.html -->\r\n";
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
      var compare = "<html lang=\"en\">";
      compare += "\r\n  <!-- FileName.html -->";
      TestCommon.Show($"{methodName}", result, compare);
    }
    #endregion

    // GetAttribs()
    // GetWrapped()

    #region Get Text Methods Test Methods

    // Gets the attributes text.
    private void GetAttribs()
    {
      var methodName = "GetAttribs()";

      var result = "";
      var compare = "Not Implemented";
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
      var compare = "<html lang=\"en\">";
      compare += "\r\n  <!-- FileName.html -->";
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
      var compare = "<html lang=\"en\">";
      compare += "\r\n  <!-- FileName.html -->";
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
      hb.AddText(text);

      var result = hb.ToString();
      var compare = "<html lang=\"en\">";
      compare += "\r\n  <!-- FileName.html -->\r\n";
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
      hb.AddText(text);

      var result = hb.ToString();
      var compare = "<html lang=\"en\">";
      compare += "\r\n  <!-- FileName.html -->";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Appends added text and new wrapped line if combined line > LineLimit.
    private void GetWrapped()
    {
      var methodName = "GetWrapped()";

      var result = "";
      var compare = "Not Implemented";
      TestCommon.Show($"{methodName}", result, compare);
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
      var compare = "<html lang=\"en\">";
      TestCommon.Show($"{methodName}-1", result, compare);

      // Do not use incremented indent for "head".
      hb.AddIndent(-1);
      hb.Begin("head");
      result = hb.ToString();
      compare = "<html lang=\"en\">";
      compare += "\r\n<head>";
      TestCommon.Show($"{methodName}-2", result, compare);

      hb.Meta("title", "The Title");
      hb.End("head");
      result = hb.ToString();
      compare = "<html lang=\"en\">";
      compare += "\r\n<head>";
      compare += "\r\n  <meta name=\"title\" content=\"The Title\" />";
      compare += "\r\n</head>";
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
      compare = "<html lang=\"en\">";
      compare += "\r\n<head>";
      compare += "\r\n  <meta name=\"title\" content=\"The Title\" />";
      compare += "\r\n</head>";
      compare += "\r\n<body>";
      compare += "\r\n  <div class=\"page\">";
      compare += "\r\n  </div>";
      compare += "\r\n</body>";
      compare += "\r\n</html>";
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
      var compare = "<html lang=\"en\">";
      compare += "\r\n<body>";
      compare += "\r\n  <div>Some Text</div>";
      compare += "\r\n</body>";
      compare += "\r\n</html>";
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
      var compare = "<html lang=\"en\">";
      compare += "\r\n<body>";
      compare += "\r\n  <div>Some Text</div>";
      compare += "\r\n</body>";
      compare += "\r\n</html>";
      TestCommon.Show($"{methodName}", result, compare);
    }
    #endregion

    // GetBeginSelector()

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
      // Error: text does not include leading newline.
      text = hb.GetBegin("head");
      //hb.AddText(text);
      hb.Text(text, false);
      result = hb.ToString();
      compare = "<html lang=\"en\">";
      compare += "\r\n<head>";
      TestCommon.Show($"{methodName}-2", result, compare);
    }

    // Gets beginning of style selector.
    private void GetBeginSelector()
    {
      var methodName = "GetBeginSelector()";

      var result = "";
      var compare = "Not Implemented";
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
      // Error: text does not include leading newline.
      var text = hb.GetCreate("div", "Some Text");
      //hb.AddText(text);
      hb.Text(text, false);

      hb.End("body");
      hb.End("html");
      var result = hb.ToString();
      var compare = "<html lang=\"en\">";
      compare += "\r\n<body>";
      compare += "\r\n  <div>Some Text</div>";
      compare += "\r\n</body>";
      compare += "\r\n</html>";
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
      // Error: text does not include leading newline.
      var text = hb.GetCreate("div", "Some Text");
      //hb.AddText(text);
      hb.Text(text, false);

      hb.End("body");
      hb.End("html");
      var result = hb.ToString();
      var compare = "<html lang=\"en\">";
      compare += "\r\n<body>";
      compare += "\r\n  <div>Some Text</div>";
      compare += "\r\n</body>";
      compare += "\r\n</html>";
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
      var compare = "<html lang=\"en\">";
      compare += "\r\n<head>";
      compare += "\r\n  <meta name=\"title\" content=\"The Title\" />";
      compare += "\r\n  <meta charset=\"utf-8\" />";
      compare += "\r\n  <link rel=\"stylesheet\" type=\"text/css\"";
      compare += " href=\"../../CSS/CodeDoc.css\" />";
      compare += "\r\n</head>";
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
      var compare = "<html lang=\"en\">";
      compare += "\r\n<head>";
      compare += "\r\n  <meta name=\"title\" content=\"The Title\" />";
      compare += "\r\n  <meta charset=\"utf-8\" />";
      TestCommon.Show($"{methodName}-1", result, compare);

      var content = Builder2.ViewportContent();
      hb.Meta("viewport", content);
      hb.End("head");
      result = hb.ToString();
      compare = "<html lang=\"en\">";
      compare += "\r\n<head>";
      compare += "\r\n  <meta name=\"title\" content=\"The Title\" />";
      compare += "\r\n  <meta charset=\"utf-8\" />";
      compare += $"\r\n  <meta name=\"viewport\" content=\"{content}\" />";
      compare += "\r\n</head>";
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
      var compare = "<html lang=\"en\">";
      compare += "\r\n<head>";
      compare += "\r\n  <meta charset=\"utf-8\" />";
      compare += "\r\n  <meta name=\"description\" content=\"Description\" />";
      compare += "\r\n  <meta name=\"keywords\" content=\"Keywords\" />";
      compare += "\r\n  <meta name=\"author\" content=\"Author Name\" />";
      var content = Builder2.ViewportContent();
      compare += $"\r\n  <meta name=\"viewport\" content=\"{content}\" />";
      compare += "\r\n</head>";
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
      var compare = "<html lang=\"en\">";
      compare += "\r\n<head>";
      compare += "\r\n  <script src=\"../../Script/Script.js\"></script>";
      compare += "\r\n</head>";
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
      var compare = "<html lang=\"en\">";
      compare += "\r\n<head>";
      compare += "\r\n  <meta name=\"title\" content=\"The Title\" />";
      compare += "\r\n  <meta charset=\"utf-8\" />";
      compare += "\r\n  <link rel=\"stylesheet\" type=\"text/css\"";
      compare += " href=\"../../CSS/CodeDoc.css\" />";
      compare += "\r\n</head>";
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
      var compare = "<html lang=\"en\">";
      compare += "\r\n<head>";
      compare += "\r\n  <meta name=\"title\" content=\"The Title\" />";
      compare += "\r\n  <meta charset=\"utf-8\" />";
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
      var compare = "<html lang=\"en\">";
      compare += "\r\n<head>";
      compare += "\r\n  <meta charset=\"utf-8\" />";
      compare += "\r\n  <meta name=\"description\" content=\"Description\" />";
      compare += "\r\n  <meta name=\"keywords\" content=\"Keywords\" />";
      compare += "\r\n  <meta name=\"author\" content=\"Author Name\" />";
      var content = Builder2.ViewportContent();
      compare += $"\r\n  <meta name=\"viewport\" content=\"{content}\" />";
      compare += "\r\n</head>";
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
      var compare = "<html lang=\"en\">";
      compare += "\r\n<head>";
      compare += "\r\n  <script src=\"../../Script/Script.js\"></script>";
      compare += "\r\n</head>";
      TestCommon.Show($"{methodName}", result, compare);
    }
    #endregion

    // HTMLBegin()
    // GetHTMLBegin()
    // GetHTMLEnd()
    // Get HTMLHead()

    #region HTML Methods Test Methods

    // Creates the HTML beginning up to and including <head>.
    private void HTMLBegin()
    {
      var methodName = "HTMLBegin()";

      var result = "";
      var compare = "Not Implemented";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets the HTML beginning up to <head>.
    private void GetHTMLBegin()
    {
      var methodName = "GetHTMLBegin()";

      var result = "";
      var compare = "Not Implemented";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets the HTML end <body> and <html>.
    private void GetHTMLEnd()
    {
      var methodName = "GetHTMLEnd()";

      var result = "";
      var compare = "Not Implemented";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets the main HTML Head elements.
    private void GetHTMLHead()
    {
      var methodName = "GetHTMLHead()";

      var result = "";
      var compare = "Not Implemented";
      TestCommon.Show($"{methodName}", result, compare);
    }
    #endregion

    // Attribs()
    // StartAttribs()
    // StartXMLAttribs()
    // TableAttribs()

    #region Get Attribs Methods Test Methods

    // Gets common element attributes.
    private void Attribs()
    {
      var methodName = "Attribs()";

      var result = "";
      var compare = "Not Implemented";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Creates the HTML element attributes.
    private void StartAttribs()
    {
      var methodName = "StartAttribs()";

      var result = "";
      var compare = "Not Implemented";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Creates the XML start attributes.
    private void StartXMLAttribs()
    {
      var methodName = "StartXMLAttribs()";

      var result = "";
      var compare = "Not Implemented";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets common table attributes.
    private void TableAttribs()
    {
      var methodName = "TableAttribs()";

      var result = "";
      var compare = "Not Implemented";
      TestCommon.Show($"{methodName}", result, compare);
    }
    #endregion
  }
}
