// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// LJCHTMLBuilder.cs
using System.Text;

namespace LJCNetCommon5
{
  // Provides methods for creating HTML text.
  /// <include file='Doc/LJCHTMLBuilder2.xml'
  ///  path='members/LJCHTMLBuilder/*'/>
  public class LJCHTMLBuilder2
  {
    #region Static Methods

    // Gets common element attributes.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/Attribs/*'/>
    public static LJCAttributes Attribs(string? className = null, string? id = null)
    {
      var retAttribs = new LJCAttributes();
      if (LJC.HasText(id))
      {
        retAttribs.Add("id", id);
      }
      if (LJC.HasText(className))
      {
        retAttribs.Add("class", className);
      }
      return retAttribs;
    }

    // Gets the XML beginning.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/GetXMLBegin/*'/>
    public static string GetXMLBegin(List<string>? copyright = null
      , string? sourceFileSpec = null)
    {
      string? retText;

      var hb = new LJCHTMLBuilder2();
      var attribs = new LJCAttributes
      {
        { "version", "1.0" },
        { "encoding", "utf-8" }
      };
      string text = hb.GetBegin("?xml", attribs);
      text = text.Replace(">", " ?>");
      // Remove child indent.
      hb.AddIndent(-1);
      hb.Text(text, false);

      if (LJC.HasListItems(copyright))
      {
        foreach (var line in copyright)
        {
          hb.Line($"<!-- {line} -->");
        }
      }
      if (LJC.HasText(sourceFileSpec))
      {
        var fileName = Path.GetFileNameWithoutExtension(sourceFileSpec);
        hb.Line($"<!-- {fileName}.xml -->");
      }
      retText = hb.ToString();
      return retText;
    }

    // Creates the HTML element attributes.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/StartAttribs/*'/>
    public static LJCAttributes StartAttribs()
    {
      var retAttribs = new LJCAttributes()
      {
        { "lang", "en" },
        //{ "xmlns", "http://www.w3.org/1999/xhtml" },
      };
      return retAttribs;
    }

    // Creates the XML start attributes.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/StartXMLAttributes/*'/>
    public static LJCAttributes StartXMLAttribs()
    {
      var retAttribs = new LJCAttributes
      {
        { "xmlns:xsd", "http://www.w3.org/2001/XMLSchema" },
        { "xmlns:xsi", "http://www.w3.org/2001/XMLSchema-instance" }
      };
      return retAttribs;
    }

    // Gets common table attributes.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/TableAttribs/*'/>
    public static LJCAttributes TableAttribs(int border = 1, int cellSpacing = 0
      , int cellPadding = 2, string? className = null, string? id = null)
    {
      var retAttribs = Attribs(className, id);
      retAttribs.Add("border", border.ToString());
      retAttribs.Add("cellspacing", cellSpacing.ToString());
      retAttribs.Add("cellpadding", cellPadding.ToString());
      return retAttribs;
    }

    // Gets the standard viewport content.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/ViewportContent/*'/>
    public static string ViewportContent()
    {
      return "width=device-width initial-scale=1";
    }
    #endregion

    #region Properties

    // Gets or sets the child indent count.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/ChildIndentCount/*'/>
    public int ChildIndentCount { get; set; }

    // Gets or sets the indent character count.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/IndentCharCount/*'/>
    public int IndentCharCount { get; set; }

    // Gets the current length.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/LineLength/*'/>
    public int LineLength { get; private set; }

    // Gets or sets the character limit.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/LineLimit/*'/>
    public int LineLimit { get; set; }

    // Indicates if line wrapping is enabled.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/WrapEnabled/*'/>
    public bool WrapEnabled { get; set; }

    // The internal StringBuilder class.
    private StringBuilder Builder { get; set; }

    // Gets or sets the current indent count.
    private int IndentCount
    {
      get => mIndentCount;
      set
      {
        if (value >= 0)
        {
          mIndentCount = value;
        }
      }
    }
    private int mIndentCount;
    #endregion

