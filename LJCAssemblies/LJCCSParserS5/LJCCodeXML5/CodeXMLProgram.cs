// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// CodeXMLProgram.cs
using LJCCodeXMLLib5;
using LJCNetCommon5;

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

      while (true)
      {
        if (IsShowSyntax(args))
        {
          break;
        }
        SetVars(args, out string? filePath, out string pattern
          , out string docOutput);

        // Create the folder.
        var docFolder = Path.GetDirectoryName(filePath);
        docFolder += $@"\{docOutput}\";
        LJCNetFile.CreateFolder(docFolder);

        // Create the file list.
        List<string> files = [];
        if (File.Exists(filePath))
        {
          files.Add(filePath);
        }
        if (Directory.Exists(filePath))
        {
          var fileNames = Directory.GetFiles(filePath, pattern);
          files = [.. fileNames];
        }

        // Process the files.
        var exists = false;
        var codeXML = new LJCCodeXMLLib();
        foreach (var file in files)
        {
          var xml = codeXML.CreateXML(file);

          // Create the XML file name.
          var xmlFileName = Path.GetFileNameWithoutExtension(file);
          var xmlFileSpec = $@"{docFolder}\{xmlFileName}.xml";
          //var xmlFileSpec = IncrementNameIndex(xmlFileName, docFolder);

          if (File.Exists(xmlFileSpec))
          {
            Console.WriteLine($"File {xmlFileSpec} already exists.");
            exists = true;
          }
          File.WriteAllText(xmlFileSpec, xml);
        }
        if (exists)
        {
          Console.ReadKey();
        }
        break;
      }
    }

    // Increments the file name index.
    private static string IncrementNameIndex(string fileName, string docFolder)
    {
      var retFileSpec = $@"{docFolder}\{fileName}.xml";

      var index = 0;
      while (File.Exists(retFileSpec))
      {
        index++;
        retFileSpec = $@"{docFolder}\{fileName}{index}.xml";
      }
      return retFileSpec;
    }

    // Checks the args syntax.
    private static bool IsShowSyntax(string[] args)
    {
      var retShow = false;

      while (true)
      {
        if (!SetVars(args, out string? _, out string _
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
    private static bool SetVars(string[] args, out string? filePath
      , out string pattern, out string docFolder)
    {
      var retValue = false;

      filePath = null;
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
