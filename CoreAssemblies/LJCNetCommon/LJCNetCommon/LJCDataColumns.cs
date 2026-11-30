// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// LJCDataColumns.cs
using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace LJCNetCommon
{
  // Represents a collection of LJCDataColumn objects.
  /// <include file='Doc/LJCDataColumns.xml'
  ///  path='members/LJCDataColumns/*'/>
  [XmlRoot("LJCDataColumns")]
  public class LJCDataColumns : List<LJCDataColumn>
  {
    #region Static Methods

    // Compare column value to key column value.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/LJCCompareColumn/*'/>
    public static int LJCCompareColumn(string columnValue, LJCDataValue keyColumn
      , bool ignoreCase = true)
    {
      string searchValue = null;
      if (keyColumn.Value != null)
      {
        searchValue = keyColumn.Value.ToString();
      }
      int retIndex = string.Compare(columnValue, searchValue, ignoreCase);
      return retIndex;
    }

    // Deserializes from the specified XML file.
    /// <include file='../../../CoreUtilities/LJCGenDoc/Common/Collection.xml'
    ///  path='members/LJCDeserialize/*'/>
    public static LJCDataColumns LJCDeserialize(string fileSpec = null)
    {
      LJCDataColumns retColumns;

      if (!LJC.HasText(fileSpec))
      {
        fileSpec = LJCDefaultFileName;
      }
      retColumns = LJC.XmlDeserialize(typeof(LJCDataColumns), fileSpec)
        as LJCDataColumns;
      return retColumns;
    }

    // Gets a collection of items from a data object.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/LJCObjectColumns/*'/>
    public static LJCDataColumns LJCObjectColumns(object dataObject
      , LJCDataColumns dataDefinition = null)
    {
      LJCDataColumns retColumns = null;

      var reflect = new LJCReflect(dataObject);
      List<string> propertyNames = reflect.GetPropertyNames();

      if (propertyNames != null)
      {
        retColumns = new LJCDataColumns();
        foreach (string propertyName in propertyNames)
        {
          if ("ChangedNames" == propertyName)
          {
            continue;
          }

          var dataColumn = new LJCDataColumn()
          {
            Caption = propertyName,
            ColumnName = propertyName,
            Value = reflect.GetValue(propertyName)
          };

          Type type = reflect.GetPropertyType(propertyName);
          if (type != null)
          {
            dataColumn.DataTypeName = type.Name;
            if (dataDefinition != null)
            {
              var definitionColumn = dataDefinition[propertyName];
              if (definitionColumn != null
                && "String" == type.Name)
              {
                dataColumn.MaxLength = definitionColumn.MaxLength;
              }
            }
          }
          retColumns.Add(dataColumn);
        }
      }
      return retColumns;
    }

    // Gets a collection of items from a data object that match the supplied
    // property Names.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/LJCObjectColumnsInList/*'/>
    public static LJCDataColumns LJCObjectColumnsInList(object dataObject
      , List<string> propertyNames = null)
    {
      var retColumns = LJCObjectColumns(dataObject);
      if (retColumns != null
        && propertyNames != null)
      {
        retColumns = retColumns.LJCColumns(propertyNames);
      }
      return retColumns;
    }

    // Gets a list of property names from a data object.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/LJCObjectPropertyNames/*'/>
    public static List<string> LJCObjectPropertyNames(object dataObject)
    {
      List<string> retNames = null;

      var reflect = new LJCReflect(dataObject);
      List<string> propertyNames = reflect.GetPropertyNames();

      if (propertyNames != null)
      {
        retNames = new List<string>();
        foreach (string propertyName in propertyNames)
        {
          if ("ChangedNames" == propertyName)
          {
            continue;
          }
          retNames.Add(propertyName);
        }
      }
      return retNames;
    }

    // Custom binary search for Name value.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/LJCSearchColumns/*'/>
    public static int LJCSearchColumns<T>(List<T> list, LJCDataValues keyColumns)
    {
      int retIndex = -1;

      int leftIndex = 0;
      int rightIndex = list.Count - 1;
      while (leftIndex <= rightIndex)
      {
        // Get the midpoint.
        int middleIndex = leftIndex + (rightIndex - leftIndex) / 2;

        // Get the object compare value.
        if (!(list[middleIndex] is LJCDataColumns dataColumns))
        {
          continue;
        }

        int compareValue = LJCNetString.CompareGreater;
        for (short index = 0; index < keyColumns.Count; index++)
        {
          var keyColumn = keyColumns[index];
          var propertyName = keyColumn.PropertyName;
          var columnValue = dataColumns.LJCString(propertyName);
          if (null == columnValue)
          {
            break;
          }
          compareValue = LJCCompareColumn(columnValue, keyColumn);
          if (index < keyColumns.Count - 1)
          {
            // Parent key value is not equal.
            if (compareValue != LJCNetString.CompareEqual)
            {
              break;
            }
          }
          else
          {
            // Item key value is equal.
            if (LJCNetString.CompareEqual == compareValue)
            {
              retIndex = middleIndex;
            }
          }
        }

        // DbColumns item was found.
        if (LJCNetString.CompareEqual == compareValue)
        {
          break;
        }

        if (compareValue < LJCNetString.CompareEqual)
        {
          // Eliminate left half
          leftIndex = middleIndex + 1;
        }
        else
        {
          // Eliminate right half
          rightIndex = middleIndex - 1;
        }
      }
      return retIndex;
    }

    // Operator to create LJCDataValues from LJCDataColumns.
    // var dataValues = dataColumns;
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/ToDataValues/*'/>
    public static implicit operator LJCDataValues(LJCDataColumns dataColumns)
    {
      LJCDataValues retValues = new LJCDataValues();

      if (LJC.HasListItems(dataColumns))
      {
        foreach (LJCDataColumn dataColumn in dataColumns)
        {
          var dataValue = dataColumn;
          retValues.Add(dataValue);
        }
      }
      return retValues;
    }

    // Checks if the key columns value has changed.
    private static bool IsKeyColumnsChanged(LJCDataValues newKeys
      , LJCDataValues currentKeys)
    {
      bool retIsChanged = false;

      while (true)
      {
        var hasNewColumns = LJC.HasListItems(newKeys);
        var hasSortColumns = LJC.HasListItems(currentKeys);

        // One value has no columns.
        if ((!hasNewColumns
          && hasSortColumns)
          || hasNewColumns
          && !hasSortColumns)
        {
          retIsChanged = true;
          break;
        }

        if (hasNewColumns)
        {
          if (newKeys.Count != currentKeys.Count)
          {
            retIsChanged = true;
            break;
          }

          for (short index = 0; index < newKeys.Count; index++)
          {
            var newColumn = newKeys[index];
            var currentColumn = currentKeys[index];

            var propertyName = newColumn.PropertyName;
            var propertyValue = newColumn.Value;
            var sortPropertyName = currentColumn.PropertyName;
            var sortPropertyValue = currentColumn.Value;
            // Property name or value changed.
            if (!LJC.IsEqual(propertyName, sortPropertyName)
              || !LJC.IsEqual(propertyValue, sortPropertyValue))
            {
              retIsChanged = true;
              break;
            }
          }
        }
        break;
      }
      return retIsChanged;
    }

    // Sets the Map values.
    private static void SetMapValues(LJCDataColumn dataColumn
      , string propertyName = null, string renameAs = null
      , string caption = null)
    {
      if (dataColumn != null)
      {
        if (propertyName != null)
        {
          dataColumn.PropertyName = propertyName;
        }
        if (renameAs != null)
        {
          dataColumn.RenameAs = renameAs;
        }
        if (caption != null)
        {
          dataColumn.Caption = caption;
        }
      }
    }
    #endregion

    #region Properties

    // Gets the Default File Name.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/LJCDefaultFileName/*'/>
    public static string LJCDefaultFileName
    {
      get => "LJCDataColumns.xml";
    }

    // Gets or sets the key columns.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/LJCKeys/*'/>
    public LJCDataValues LJCKeys
    {
      get => _Keys;
      set
      {
        if (IsKeyColumnsChanged(value, _Keys))
        {
          _IsPendingSort = true;
        }
        // Must be done after check for changes.
        _Keys = value;

        // New sort if count has changed.
        if (Count != _PrevCount)
        {
          _IsPendingSort = true;
          _PrevCount = Count;
        }
      }
    }
    private LJCDataValues _Keys;

    // Gets the item with the supplied property name.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/Item/*'/>
    public LJCDataColumn this[string propertyName]
    {
      get
      {
        LJCDataColumn retColumn = null;

        if (LJC.HasListItems(this)
          && LJC.HasText(propertyName))
        {
          // Get where LJCDataColumn property = "PropertyName"
          //   , value = propertyName.
          var keys = LJC.Keys(LJCDataColumn.ColumnPropertyName
          , propertyName);
          retColumn = LJCGetUnique(keys);
        }
        return retColumn;
      }
    }
    #endregion

    #region Class Data

    private bool _IsPendingSort;
    private int _PrevCount;
    #endregion

    #region Constructor Methods

    // Initializes an object instance.
    /// <include file='../../../CoreUtilities/LJCGenDoc/Common/Data.xml'
    ///  path='members/Constructor/*'/>
    public LJCDataColumns()
    {
      _IsPendingSort = false;
      _PrevCount = -1;
    }

    // Initializes an object instance with the supplied values.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/ParamConstructor/*'/>
    public LJCDataColumns(string propertyName, object value = null
      , string dataTypeName = "string", int maxLength = 5
      , string caption = null) : this()
    {
      Add(propertyName, value, dataTypeName, maxLength, caption);
    }

    // Initializes an object from the supplied items.
    /// <include file='../../../CoreUtilities/LJCGenDoc/Common/Collection.xml'
    ///  path='members/CopyConstructor/*'/>
    public LJCDataColumns(LJCDataColumns items)
    {
      if (LJC.HasListItems(items))
      {
        foreach (var item in items)
        {
          Add(new LJCDataColumn(item));
        }
      }
    }
    #endregion

    #region Collection Methods

    // Creates and returns a clone of the object.
    /// <include file='../../../CoreUtilities/LJCGenDoc/Common/Data.xml'
    ///  path='members/Clone/*'/>
    public LJCDataColumns Clone()
    {
      var retColumns = new LJCDataColumns();
      foreach (var dataColumn in this)
      {
        var newDataColumn = dataColumn.Clone();
        if (newDataColumn != null)
        {
          retColumns.Add(newDataColumn);
        }
      }
      return retColumns;
    }

    // Checks if the collection has items.
    /// <include file='../../../CoreUtilities/LJCGenDoc/Common/Collection.xml'
    ///  path='members/HasItems/*'/>
    public bool HasItems()
    {
      bool retHasItems = false;

      if (Count > 0)
      {
        retHasItems = true;
      }
      return retHasItems;
    }

    // Returns a collection of columns that match the supplied property names.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/LJCColumns/*'/>
    public LJCDataColumns LJCColumns(List<string> propertyNames)
    {
      LJCDataColumns retColumns = null;

      if (LJC.HasListItems(propertyNames))
      {
        retColumns = new LJCDataColumns();
        foreach (string propertyName in propertyNames)
        {
          var searchName = LJCNetString.GetSearchName(propertyName);
          var searchColumn = this[searchName];
          if (searchColumn != null)
          {
            retColumns.Add(new LJCDataColumn(searchColumn));
          }
        }
      }
      return retColumns;
    }

    // Gets a list of property names from the collection items.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/LJCKeysPropertyNames/*'/>
    public List<string> LJCKeysPropertyNames(LJCDataValues keys = null)
    {
      List<string> retNames = null;

      if (!LJC.HasListItems(keys))
      {
        keys = _Keys;
      }
      if (LJC.HasListItems(keys))
      {
        retNames = new List<string>();
        foreach (var key in keys)
        {
          retNames.Add(key.PropertyName);
        }
      }
      return retNames;
    }

    // Gets a list of property names from the collection items.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/LJCColumnsPropertyNames/*'/>
    public List<string> LJCColumnsPropertyNames(LJCDataColumns dataColumns = null)
    {
      List<string> retNames = null;

      if (!LJC.HasListItems(dataColumns))
      {
        dataColumns = this;
      }
      if (LJC.HasListItems(dataColumns))
      {
        retNames = new List<string>();
        foreach (var dataColumn in dataColumns)
        {
          retNames.Add(dataColumn.PropertyName);
        }
      }
      return retNames;
    }

    // Serializes the collection
    /// <include file='../../../CoreUtilities/LJCGenDoc/Common/Collection.xml'
    ///  path='members/LJCSerialize/*'/>
    public void LJCSerialize(string fileSpec = null)
    {
      if (!LJC.HasText(fileSpec))
      {
        fileSpec = LJCDefaultFileName;
      }
      LJC.XmlSerialize(GetType(), this, null, fileSpec);
    }
    #endregion

    #region Collection Data Methods

    // Adds the supplied item to the collection
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/Add1/*'/>
    public new void Add(LJCDataColumn dataColumn)
    {
      base.Add(dataColumn);
      int newIndex = Count - 1;
      dataColumn.AddOrderIndex = newIndex;
    }

    // Creates item with Position and MaxLength and adds it to the collection.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/Add2/*'/>
    public LJCDataColumn Add(string propertyName, int position, int maxLength)
    {
      var retColumn = new LJCDataColumn()
      {
        PropertyName = propertyName,
        Position = position,
        MaxLength = maxLength,

        AutoIncrement = false,
        DataTypeName = "string",
      };
      Add(retColumn);
      return retColumn;
    }

    // Creates item with Value and adds it to the collection.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/Add3/*'/>
    public LJCDataColumn Add(string propertyName, object value = null
      , string dataTypeName = "string", int maxLength = 5
      , string caption = null)
    {
      var retColumn = new LJCDataColumn()
      {
        PropertyName = propertyName,
        Value = value,
        DataTypeName = dataTypeName,
        MaxLength = maxLength,
        Caption = caption,

        AutoIncrement = false,
      };
      Add(retColumn);
      return retColumn;
    }

    // Gets the column that matches the key columns.
    // The column is identified by its property names and values.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/LJCGetUnique/*'/>
    public LJCDataColumn LJCGetUnique(LJCDataValues keys = null)
    {
      LJCDataColumn retColumn = null;

      if (keys != null)
      {
        LJCKeys = keys;
      }

      if (LJC.HasListItems(LJCKeys))
      {
        LJCSort();

        // Create search item.
        var dataColumn = new LJCDataColumn();
        var reflect = new LJCReflect(dataColumn);
        foreach (var keyColumn in LJCKeys)
        {
          reflect.SetValue(keyColumn.PropertyName, keyColumn.Value);
        }

        // Create comparer.
        DataColumnKey comparer = null;
        var propertyNames = LJCKeysPropertyNames(LJCKeys);
        if (propertyNames != null)
        {
          comparer = new DataColumnKey()
          {
            LJCPropertyNames = propertyNames,
          };
        }

        int index = BinarySearch(dataColumn, comparer);
        if (index > -1)
        {
          retColumn = this[index];
        }
      }
      return retColumn;
    }

    // Removes the item with the supplied property name.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/LJCRemove/*'/>
    public void LJCRemove(string propertyName)
    {
      var dataColumn = this[propertyName];
      if (dataColumn != null)
      {
        Remove(dataColumn);
      }
    }

    // Add or Update.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/LJCSetData/*'/>
    public void LJCSetData(LJCDataColumn dataColumn)
    {
      if (LJC.HasListItems(this))
      {
        var updateColumn = this[dataColumn.PropertyName];
        if (updateColumn != null)
        {
          updateColumn.AllowDBNull = dataColumn.AllowDBNull;
          updateColumn.AutoIncrement = dataColumn.AutoIncrement;
          updateColumn.Caption = dataColumn.Caption;
          updateColumn.ColumnName = dataColumn.ColumnName;
          updateColumn.DataTypeName = dataColumn.DataTypeName;
          updateColumn.MaxLength = dataColumn.MaxLength;
          updateColumn.Position = dataColumn.Position;
          updateColumn.PropertyName = dataColumn.PropertyName;
          updateColumn.RenameAs = dataColumn.RenameAs;
          updateColumn.SQLTypeName = dataColumn.SQLTypeName;
          updateColumn.Value = dataColumn.Value;
        }
        else
        {
          Add(dataColumn);
        }
      }
    }

    // Sorts on the current key columns.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/LJCSort/*'/>
    public void LJCSort(LJCDataValues keys = null)
    {
      if (LJC.HasListItems(keys))
      {
        LJCKeys = keys;
      }

      if (_IsPendingSort)
      {
        var sortNames = LJCKeysPropertyNames(_Keys);
        if (sortNames != null)
        {
          var uniqueComparer = new DataColumnKey
          {
            LJCPropertyNames = sortNames
          };
          Sort(uniqueComparer);
        }
      }
      _IsPendingSort = false;
    }
    #endregion

    #region Changes Methods

    // Gets a collection of changed columns.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/LJCChanged/*'/>
    public LJCDataColumns LJCChanged()
    {
      List<LJCDataColumn> dataColumns;
      var retColumns = new LJCDataColumns();

      dataColumns = FindAll(x => x.IsChanged);
      foreach (LJCDataColumn dataColumn in dataColumns)
      {
        var newDataColumn = dataColumn.Clone();
        if (newDataColumn != null)
        {
          retColumns.Add(newDataColumn);
        }
      }
      return retColumns;
    }

    // Sets the IsChanged value to false for all items.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/LJCClearChanged/*'/>
    public void LJCClearChanged()
    {
      foreach (LJCDataColumn dataColumn in this)
      {
        dataColumn.IsChanged = false;
      }
    }
    #endregion

    #region Other Methods

    // Sets caption properties for supplied columns from current columns.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/LJCSetCaptions/*'/>
    public void LJCSetCaptions(LJCDataColumns dataColumns)
    {
      if (LJC.HasListItems(dataColumns))
      {
        foreach (var dataColumn in dataColumns)
        {
          var foundColumn = this[dataColumn.PropertyName];
          if (foundColumn != null)
          {
            dataColumn.Caption = foundColumn.Caption;
          }
        }
      }
    }

    // Maps the column property and rename values.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/LJCMapNames/*'/>
    public void LJCMapNames(string columnName, string propertyName = null
      , string renameAs = null, string caption = null)
    {
      var dataColumn = this[columnName];
      if (dataColumn != null)
      {
        SetMapValues(dataColumn, propertyName, renameAs, caption);
      }
    }
    #endregion

    #region Value Methods

    // Gets the column object value as a bool.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/LJCBoolean/*'/>
    public bool LJCBoolean(string propertyName)
    {
      var value = LJCValue(propertyName);
      var retValue = LJC.GetBoolean(value);
      return retValue;
    }

    // Gets the column object value as a byte.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/LJCByte/*'/>
    public byte LJCByte(string propertyName)
    {
      var value = LJCValue(propertyName);
      var retValue = LJC.GetByte(value);
      return retValue;
    }

    // Gets the column object value as a byte array.
    /// <include file="Doc/LJCDataColumns.xml"
    /// path="members/LJCBytes/*"/>
    public byte[] LJCBytes(string propertyName)
    {
      var value = LJCValue(propertyName);
      var retValue = LJC.GetBytes(value);
      return retValue;
    }

    // Gets the column object value as a char.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/LJCChar/*'/>
    public char LJCGetChar(string propertyName)
    {
      var value = LJCValue(propertyName);
      var retValue = LJC.GetChar(value);
      return retValue;
    }

    // Gets the column object value as a char array.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/LJCChars/*'/>
    public char[] LJCChars(string propertyName)
    {
      var value = LJCValue(propertyName);
      var retValue = LJC.GetChars(value);
      return retValue;
    }

    // Gets the column object as a DateTime value.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/LJCDateTime/*'/>
    public DateTime LJCDateTime(string propertyName)
    {
      var value = LJCValue(propertyName);
      var retValue = LJC.GetDateTime(value);
      return retValue;
    }

    // Gets the column object value as a decimal.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/LJCDecimal/*'/>
    public decimal LJCDecimal(string propertyName)
    {
      var value = LJCValue(propertyName);
      var retValue = LJC.GetDecimal(value);
      return retValue;
    }

    // Gets the column object value as a double.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/LJCDouble/*'/>
    public double LJCDouble(string propertyName)
    {
      var value = LJCValue(propertyName);
      var retValue = LJC.GetDouble(value);
      return retValue;
    }

    // Gets the column object value as a single.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/LJCFloat/*'/>
    public float LJCFloat(string propertyName)
    {
      var value = LJCValue(propertyName);
      var retValue = LJC.GetFloat(value);
      return retValue;
    }

    // Gets the column object value as a GUID.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/LJCGuid/*'/>
    public Guid LJCGuid(string propertyName)
    {
      var value = LJCValue(propertyName);
      var retValue = LJC.GetGuid(value);
      return retValue;
    }

    // Gets the column object value as a short int.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/LJCInt16/*'/>
    public short LJCInt16(string propertyName)
    {
      var value = LJCValue(propertyName);
      var retValue = LJC.GetInt16(value);
      return retValue;
    }

    // Gets the column object value as an int.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/LJCInt32/*'/>
    public int LJCInt32(string propertyName)
    {
      var value = LJCValue(propertyName);
      var retValue = LJC.GetInt32(value);
      return retValue;
    }

    // Gets the column object value as a long int.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/LJCInt64/*'/>
    public long LJCInt64(string propertyName)
    {
      var value = LJCValue(propertyName);
      var retValue = LJC.GetInt64(value);
      return retValue;
    }

    // Gets the column object value as a string.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/LJCString/*'/>
    public string LJCString(string propertyName)
    {
      var value = LJCValue(propertyName);
      var retValue = LJC.GetString(value);
      return retValue;
    }

    // Gets the column object value.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/LJCValue/*'/>
    public object LJCValue(string propertyName)
    {
      object retValue = default;

      var dataColumn = this[propertyName];
      if (dataColumn != null
        && dataColumn.Value != null)
      {
        retValue = dataColumn.Value;
      }
      return retValue;
    }
    #endregion

    #region Other Value Methods

    // Gets a database DateTime string.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/LJCDbDateString/*'/>
    public string LJCDbDateString(string propertyName)
    {
      var value = LJCValue(propertyName);
      var retValue = LJC.GetDbDateString(value);
      return retValue;
    }

    // Gets the column object value as a DateTime.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/LJCDbDateTime/*'/>
    public DateTime LJCDbDateTime(string propertyName)
    {
      var value = LJCValue(propertyName);
      var retValue = LJC.GetDbDateTime(value);
      return retValue;
    }

    // Sets the column object value.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/LJCSetValue/*'/>
    public void LJCSetValue(string propertyName, object value)
    {
      var dataColumn = this[propertyName];
      if (dataColumn != null)
      {
        dataColumn.Value = value;
      }
    }
    #endregion
  }

  // Sort and search on key values.
  /// <include file='Doc/LJCDataColumns.xml'
  ///  path='members/DataColumnKey/*'/>
  public class DataColumnKey : IComparer<LJCDataColumn>
  {
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/LJCPropertyNames/*'/>
    public List<string> LJCPropertyNames { get; set; }

    // Compares two objects.
    /// <include file='Doc/LJCDataColumns.xml'
    ///  path='members/Compare/*'/>
    public int Compare(LJCDataColumn x, LJCDataColumn y)
    {
      int retValue;

      // Check for null objects.
      retValue = LJC.CompareNull(x, y);

      while (true)
      {
        // End if one or both objects are null.
        if (null == LJCPropertyNames
          || retValue != LJCNetString.CompareNotNullFinal)
        {
          break;
        }

        var xReflect = new LJCReflect(x);
        var yReflect = new LJCReflect(y);

        // Check for null values.
        foreach (string propertyName in LJCPropertyNames)
        {
          var xValue = xReflect.GetString(propertyName);
          var yValue = yReflect.GetString(propertyName);
          retValue = LJC.CompareNull(xValue, yValue);

          // Break if one or both values are null.
          if (retValue != LJCNetString.CompareNotNullFinal)
          {
            break;
          }
        }

        // End if one or both values are null.
        if (retValue != LJCNetString.CompareNotNullFinal)
        {
          break;
        }

        for (int index = 0; index < LJCPropertyNames.Count; index++)
        {
          var propertyName = LJCPropertyNames[index];
          var xValue = xReflect.GetString(propertyName);
          var yValue = yReflect.GetString(propertyName);

          if (xValue != null)
          {
            if (index < LJCPropertyNames.Count - 1)
            {
              // Compare parent keys.
              retValue = xValue.CompareTo(yValue);
              if (retValue != LJCNetString.CompareEqual)
              {
                break;
              }
            }
            else
            {
              // Compare value if parent keys are equal.
              retValue = xValue.CompareTo(yValue);
            }
          }
        }
        break;
      }
      return retValue;
    }
  }
}
