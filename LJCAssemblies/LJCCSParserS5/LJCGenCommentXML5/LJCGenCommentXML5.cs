// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// LJCGenCommentXML5.cs
using LJCCSParser5;
using LJCNetCommon5;

namespace LJCGenCommentXML5
{
  // Provides method to generate a comment XML file from source code.
  /// <include file='Doc/LJCGenCommentXML.xml'
  ///  path='members/LJCGenCommentXML/*'/>
  public class LJCGenCommentXML
  {
    #region Properties

    // The C# parser object.
    /// <include file='Doc/LJCGenCommentXML.xml'
    ///  path='members/CSParser/*'/>
    public LJCCSParser CSParser { get; set; }
    #endregion

    #region Constructor Methods

    // Initializes an object instance.
    /// <include file='Doc/LJCGenCommentXML.xml'
    ///  path='members/Constructor/*'/>
    public LJCGenCommentXML()
    {
      CSParser = new LJCCSParser();
    }
    #endregion

    #region Methods

    // Generates the comment XML text.
    /// <include file='Doc/LJCGenCommentXML.xml'
    ///  path='members/GenXML/*'/>
    public string GenXML(string sourceFileSpec)
    {
      string retXML = "";

      while (true)
      {
        if (!File.Exists(sourceFileSpec))
        {
          break;
        }

        var lines = File.ReadAllLines(sourceFileSpec);

        // Process source lines.
        for (int index = 0; index < lines.Length; index++)
        {
          var line = lines[index];

          if (!LJCCSParser.IsDeclaration(line))
          {
            continue;
          }

          string? name;
          string summary;
          LJCParams parms = [];
          LJC.HasListItems(parms); // Testing
          while (true)
          {
            string beginStatement = LJCCSParser.BeginStatement(lines
              , ref index);

            // Get the name, syntax and summary with CSParser.
            name = CSParser.ClassName(beginStatement, out string syntax);
            if (LJC.HasText(name))
            {
              summary = LJCCSParser.Summary(lines, index);
              LJC.HasText(syntax); // Testing
              LJC.HasText(summary); // Testing
              break;
            }

            // Get the name, syntax, summary and params with CSParser.
            name = CSParser.MethodName(beginStatement, out syntax
              , out bool hasReturn);
            if (LJC.HasText(name))
            {
              summary = LJCCSParser.Summary(lines, index);
              parms = LJCCSParser.Params(syntax, []);
              LJC.HasText(syntax); // Testing
              if (hasReturn) { }; // testing
              LJC.HasText(summary); // Testing
              LJC.HasListItems(parms); // Testing
              break;
            }

            // Get the name, syntax and summary with CSParser.
            name = CSParser.PropertyName(beginStatement, out syntax);
            if (LJC.HasText(name))
            {
              summary = LJCCSParser.Summary(lines, index);
              LJC.HasText(syntax); // Testing
              LJC.HasText(summary); // Testing
              break;
            }

            // Get the name, syntax and summary with CSParser.
            name = CSParser.FieldName(beginStatement, out syntax);
            if (LJC.HasText(name))
            {
              summary = LJCCSParser.Summary(lines, index);
              LJC.HasText(syntax); // Testing
              LJC.HasText(summary); // Testing
              break;
            }
            break;
          }
        }
      }
      return retXML;
    }
    #endregion
  }
}