    #region Constructor Methods

    // Initializes an object instance.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/ParamConstructor/*'/>
    public LJCHTMLBuilder2(int indentCount = 0)
    {
      Builder = new StringBuilder(128);
      ChildIndentCount = 0;
      IndentCharCount = 2;
      IndentCount = 0;
      if (indentCount > 0)
      {
        AddIndent(indentCount);
      }
      LineLength = 0;
      LineLimit = 80;
      WrapEnabled = false;
    }
    #endregion

    #region Data Class Methods

    // Retrieves the object text.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/ToString/*'/>
    public override string ToString()
    {
      return Builder.ToString();
    }
    #endregion

    #region Methods

    // Changes the IndentCount by the provided value.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/AddIndent/*'/>
    public int AddIndent(int increment = 1)
    {
      IndentCount += increment;
      if (IndentCount < 0)
      {
        IndentCount = 0;
      }
      return IndentCount;
    }

    // Adds the new (child) indents.
    // Use AddChildIndent after beginning an element.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/ApplyChildIndent/*'/>
    public void ApplyChildIndent(string createText, int childIndentCount = -1)
    {
      if (-1 == childIndentCount)
      {
        childIndentCount = ChildIndentCount;
      }

      if (TextLength(createText) > 0
        && childIndentCount > 0)
      {
        AddIndent(childIndentCount);
        ChildIndentCount = 0;
      }
    }

    // Indicates if the builder text ends with a newline.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/EndsWithNewLine/*'/>
    public bool EndsWithNewLine()
    {
      var retValue = false;

      var length = Builder.Length;
      if (length > 0)
      {
        if ('\n' == Builder[length - 1])
        {
          retValue = true;
        }
      }
      return retValue;
    }

    // Indicates if the builder has text.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/HasText/*'/>
    public bool HasText()
    {
      bool retValue = false;

      if (Builder.Length > 0)
      {
        retValue = true;
      }
      return retValue;
    }

    // Gets the current indent length.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/IndentLength/*'/>
    public int IndentLength()
    {
      return IndentCount * IndentCharCount;
    }

    // Checks if text can start with a newline.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/StartWithNewLine/*'/>
    public bool StartWithNewLine(bool allowNewLine)
    {
      bool retValue = false;

      if (allowNewLine
        && HasText()
        && !EndsWithNewLine())
      {
        retValue = true;
      }
      return retValue;
    }
    #endregion

    #region Text Methods

    // Adds a text line without modification.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/AddLine/*'/>
    public string AddLine(string? text = null)
    {
      var retText = $"{text}\r\n";
      Builder.Append(retText);
      return retText;
    }

    // Adds text without modification.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/AddText/*'/>
    public void AddText(string text)
    {
      if (TextLength(text) > 0)
      {
        Builder.Append(text);
      }
    }

    // Adds a potentially modified text line to the builder.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/Line/*'/>
    public string Line(string? text = null, bool addIndent = true
      , bool allowNewLine = true)
    {
      string retText = "";

      // Start with newline if text exists.
      if (StartWithNewLine(allowNewLine))
      {
        retText = "\r\n";
      }

      retText += GetLine(text, addIndent);
      Builder.Append(retText);
      return retText;
    }

    // Adds potentially modified text to the builder.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/Text/*'/>
    public string Text(string text, bool addIndent = true
      , bool allowNewLine = true)
    {
      string retText = "";

      // Start with newline if text exists.
      if (StartWithNewLine(allowNewLine))
      {
        retText = "\r\n";
      }

      retText += GetText(text, addIndent);
      if (TextLength(retText) > 0)
      {
        Builder.Append(retText);
      }
      return retText;
    }
    #endregion

    #region Get Text Methods

