// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// LJCSourceXML5.cs
using LJCCSParser5;
using LJCNetCommon5;
using static System.Net.Mime.MediaTypeNames;
using Builder2 = LJCNetCommon5.LJCHTMLBuilder2;
using CSParser = LJCCSParser5.LJCCSParser;

namespace LJCSourceXML5
{
  // Provides methods for create XML comments from C# source.
  /// <include file='Doc/LJCSourceXML.xml'
  ///  path='members/LJCSourceXML/*'/>
  public class LJCSourceXML
  {
    #region Static Methods

    // Uses the XML comment values to create an XML member node.
    /// <include file='Doc/LJCSourceXML.xml'
    ///  path='members/MemberNode/*'/>
    private static string MemberNode(LJCSourceValue value, int indent)
    {
      var retNode = "";

      if (LJC.HasText(value.Name))
      {
        Console.WriteLine();
        var hb = new Builder2(indent);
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
        hb.AddLine();
        retNode = hb.ToString();
      }
      return retNode;
    }
    #endregion

    #region Properties

    // Gets or sets the current class.
    private string? CurrentClass { get; set; }

    // The C# source parser.
    private CSParser CSParser { get; set; }

    // Gets or sets the declaration name.
    private string? Name { get; set; }

    private string? Section { get; set; }
    #endregion

    #region Constructor Methods

    /// <include file='Doc/LJCSourceXML.xml'
    ///  path='members/Constructor/*'/>
    public LJCSourceXML()
    {
      CSParser = new CSParser();
    }
    #endregion

    #region Methods

    private static string GetXMLBegin(List<string>? copyright = null
      , string? sourceFileSpec = null)
    {
      string? retText;

      var hb = new Builder2();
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

    // Creates an XML comment file string.
    /// <include file='Doc/LJCSourceXML.xml'
    ///  path='members/CreateXML/*'/>
    public string CreateXML(string sourceFileSpec)
    {
      string retXML = "";

      var hb = new Builder2();
      while (true)
      {
        if (!File.Exists(sourceFileSpec))
        {
          break;
        }

        string text;

        List<string> copyright =
        [
          "Copyright (c) Lester J. Clark and Contributors.",
          "Licensed under the MIT License.",
        ];
        text = GetXMLBegin(copyright, sourceFileSpec);
        hb.Text(text, false);

        CurrentClass = "";
        Section = "";

        hb.Begin("members");
        var lines = File.ReadAllLines(sourceFileSpec);
        for (int index = 0; index < lines.Length; index++)
        {
          var line = lines[index];
          if (!CSParser.IsDeclaration(line))
          {
            continue;
          }

          Name = null;
          GetClass(line, hb, out string? syntax);
          if (!LJC.HasText(Name))
          {
            GetProperty(line, hb, out syntax);
          }
          if (!LJC.HasText(Name))
          {
            GetField(line, hb, out syntax);
          }
          if (!LJC.HasText(Name))
          {
            GetMethod(line, hb, out syntax);
          }

          // Create the member node.
          if (LJC.HasText(Name)
            && LJC.HasText(CurrentClass))
          {
            string? summary = CSParser.Summary(lines, index);

            List<string> parameters = [];
            if (LJC.HasText(syntax))
            {
              parameters = CSParser.Params(syntax);
            }

            var sourceValue = new LJCSourceValue(Name, summary, syntax
              , parameters);
            var indentCount = hb.IndentLength() / hb.IndentCharCount;
            text = MemberNode(sourceValue, indentCount);
            hb.Text(text, false);
          }
        }
        hb.End("members");
        retXML = hb.ToString();
        break;
      }
      return retXML;
    }

    // Get the class declaration XML.
    public void GetClass(string line, Builder2 hb, out string syntax)
    {
      Name = CSParser.ClassName(line, out syntax);
      if (LJC.HasText(Name)
        && Section != "Class")
      {
        CurrentClass = Name;
        if (LJC.HasText(Section))
        {
          hb.Line();
        }
        hb.Text("<!-- Class -->");
        Section = "Class";
      }
    }

    // Get the property declaration XML.
    public void GetProperty(string line, Builder2 hb, out string syntax)
    {
      Name = CSParser.PropertyName(line, out syntax);
      if (LJC.HasText(Name)
        && LJC.HasText(CurrentClass)
        && Section != "Properties")
      {
        Section = "Properties";
        hb.Line();
        hb.Text("<!-- Properties -->");
      }
    }

    // Get the field declaration XML.
    public void GetField(string line, Builder2 hb, out string syntax)
    {
      Name = CSParser.FieldName(line, out syntax);
      if (LJC.HasText(Name)
        && LJC.HasText(CurrentClass)
        && Section != "Fields")
      {
        Section = "Fields";
        hb.Line();
        hb.Text("<!-- Fields -->");
      }
    }

    // Get the method declaration XML.
    public void GetMethod(string line, Builder2 hb, out string syntax)
    {
      Name = CSParser.MethodName(line, out syntax);
      if (LJC.HasText(Name)
        && LJC.HasText(CurrentClass)
        && Section != "Methods")
      {
        Section = "Methods";
        hb.Line();
        hb.Text("<!-- Methods -->");
      }
    }
    #endregion
  }
}
