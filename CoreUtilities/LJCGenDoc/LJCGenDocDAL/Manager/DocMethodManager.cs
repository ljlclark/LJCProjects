// Copyright(c) Lester J.Clark and Contributors.
// Licensed under the MIT License.
// DocMethodManager.cs
using LJCDataAccess;
using LJCDBClientLib;
using LJCDBMessage;
using LJCNetCommon;
using System.Collections.Generic;
using System.Data;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace LJCGenDocDAL
{
  /// <summary>Provides table specific data methods.</summary>
  public class DocMethodManager
  {
    #region Constructors

    // Initializes an object instance.
    /// <include path='items/DataManagerC/*' file='../../LJCGenDoc/Common/Manager.xml'/>
    public DocMethodManager(DbServiceRef dbServiceRef, string dataConfigName
      , string tableName = "DocMethod", string schemaName = null)
    {
      InitArgError(dbServiceRef, dataConfigName);

      Manager = new DataManager(dbServiceRef, dataConfigName, tableName
        , schemaName);
      ResultConverter = new ResultConverter<DocMethod, DocMethods>();

      // Map table names with property names or captions
      // that differ from the column names.
      Manager.MapNames(DocMethod.ColumnID, caption: "DocMethod ID");

      // Create the list of database assigned columns.
      Manager.SetDbAssignedColumns(new string[]
      {
        DocMethod.ColumnID
      });

      // Create the list of lookup column names.
      Manager.SetLookupColumns(new string[]
      {
        DocMethod.ColumnDocMethodGroupID,
        DocMethod.ColumnName
      });
    }

    //  Initialize argument error handline.
    private void InitArgError(DbServiceRef dbServiceRef, string dataConfigName)
    {
      ArgError = new LJCArgError("LJCGenDocDAL.DocMethodManager")
      {
        MethodName = "DocMethodManager(dbServiceRef, dataConfigName)"
      };
      ArgError.Add(DbServiceRef.ItemValues(dbServiceRef));
      ArgError.Add(dataConfigName, "dataConfigName");
      LJCNetString.ThrowArgError(ArgError.ToString());
    }
    #endregion

    #region Data Methods

    // Adds a record to the database.
    /// <include path='items/Add/*' file='../../LJCGenDoc/Common/Manager.xml'/>
    public DocMethod Add(DocMethod dataObject
      , List<string> propertyNames = null)
    {
      ArgError.MethodName = "Add(dataObject)";
      ArgError.Add(dataObject, "dataObject");
      LJCNetString.ThrowArgError(ArgError.ToString());

      ChangeSequence(0, TargetSequence);
      var dbResult = Manager.Add(dataObject, propertyNames);
      var retValue = ResultConverter.CreateData(dbResult);
      if (retValue != null)
      {
        dataObject.ID = retValue.ID;
      }
      return retValue;
    }

    // Deletes the records with the specified key values.
    /// <include path='items/Delete/*' file='../../LJCGenDoc/Common/Manager.xml'/>
    public void Delete(LJCDataColumns keyColumns, DbFilters filters = null)
    {
      ArgError.MethodName = "Delete(keyColumns, filters)";
      if (null == keyColumns
        && null == filters)
      {
        ArgError.Add("Must have keyColumns or filters.");
      }
      LJCNetString.ThrowArgError(ArgError.ToString());

      ChangeSequence(-1, TargetSequence);
      Manager.Delete(keyColumns, filters);
    }

    // Gets the collection of specified columns.
    /// <include path='items/GetColumns/*' file='../../LJCGenDoc/Common/Manager.xml'/>
    public LJCDataColumns GetColumns(List<string> propertyNames)
    {
      return Manager.DataDefinition.LJCColumns(propertyNames);
    }

    // Retrieves a collection of data records.
    /// <include path='items/Load/*' file='../../LJCGenDoc/Common/Manager.xml'/>
    public DocMethods Load(LJCDataColumns keyColumns = null
      , List<string> propertyNames = null, DbFilters filters = null
      , DbJoins joins = null)
    {
      var dbResult = Manager.Load(keyColumns, propertyNames, filters, joins);
      var retValue = ResultConverter.CreateCollection(dbResult);
      return retValue;
    }

    // Retrieves a collection of data records.
    /// <include path='items/Load/*' file='../../LJCGenDoc/Common/Manager.xml'/>
    public DbResult LoadResult(LJCDataColumns keyColumns = null
      , List<string> propertyNames = null, DbFilters filters = null
      , DbJoins joins = null)
    {
      var retValue = Manager.Load(keyColumns, propertyNames, filters, joins);
      return retValue;
    }

    // Retrieves a record from the database.
    /// <include path='items/Retrieve/*' file='../../LJCGenDoc/Common/Manager.xml'/>
    public DocMethod Retrieve(LJCDataColumns keyColumns
      , List<string> propertyNames = null, DbFilters filters = null
      , DbJoins joins = null)
    {
      ArgError.MethodName = "Retrieve(keyColumns, filters)";
      if (null == keyColumns
        && null == filters)
      {
        ArgError.Add("Must have keyColumns or filters.");
      }
      LJCNetString.ThrowArgError(ArgError.ToString());

      var dbResult = Manager.Retrieve(keyColumns, propertyNames, filters, joins);
      var retValue = ResultConverter.CreateData(dbResult);
      return retValue;
    }

    // Updates the record.
    /// <include path='items/Update/*' file='../../LJCGenDoc/Common/Manager.xml'/>
    public void Update(DocMethod dataObject, LJCDataColumns keyColumns
      , List<string> propertyNames = null, DbFilters filters = null)
    {
      ArgError.MethodName = "Update(dataObjecct, keyColumns, filters)";
      ArgError.Add(dataObject, "dataObject");
      if (null == keyColumns
        && null == filters)
      {
        ArgError.Add("Must have keyColumns or filters.");
      }
      LJCNetString.ThrowArgError(ArgError.ToString());

      ChangeSequence(SourceSequence, TargetSequence);
      Manager.Update(dataObject, keyColumns, propertyNames, filters);
    }
    #endregion

    #region Load/Retrieve Methods

    // Retrieves a collection of data records with the supplied values.
    /// <include path='items/LoadWithGroup/*' file='Doc/DocClassManager.xml'/>
    public DocMethods LoadWithGroup(short groupID)
    {
      ArgError.MethodName = "LoadWithGroup(groupID)";
      if (groupID <= 0)
      {
        ArgError.Add("groupID must be greater than zero.");
      }
      LJCNetString.ThrowArgError(ArgError.ToString());

      var keyColumns = GetForeignKey(groupID);
      var dbResult = Manager.Load(keyColumns);
      var retValue = ResultConverter.CreateCollection(dbResult);
      return retValue;
    }

    // Retrieves a collection of data records with the supplied values.
    /// <include path='items/LoadWithParentID/*' file='../../LJCGenDoc/Common/Manager.xml'/>
    public DocMethods LoadWithParentID(short parentID
      , List<string> propertyNames = null)
    {
      ArgError.MethodName = "LoadWithGroup(groupID)";
      if (parentID <= 0)
      {
        ArgError.Add("parentID must be greater than zero.");
      }
      LJCNetString.ThrowArgError(ArgError.ToString());

      var keyColumns = GetForeignKey(parentID);
      var dbResult = Manager.Load(keyColumns, propertyNames);
      var retValue = ResultConverter.CreateCollection(dbResult);
      return retValue;
    }

    // Retrieves a record with the supplied value.
    /// <include path='items/RetrieveWithID/*' file='../../LJCGenDoc/Common/Manager.xml'/>
    public DocMethod RetrieveWithID(int id, List<string> propertyNames = null)
    {
      ArgError.MethodName = "RetrieveWithID(id)";
      if (id <= 0)
      {
        ArgError.Add("id must be greater than zero.");
      }
      LJCNetString.ThrowArgError(ArgError.ToString());

      var keyColumns = GetIDKey(id);
      var dbResult = Manager.Retrieve(keyColumns, propertyNames);
      var retValue = ResultConverter.CreateData(dbResult);
      return retValue;
    }

    // Retrieves a record with the supplied unique values.
    // *** New Method *** 9/25/23 #Overload
    /// <include path='items/RetrieveWithUnique/*' file='../Doc/DocClassManager.xml'/>
    public DocMethod RetrieveWithName(short classID, string name
      , List<string> propertyNames = null)
    {
      ArgError.MethodName = "RetrieveWithName(name)";
      ArgError.Add(name, "name");
      LJCNetString.ThrowArgError(ArgError.ToString());

      var keyColumns = GetNameKey(classID, name);
      var dbResult = Manager.Retrieve(keyColumns, propertyNames);
      var retValue = ResultConverter.CreateData(dbResult);
      return retValue;
    }

    // Retrieves a record with the supplied unique values.
    // *** New Method *** 9/25/23 #Overload
    /// <include path='items/RetrieveWithUnique/*' file='../Doc/DocClassManager.xml'/>
    public DocMethod RetrieveWithOverload(short classID, string overloadName
      , List<string> propertyNames = null)
    {
      ArgError.MethodName = "RetrieveWithOverload(overloadName)";
      ArgError.Add(overloadName, "overloadName");
      LJCNetString.ThrowArgError(ArgError.ToString());

      var keyColumns = GetOverloadKey(classID, overloadName);
      var dbResult = Manager.Retrieve(keyColumns, propertyNames);
      var retValue = ResultConverter.CreateData(dbResult);
      return retValue;
    }
    #endregion

    #region GetKey Methods

    // Gets the ID key columns.
    /// <include path='items/GetForeignKey/*' file='../../LJCGenDoc/Common/Manager.xml'/>
    public LJCDataColumns GetForeignKey(short foreignID)
    {
      // Needs cast for string to select the correct Add overload.
      var retValue = new LJCDataColumns()
      {
        { DocMethod.ColumnDocMethodGroupID, foreignID }
      };
      return retValue;
    }

    // Gets the ID key columns.
    /// <include path='items/GetIDKey/*' file='../../LJCGenDoc/Common/Manager.xml'/>
    public LJCDataColumns GetIDKey(int id)
    {
      // Add(columnName, propertyName = null, renameAs = null
      //   , datatypeName = "String", caption = null);
      // Add(columnName, object value, dataTypeName = "String");
      var retValue = new LJCDataColumns()
      {
        { DocMethod.ColumnID, id }
      };
      return retValue;
    }

    // Gets the Parent key columns.
    /// <include path='items/GetParentIDKey/*' file='../../LJCGenDoc/Common/Manager.xml'/>
    public LJCDataColumns GetParentIDKey(short parentID)
    {
      // Needs cast for string to select the correct Add overload.
      var retValue = new LJCDataColumns()
      {
        { DocMethod.ColumnDocClassID, parentID }
      };
      return retValue;
    }

    // Gets the ID key columns.
    // *** New Method *** 9/25/23 #Overload
    /// <include path='items/RetrieveWithUnique/*' file='../Doc/DocClassManager.xml'/>
    public LJCDataColumns GetNameKey(short classID, string name)
    {
      // Needs cast for string to select the correct Add overload.
      var retValue = new LJCDataColumns()
      {
        { DocMethod.ColumnDocClassID, classID },
        { DocMethod.ColumnName, (object)name },
        { DocMethod.ColumnOverloadName, (object)"-null" }
      };
      return retValue;
    }

    // Gets the ID key columns.
    // *** New Method *** 9/25/23 #Overload
    /// <include path='items/RetrieveWithUnique/*' file='../Doc/DocClassManager.xml'/>
    public LJCDataColumns GetOverloadKey(short classID, string overloadName)
    {
      // Needs cast for string to select the correct Add overload.
      var retValue = new LJCDataColumns()
      {
        { DocMethod.ColumnDocClassID, classID },
        { DocMethod.ColumnOverloadName, (object)overloadName }
      };
      return retValue;
    }
    #endregion

    #region Other Methods

    // Changes the moved sequence values.
    /// <include path='items/ChangeSequence/*' file='../../../CoreUtilities/LJCGenDoc/Common/Manager.xml'/>
    public void ChangeSequence(int sourceSequence, int targetSequence)
    {
      if (MethodGroupID > 0)
      {
        var where = $"DocMethodGroupID = {MethodGroupID}";
        var parms = new ProcedureParameters()
        {
          { "@table", SqlDbType.VarChar, 100, "DocMethod" },
          { "@column", SqlDbType.VarChar, 100, "Sequence" },
          { "@sourceSequence", SqlDbType.Int, 0, sourceSequence },
          { "@targetSequence", SqlDbType.Int, 0, targetSequence },
          { "@where", SqlDbType.VarChar, 200, where }
        };
        Manager.LoadProcedure("sp_ChangeSequence", parms);
      }
    }

    // Check for duplicate unique key.
    /// <include path='items/IsDuplicate/*' file='../../../CoreUtilities/LJCGenDoc/Common/Manager.xml'/>
    public bool IsDuplicate(DocMethod lookupRecord
      , DocMethod currentRecord, bool isUpdate = false)
    {
      bool retValue = false;

      if (lookupRecord != null)
      {
        if (!isUpdate)
        {
          // Duplicate for "New" record that already exists.
          retValue = true;
        }
        else
        {
          if (lookupRecord.ID != currentRecord.ID)
          {
            // Duplicate for "Update" where unique key is modified.
            retValue = true;
          }
        }
      }
      return retValue;
    }

    /// <summary>Resets the sequence values.</summary>
    public void ResetSequence()
    {
      if (MethodGroupID > 0)
      {
        var where = $"DocMethodGroupID = {MethodGroupID}";
        var parms = new ProcedureParameters()
        {
          { "@table", SqlDbType.VarChar, 100, "DocMethod" },
          { "@idColumn", SqlDbType.VarChar, 100, "ID" },
          { "@sequenceColumn", SqlDbType.VarChar, 100, "Sequence" },
          { "@where", SqlDbType.VarChar, 200, where}
        };
        Manager.LoadProcedure("sp_ResetSequence", parms);
      }
    }

    // Sets the current OrderBy names.
    /// <include path='items/SetOrderBy/*' file='../../../CoreUtilities/LJCGenDoc/Common/Manager.xml'/>
    public void SetOrderBy(List<string> names)
    {
      Manager.OrderByNames = names;
    }
    #endregion

    #region Properties

    /// <summary>Gets or sets the MethodGroupID value.</summary>
    public int MethodGroupID { get; set; }

    /// <summary>Gets or sets the DataManager reference.</summary>
    public DataManager Manager { get; set; }

    /// <summary>Gets or sets the ResultConverter reference.</summary>
    public ResultConverter<DocMethod, DocMethods> ResultConverter { get; set; }

    /// <summary>Gets or sets the SourceSequence value.</summary>
    public int SourceSequence { get; set; }

    /// <summary>Gets or sets the TargetSequence value.</summary>
    public int TargetSequence { get; set; }

    // Represents Argument errors.
    private LJCArgError ArgError { get; set; }
    #endregion
  }
}