    // Gets the attributes text.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/GetAttribs/*'/>
    public string GetAttribs(LJCAttributes? attribs)
    {
      string retText = "";

      if (LJC.HasListItems(attribs))
      {
        var hb = new LJCHTMLBuilder2(IndentCount);
        var isFirst = true;
        foreach (LJCAttribute attrib in attribs)
        {
          var name = attrib.Name;
          var value = attrib.Value;

          if (!isFirst)
          {
            // Wrap line for large attribute value.
            if (LJC.HasText(value)
              && value.Length > 35)
            {
              hb.AddText($"\r\n{GetIndentString()}");
            }
          }
          isFirst = false;

          hb.AddText($" {name}");
          if (LJC.HasText(value))
          {
            hb.AddText($"=\"{value}\"");
          }
        }
        retText = hb.ToString();
      }
      return retText;
    }

    // Gets a new potentially indented line.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/GetIndented/*'/>
    public string GetIndented(string text)
    {
      string retText = "";

      // Allow add of blank characters.
      if (text != null)
      {
        retText = GetIndentString();
        retText += text;
      }
      return retText;
    }

    // Returns the current indent string.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/GetIndentString/*'/>
    public string GetIndentString()
    {
      var retValue = new string(' ', IndentLength());
      return retValue;
    }

    // Gets a modified text line.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/GetLine/*'/>
    public string GetLine(string? text = null, bool addIndent = true)
    {
      var retLine = GetText(text, addIndent);
      retLine += "\r\n";
      return retLine;
    }

    // Gets potentially indented and wrapped text.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/GetText/*'/>
    public string GetText(string? text, bool addIndent = true)
    {
      var retText = "";

      if (LJC.HasText(text))
      {
        if (addIndent)
        {
          retText += GetIndentString();
        }
        retText += text;

        if (WrapEnabled)
        {
          retText = GetWrapped(retText);
        }
      }
      return retText;
    }

    // Appends added text and new wrapped line if combined line > LineLimit.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/GetWrapped/*'/>
    public string GetWrapped(string text)
    {
      string retText = text;

      string buildText = "";
      var workText = text;
      var totalLength = LineLength + TextLength(workText);
      if (totalLength < LineLimit)
      {
        // No wrap.
        LineLength += TextLength(text);
      }

      while (totalLength > LineLimit)
      {
        // Index where text can be added to the current line
        // and the remainder is wrapped.
        var wrapIndex = WrapIndex(workText);
        if (wrapIndex > -1)
        {
          // *** Begin ***
          if (0 == LineLength)
          {
            wrapIndex = 0;
          }
          // *** End ***
          // Adds leading space if line exists and valid wrapIndex.
          var addText = GetAddText(retText, wrapIndex);
          buildText += $"{addText}";
          // *** Begin ***
          if (LineLength > 0)
          {
            buildText += "\r\n";
          }
          // *** End ***

          // Next text up to LineLimit - prepend length without leading space.
          string wrapText = WrapText(workText, wrapIndex);
          // *** Different than TextBuilder ***
          var lineText = $"{GetIndentString()}{wrapText}";
          LineLength = lineText.Length;
          buildText += lineText;

          // End loop unless there is more text.
          totalLength = 0;

          // Get index of next section.
          var nextIndex = wrapIndex + wrapText.Length;
          if (!workText.StartsWith(','))
          {
            // Adjust for removed leading space.
            nextIndex++;
          }

          // Get next work text if available.
          if (nextIndex < workText.Length)
          {
            //var tempText = workText.Substring(nextIndex);
            var tempText = workText[nextIndex..];
            workText = tempText;
            totalLength = LineLength + TextLength(workText);
          }
        }
      }

      if (buildText != null
        && buildText.Length > 0)
      {
        retText = buildText;
      }
      return retText;
    }
    #endregion

    #region Element Methods

    // Appends the element begin tag.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/Begin/*'/>
    public string Begin(string name, LJCAttributes? attribs = null
      , bool addChildIndent = true)
    {
      var createText = GetBegin(name, attribs, addChildIndent);
      Text(createText, false);
      return createText;
    }

