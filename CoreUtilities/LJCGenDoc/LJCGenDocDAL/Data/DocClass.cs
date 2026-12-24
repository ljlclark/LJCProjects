// Copyright(c) Lester J.Clark and Contributors.
// Licensed under the MIT License.
// DocClass.cs
using LJCNetCommon;
using System;
using System.Collections.Generic;
using LJCDBMessage;

namespace LJCGenDocDAL
{
  /// <summary>The DocClass table Data Object.</summary>
  public class DocClass : IComparable<DocClass>
  {
    #region Constructors

    // Initializes an object instance.
    /// <include path='items/DefaultConstructor/*' file='../../LJCGenDoc/Common/Data.xml'/>
    public DocClass()
    {
      ArgError = new LJCArgError("LJCGenDocDAL.DocClass");
      ChangedNames = new ChangedNames();
    }

    // The Copy constructor.
    /// <include path='items/CopyConstructor/*' file='../../LJCGenDoc/Common/Data.xml'/>
    public DocClass(DocClass item)
    {
      ArgError.MethodName = "DocClass(item)";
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
    public DocClass Clone()
    {
      var retValue = MemberwiseClone() as DocClass;
      return retValue;
    }

    // Provides the default Sort functionality.
    /// <include path='items/CompareTo/*' file='../../LJCGenDoc/Common/Data.xml'/>
    public int CompareTo(DocClass other)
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
      return $"{mSequence}){mName}";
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

    /// <summary>Gets or sets the DocAssemblyID value.</summary>
    //[Required]
    //[Column("DocAssemblyID", TypeName="smallint")]
    public Int16 DocAssemblyID
    {
      get { return mDocAssemblyID; }
      set
      {
        mDocAssemblyID = ChangedNames.Add(ColumnDocAssemblyID, mDocAssemblyID, value);
      }
    }
    private Int16 mDocAssemblyID;

    /// <summary>Gets or sets the DocClassGroupID value.</summary>
    //[Column("DocClassGroupID", TypeName="smallint")]
    public Int16 DocClassGroupID
    {
      get { return mDocClassGroupID; }
      set
      {
        mDocClassGroupID = ChangedNames.Add(ColumnDocClassGroupID, mDocClassGroupID, value);
      }
    }
    private Int16 mDocClassGroupID;

    /// <summary>Gets or sets the Name value.</summary>
    //[Required]
    //[Column("Name", TypeName="nvarchar(60")]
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

    /// <summary>Gets or sets the Description value.</summary>
    //[Required]
    //[Column("Description", TypeName="nvarchar(100")]
    public String Description
    {
      get { return mDescription; }
      set
      {
        value = LJCNetString.InitString(value);
        mDescription = ChangedNames.Add(ColumnDescription, mDescription, value);
      }
    }
    private String mDescription;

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

    /// <summary>Gets or sets the Sequence value.</summary>
    //[Required]
    //[Column("ActiveFlag", TypeName="bit")]
    public bool ActiveFlag
    {
      get { return mActiveFlag; }
      set
      {
        mActiveFlag = ChangedNames.Add(ColumnActiveFlag, mActiveFlag, value);
      }
    }
    private bool mActiveFlag;
    #endregion

    #region Class Properties

    /// <summary>Gets a reference to the ChangedNames list.</summary>
    public ChangedNames ChangedNames { get; private set; }

    // Gets or sets the ArgError object.
    private LJCArgError ArgError { get; set; }
    #endregion

    #region Class Data

    /// <summary>The table name.</summary>
    public static string TableName = "DocClass";

    /// <summary>The ID column name.</summary>
    public static string ColumnID = "ID";

    /// <summary>The DocAssemblyID column name.</summary>
    public static string ColumnDocAssemblyID = "DocAssemblyID";

    /// <summary>The DocClassGroupID column name.</summary>
    public static string ColumnDocClassGroupID = "DocClassGroupID";

    /// <summary>The Name column name.</summary>
    public static string ColumnName = "Name";

    /// <summary>The Description column name.</summary>
    public static string ColumnDescription = "Description";

    /// <summary>The Sequence column name.</summary>
    public static string ColumnSequence = "Sequence";

    /// <summary>The ActiveFlag column name.</summary>
    public static string ColumnActiveFlag = "ActiveFlag";

    /// <summary>The Description maximum length.</summary>
    public static int LengthDescription = 100;

    /// <summary>The Name maximum length.</summary>
    public static int LengthName = 60;
    #endregion
  }

  #region Comparers

  /// <summary>Sort and search on Name value.</summary>
  public class DocClassUniqueComparer : IComparer<DocClass>
  {
    // Compares two objects.
    /// <include path='items/Compare/*' file='../../LJCGenDoc/Common/Data.xml'/>
    public int Compare(DocClass x, DocClass y)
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
