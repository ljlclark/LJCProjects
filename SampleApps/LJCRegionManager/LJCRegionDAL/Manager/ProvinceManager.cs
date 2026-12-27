// Copyright(c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// ProvinceManager.cs
using LJCDBClientLib;
using LJCDBMessage;
using LJCNetCommon;
using System.Collections.Generic;

namespace LJCRegionDAL
{
  /// <summary>Provides Table specific data manipulation methods.</summary>
  public class ProvinceManager
    : ObjectManager<Province, Provinces>
  {
    #region Constructors

    // Initializes an object instance.
    /// <include path='items/ObjectManagerC/*' file='../../../CoreUtilities/LJCGenDoc/Common/Manager.xml'/>
    public ProvinceManager(DbServiceRef dbServiceRef, string dataConfigName
      , string tableName = "Province")
      : base(dbServiceRef, dataConfigName, tableName)
    {
      // Create the list of database assigned columns.
      SetDbAssignedColumns(new string[]
      {
        Province.ColumnID
      });

      // Create the list of lookup column names.
      SetLookupColumns(new string[]
      {
        Province.ColumnRegionID,
        Province.ColumnName
      });
    }
    #endregion

    #region Load/Retrieve Methods

    // Retrieves a Data Record with the supplied value.
    /// <include path='items/RetrieveWithID/*' file='../../../CoreUtilities/LJCGenDoc/Common/Manager.xml'/>
    public Province RetrieveWithID(int id, List<string> propertyNames = null)
    {
      var keyColumns = GetIDKey(id);
      return Retrieve(keyColumns, propertyNames);
    }
    #endregion

    #region GetKey Methods

    // Gets the ID key record.
    /// <include path='items/GetIDKey/*' file='../../../CoreUtilities/LJCGenDoc/Common/Manager.xml'/>
    public LJCDataColumns GetIDKey(int id)
    {
      var retValue = new LJCDataColumns()
      {
        { Province.ColumnID, id }
      };
      return retValue;
    }
    #endregion

    #region KeyItem Methods

    // Creates the RecordColumns object.
    /// <include path='items/DataColumns/*' file='../../../CoreUtilities/LJCGenDoc/Common/Manager.xml'/>
    public LJCDataColumns DataColumns(long id)
    {
      LJCDataColumns retValue = null;

      // Use common data definitions.
      var keyColumns = GetIDKey((int)id);
      var dbResult = DataManager.Retrieve(keyColumns);
      if (DbResult.HasRows(dbResult))
      {
        retValue = dbResult.GetValueColumns(dbResult.Rows[0].Values);
      }
      return retValue;
    }

    // Creates the KeyItem object.
    /// <include path='items/GetKeyItem/*' file='../../../CoreUtilities/LJCGenDoc/Common/Manager.xml'/>
    public LJCKeyItem GetKeyItem(string propertyName, long id)
    {
      LJCKeyItem retValue = null;

      var record = RetrieveWithID((int)id);
      if (record != null)
      {
        retValue = new LJCKeyItem
        {
          Description = record.Name,
          ID = id,
          MaxLength = Province.LengthName,
          PrimaryKeyName = Province.ColumnID,
          PropertyName = propertyName,
          TableName = Province.TableName
        };
      }
      return retValue;
    }

    // Creates the KeyItems collection.
    /// <include path='items/GetKeyItems/*' file='../../../CoreUtilities/LJCGenDoc/Common/Manager.xml'/>
    public LJCKeyItems GetKeyItems(string propertyName
      , LJCDataColumns keyColumns = null)
    {
      LJCKeyItems retValue = null;

      var records = Load(keyColumns);
      if (records != null)
      {
        retValue = new LJCKeyItems();
        foreach (Province record in records)
        {
          retValue.Add(propertyName, record.ID, record.Name
            , Province.LengthName);
        }
      }
      return retValue;
    }
    #endregion

    #region OrderBys

    /// <summary>Sets the current OrderBy names.</summary>
    public void SetOrderByName() => DataManager.OrderByNames = new List<string>()
    {
      Province.ColumnName
    };
    #endregion
  }
}
