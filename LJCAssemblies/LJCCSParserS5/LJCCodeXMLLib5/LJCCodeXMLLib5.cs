// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// LJCCodeXMLLib5.cs
using LJCCSParser5;
using LJCNetCommon5;
using Builder2 = LJCNetCommon5.LJCHTMLBuilder2;
using CSParser = LJCCSParser5.LJCCSParser;

// CodeXML - Include XML Comments
// DocXML - VS Documentation XML (member name=: N, T, M, P, F, E)
// DocData - Data XML (DocDataFile/DocDataClass/DocDataMethod
//             DocDataParam/DocDataProperty)
// GenData - Generator XML (Section/ReplacementItem/Replacement)

namespace LJCCodeXMLLib5
{
  // Provides methods for creating "include" CodeXML comments from C# source.
  /// <include file='Doc/LJCCodeXMLLib5.xml'
  ///  path='members/LJCCodeXMLLib/*'/>
  public class LJCCodeXMLLib
  {
    #region Static Methods

    // Uses the XML comment values to create an XML member node.
    private static string MemberNode(LJCSourceValue sourceValue, int indent)
    {
      var retNode = "";

      if (LJC.HasText(sourceValue.Name))
      {
        var hb = new Builder2(indent);
        hb.Begin(sourceValue.Name);

        if (LJC.HasText(sourceValue.Summary))
        {
          hb.Begin("summary");
          var wrapped = hb.GetWrapped(sourceValue.Summary);
          hb.Text(wrapped);
          hb.End("summary");
        }

        if (LJC.HasListItems(sourceValue.Parameters))
        {
          var attribs = new LJCAttributes();
          foreach (LJCParam param in sourceValue.Parameters)
          {
            if (LJC.HasText(param.Name))
            {
              var paramName = LJC.XmlEncode(param.Name);
              attribs.Reset("name", paramName!);
              hb.Create("param", param.Text, attribs);
            }
          }
        }

        if (LJC.HasText(sourceValue.Syntax))
        {
          hb.Begin("syntax");
          var syntaxValue = LJC.XmlEncode(sourceValue.Syntax);
          hb.Text(syntaxValue!);
          hb.End("syntax");
        }

        if (sourceValue.HasReturn)
        {
          hb.Create("returns", "");
        }

        hb.End(sourceValue.Name);
        hb.AddLine();
        retNode = hb.ToString();
      }
      return retNode;
    }
    #endregion

    #region Properties

    // Gets or sets the current class.
    private string? CurrentClass { get; set; }

    // Gets or sets the current region.
    private string? CurrentRegion { get; set; }

    // The C# source parser.
    private CSParser CSParser { get; set; }

    // Gets or sets the declaration name.
    private string? Name { get; set; }

    // Gets or sets the declaration section.
    private string? Section { get; set; }

    // Gets or sets the lookup params.
    private LJCParams CodeParams { get; set; } = null!;
    #endregion

    #region Constructor Methods

    // Initializes an object instance.
    /// <include file='Doc/LJCCodeXMLLib5.xml'
    ///  path='members/Constructor/*'/>
    public LJCCodeXMLLib()
    {
      CSParser = new CSParser();
    }

    // Initializes an object instance with the supplied values.
    /// <include file='Doc/LJCCodeXMLLib5.xml'
    ///  path='members/ParamConstructor/*'/>
    public LJCCodeXMLLib(LJCParams codeParams) : this()
    {
      CodeParams = codeParams;
    }
    #endregion

    #region Methods

    // The entry method.
    // Creates an XML comment file string.
    /// <include file='Doc/LJCCodeXMLLib5.xml'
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
        text = Builder2.GetXMLBegin(copyright, sourceFileSpec);
        hb.Text(text, false);

        CurrentClass = "";
        Section = "";

        hb.Begin("members");
        var lines = File.ReadAllLines(sourceFileSpec);
        for (int index = 0; index < lines.Length; index++)
        {
          var line = lines[index];

          var regionText = RegionText(line);
          if (LJC.HasText(regionText))
          {
            CurrentRegion = regionText;
          }

          if (!CSParser.IsDeclaration(line))
          {
            continue;
          }
          string beginStatement = CSParser.BeginStatement(lines, ref index);

          SetClass(beginStatement, hb, out string? syntax);
          if (!LJC.HasText(Name))
          {
            SetProperty(beginStatement, hb, out syntax);
          }
          if (!LJC.HasText(Name))
          {
            SetField(beginStatement, hb, out syntax);
          }
          bool hasReturn = false;
          if (!LJC.HasText(Name))
          {
            SetMethod(beginStatement, hb, out syntax, out hasReturn);
          }

          // Create the member node.
          if (LJC.HasText(Name)
            && LJC.HasText(CurrentClass))
          {
            string? summary = CSParser.Summary(lines, index);

            LJCParams paramValues = [];
            if (LJC.HasText(syntax))
            {
              paramValues = CSParser.Params(syntax, CodeParams);
            }

            var sourceValue = new LJCSourceValue(Name, summary, syntax
              , hasReturn, paramValues);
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
    /// <include file='Doc/LJCCodeXMLLib5.xml'
    ///  path='members/SetClass/*'/>
    public void SetClass(string line, Builder2 hb, out string syntax)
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
        Section = "Class";
        hb.Text("<!-- Class -->");
      }
    }

    // Get the field declaration XML.
    /// <include file='Doc/LJCCodeXMLLib5.xml'
    ///  path='members/SetField/*'/>
    public void SetField(string line, Builder2 hb, out string syntax)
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
    /// <include file='Doc/LJCCodeXMLLib5.xml'
    ///  path='members/SetMethod/*'/>
    public void SetMethod(string line, Builder2 hb, out string syntax
      , out bool hasReturn)
    {
      Name = CSParser.MethodName(line, out syntax, out hasReturn);
      if (LJC.HasText(Name)
        && LJC.HasText(CurrentClass)
        && Section != CurrentRegion)
      {
        Section = CurrentRegion;
        hb.Line();
        hb.Text($"<!-- {CurrentRegion} -->");
      }
    }

    // Get the property declaration XML.
    /// <include file='Doc/LJCCodeXMLLib5.xml'
    ///  path='members/SetProperty/*'/>
    public void SetProperty(string line, Builder2 hb, out string syntax)
    {
      Name = CSParser.PropertyName(line, out syntax);
      if (LJC.HasText(Name)
        && LJC.HasText(CurrentClass)
        && Section != CurrentRegion)
      {
        Section = CurrentRegion;
        hb.Line();
        hb.Text($"<!-- {CurrentRegion} -->");
      }
    }

    // Gets the region text.
    private string RegionText(string line)
    {
      var retText = "";

      if (line.Trim().StartsWith("#region"))
      {
        var tokens = LJCNetString.Split(line, " ");
        if (LJC.HasArrayElements(tokens)
          && tokens.Length > 1)
        {
          for (int tokenIndex = 1; tokenIndex < tokens.Length; tokenIndex++)
          {
            var token = tokens[tokenIndex];
            if (LJC.HasText(retText))
            {
              retText += " ";
            }
            retText += token;
          }
          CurrentRegion = retText;
        }
      }
      return retText;
    }
    #endregion
  }
}
