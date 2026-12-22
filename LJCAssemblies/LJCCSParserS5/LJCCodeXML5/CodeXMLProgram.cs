// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// CodeXMLProgram.cs
using LJCNetCommon5;
using CodeXML = LJCCodeXML5.LJCCodeXML;

namespace LJCCodeXML5
{
  // Provides classes to create Code XML files.
  internal class CodeXMLProgram
  {
    // The entry method.
    static void Main(string[] args)
    {
      // Create default current folder.
      if (!LJC.HasArrayElements(args))
      {
        args = new string[1];
        args[0] = Directory.GetCurrentDirectory();
      }

      // Testing
      //if (!LJC.HasArrayElements(args))
      //{
      //  args = new string[3];
      //  args[0] = @"..\..\..\..\LJCCSParser5";
      //  //args[0] = @"..\..\..\..\LJCCSParser5\LJCCSParser5.cs";
      //  args[1] = "*.cs";
      //}

      if (!IsShowSyntax(args))
      {
        SetVars(args, out string filePath, out string pattern
          , out string docOutput);

        // Create the doc folder.
        var docFolder = Path.GetDirectoryName(filePath);
        docFolder += $@"\{docOutput}\";
        LJCNetFile.CreateFolder(docFolder);

        // Write the XML file(s).
        var codeXML = new CodeXML();
        var files = CodeXML.FileList(filePath, pattern);
        if (codeXML.CreateFiles(files, docFolder))
        {
          Console.ReadKey();
        }
      }
    }

    // Checks the args syntax.
    private static bool IsShowSyntax(string[] args)
    {
      var retShow = false;

      while (true)
      {
        if (!SetVars(args, out string _, out string _
          , out string docOutput))
        {
          retShow = true;
          break;
        }

        if (LJC.HasText(docOutput))
        {
          var firstIndex = docOutput.LastIndexOf(".\\");
          var lastIndex = docOutput.LastIndexOf('.');
          if (-1 == firstIndex)
          {
            firstIndex = lastIndex;
          }
          if (lastIndex > firstIndex)
          {
            Console.Write($"Doc output subfolder \"{docOutput}\" must not have");
            Console.WriteLine(" an extention");
            retShow = true;
            break;
          }
        }
        break;
      }

      if (retShow)
      {
        Console.Write("Syntax: LJCCodeXML5 {fileSpec|folderPath} pattern");
        Console.WriteLine(" [DocOutput]");
        Console.ReadKey();
      }
      return retShow;
    }

    // Sets the variable values.
    private static bool SetVars(string[] args, out string filePath
      , out string pattern, out string docFolder)
    {
      var retValue = false;

      filePath = "";
      pattern = "*.cs";
      docFolder = "DocOutput";

      while (true)
      {
        if (!LJC.HasArrayElements(args)
          || args.Length < 1
          || args.Length > 3)
        {
          break;
        }

        var path = args[0];
        if (File.Exists(path))
        {
          filePath = path;
        }

        if (!LJC.HasText(filePath)
          && Directory.Exists(path))
        {
          filePath = path;
          if (!filePath.EndsWith('\\'))
          {
            filePath += "\\";
          }
        }

        if (args.Length > 1)
        {
          pattern = args[1];
        }

        if (3 == args.Length
          && LJC.HasText(args[2]))
        {
          docFolder = args[2];
        }
        retValue = true;
        break;
      }
      return retValue;
    }
  }
}
