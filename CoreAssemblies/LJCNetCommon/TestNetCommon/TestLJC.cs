// Copyright (c) Lester J.Clark and Contributors.
// Licensed under the MIT License.
// TestLJC.cs
using LJCNetCommon;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;

namespace TestNetCommon
{
  // Provides the LJC test methods.
  internal class TestLJC
  {
    #region Class Data

    // The test common object.
    private LJCTestCommon TestCommon { get; set; }
    #endregion

    #region Constructor Methods

    // Initializes an object instance.
    public TestLJC()
    {
      TestCommon = new LJCTestCommon("TestLJC");
      Console.WriteLine();
      Console.WriteLine("**********************");
      Console.Write("*** LJC ***");
      Run();
    }

    // Runs the test methods.
    private void Run()
    {
      // Common Methods
      DbDateTimeString();
      Keys();
      MinSqlDate();
      ToInt16();
      ToInt32();
      UIDateString();
      UIDateTimeString();
      UITimeString();

      // Check Values Methods
      CheckArgument();
      //CompareNull();
      HasTableColumns1();
      HasTableColumns2();
      HasTableData();
      HasArrayElements();
      HasListItems();
      HasTables();
      HasText();
      IsEqual();
      IsDbMinDate();

      // Console Methods
      //ClearReadKey();
      //ClearReadLine();
      //KeyOption();

      // Object Value Methods
      GetBoolean();
      GetByte();
      GetBytes();
      GetChar();
      GetChars();
      GetDateTime();
      GetDecimal();
      GetDouble();
      GetFloat();
      GetGuid();
      GetInt16();
      GetInt32();
      GetInt64();
      GetString();
      GetValue();

      // Additional Value Methods
      GetDbDateString();
      GetDbDateTime();

      // Project Config Values Methods
      ConfigBool();
      ConfigColor();
      //ConfigString();
      //ConsoleConfig();

      // Serialization Methods
      XmlDeserialize();
      XmlDeserializeMessage();
      XmlSerialize();
      XmlSerializeToString();

      // Text Conversion Methods
      Base64BytesToText();
      TextToBase64Bytes();
      Base64BytesToTextBytes();
      TextBytesToBase64Bytes();
      Base64ToText();
      TextToBase64();
      Base64ToTextBytes();
      TextBytesToBase64();
      BytesToText();
      TextToBytes();
      MemStreamToBytes();
      BytesToMemStream();
      MemStreamToString();
      StringToMemStream();
      XmlDecode();
      XmlEncode();
    }
    #endregion

    #region Common Methods