    // Appends an element.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/Create/*'/>
    public string Create(string name, string? text
      , LJCAttributes? attribs = null, bool isEmpty = false, bool close = true
      , bool addChildIndent = true)
    {
      // Adds the indent string.
      var createText = GetCreate(name, text, attribs, isEmpty, close);
      Text(createText, false);
      if (!close)
      {
        if (addChildIndent)
        {
          ApplyChildIndent(createText);
        }
      }
      return createText;
    }

    // Appends the element end tag.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/End/*'/>
    public string End(string name)
    {
      var createText = GetEnd(name);
      Text(createText, false);
      return createText;
    }
    #endregion

    #region Get Element Methods

    // Gets the element begin tag.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/GetBegin/*'/>
    public string GetBegin(string name, LJCAttributes? attribs = null
      , bool addChildIndent = true)
    {
      var hb = new LJCHTMLBuilder2(IndentCount);

      var createText = GetCreate(name, null, attribs, close: false);
      hb.Text(createText, false);
      if (addChildIndent)
      {
        ApplyChildIndent(createText);
      }
      var retValue = hb.ToString();
      return retValue;
    }

    // Gets beginning of style selector.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/GetBeginSelector/*'/>
    public string GetBeginSelector(string selectorName)
    {
      var hb = new LJCHTMLBuilder2(IndentCount);

      hb.Text(selectorName);
      hb.AddText(" {");

      var retValue = hb.ToString();
      return retValue;
    }

    // Gets the element text.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/GetCreate/*'/>
    public string GetCreate(string name, string? text
      , LJCAttributes? attribs = null, bool isEmpty = false, bool close = true)
    {
      ChildIndentCount = 0;
      var hb = new LJCHTMLBuilder2(IndentCount);

      // Start text with the opening tag.
      hb.Text($"<{name}");
      var getText = GetAttribs(attribs);
      hb.AddText(getText);
      if (isEmpty)
      {
        hb.AddText(" /");
        close = false;
      }
      hb.AddText(">");

      // Content is added if not an empty element.
      var isWrapped = false;
      if (!isEmpty
        && LJC.HasText(text))
      {
        var content = Content(text, isEmpty, out isWrapped);
        hb.AddText(content);
      }

      // Close the element.
      if (close)
      {
        if (isWrapped)
        {
          hb.Line();
          hb.AddText(GetIndentString());
        }
        hb.AddText($"</{name}>");
      }

      // Increment ChildIndentCount if not empty and not closed.
      if (!isEmpty
        && !close)
      {
        ChildIndentCount++;
      }

      var retElement = hb.ToString();
      return retElement;
    }

    // Gets the element end tag.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/GetEnd/*'/>
    public string GetEnd(string name)
    {
      var hb = new LJCHTMLBuilder2(IndentCount);

      // Subtract 1 from indent.
      AddSyncIndent(hb, -1);
      hb.Text($"</{name}>");

      var retElement = hb.ToString();
      return retElement;
    }
    #endregion

    #region Create Elements Methods

    // Appends a <link> element for a style sheet.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/Link/*'/>
    public string Link(string fileName)
    {
      var createText = GetLink(fileName);
      Text(createText, false);
      return createText;
    }

    // Appends a <meta> element.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/Meta/*'/>
    public string Meta(string name, string? content)
    {
      var createText = GetMeta(name, content);
      Text(createText, false);
      return createText;
    }

    // Appends common <meta> elements.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/Metas/*'/>
    public string Metas(string? author, string? description = null
      , string? keywords = null, string charSet = "utf-8")
    {
      var createText = GetMetas(author, description, keywords
        , charSet);
      Text(createText, false);
      return createText;
    }

    // Appends a <script> element for a script file.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/Script/*'/>
    public string Script(string fileName)
    {
      var createText = GetScript(fileName);
      Text(createText, false);
      return createText;
    }

