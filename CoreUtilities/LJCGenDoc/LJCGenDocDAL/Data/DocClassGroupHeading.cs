// Copyright(c) Lester J.Clark and Contributors.
// Licensed under the MIT License.
// DocClassGroupHeading.cs
using LJCNetCommon;
using System;
using System.Collections.Generic;
using LJCDBMessage;

namespace LJCGenDocDAL
{
  /// <summary>The DocClassGroupHeading table Data Object.</summary>
  public class DocClassGroupHeading : IComparable<DocClassGroupHeading>
  {
    #region Constructors

    // Initializes an object instance.
    /// <include path='items/DefaultConstructor/*' file='../../LJCGenDoc/Common/Data.xml'/>
    public DocClassGroupHeading()
    {
      ArgError = new LJCArgError("LJCGenDocDAL.DocClassGroupHeading");
      ChangedNames = new ChangedNames();
    }

    // The Copy constructor.
    /// <include path='items/CopyConstructor/*' file='../../LJCGenDoc/Common/Data.xml'/>
    public DocClassGroupHeading(DocClassGroupHeading item)
    {
      ArgError.MethodName = "DocClassGroupHeading(item)";
      if (item != null
        && item.ID <= 0)
      {
        ArgError.Add("item.ID must be greater than zero.");
      }
      LJCNetString.ThrowArgError(ArgError.ToString());

      ChangedNames = new ChangedNames();
      ID = item.ID;
    }
    #endregion

    #region Data Methods

    // Creates and returns a clone of this object.
    /// <include path='items/Clone/*' file='../../LJCGenDoc/Common/Data.xml'/>
    public DocClassGroupHeading Clone()
    {
      var retValue = MemberwiseClone() as DocClassGroupHeading;
      return retValue;
    }

    // Provides the default Sort functionality.
    /// <include path='items/CompareTo/*' file='../../LJCGenDoc/Common/Data.xml'/>
    public int CompareTo(DocClassGroupHeading other)
    {
      int retValue;

      if (null == other)
      {
        // This value is greater than null.
        retValue = 1;
      }
      else
      {
        // Case sensitive.
        retValue = ID.CompareTo(other.ID);
      }
      return retValue;
    }

    // The object string identifier.
    /// <include path='items/ToString/*' file='../../LJCGenDoc/Common/Data.xml'/>
    public override string ToString()
    {
      // $"{mSequence}){mName}:{mID}-{mValue}"
      return $"{mSequence}){mHeading}";
    }
    #endregion

    #region Data Properties

    // Update ChangedNames.Add() statements to "Property" constant
    // if property was renamed.

    /// <summary>Gets or sets the ID value.</summary>
    //[Required]
    //[Column("ID", TypeName="smallint")]
    public Int16 ID
    {
      get { return mID; }
      set
      {
        mID = ChangedNames.Add(ColumnID, mID, value);
      }
    }
    private Int16 mID;

    /// <summary>Gets or sets the Heading value.</summary>
    //[Required]
    //[Column("Name", TypeName="nvarchar(60)")]
    public String Name
    {
      get { return mName; }
      set
      {
        value = LJCNetString.InitString(value);
        mName = ChangedNames.Add(ColumnName, mName, value);
      }
    }
    private String mName;

    /// <summary>Gets or sets the Heading value.</summary>
    //[Required]
    //[Column("Heading", TypeName="nvarchar(100)")]
    public String Heading
    {
      get { return mHeading; }
      set
      {
        value = LJCNetString.InitString(value);
        mHeading = ChangedNames.Add(ColumnHeading, mHeading, value);
      }
    }
    private String mHeading;

    /// <summary>Gets or sets the Sequence value.</summary>
    //[Required]
    //[Column("Sequence", TypeName="smallint")]
    public Int16 Sequence
    {
      get { return mSequence; }
      set
      {
        mSequence = ChangedNames.Add(ColumnSequence, mSequence, value);
      }
    }
    private Int16 mSequence;
    #endregion

    #region Class Properties

    /// <summary>Gets a reference to the ChangedNames list.</summary>
    public ChangedNames ChangedNames { get; private set; }

    // Gets or sets the ArgError object.
    private LJCArgError ArgError { get; set; }
    #endregion

    #region Class Data

    /// <summary>The table name.</summary>
    public static string TableName = "DocClassGroupHeading";

    /// <summary>The ID column name.</summary>
    public static string ColumnID = "ID";

    /// <summary>The Name column name.</summary>
    public static string ColumnName = "Name";

    /// <summary>The Heading column name.</summary>
    public static string ColumnHeading = "Heading";

    /// <summary>The Sequence column name.</summary>
    public static string ColumnSequence = "Sequence";

    /// <summary>The Heading maximum length.</summary>
    public static int LengthHeading = 100;
    #endregion
  }

  #region Comparers

  /// <summary>Sort and search on Name value.</summary>
  public class DocClassGroupHeadingUniqueComparer : IComparer<DocClassGroupHeading>
  {
    // Compares two objects.
    /// <include path='items/Compare/*' file='../../LJCGenDoc/Common/Data.xml'/>
    public int Compare(DocClassGroupHeading x, DocClassGroupHeading y)
    {
      int retValue;

      retValue = LJC.CompareNull(x, y);
      if (-2 == retValue)
      {
        retValue = LJC.CompareNull(x.Name, y.Name);
        if (-2 == retValue)
        {
          // Not case sensitive.
          retValue = string.Compare(x.Name, y.Name, true);
        }
      }
      return retValue;
    }
  }
  #endregion
}
