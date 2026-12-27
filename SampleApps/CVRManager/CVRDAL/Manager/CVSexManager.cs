// Copyright(c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// CVSexManager.cs
using LJCDBClientLib;
using LJCDBMessage;
using LJCNetCommon;
using System.Collections.Generic;

namespace CVRDAL
{
  /// <summary>Provides Table specific data manipulation methods.</summary>
  public class CVSexManager
    : ObjectManager<CVSex, CVSexes>
  {
    #region Constructors

    // Initializes an object instance.
    /// <include path='items/ObjectManagerC/*' file='../../../CoreUtilities/LJCGenDoc/Common/Manager.xml'/>
    public CVSexManager(DbServiceRef dbServiceRef, string dataConfigName
      , string tableName = "CVSex")
      : base(dbServiceRef, dataConfigName, tableName)
    {
      // Create the list of database assigned columns.
      SetDbAssignedColumns(new string[]
      {
        CVSex.ColumnID
      });

      // Create the list of lookup column names.
      SetLookupColumns(new string[]
      {
        CVSex.ColumnName
      });
    }
    #endregion

    #region Load/Retrieve Methods

    // Retrieves a Data Record with the supplied value.
    /// <include path='items/RetrieveWithID/*' file='../../../CoreUtilities/LJCGenDoc/Common/Manager.xml'/>
    public CVSex RetrieveWithID(int id, List<string> propertyNames = null)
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
        { CVSex.ColumnID, id }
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
          MaxLength = CVSex.LengthName,
          PrimaryKeyName = CVSex.ColumnID,
          PropertyName = propertyName,
          TableName = CVSex.TableName
        };
      }
      return retValue;
    }

    // Creates the KeyItems collection.
    /// <include path='items/GetKeyItems/*' file='../../../CoreUtilities/LJCGenDoc/Common/Manager.xml'/>
    public LJCKeyItems GetKeyItems(string propertyName, LJCDataColumns keyColumns = null)
    {
      LJCKeyItems retValue = null;

      var records = Load(keyColumns);
      if (records != null)
      {
        retValue = new LJCKeyItems();
        foreach (CVSex record in records)
        {
          retValue.Add(propertyName, record.ID, record.Name
            , CVSex.LengthName);
        }
      }
      return retValue;
    }
    #endregion
  }
}
