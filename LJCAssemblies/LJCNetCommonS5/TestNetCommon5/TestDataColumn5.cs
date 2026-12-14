// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// TestDataColumn5.cs
using LJCNetCommon5;

namespace TestNetCommon5
{
  // Provides LJCDataColumn test methods.
  internal class TestDataColumn
  {
    #region Properties

    // Gets or sets the TestCommon object.
    private static LJCTestCommon? TestCommon { get; set; }
    #endregion

    #region Constructor Methods

    // Initializes an object instance.
    public TestDataColumn(bool showNotImplemented)
    {
      TestCommon = new LJCTestCommon("TestDataColumn")
      {
        ShowNotImplemented = showNotImplemented,
      };
      Run();
    }

    // Runs the tests.
    private static void Run()
    {
      // Constructor Test Methods
      ParamConstructor();
      CopyConstructor();

      // Data Test Methods
      Clone();
      FormatValue();
      TestToString();
      CreateValue();

      // Data Property Test Methods
      AllowDBNull();
      AutoIncrement();
      Caption();
      ColumnName();
      DataTypeName();
      MaxLength();
      Position();
      PropertyName();
      RenameAs();
      SQLTypeName();
      Value();

      // Additional Property Test Methods
      AddOrderIndex();
      DefaultValue();
      IsChanged();
      IsPrimaryKey();
      IsUniqueKey();
      KeyType();
      OriginalValue();

      // View Join Data Test Properties
      ID();
      Sequence();
      ViewDataID();
      ViewJoinID();
      Width();
    }
    #endregion

    #region Constructor Test Methods

    // Initializes an object instance with the supplied values.
    private static void ParamConstructor()
    {
      var methodName = "ParamConstructor()";

      // Test Method
      var dataColumn = new LJCDataColumn("TestValue")
      {
        Value = 3
      };
      var result = $"{dataColumn.PropertyName}";
      var compare = "TestValue";
      TestCommon?.Show($"{methodName}", result, compare);
    }

    // The Copy constructor.
    private static void CopyConstructor()
    {
      var methodName = "CopyConstructor()";

      var dataColumn = new LJCDataColumn()
      {
        DataTypeName = "String",
        IsChanged = false,
        PropertyName = "TestValue",
        Value = 3
      };

      // Test Method
      var newDataColumn = new LJCDataValue(dataColumn);
      var result = $"{newDataColumn.PropertyName}";
      var compare = "TestValue";
      TestCommon?.Show($"{methodName}", result, compare);
    }
    #endregion

    #region Data Test Methods

    // Creates and returns a clone of the object.
    private static void Clone()
    {
      var methodName = "Clone()";

      var dataColumn = new LJCDataColumn("TestValue", "3");

      // Test Method
      var newDataColumn = dataColumn.Clone();
      var result = $"{newDataColumn?.PropertyName}";
      var compare = "TestValue";
      TestCommon?.Show($"{methodName}", result, compare);
    }

    // Formats the column value for an SQL string.
    private static void FormatValue()
    {
      var methodName = "FormatValue()";

      var dataColumn = new LJCDataColumn("TestValue")
      {
        Value = 3
      };
      // Test Method
      var result = dataColumn.FormatValue();
      var compare = "'3'";
      TestCommon?.Show($"{methodName}1", result!, compare);

      dataColumn = new LJCDataColumn("TestValue", "O'Brian");
      // Test Method
      result = dataColumn.FormatValue();
      compare = "'O''Brian'";
      TestCommon?.Show($"{methodName}2", result, compare);

      dataColumn = new LJCDataColumn("TestValue", "true", LJC.TypeBoolean);
      // Test Method
      result = dataColumn.FormatValue();
      compare = "1";
      TestCommon?.Show($"{methodName}3", result, compare);

      var dateTime = new DateTime(2026, 1, 1);
      var dateTimeString = dateTime.ToString();
      dataColumn = new LJCDataColumn("TestValue", dateTimeString, LJC.TypeDateTime);
      result = dataColumn.FormatValue();
      compare = "'2026/01/01 00:00:00'";
      TestCommon?.Show($"{methodName}4", result, compare);
    }

    // Returns the object string identifier.
    private static void TestToString()
    {
      var methodName = "TestToString()";

      var dataColumn = new LJCDataColumn("TestValue")
      {
        Value = 3
      };
      // Test Method
      var result = dataColumn.ToString();
      var compare = "TestValue:3";
      TestCommon?.Show($"{methodName}1", result, compare);

      var dateTime = new DateTime(2026, 1, 1);
      var dateTimeString = dateTime.ToString();
      dataColumn = new LJCDataColumn("TestValue", dateTimeString, LJC.TypeDateTime);
      // Test Method
      result = dataColumn.ToString();
      compare = "TestValue:1/1/2026 12:00:00 AM";
      TestCommon?.Write("ToStringMethod()2", result, compare);
      TestCommon?.Show($"{methodName}2", result, compare);
    }

    // Creates a LJCDataValue object from an LJCDataColumn object.
    private static void CreateValue()
    {
      var methodName = "CreateValue()";

      var dataColumn = new LJCDataColumn("TestValue")
      {
        Value = 3
      };
      // Test Method
      var newDataValue = dataColumn;
      var result = $"{newDataValue.Value}";
      var compare = "3";
      TestCommon?.Show($"{methodName}", result, compare);
    }
    #endregion

    #region Data Property Test Methods

    // Gets or sets the AllowDBNull flag.
    private static void AllowDBNull()
    {
      var methodName = "AllowDBNull()";

      // Test Method

      var result = "";
      var compare = "Not Implemented";
      TestCommon?.Show($"{methodName}", result, compare);
    }

