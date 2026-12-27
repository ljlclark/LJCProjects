// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// ViewJoin.cs
using LJCDBClientLib;
using LJCDBMessage;
using LJCNetCommon;
using System;

namespace LJCDBViewDAL
{
	/// <summary>The ViewJoin table Data Record.</summary>
	public class ViewJoin : IComparable<ViewJoin>
	{
    #region Constructors

    // Initializes an object instance.
    /// <include file='../../../CoreUtilities/LJCGenDoc/Common/Data.xml'
    ///  path='items/DefaultConstructor/*'/>
    public ViewJoin()
		{
			ChangedNames = new ChangedNames();
		}
    #endregion

    #region Data Methods

    // Creates and returns a clone of this object.
    /// <include file='../../../CoreUtilities/LJCGenDoc/Common/Data.xml'
    ///  path='items/Clone/*'/>
    public ViewJoin Clone()
    {
      var retValue = MemberwiseClone() as ViewJoin;
      return retValue;
    }

    // The object string identifier.
    /// <include file='../../../CoreUtilities/LJCGenDoc/Common/Data.xml'
    ///  path='items/ToString/*'/>
    public override string ToString()
		{
			return mJoinTableName;
		}

    // Provides the default Sort functionality.
    /// <include file='../../../CoreUtilities/LJCGenDoc/Common/Data.xml'
    ///  path='items/CompareTo/*'/>
    public int CompareTo(ViewJoin other)
		{
			int retValue;

			if (null == other)
			{
				retValue = 1;
			}
			else
			{
				// Not case sensitive.
				retValue = string.Compare(JoinTableName, other.JoinTableName, true);
			}
			return retValue;
		}
		#endregion

		#region Data Properties

		// Update ChangedNames.Add() statements to "Property" constant
		// if property was renamed.

		/// <summary>Gets or sets the ID value.</summary>
		//[Required]
		//[Column("ID", TypeName="int")]
		public Int32 ID
		{
			get { return mID; }
			set
			{
				mID = ChangedNames.Add(ColumnID, mID, value);
			}
		}
		private Int32 mID;

		/// <summary>Gets or sets the ViewDataID value.</summary>
		//[Required]
		//[Column("ViewDataID", TypeName="int")]
		public long ViewDataID
		{
			get { return mViewDataID; }
			set
			{
				mViewDataID = ChangedNames.Add(ColumnViewDataID, mViewDataID, value);
			}
		}
		private long mViewDataID;

		/// <summary>Gets or sets the JoinTableName value.</summary>
		//[Required]
		//[Column("JoinTableName", TypeName="nvarchar(60)")]
		public String JoinTableName
		{
			get { return mJoinTableName; }
			set
			{
				value = LJCNetString.InitString(value);
				mJoinTableName = ChangedNames.Add(PropertyTableName, mJoinTableName, value);
			}
		}
		private String mJoinTableName;

		/// <summary>Gets or sets the JoinType value.</summary>
		//[Column("JoinType", TypeName="nvarchar(60)")]
		public String JoinType
		{
			get { return mJoinType; }
			set
			{
				value = LJCNetString.InitString(value);
				mJoinType = ChangedNames.Add(ColumnJoinType, mJoinType, value);
			}
		}
		private String mJoinType;

		/// <summary>Gets or sets the TableAlias value.</summary>
		//[Column("TableAlias", TypeName="nvarchar(60)")]
		public String TableAlias
		{
			get { return mTableAlias; }
			set
			{
				value = LJCNetString.InitString(value);
				mTableAlias = ChangedNames.Add(ColumnTableAlias, mTableAlias, value);
			}
		}
		private String mTableAlias;
		#endregion

		#region Class Properties

		/// <summary>Gets a reference to the ChangedNames list.</summary>
		public ChangedNames ChangedNames { get; private set; }
		#endregion

		#region Class Data

		/// <summary>The table name value.</summary>
		public static string TableName = "ViewJoin";

		/// <summary>The ID column value.</summary>
		public static string ColumnID = "ID";

		/// <summary>The ViewDataID value.</summary>
		public static string ColumnViewDataID = "ViewDataID";

		/// <summary>The TableName value.</summary>
		public static string ColumnTableName = "TableName";

		/// <summary>The TableName value.</summary>
		public static string PropertyTableName = "JoinTableName";

		/// <summary>The JoinType value.</summary>
		public static string ColumnJoinType = "JoinType";

		/// <summary>The TableAlias column name.</summary>
		public static string ColumnTableAlias = "TableAlias";

		/// <summary>The TableName maximum length.</summary>
		public static int LengthTableName = 60;

		/// <summary>The JoinType maximum length.</summary>
		public static int LengthJoinType = 60;

		/// <summary>The TableAlias maximum length.</summary>
		public static int LengthTableAlias = 60;
		#endregion
	}
}
