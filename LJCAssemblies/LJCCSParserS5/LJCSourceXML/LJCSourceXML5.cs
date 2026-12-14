// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// LJCSourceXML5.cs
using LJCCSParser5;
using LJCNetCommon5;
using System.Xml.Linq;
using static System.Collections.Specialized.BitVector32;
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

    // The C# source parser.
    private CSParser CSParser { get; set; }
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

        string? currentClass = "";
        string? section = "";
        string text;

        hb.Begin("members");
        var lines = File.ReadAllLines(sourceFileSpec);
        for (int index = 0; index < lines.Length; index++)
        {
          var line = lines[index];
          if (!CSParser.IsDeclaration(line))
          {
            continue;
          }

          string? name = "";
          string xml;
          string syntax = "";
          if (!LJC.HasText(name))
          {
            GetClass(line, ref name, ref currentClass, ref section, out xml
              , out syntax);
            if (LJC.HasText(xml))
            {
              hb.Text(xml);
            }
          }

          if (!LJC.HasText(name))
          {
            GetProperty(line, ref name, ref currentClass, ref section, out xml
              , out syntax);
            if (LJC.HasText(xml))
            {
              hb.Text(xml);
            }
          }

          if (!LJC.HasText(name))
          {
            GetField(line, ref name, ref currentClass, ref section, out xml
              , out syntax);
            if (LJC.HasText(xml))
            {
              hb.Text(xml);
            }
          }

          if (!LJC.HasText(name))
          {
            GetMethod(line, ref name, ref currentClass, ref section, out xml
              , out syntax);
            if (LJC.HasText(xml))
            {
              hb.Text(xml);
            }
          }

          // Get the name, syntax, summary and params with CSParser.
          if (LJC.HasText(name)
              && LJC.HasText(currentClass))
          {
            string? summary = CSParser.Summary(lines, index);
            var parameters = CSParser.Params(syntax);
            var sourceValue = new LJCSourceValue(name, summary, syntax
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
    public void GetClass(string line, ref string? name, ref string currentClass
      , ref string section, out string outXML, out string syntax)
    {
      outXML = "";
      syntax = "";

      name = CSParser.ClassName(line, out syntax);
      if (LJC.HasText(name)
        && section != "Class")
      {
        currentClass = name;
        if (LJC.HasText(section))
        {
          outXML = "\r\n";
        }
        section = "Class";
        outXML += "<!-- Class -->";
      }
    }

    // Get the property declaration XML.
    public void GetProperty(string line, ref string? name, ref string currentClass
      , ref string section, out string outXML, out string syntax)
    {
      outXML = "";
      syntax = "";

      name = CSParser.PropertyName(line, out syntax);
      if (LJC.HasText(name)
        && LJC.HasText(currentClass)
        && section != "Properties")
      {
        section = "Properties";
        outXML = "\r\n";
        outXML += "<!-- Properties -->";
      }
    }

    // Get the field declaration XML.
    public void GetField(string line, ref string? name, ref string currentClass
      , ref string section, out string outXML, out string syntax)
    {
      outXML = "";
      syntax = "";

      name = CSParser.FieldName(line, out syntax);
      if (LJC.HasText(name)
        && LJC.HasText(currentClass)
        && section != "Fields")
      {
        section = "Fields";
        outXML = "\r\n";
        outXML += "<!-- Fields -->";
      }
    }

    // Get the method declaration XML.
    public void GetMethod(string line, ref string? name, ref string currentClass
      , ref string section, out string outXML, out string syntax)
    {
      outXML = "";
      syntax = "";

      name = CSParser.MethodName(line, out syntax);
      if (LJC.HasText(name)
        && LJC.HasText(currentClass)
        && section != "Methods")
      {
        section = "Methods";
        outXML = "\r\n";
        outXML += "<!-- Methods -->";
      }
    }
    #endregion
  }
}
