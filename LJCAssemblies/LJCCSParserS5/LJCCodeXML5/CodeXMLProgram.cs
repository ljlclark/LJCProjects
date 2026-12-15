using LJCCodeXMLLib5;
using LJCNetCommon5;

namespace LJCCodeXML5
{
  internal class CodeXMLProgram
  {
    static void Main(string[] args)
    {
      // Testing
      if (!LJC.HasArrayElements(args))
      {
        args = new string[2];
        args[0] = @"..\..\..\..\LJCCSParser5";
        //args[0] = @"..\..\..\..\LJCCSParser5\LJCCSParser5.cs";
        args[1] = "*.cs";
      }

      while (true)
      {
        if (!LJC.HasArrayElements(args)
          || args.Length < 2)
        {
          Console.WriteLine("Syntax: LJCCodeXML5 fileSpec *.cs");
          Console.WriteLine("Press the ENTER key to continue...");
          Console.ReadLine();
          break;
        }

        // Folder ends with \.
        if (!args[0].EndsWith(args[1])
          && !args[0].EndsWith('\\'))
        {
          args[0] += @"\";
        }

        // Create the folder.
        var docFolder = Path.GetDirectoryName(args[0]);
        docFolder += @"\DocOutput\";
        LJCNetFile.CreateFolder(docFolder);

        // Create the file list.
        List<string>? files = [];
        if (File.Exists(args[0]))
        {
          files.Add(args[0]);
        }
        if (Directory.Exists(args[0]))
        {
          var fileNames = Directory.GetFiles(args[0], "*.cs");
          //files = fileNames.ToList();
          files = [.. fileNames];
        }

        // Process the files.
        var codeXML = new LJCCodeXMLLib();
        foreach (var file in files)
        {
          var xml = codeXML.CreateXML(file);

          // Create the XML file name.
          var xmlFileName = Path.GetFileNameWithoutExtension(file);
          var xmlFileSpec = $@"{docFolder}\{xmlFileName}.xml";

          // Increment file name.
          //var index = 0;
          //while (File.Exists(xmlFileSpec))
          //{
          //  index++;
          //  xmlFileSpec = $@"{docFolder}\{xmlFileName}{index}.xml";
          //}

          if (File.Exists(xmlFileSpec))
          {
            Console.WriteLine($"File {xmlFileSpec} already exists.");
          }

          File.WriteAllText(xmlFileSpec, xml);
        }
        break;
      }
    }
  }
}