    // Gets or sets the AutoIncrement flag.
    private static void AutoIncrement()
    {
      var methodName = "AutoIncrement()";

      // Test Method

      var result = "";
      var compare = "Not Implemented";
      TestCommon?.Show($"{methodName}", result, compare);
    }

    // Gets or sets the Caption value.
    private static void Caption()
    {
      var methodName = "Caption()";

      // Test Method

      var result = "";
      var compare = "Not Implemented";
      TestCommon?.Show($"{methodName}", result, compare);
    }

    // Gets or sets the ColumnName value.
    private static void ColumnName()
    {
      var methodName = "ColumnName()";

      // Test Method

      var result = "";
      var compare = "Not Implemented";
      TestCommon?.Show($"{methodName}", result, compare);
    }

    // Gets or sets the DataTypeName value.
    private static void DataTypeName()
    {
      var methodName = "DataTypeName()";

      // Test Method

      var result = "";
      var compare = "Not Implemented";
      TestCommon?.Show($"{methodName}", result, compare);
    }

    // Gets or sets the MaxLength value.
    private static void MaxLength()
    {
      var methodName = "MaxLength()";

      // Test Method

      var result = "";
      var compare = "Not Implemented";
      TestCommon?.Show($"{methodName}", result, compare);
    }

    // Gets or sets the Fixed Length Field Position value.
    private static void Position()
    {
      var methodName = "Position()";

      // Test Method

      var result = "";
      var compare = "Not Implemented";
      TestCommon?.Show($"{methodName}", result, compare);
    }

    // Gets or sets the PropertyName value.
    private static void PropertyName()
    {
      var methodName = "PropertyName()";

      // Test Method

      var result = "";
      var compare = "Not Implemented";
      TestCommon?.Show($"{methodName}", result, compare);
    }

    // Gets or sets the RenameAs value.
    private static void RenameAs()
    {
      var methodName = "RenameAs()";

      // Test Method

      var result = "";
      var compare = "Not Implemented";
      TestCommon?.Show($"{methodName}", result, compare);
    }

    // Gets or sets the SQLTypeName value.
    private static void SQLTypeName()
    {
      var methodName = "SQLTypeName()";

      // Test Method

      var result = "";
      var compare = "Not Implemented";
      TestCommon?.Show($"{methodName}", result, compare);
    }

    // Gets or sets the Value object.
    private static void Value()
    {
      var methodName = "Value()";

      // Test Method

      var result = "";
      var compare = "Not Implemented";
      TestCommon?.Show($"{methodName}", result, compare);
    }
    #endregion

    #region Additional Property Test Methods

    // Gets or sets the add order index.
    private static void AddOrderIndex()
    {
      var methodName = "AddOrderIndex()";

      // Test Method

      var result = "";
      var compare = "Not Implemented";
      TestCommon?.Show($"{methodName}", result, compare);
    }

    // Gets or sets the default value.
    private static void DefaultValue()
    {
      var methodName = "DefaultValue()";

      // Test Method

      var result = "";
      var compare = "Not Implemented";
      TestCommon?.Show($"{methodName}", result, compare);
    }

    // Gets or sets the changed indicator.
    private static void IsChanged()
    {
      var methodName = "IsChanged()";

      // Test Method

      var result = "";
      var compare = "Not Implemented";
      TestCommon?.Show($"{methodName}", result, compare);
    }

    // Gets or sets the primary key indicator.
    private static void IsPrimaryKey()
    {
      var methodName = "IsPrimaryKey()";

      // Test Method

      var result = "";
      var compare = "Not Implemented";
      TestCommon?.Show($"{methodName}", result, compare);
    }

    // Gets or sets the unique key indicator.
    private static void IsUniqueKey()
    {
      var methodName = "IsUniqueKey()";

      // Test Method

      var result = "";
      var compare = "Not Implemented";
      TestCommon?.Show($"{methodName}", result, compare);
    }

    // Gets or sets the KeyType value.
    // "Natural", "Natural*", "Foreign"
    private static void KeyType()
    {
      var methodName = "KeyType()";

      // Test Method

      var result = "";
      var compare = "Not Implemented";
      TestCommon?.Show($"{methodName}", result, compare);
    }

    // Gets or sets the original value.
    private static void OriginalValue()
    {
      var methodName = "KeyType()";

      // Test Method

      var result = "";
      var compare = "Not Implemented";
      TestCommon?.Show($"{methodName}", result, compare);
    }
    #endregion

    #region View Join Data Property Test Methods

    // Gets or sets the view ID value.
    private static void ID()
    {
      var methodName = "ID()";

      // Test Method

      var result = "";
      var compare = "Not Implemented";
      TestCommon?.Show($"{methodName}", result, compare);
    }

    // Gets or sets the view Sequence value.
    private static void Sequence()
    {
      var methodName = "Sequence()";

      // Test Method

      var result = "";
      var compare = "Not Implemented";
      TestCommon?.Show($"{methodName}", result, compare);
    }

    // Gets or sets the view DataID value.
    private static void ViewDataID()
    {
      var methodName = "ViewDataID()";

      // Test Method

      var result = "";
      var compare = "Not Implemented";
      TestCommon?.Show($"{methodName}", result, compare);
    }

    // Gets or sets the view JoinID value.
    private static void ViewJoinID()
    {
      var methodName = "ViewJoinID()";

      // Test Method

      var result = "";
      var compare = "Not Implemented";
      TestCommon?.Show($"{methodName}", result, compare);
    }

    // Gets or sets the view Width value.
    private static void Width()
    {
      var methodName = "Width()";

      // Test Method

      var result = "";
      var compare = "Not Implemented";
      TestCommon?.Show($"{methodName}", result, compare);
    }
    #endregion
  }
}