    // Gets the <link> element for a style sheet.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/GetLink/*'/>
    public string GetLink(string fileName)
    {
      var hb = new LJCHTMLBuilder2(IndentCount);

      var attribs = new LJCAttributes()
      {
        { "rel", "stylesheet" },
        { "type", "text/css" },
        { "href", fileName },
      };
      var createText = hb.GetCreate("link", null, attribs, isEmpty: true);
      hb.Text(createText, false);

      var retValue = hb.ToString();
      return retValue;
    }

    // Gets a <meta> element.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/GetMeta/*'/>
    public string GetMeta(string name, string? content)
    {
      var hb = new LJCHTMLBuilder2(IndentCount);

      var attribs = new LJCAttributes()
      {
        { "name", name },
      };
      if (content != null)
      {
        attribs.Add("content", content);
      }
      var createText = hb.GetCreate("meta", null, attribs
        , isEmpty: true);
      hb.Text(createText, false);

      var retValue = hb.ToString();
      return retValue;
    }

    // Gets common <meta> elements.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/GetMetas/*'/>
    public string GetMetas(string? author, string? description = null
      , string? keywords = null, string charSet = "utf-8")
    {
      var hb = new LJCHTMLBuilder2(IndentCount);

      var attribs = new LJCAttributes()
      {
        { "charset", charSet }
      };
      var createText = hb.GetCreate("meta", null, attribs, isEmpty: true);
      hb.Text(createText, false);

      if (LJC.HasText(description))
      {
        hb.Meta("description", description);
      }
      if (LJC.HasText(keywords))
      {
        hb.Meta("keywords", keywords);
      }
      hb.Meta("author", author);
      var content = "width=device-width initial-scale=1";
      hb.Meta("viewport", content);

      var retValue = hb.ToString();
      return retValue;
    }

    // Gets the <script> element.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/GetScript/*'/>
    public string GetScript(string fileName)
    {
      var hb = new LJCHTMLBuilder2(IndentCount);

      var attribs = new LJCAttributes()
      {
        { "src", fileName },
      };
      var createText = hb.GetCreate("script", null, attribs);
      hb.Text(createText, false);

      var retValue = hb.ToString();
      return retValue;
    }
    #endregion

    #region HTML Methods

    // Creates the HTML beginning up to and including <head>.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/HTMLBegin/*'/>
    public string HTMLBegin(string[]? copyright = null, string? fileName = null
      , bool addChildIndent = true)
    {
      var retValue = GetHTMLBegin(copyright, fileName, addChildIndent);
      Text(retValue, false);
      return retValue;
    }

    // Gets the HTML beginning up to <head>.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/GetHTMLBegin/*'/>
    public string GetHTMLBegin(string[]? copyright = null
      , string? fileName = null, bool addChildIndent = true)
    {
      var hb = new LJCHTMLBuilder2(IndentCount);

      hb.Text("<!DOCTYPE html>");
      if (LJC.HasArrayElements(copyright))
      {
        foreach (string line in copyright)
        {
          hb.Text($"<!-- {line} -->");
        }
      }
      if (LJC.HasText(fileName))
      {
        hb.Text($"<!-- {fileName} -->");
      }

      var startAttribs = StartAttribs();
      var createText = hb.GetBegin("html", startAttribs, addChildIndent);
      hb.Text(createText, false);
      UpdateIndents(addChildIndent, hb.IndentCount, hb.ChildIndentCount);

      createText = hb.GetBegin("head", null, addChildIndent);
      hb.Text(createText, false);
      UpdateIndents(addChildIndent, hb.IndentCount, hb.ChildIndentCount);
      var retValue = hb.ToString();
      return retValue;
    }

    // Gets the HTML end <body> and <html>.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/GetHTMLEnd/*'/>
    public string GetHTMLEnd()
    {
      var hb = new LJCHTMLBuilder2(IndentCount);

      var text = hb.GetEnd("body");
      hb.Text(text, false);

      text = hb.GetEnd("html");
      hb.Text(text, false);
      AddSyncIndent(hb);

      var retValue = hb.ToString();
      return retValue;
    }

