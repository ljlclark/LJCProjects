// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// LJCCodeXML5.cs
using LJCCodeXMLLib5;
using LJCCSParser5;
using LJCNetCommon5;
using CSParser = LJCCSParser5.LJCCSParser;

namespace LJCCodeXML5
{
  // Provides methods to generate XML files.
  /// <include file='Doc/LJCCodeXML5.xml'
  ///  path='members/LJCCodeXML/*'/>
  public class LJCCodeXML
  {
    #region Static Methods

    // Creates the file list.
    /// <include file='Doc/LJCCodeXML5.xml'
    ///  path='members/FileList/*'/>
    public static List<string> FileList(string filePath, string pattern)
    {
      List<string> retList = [];

      // Create the file list.
      if (File.Exists(filePath))
      {
        retList.Add(filePath);
      }
      if (Directory.Exists(filePath))
      {
        var fileNames = Directory.GetFiles(filePath, pattern);
        retList = [.. fileNames];
      }
      return retList;
    }
    #endregion

    #region Properties

    // Gets or sets the create code XML library object.
    private LJCCodeXMLLib CodeXMLLib { get; set; }

    // Gets or sets the lookup params.
    private LJCParams LookupParams { get; set; } = null!;
    #endregion

    #region Constructor Methods

    // Initializes an object instance.
    /// <include file='Doc/LJCCodeXML5.xml'
    ///  path='members/Constructor/*'/>
    public LJCCodeXML()
    {
      //LookupParams = CSParser.LookupParams();
      LookupParams = [];
      LookupParams.LoadFile();
      CodeXMLLib = new LJCCodeXMLLib(LookupParams);
    }
    #endregion

    #region Methods

    // Creates the XML string.
    /// <include file='Doc/LJCCodeXML5.xml'
    ///  path='members/CreateFiles/*'/>
    public bool CreateFiles(List<string> fileSpecs, string? outputFolder)
    {
      var retValue = false;

      foreach (var fileSpec in fileSpecs)
      {
        var xml = CodeXMLLib.CreateXML(fileSpec);

        // Create the XML file name.
        var xmlFileName = Path.GetFileNameWithoutExtension(fileSpec);
        string xmlFileSpec = "";
        if (LJC.HasText(outputFolder))
        {
          xmlFileSpec += $@"{outputFolder}\";
        }
        xmlFileSpec += $"{xmlFileName}.xml";

        if (File.Exists(xmlFileSpec))
        {
          retValue = true;
          Console.WriteLine($"File {xmlFileSpec} already exists.");
        }
        File.WriteAllText(xmlFileSpec, xml);
      }
      return retValue;
    }
    #endregion
  }
}