    // Formats the DateTime value to a date/time string in database format.
    private void DbDateTimeString()
    {
      var methodName = "DbDateTimeString()";

      // Test Method
      var dateTime = new DateTime(2025, 12, 25, 21, 30, 0);
      var result = LJC.DbDateTimeString(dateTime);
      var compare = "2025/12/25 21:30:00";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Creates the keys collection.
    private void Keys()
    {
      var methodName = "Keys()";

      // Test Method
      var keys = LJC.Keys("PropertyName", "SearchValue");

      var value = keys[0].Value;
      var result = "";
      if (value != null)
      {
        result = value.ToString();
      }
      var compare = "SearchValue";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets the minimum date value.
    private void MinSqlDate()
    {
      var methodName = "MinSqlDate()";

      // Test Method
      var result = LJC.MinSqlDate();

      var compare = "1753/01/01 00:00:00";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets a short from a text string.
    private void ToInt16()
    {
      var methodName = "ToInt16()";

      // Test Method
      var value = LJC.ToInt16("3");

      var result = "";
      if (value > 0)
      {
        result = value.ToString();
      }
      var compare = "3";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets an int from a text string.
    private void ToInt32()
    {
      var methodName = "ToInt32()";

      // Test Method
      var value = LJC.ToInt32("3");

      var result = "";
      if (value > 0)
      {
        result = value.ToString();
      }
      var compare = "3";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Format the date value for display.
    private void UIDateString()
    {
      var methodName = "UIDateString()";

      var dateTime = new DateTime(2025, 12, 25, 12, 30, 10);

      // Test Method
      var result = LJC.UIDateString(dateTime);
      var compare = "12/25/2025";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Format the date/time value for display.
    private void UIDateTimeString()
    {
      var methodName = "UIDateTimeString()";

      var dateTime = new DateTime(2025, 12, 25, 12, 30, 10);

      // Test Method
      var result = LJC.UIDateTimeString(dateTime);
      var compare = "12/25/2025 12:30:10";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Format the date/time to time for display.
    private void UITimeString()
    {
      var methodName = "UITimeString()";

      var dateTime = new DateTime(2025, 12, 25, 12, 30, 10);

      // Test Method
      var result = LJC.UITimeString(dateTime);
      var compare = "12:30 PM";
      TestCommon.Show($"{methodName}", result, compare);
    }
    #endregion

    #region Check Values Methods

    // Check for missing argument of type: string with no value, null, 
    //   integer = 0, IList with no items, decimal = 0 or DataTable with no rows.
    private void CheckArgument()
    {
      var methodName = "CheckArgument()";

      // Test Method
      var value = LJC.CheckArgument("X", "StringArg");

      var result = value.ToString();
      var compare = "True";
      TestCommon.Show($"{methodName}-1", result, compare);

      value = LJC.CheckArgument(3, "IntArg");
      result = value.ToString();
      compare = "True";
      TestCommon.Show($"{methodName}-2", result, compare);

      value = LJC.CheckArgument(3.14, "FloatArg");
      result = value.ToString();
      compare = "True";
      TestCommon.Show($"{methodName}-3", result, compare);

      List<string> list = new List<string>();
      value = LJC.CheckArgument(list, "ListArg");
      result = value.ToString();
      compare = "True";
      TestCommon.Show($"{methodName}-4", result, compare);

      DataTable dataTable = new DataTable();
      value = LJC.CheckArgument(dataTable, "DataTableArg");
      result = value.ToString();
      compare = "True";
      TestCommon.Show($"{methodName}-5", result, compare);
    }

    // Compare null values.
    private void CompareNull()
    {
      var methodName = "CompareNull()";

      var result = "";
      var compare = "Not Implemented.";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Checks an ADO DataColumn Collection for items.
    private void HasTableColumns1()
    {
      var methodName = "HasTableColumns1()";

      DataTable dataTable = new DataTable();

      // Test Method
      var value = LJC.HasTableColumns(dataTable.Columns);

      var result = value.ToString();
      var compare = "False";
      TestCommon.Show($"{methodName}-1", result, compare);

      dataTable.Columns.Add("Name", typeof(string));
      value = LJC.HasTableColumns(dataTable.Columns);
      result = value.ToString();
      compare = "True";
      TestCommon.Show($"{methodName}-2", result, compare);
    }

    // Checks a table for data columns.
    private void HasTableColumns2()
    {
      var methodName = "HasTableColumns2()";

      DataTable dataTable = new DataTable();

      // Test Method
      var value = LJC.HasTableColumns(dataTable);

      var result = value.ToString();
      var compare = "False";
      TestCommon.Show($"{methodName}-1", result, compare);

      dataTable.Columns.Add("Name", typeof(string));
      value = LJC.HasTableColumns(dataTable);
      result = value.ToString();
      compare = "True";
      TestCommon.Show($"{methodName}-2", result, compare);
    }

    // Checks a data table for rows.
    private void HasTableData()
    {
      var methodName = "HasTableData()";

      DataTable dataTable = new DataTable();
      dataTable.Columns.Add("Name", typeof(string));

      // Test Method
      var value = LJC.HasTableData(dataTable);

      var result = value.ToString();
      var compare = "False";
      TestCommon.Show($"{methodName}-2", result, compare);

      object[] values = new object[]
      {
        "NameValue",
      };
      dataTable.Rows.Add(values);
      value = LJC.HasTableData(dataTable);
      result = value.ToString();
      compare = "True";
      TestCommon.Show($"{methodName}-2", result, compare);
    }

    // Checks an array for elements.
    private void HasArrayElements()
    {
      var methodName = "HasArrayElements()";

      var array = new string[0];

      // Test Method
      var value = LJC.HasArrayElements(array);

      var result = value.ToString();
      var compare = "False";
      TestCommon.Show($"{methodName}-1", result, compare);

      array = new string[]
      {
        "Value1",
        "Value2"
      };
      value = LJC.HasArrayElements(array);
      result = value.ToString();
      compare = "True";
      TestCommon.Show($"{methodName}-2", result, compare);
    }

    // Checks an IList collection for items.
    private void HasListItems()
    {
      var methodName = "HasListItems()";

      var list = new List<string>();

      // Test Method
      var value = LJC.HasListItems(list);

      var result = value.ToString();
      var compare = "False";
      TestCommon.Show($"{methodName}-1", result, compare);

      list.Add("Value");
      value = LJC.HasListItems(list);
      result = value.ToString();
      compare = "True";
      TestCommon.Show($"{methodName}-2", result, compare);
    }

    // Checks a DataSet for tables.
    private void HasTables()
    {
      var methodName = "HasTables()";

      var dataSet = new DataSet();

      // Test Method
      var value = LJC.HasTables(dataSet);

      var result = value.ToString();
      var compare = "False";
      TestCommon.Show($"{methodName}-1", result, compare);

      dataSet.Tables.Add(new DataTable("Name"));
      value = LJC.HasTables(dataSet);
      result = value.ToString();
      compare = "True";
      TestCommon.Show($"{methodName}-2", result, compare);
    }

    // Checks if a text value exists.
    private void HasText()
    {
      var methodName = "HasText()";

      var text = "";

      // Test Method
      var value = LJC.HasText(text);

      var result = value.ToString();
      var compare = "False";
      TestCommon.Show($"{methodName}-1", result, compare);

      text = "Text";
      value = LJC.HasText(text);
      result = value.ToString();
      compare = "True";
      TestCommon.Show($"{methodName}-2", result, compare);
    }

    // Checks if two values are equal.
    private void IsEqual()
    {
      var methodName = "IsEqual()";

      string compareValue = null;
      string compareTo = null;

      // Test Method
      var value = LJC.IsEqual(compareValue, compareTo);

      var result = value.ToString();
      var compare = "True";
      TestCommon.Show($"{methodName}-1", result, compare);

      compareTo = "X";
      value = LJC.IsEqual(compareValue, compareTo);
      result = value.ToString();
      compare = "False";
      TestCommon.Show($"{methodName}-2", result, compare);

      compareValue = "x";
      value = LJC.IsEqual(compareValue, compareTo);
      result = value.ToString();
      compare = "True";
      TestCommon.Show($"{methodName}-3", result, compare);

      compareValue = "x";
      value = LJC.IsEqual(compareValue, compareTo, true);
      result = value.ToString();
      compare = "False";
      TestCommon.Show($"{methodName}-4", result, compare);
    }

    // Check for DB Minimum date or less.
    private void IsDbMinDate()
    {
      var methodName = "IsDbMinDate()";

      var dateTime = new DateTime(1752, 1, 1);

      // Test Method
      var value = LJC.IsDbMinDate(dateTime);

      var result = value.ToString();
      var compare = "True";
      TestCommon.Show($"{methodName}-1", result, compare);

      dateTime = new DateTime(1753, 1, 1);
      value = LJC.IsDbMinDate(dateTime);
      result = value.ToString();
      compare = "True";
      TestCommon.Show($"{methodName}-2", result, compare);

      dateTime = new DateTime(1753, 1, 2);
      value = LJC.IsDbMinDate(dateTime);
      result = value.ToString();
      compare = "False";
      TestCommon.Show($"{methodName}", result, compare);
    }
    #endregion

    #region Console Methods

    // Clears an invalid ReadKey() selection.
    private void ClearReadKey()
    {
      Console.WriteLine();
      Console.WriteLine("TestLJC.ClearReadKey()");

      Console.Write("Press the [backspace] key: ");
      Console.ReadKey();
      var charValue = '\b';

      // Test Method
      LJC.ClearReadKey("Press the [backspace] key: ", charValue);

      Console.ReadKey();
      Console.WriteLine();
      Console.Write("Press the [space] key: ");
      Console.ReadKey();
      charValue = ' ';
      LJC.ClearReadKey("Press the [space] key: ", charValue);

      Console.ReadKey();
      Console.WriteLine();
      Console.Write("Press the [tab] key: ");
      Console.ReadKey();
      charValue = '\t';
      LJC.ClearReadKey("Press the [tab] key: ", charValue);

      Console.ReadKey();
      Console.WriteLine();
      Console.Write("Press the [enter] key: ");
      Console.ReadKey();
      charValue = '\r';
      LJC.ClearReadKey("Press the [enter] key: ", charValue);

      Console.ReadKey();
      Console.WriteLine();
    }

    // Clears an invalid ReadLine() selection.
    private void ClearReadLine()
    {
      Console.WriteLine();
      Console.WriteLine("TestLJC.ClearReadLine()");

      Console.Write("Press the [enter] key: X");
      Console.ReadLine();
      var value = "X";

      // Test Method
      LJC.ClearReadLine("Press the [enter] key: ", value);

      Console.ReadKey();
      Console.WriteLine();
    }

    // Get a console character option value.
    private void KeyOption()
    {
      Console.WriteLine();
      Console.WriteLine("TestLJC.KeyOption()");

      var options = "X";
      Console.WriteLine("Valid options are 'X'.");
      Console.WriteLine();
      Console.Write("Enter an option: ");

      // Test Method
      LJC.KeyOption("Enter an option: ", options);
    }
    #endregion

    #region Object Value Methods

    // Gets a decimal value from an object.
    private void GetBoolean()
    {
      var methodName = "GetBoolean()";

      // Simulates an Object value like that received from a DataTable.
      bool setup = true;
      object obj = setup;

      // Gets a short value from an object.
      var value = LJC.GetBoolean(obj);
      var result = value.ToString();
      var compare = "True";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets a byte value from an object.
    private void GetByte()
    {
      var methodName = "GetByte()";

      // Simulates an Object value like that received from a DataTable.
      byte setup = Convert.ToByte('A');
      object obj = setup;

      // Gets a byte value from an object.
      byte value = LJC.GetByte(obj);
      var result = value.ToString();
      var compare = "65";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets an array of bytes from an object.
    private void GetBytes()
    {
      var methodName = "GetBytes()";

      // Simulates an Object value.
      byte[] a = LJC.TextToBytes("A");
      byte[] b = LJC.TextToBytes("B");
      var setup = new byte[]
      {
        a[0],
        b[0],
      };
      object obj = setup;

      // Test Method
      byte[] value = LJC.GetBytes(obj);

      var resultValue = value[0];
      var result = resultValue.ToString();
      var compare = "65";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets a character value from an object.
    private void GetChar()
    {
      var methodName = "GetChar()";

      // Simulates an Object value like that received from a DataTable.
      char setup = Convert.ToChar('A');
      object obj = setup;

      // Gets a byte value from an object.
      char value = LJC.GetChar(obj);
      var result = value.ToString();
      var compare = "A";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets a character array from an object.
    private void GetChars()
    {
      var methodName = "GetChars()";

      // Simulates an Object value like that received from a DataTable.
      var setup = new char[]
      {
        'A',
        'B',
      };
      object obj = setup;

      // Test Method
      char[] value = LJC.GetChars(obj);

      var resultValue = value[0];
      var result = resultValue.ToString();
      var compare = "A";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets a DateTime value from an object.
    private void GetDateTime()
    {
      var methodName = "GetDateTime()";

      // Simulates an Object value like that received from a DataTable.
      string setup = "2026/06/15 12:30:00 PM";
      object obj = setup;

      // Gets a decimal value from an object.
      DateTime? returnValue = LJC.GetDateTime(obj);
      if (returnValue != null)
      {
        DateTime value = (DateTime)returnValue;
        var result = $"{value:yyyy/MM/dd HH:mm:ss tt}";
        var compare = value.ToString("yyyy/MM/dd HH:mm:ss tt");
        TestCommon.Show($"{methodName}-1", result, compare);

        compare = "2026/06/15 12:30:00 PM";
        TestCommon.Show($"{methodName}-2", result, compare);
      }
    }

    // Gets a decimal value from an object.
    private void GetDecimal()
    {
      var methodName = "GetDecimal()";

      // Simulates an Object value like that received from a DataTable.
      decimal setup = 3.14m;
      object obj = setup;

      // Gets a decimal value from an object.
      decimal value = LJC.GetDecimal(obj);
      var result = value.ToString();
      var compare = "3.14";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets a double value from an object.
    private void GetDouble()
    {
      var methodName = "GetDouble()";

      // Simulates an Object value like that received from a DataTable.
      double setup = 3.14d;
      object obj = setup;

      // Gets a decimal value from an object.
      var value = LJC.GetDouble(obj);
      var result = value.ToString();
      var compare = "3.14";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets a float value from an object.
    private void GetFloat()
    {
      var methodName = "GetFloat()";

      // Simulates an Object value like that received from a DataTable.
      float setup = 3.14f;
      object obj = setup;

      // Gets a decimal value from an object.
      var value = LJC.GetFloat(obj);
      var result = value.ToString();
      var compare = "3.14";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets a GUID value from an object.
    private void GetGuid()
    {
      var methodName = "GetGuid()";

      // Simulates an Object value.
      var guid = Guid.NewGuid();
      object obj = guid;

      // Test Method
      var value = LJC.GetGuid(obj);
      var result = value.ToString();
      result = result.Length.ToString();
      var compare = "36";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets a short value from an object.
    private void GetInt16()
    {
      var methodName = "GetInt16()";

      // Simulates an Object value like that received from a DataTable.
      short setup = 3;
      object obj = setup;

      // Gets a short value from an object.
      short value = LJC.GetInt16(obj);
      var result = value.ToString();
      var compare = "3";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets an integer value from an object.
    private void GetInt32()
    {
      var methodName = "GetInt32()";

      // Simulates an Object value like that received from a DataTable.
      int setup = 3;
      object obj = setup;

      // Gets an int value from an object.
      int value = LJC.GetInt32(obj);
      var result = value.ToString();
      var compare = "3";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets a long value from an object.
    private void GetInt64()
    {
      var methodName = "GetInt64()";

      // Simulates an Object value like that received from a DataTable.
      long setup = 3;
      object obj = setup;

      // Gets a long value from an object.
      long value = LJC.GetInt64(obj);
      var result = value.ToString();
      var compare = "3";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets a trimmed string value from an object.
    private void GetString()
    {
      var methodName = "GetString()";

      // Simulates an Object value like that received from a DataTable.
      string setup = "3";
      object obj = setup;

      // Gets a string value from an object.
      var result = LJC.GetString(obj);
      var compare = "3";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets an instantiated object value.
    private void GetValue()
    {
      var methodName = "GetValue()";

      object setup = "A";

      // Test Method
      var value = LJC.GetValue(setup);

      var result = LJC.GetString(value);
      var compare = "A";
      TestCommon.Show($"{methodName}", result, compare);
    }
    #endregion

    #region Additional Value Methods

    // Gets a database DateTime string value from an object.
    private void GetDbDateString()
    {
      var methodName = "GetDbDateString()";

      // Simulates an Object value.
      var dateTime = new DateTime(2026, 10, 1);
      object obj = dateTime;

      // Test Method
      var result = LJC.GetDbDateString(obj);

      var compare = "2026/10/01 00:00:00";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets a DateTime value from an object.
    private void GetDbDateTime()
    {
      var methodName = "GetDbDateTime()";

      var setup = "10/1/2026 00:00:00";
      object obj = setup;

      // Test Method
      var value = LJC.GetDbDateTime(obj);

      var result = LJC.GetDbDateString(value);
      var compare = "2026/10/01 00:00:00";
      TestCommon.Show($"{methodName}-1", result, compare);

      setup = "2026/10/1 00:00:00";
      obj = setup;
      value = LJC.GetDbDateTime(obj);
      result = LJC.GetDbDateString(value);
      compare = "2026/10/01 00:00:00";
      TestCommon.Show($"{methodName}-2", result, compare);
    }
    #endregion

    #region Project Config Values Methods

    // Retrieves the Config bool value.
    private void ConfigBool()
    {
      var methodName = "ConfigBool()";

      bool localDbAccess = LJC.ConfigBool("LocalDbDataAccess");
      var result = localDbAccess.ToString();
      var compare = "False";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Retrieves the Config Color value.
    private void ConfigColor()
    {
      var methodName = "ConfigColor()";

      // This returns var beginColor that is Color.AliceBlue.
      // If the key is not found it returns Color.Black.
      LJC.ConfigColor("BeginColor", out Color beginColor);
      var result = beginColor.ToString();
      var compare = "Color [Black]";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Retrieves the Config string value.
    private void ConfigString()
    {
      var methodName = "ConfigString()";

      string result = LJC.ConfigString("ConnectionType");
      string compare = null;
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Accept or Select the DataConfig.
    private void ConsoleConfig()
    {
      var methodName = "ConsoleConfig()";

      var result = "";
      var compare = "Not Implemented.";
      TestCommon.Show($"{methodName}", result, compare);
    }
    #endregion

    #region Serialization Methods

    // Deserialize an XML message file to an object.
    private void XmlDeserialize()
    {
      var methodName = "XmlDeserialize()";

      // Setup
      var person = new Person()
      {
        Id = 1,
        Name = "Text",
        PrincipleFlag = true
      };
      string file = "Text.xml";
      LJC.XmlSerialize(person.GetType(), person, null, file);

      // Deserialize an XML message file to an object.
      Person newPerson;
      newPerson = LJC.XmlDeserialize(typeof(Person), file) as Person;
      var result = newPerson.Name;
      var compare = "Text";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Deserialize an XML message string to an object.
    private void XmlDeserializeMessage()
    {
      var methodName = "XmlDeserializeMessage()";

      // Setup
      var person = new Person()
      {
        Id = 2,
        Name = "Text",
        PrincipleFlag = true
      };
      string message = LJC.XmlSerializeToString(person.GetType(), person, null);

      // Deserialize an XML message string to an object.
      Person newPerson;
      newPerson = LJC.XmlDeserializeMessage(typeof(Person), message) as Person;
      var result = newPerson.Name;
      var compare = "Text";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Serialize an object to an XML message file.
    private void XmlSerialize()
    {
      var methodName = "XmlSerialize()";

      // Setup
      var person = new Person()
      {
        Id = 2,
        Name = "Text",
        PrincipleFlag = true
      };
      string file = "Text.xml";

      // Serialize an object to an XML message file.
      LJC.XmlSerialize(person.GetType(), person, null, file);

      // Check the object.
      Person newPerson;
      newPerson = LJC.XmlDeserialize(typeof(Person), file) as Person;
      var result = newPerson.Name;
      var compare = "Text";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Serialize an object to an XML message string.
    private void XmlSerializeToString()
    {
      var methodName = "XmlSerializeToString()";

      // Serialize an object to an XML message string.
      var person = new Person()
      {
        Id = 2,
        Name = "Text",
        PrincipleFlag = true
      };
      string message = LJC.XmlSerializeToString(person.GetType(), person, null);

      // Check the object.
      Person newPerson;
      newPerson = LJC.XmlDeserializeMessage(typeof(Person), message) as Person;
      var result = newPerson.Name;
      var compare = "Text";
      TestCommon.Show($"{methodName}", result, compare);
    }
    #endregion

    #region Text Conversion Methods

    // Decodes a Base64 byte array to a Text value.
    private void Base64BytesToText()
    {
      var methodName = "Base64BytesToText()";

      // Setup
      // Encodes a Text value to a Base64 byte array.
      byte[] base64Bytes = LJC.TextToBase64Bytes("Text");

      // Decodes a Base64 byte array to a Text value.
      var result = LJC.Base64BytesToText(base64Bytes);
      var compare = "Text";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Encodes a Text value to a Base64 byte array.
    private void TextToBase64Bytes()
    {
      var methodName = "TextToBase64Bytes()";

      // Create Text from Base64 byte array.
      byte[] base64Bytes = LJC.TextToBase64Bytes("Text");

      // Check the text.
      var result = LJC.Base64BytesToText(base64Bytes);
      var compare = "Text";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Decodes a Base64 byte array to a Text byte array.
    private void Base64BytesToTextBytes()
    {
      var methodName = "Base64BytesToTextBytes()";

      // Setup
      // Encodes a Text value to a Base64 byte array.
      byte[] base64Bytes = LJC.TextToBase64Bytes("Text");

      // Decodes a Base64 byte array to a Text byte array.
      byte[] textBytes = LJC.Base64BytesToTextBytes(base64Bytes);

      // Check the text.
      var result = LJC.BytesToText(textBytes);
      var compare = "Text";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Encodes a Text byte array to a Base64 byte array.
    private void TextBytesToBase64Bytes()
    {
      var methodName = "TextBytesToBase64Bytes()";

      // Setup
      // Creates a byte array from text.
      byte[] textBytes = LJC.TextToBytes("Text");

      // Encodes a byte array to a Base64 byte array.
      byte[] base64Bytes = LJC.TextBytesToBase64Bytes(textBytes);

      // Check the text.
      var result = LJC.Base64BytesToText(base64Bytes);
      var compare = "Text";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Decodes a Base64 value to a Text value.
    private void Base64ToText()
    {
      var methodName = "Base64ToText()";

      // Setup
      // Encodes a Text value to a Base64 value.
      string base64 = LJC.TextToBase64("Text");

      // Decodes a Base64 string to Text.
      var result = LJC.Base64ToText(base64);
      var compare = "Text";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Encodes a Text value to a Base64 value.
    private void TextToBase64()
    {
      var methodName = "TextToBase64()";

      string text = "Text";

      // Encodes text to a Base64 string.
      string base64 = LJC.TextToBase64(text);

      // Check the text.
      var result = LJC.Base64ToText(base64);
      var compare = "Text";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Decodes a Base64 value to a Text byte array.
    private void Base64ToTextBytes()
    {
      var methodName = "Base64ToTextBytes()";

      // Setup
      // Encodes a Text value to a Base64 value.
      string base64 = LJC.TextToBase64("Text");

      // Decodes a Base64 value to a Text byte array.
      byte[] textBytes = LJC.Base64ToTextBytes(base64);

      // Check the text.
      var result = LJC.BytesToText(textBytes);
      var compare = "Text";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Encodes a Text byte array to a Base64 value.
    private void TextBytesToBase64()
    {
      var methodName = "TextBytesToBase64()";

      // Setup
      // Creates a byte array from text.
      byte[] TextBytes = LJC.TextToBytes("Text");

      // Encodes a Text byte array to a Base64 value.
      string base64 = LJC.TextBytesToBase64(TextBytes);

      // Check the text.
      var result = LJC.Base64ToText(base64);
      var compare = "Text";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Creates text from a byte array.
    private void BytesToText()
    {
      var methodName = "BytesToText()";

      // Setup
      // Creates a byte array from text.
      byte[] bytes = LJC.TextToBytes("Text");

      // Creates text from a byte array.
      var result = LJC.BytesToText(bytes);
      var compare = "Text";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Creates a byte array from text.
    private void TextToBytes()
    {
      var methodName = "TextToBytes()";

      // Setup
      string text = "Text";

      // Creates a byte array from text.
      byte[] bytes = LJC.TextToBytes(text);

      // Check the text.
      var result = LJC.BytesToText(bytes);
      var compare = "Text";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Copies a memory stream to a byte array.
    private void MemStreamToBytes()
    {
      var methodName = "MemStreamToBytes()";

      // Setup
      byte[] textBytes;
      // Creates a memory stream from a string.
      using (Stream stream = LJC.StringToMemStream("Text"))
      {
        // Copies a memory stream to a byte array.
        textBytes = LJC.MemStreamToBytes(stream);
      }

      // Check the text.
      var result = LJC.BytesToText(textBytes);
      var compare = "Text";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Copies a byte array to a memory stream.
    private void BytesToMemStream()
    {
      var methodName = "BytesToMemStream()";

      // Setup
      // Creates a byte array from text.
      byte[] bytes = LJC.TextToBytes("Text");

      // Copies a byte array to a memory stream.
      using (Stream stream = LJC.BytesToMemStream(bytes))
      {
        // Check the text.
        var result = LJC.MemStreamToString(stream);
        var compare = "Text";
        TestCommon.Show($"{methodName}", result, compare);
      }
    }

    // Creates a string from a memory stream.
    private void MemStreamToString()
    {
      var methodName = "MemStreamToString()";

      // Setup
      // Creates a memory stream from a string.
      using (Stream stream = LJC.StringToMemStream("Text"))
      {
        // Creates a string from a memory stream.
        var result = LJC.MemStreamToString(stream);
        var compare = "Text";
        TestCommon.Show($"{methodName}", result, compare);
      }
    }

    // Creates a memory stream from a string.
    private void StringToMemStream()
    {
      var methodName = "StringToMemStream()";

      using (Stream stream = LJC.StringToMemStream("Text"))
      {
        // Check the text.
        var result = LJC.MemStreamToString(stream);
        var compare = "Text";
        TestCommon.Show($"{methodName}", result, compare);
      }
    }

    // Decodes an encoded XML string.
    private void XmlDecode()
    {
      var methodName = "XmlDecode()";

      // Setup
      var xml = "<text>Here & There</text>";
      // Encodes a string with XML escape values.
      string encoded = LJC.XmlEncode(xml);

      // Decodes an encoded XML string.
      var result = LJC.XmlDecode(encoded);
      var compare = "<text>Here & There</text>";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Encodes a string with XML escape values.
    private void XmlEncode()
    {
      var methodName = "XmlEncode()";

      // Setup
      string xml = "<text>Here & There</text>";

      // Encodes a string with XML escape values.
      string encoded = LJC.XmlEncode(xml);

      // Check the text.
      var result = LJC.XmlDecode(encoded);
      var compare = "<text>Here & There</text>";
      TestCommon.Show($"{methodName}", result, compare);
    }
    #endregion
  }

  public class Person
  {
    public long Id { get; set; }
    public string Name { get; set; }
    public bool PrincipleFlag { get; set; }
  }
}