    // Gets the main HTML Head elements.
    /// <include file='Doc/LJCHTMLBuilder2.xml'
    ///  path='members/GetHTMLHead/*'/>
    public string GetHTMLHead(string? title = null, string? author = null
      , string? description = null)
    {
      var hb = new LJCHTMLBuilder2(IndentCount);

      hb.Create("title", title);
      hb.Metas(author, description);

      var retValue = hb.ToString();
      return retValue;
    }
    #endregion

    #region Private Methods

    // Adds indent to builders and state object.
    private void AddSyncIndent(LJCHTMLBuilder2 hb, int value = 1)
    {
      AddIndent(value);
      hb?.AddIndent(value);
    }

    // Creates the content text.
    private string Content(string text, bool isEmpty, out bool isWrapped)
    {
      string retValue = "";

      // Add text content.
      isWrapped = false;
      if (!isEmpty
        && LJC.HasText(text))
      {
        if (text.Length > 80 - IndentLength())
        {
          isWrapped = true;
          retValue += "\r\n";
          AddSyncIndent(this);
          var textValue = GetText(text);
          retValue += textValue;
          AddSyncIndent(this, -1);
          retValue += "\r\n";
          LineLength = 0;
        }
        else
        {
          retValue += text;
        }
      }
      return retValue;
    }

    // Gets the text to add to the existing line.
    private string GetAddText(string text, int addLength)
    {
      //var retText = text.Substring(0, addLength);
      var retText = text[..addLength];
      if (LineLength > 0
        && addLength > 0)
      {
        // Add a leading space.
        retText = $" {retText}";
      }
      return retText;
    }

    // Gets the text length if not null.
    private static int TextLength(string text)
    {
      int retLength = 0;

      if (text != null)
      {
        retLength = text.Length;
      }
      return retLength;
    }

    // Updates the indent values.
    private void UpdateIndents(bool addChildIndent, int indentCount
      , int childIndentCount)
    {
      if (addChildIndent)
      {
        IndentCount = indentCount;
      }
      else
      {
        ChildIndentCount = childIndentCount;
      }
    }

    // Calculates the index at which to wrap the text.
    private int WrapIndex(string text)
    {
      int retIndex = -1;

      var totalLength = LineLength + TextLength(text);
      if (totalLength > LineLimit)
      {
        // Length of additional characters that fit in LineLimit.
        // Only get up to next LineLimit length;
        var currentLength = LineLength;
        if (currentLength > LineLimit)
        {
          currentLength = LineLimit;
        }
        var wrapLength = LineLimit - currentLength;
        // *** Different than TextBuilder ***
        // Get wrap point in allowed length.
        // Wrap on a space.
        retIndex = text.LastIndexOf(' ', wrapLength);
        if (-1 == retIndex)
        {
          // Wrap index not found; Wrap at new text.
          retIndex = 0;
        }
      }
      return retIndex;
    }

    // Get next text up to LineLimit without leading space.
    private string WrapText(string text, int wrapIndex)
    {
      string retText;

      var nextLength = text.Length - wrapIndex;

      // Leave room for prepend text.
      // *** Different than TextBuilder ***
      if (nextLength <= LineLimit - IndentLength())
      {
        // Get text at the wrap index.
        retText = text.Substring(wrapIndex, nextLength);
        if (retText.StartsWith(' '))
        {
          // Remove leading space.
          //retText = retText.Substring(1);
          retText = retText[1..];
        }
      }
      else
      {
        // Get text from next section.
        var startIndex = wrapIndex;
        //var tempText = text.Substring(startIndex);
        var tempText = text[startIndex..];
        if (tempText.StartsWith(' '))
        {
          //tempText = tempText.Substring(1);
          tempText = tempText[1..];
          startIndex++;
        }
        // *** Different than TextBuilder ***
        nextLength = LineLimit - IndentLength();
        nextLength = tempText.LastIndexOf(' ', nextLength);
        retText = text.Substring(startIndex, nextLength);
      }
      return retText;
    }
    #endregion
  }
}
