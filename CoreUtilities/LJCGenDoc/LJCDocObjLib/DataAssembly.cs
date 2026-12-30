// Copyright(c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// DataAssembly.cs
using LJCDocXMLObjLib;
using LJCGenDocDAL;
using LJCNetCommon;
using System;
using System.Collections.Generic;
using System.IO;

namespace LJCDocObjLib
{
  // Represents the Assembly documentation data.
  /// <include path='items/DataAssembly/*' file='Doc/DataAssembly.xml'/>
  public class DataAssembly : IComparable<DataAssembly>
  {

    #region Data Properties

    /// <summary>Gets or sets the DataTypes list.</summary>
    public List<DataType> DataTypes { get; set; }

    /// <summary>Gets or sets the assembly description.</summary>
    public string Description { get; set; }

    /// <summary>Gets or sets the assembly page image.</summary>
    public string MainImage { get; set; }

    /// <summary>Gets or sets the Assembly Name value.</summary>
    public string Name { get; set; }
    #endregion

    #region Class Properties

    /// <summary>Gets or sets the LJCAssemblyReflect object.</summary>
    public LJCAssemblyReflect AssemblyReflect { get; private set; }

    /// <summary>Gets or sets the DataRoot value.</summary>
    public DataRoot DataRoot { get; private set; }

    // Gets or sets the Doc value.
    /// <include file='Doc/DataAssembly.xml'
    ///  path='items/Doc/*'/>
    public Doc Doc { get; private set; }

    // Gets or sets the available classes.
    /// <include file='Doc/DataAssembly.xml'
    ///  path='items/ActiveClasses/*'/>
    public DocClasses ActiveClasses { get; set; }

    /// <summary>Gets or sets the XML file specification.</summary>
    public string XmlFileSpec { get; private set; }
    #endregion
    #region Constructors

    /// <summary>Initializes an object instance.</summary>
    public DataAssembly()
    {
    }

    // Initializes an object instance.
    /// <include path='items/DataAssemblyC/*' file='Doc/DataAssembly.xml'/>
    public DataAssembly(DataRoot dataRoot, string xmlFileName
      , string description, DocClasses activeClasses
      , string mainImage = null)
    {
      bool isHtml = false;
      bool success = true;

      // *** Add ***
      ActiveClasses = activeClasses;
      DataRoot = dataRoot;
      if (!LJC.HasText(xmlFileName))
      {
        success = false;
      }

      if (success)
      {
        // Check if assembly file is HTML.
        isHtml = ".html" == Path.GetExtension(xmlFileName).ToLower();
        if (!isHtml)
        {
          // Check if assembly XML file exists.
          if (!File.Exists(xmlFileName))
          {
            success = false;
            string errorText = $"{DateTime.Now} - File '{xmlFileName}'"
              + " was not found.\r\n";
            File.AppendAllText("LJCDocObjLib.log", errorText);
          }
        }
      }

      if (success)
      {
        if (!isHtml)
        {
          // Create the AssemblyReflect reference.
          XmlFileSpec = xmlFileName;
          AssemblyReflect = GetAssemblyReflect(XmlFileSpec);
          Doc = LJC.XmlDeserialize(typeof(Doc), xmlFileName) as Doc;
        }
        if (success)
        {
          if (isHtml)
          {
            Name = Path.GetFileNameWithoutExtension(xmlFileName);
          }
          else
          {
            Name = Doc.DocAssembly.Name;
          }
          Description = description;
          MainImage = mainImage;
          if (!isHtml)
          {
            CreateTypesData();
          }
        }
      }
    }
    #endregion

    #region Methods

    // The object string identifier.
    /// <include path='items/ToString/*' file='../../LJCGenDoc/Common/Data.xml'/>
    public override string ToString()
    {
      string retValue;

      retValue = $"{Name}";
      return retValue;
    }

    // Provides the default Sort functionality.
    /// <include path='items/CompareTo/*' file='../../LJCGenDoc/Common/Data.xml'/>
    public int CompareTo(DataAssembly other)
    {
      int retValue;

      if (null == other)
      {
        retValue = 1;
      }
      else
      {
        // Not case sensitive.
        retValue = string.Compare(Name, other.Name, true);
      }
      return retValue;
    }

    // Creates the child class/type data.
    /// <include path='items/CreateTypesData/*' file='Doc/DataAssembly.xml'/>
    public void CreateTypesData()
    {
      var docTypeMembers = Doc.GetTypes();
      DataTypes = new List<DataType>();
      foreach (DocMember docTypeMember in docTypeMembers)
      {
        // *** Begin ***
        var name = Doc.GetMemberName(docTypeMember.Name);
        var docClass = ActiveClasses.LJCSearchUnique(name);
        // *** End ***
        if (docClass != null)
        {
          DataTypes.Add(new DataType(this, docTypeMember, AssemblyReflect));
        }
      }
    }

    // Get the AssemblyReflect object.
    /// <include path='items/GetAssemblyReflect/*' file='Doc/DataAssembly.xml'/>
    public LJCAssemblyReflect GetAssemblyReflect(string xmlFileSpec)
    {
      string assemblyFileSpec;
      string fileSpecFolder;
      string fileSpecRoot;
      LJCAssemblyReflect retValue = null;

      if (!xmlFileSpec.Contains(@"\"))
      {
        fileSpecFolder = null;
      }
      else
      {
        fileSpecFolder = Path.GetDirectoryName(xmlFileSpec) + @"\";
      }
      string fileName = Path.GetFileNameWithoutExtension(xmlFileSpec);
      if (fileSpecFolder != null)
      {
        fileSpecRoot = Path.Combine(fileSpecFolder, fileName);
      }
      else
      {
        fileSpecRoot = fileName;
      }
      assemblyFileSpec = $"{fileSpecRoot}.exe";
      if (!File.Exists(assemblyFileSpec))
      {
        assemblyFileSpec = $"{fileSpecRoot}.dll";
      }
      if (File.Exists(assemblyFileSpec))
      {
        retValue = new LJCAssemblyReflect();
        retValue.SetAssembly(assemblyFileSpec);
      }
      return retValue;
    }
    #endregion
  }

  #region Comparers

  /// <summary>Sort and search on Name value.</summary>
  public class DataAssemblyComparer : IComparer<DataAssembly>
  {
    // Compares two objects.
    /// <include path='items/Compare/*' file='../../LJCGenDoc/Common/Data.xml'/>
    public int Compare(DataAssembly x, DataAssembly y)
    {
      int retValue;

      retValue = LJC.CompareNull(x, y);
      if (-2 == retValue)
      {
        retValue = LJC.CompareNull(x.Description, y.Description);
        if (-2 == retValue)
        {
          // Not case sensitive.
          retValue = string.Compare(x.Description, y.Description, true);
        }
      }
      return retValue;
    }
  }
  #endregion
}
