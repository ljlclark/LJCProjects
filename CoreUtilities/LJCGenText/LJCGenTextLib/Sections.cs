// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// Sections.cs
using LJCNetCommon;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

namespace LJCGenTextLib
{
  // Represents a collection of Section objects.
  /// <include file='Doc/Sections.xml'
  ///  path='items/Sections/*'/>
  [XmlRoot("Sections")]
  public class Sections : List<Section>
  {
    #region Static Functions

    // Deserializes from the specified XML file.
    /// <include file='../../LJCGenDoc/Common/Collection.xml'
    ///  path='items/LJCDeserialize/*'/>
    public static Sections LJCDeserialize(string fileSpec = null)
    {
      Sections retValue;

      if (!LJC.HasText(fileSpec))
      {
        fileSpec = LJCDefaultFileName;
      }
      if (!File.Exists(fileSpec))
      {
        string errorText = $"File '{fileSpec}' was not found.";
        throw new FileNotFoundException(errorText);
      }
      else
      {
        retValue = LJC.XmlDeserialize(typeof(Sections)
          , fileSpec) as Sections;
      }
      return retValue;
    }
    #endregion

    #region Constructors

    // Initializes an object instance.
    /// <include file='../../LJCGenDoc/Common/Data.xml'
    ///  path='items/DefaultConstructor/*'/>
    public Sections()
    {
      mPrevCount = -1;
    }
    #endregion

    #region Methods

    // Creates the Section object with the supplied values
    /// <include file='Doc/Sections.xml'
    ///  path='items/Add/*'/>
    public Section Add(string name)
    {
      Section retValue = null;

      if (LJC.HasText(name))
      {
        retValue = Retrieve(name);
        if (null == retValue)
        {
          retValue = new Section(name);
          Add(retValue);
        }
      }
      return retValue;
    }

    // Retrieve the collection element with name.
    /// <include file='../../LJCGenDoc/Common/Collection.xml'
    ///  path='items/LJCSearchName/*'/>
    public Section Retrieve(string name)
    {
      Section section;
      int index;
      Section retValue = null;

      if (Count != mPrevCount)
      {
        mPrevCount = Count;
        Sort();
      }

      section = new Section(name);
      index = BinarySearch(section);
      if (index > -1)
      {
        retValue = this[index];
      }
      return retValue;
    }

    // Serializes the collection to a file.
    /// <include file='../../LJCGenDoc/Common/Collection.xml'
    ///  path='items/LJCSerialize/*'/>
    public void LJCSerialize(string fileSpec = null)
    {
      if (!LJC.HasText(fileSpec))
      {
        fileSpec = LJCDefaultFileName;
      }
      LJC.XmlSerialize(GetType(), this, null, fileSpec);
    }

    // Serializes the collection to a string.
    /// <include file='../../LJCGenDoc/Common/Collection.xml'
    ///  path='items/LJCSerializeToString/*'/>
    public string LJCSerializeToString()
    {
      string retValue;

      retValue = LJC.XmlSerializeToString(GetType(), this, null);
      return retValue;
    }
    #endregion

    #region Properties

    // Gets the Default File Name.
    /// <include file='../../LJCGenDoc/Common/Collection.xml'
    ///  path='items/LJCDefaultFileName/*'/>
    [XmlIgnore()]
    public static string LJCDefaultFileName
    {
      get { return "Sections.xml"; }
    }
    #endregion

    #region Class Data

    private int mPrevCount;
    #endregion
  }
}
