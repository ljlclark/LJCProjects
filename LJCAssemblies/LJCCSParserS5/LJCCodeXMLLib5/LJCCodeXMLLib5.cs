// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// LJCCodeXML5.cs
using LJCCSParser5;
using LJCNetCommon5;
using Builder2 = LJCNetCommon5.LJCHTMLBuilder2;
using CSParser = LJCCSParser5.LJCCSParser;

// CodeXML - Include XML Comments
// DocXML - Documentation XML
// DataXML - Data XML
// GenXML - Generator XML
namespace LJCCodeXMLLib5
{
  // Provides methods for create XML comments from C# source.
  /// <include file='Doc/LJCCodeXML.xml'
  ///  path='members/LJCCodeXML/*'/>
  public class LJCCodeXMLLib
  {
    #region Static Methods

    // Uses the XML comment values to create an XML member node.
    /// <include file='Doc/LJCCodeXML.xml'
    ///  path='members/MemberNode/*'/>
    private static string MemberNode(LJCSourceValue value, int indent)
    {
      var retNode = "";

      if (LJC.HasText(value.Name))
      {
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
            var parameter = LJC.XmlEncode(param);
            attribs.Reset("name", parameter!);
            hb.Create("param", null, attribs);
          }
        }

        if (LJC.HasText(value.Syntax))
        {
          hb.Begin("syntax");
          var syntaxValue = LJC.XmlEncode(value.Syntax);
          hb.Text(syntaxValue!);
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

    /// <include file='Doc/LJCCodeXML.xml'
    ///  path='members/Constructor/*'/>
    public LJCCodeXMLLib()
    {
      CSParser = new CSParser();
    }
    #endregion

    #region Methods

    // Creates an XML comment file string.
    /// <include file='Doc/LJCCodeXML.xml'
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
          if (!CSParser.IsDeclaration(line))
          {
            continue;
          }

          //Name = null;
          SetClass(line, hb, out string? syntax);
          if (!LJC.HasText(Name))
          {
            SetProperty(line, hb, out syntax);
          }
          if (!LJC.HasText(Name))
          {
            SetField(line, hb, out syntax);
          }
          if (!LJC.HasText(Name))
          {
            SetMethod(line, hb, out syntax);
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

    // Get the property declaration XML.
    public void SetProperty(string line, Builder2 hb, out string syntax)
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
    public void SetMethod(string line, Builder2 hb, out string syntax)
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

    // Sets mVarList.
    private void SetVarNames()
    {
      Add("LJCCSParser");
      Add("int", "index");
      Add("string", "name");
      Add("string", "text");
      Sort();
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
