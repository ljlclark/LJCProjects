// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// TestNetString5.cs
using LJCNetCommon5;

namespace TestNetCommon5
{
  // Provides LJCNetString test methods.
  internal class TestNetString
  {
    #region Properties

    // Gets or sets the TestCommon object.
    private LJCTestCommon TestCommon { get; set; } = null!;
    #endregion

    #region Constructor Methods

    // Initializes an object instance.
    public TestNetString(bool showNotImplemented)
    {
      TestCommon = new LJCTestCommon("TestNetString")
      {
        ShowNotImplemented = showNotImplemented,
      };
      Run();
    }

    // Runs the test methods.
    private void Run()
    {
      // Checking String Values Test Methods
      HasValue();
      IsDigits();
      IsEqual();

      // Formatting a String Test Methods
      AddDelimitedValue();
      DelimitValues();
      ExceptionString();
      FormatValue();
      GetPropertyName();
      GetSearchName();
      InitString();
      ScrubDelimitedValues();
      SplitSeparator();
      SplitSeparators();
      Truncate();

      // Soundex Test Methods
      CreateLSoundex();
      CreatePSoundex();
      Soundex();
      IsSoundexLetter();
      Phonetic();

      // Other Test Methods
      AddObjectArgError();
      ThrowArgError();
    }
    #endregion

    #region Checking String Values Test Methods

    // Checks if a text value exists.
    private void HasValue()
    {
      var methodName = "HasValue()";

      string? text = null;
      var value = LJC.HasText(text);
      var result = value.ToString();
      var compare = "False";
      TestCommon.Show($"{methodName}-1: text", result, compare);

      text = "  ";
      value = LJC.HasText(text);
      result = value.ToString();
      compare = "False";
      TestCommon.Show($"{methodName}-2: text", result, compare);

      text = " x ";
      value = LJC.HasText(text);
      result = value.ToString();
      compare = "True";
      TestCommon.Show($"{methodName}-3: text", result, compare);
    }

    // Checks a string value for digits.
    private void IsDigits()
    {
      var methodName = "IsDigits()";

      string? text = null;
      var value = LJCNetString.IsDigits(text);
      var result = value.ToString();
      var compare = "False";
      TestCommon.Show($"{methodName}-1: text", result, compare);

      text = "A123";
      value = LJCNetString.IsDigits(text);
      result = value.ToString();
      compare = "False";
      TestCommon.Show($"{methodName}-2: text", result, compare);

      text = "123";
      value = LJCNetString.IsDigits(text);
      result = value.ToString();
      compare = "True";
      TestCommon.Show($"{methodName}-3: text", result, compare);
    }

    // Do an Ignore Case string compare.
    private void IsEqual()
    {
      var methodName = "IsEqual()";

      string? stringA = null;
      string? stringB = null;
      var value = LJCNetString.IsEqual(stringA, stringB);
      var result = value.ToString();
      var compare = "True";
      TestCommon.Show($"{methodName}-1: text", result, compare);

      stringA = "Check";
      stringB = null;
      value = LJCNetString.IsEqual(stringA, stringB);
      result = value.ToString();
      compare = "False";
      TestCommon.Show($"{methodName}-2: text", result, compare);

      stringA = "Check";
      stringB = "check";
      value = LJCNetString.IsEqual(stringA, stringB);
      result = value.ToString();
      compare = "True";
      TestCommon.Show($"{methodName}-3: text", result, compare);
    }
    #endregion

    #region Formatting a String Test Methods

    // Adds a value to a comma delimited string.
    private void AddDelimitedValue()
    {
      var methodName = "AddDelimitedValue()";

      string? text = null;
      LJCNetString.AddDelimitedValue(ref text, "One");
      var result = text;
      var compare = "One";
      TestCommon.Show($"{methodName}-1: text", result, compare);

      LJCNetString.AddDelimitedValue(ref text, "Two");
      result = text;
      compare = "One, Two";
      TestCommon.Show($"{methodName}-2: text", result, compare);
    }

    // Adds delimiters to one or more values.
    private void DelimitValues()
    {
      var methodName = "DelimitValues()";

      string? text = null;
      var result = LJCNetString.DelimitValues(text, "+", "-");
      string compare = "No Result";
      TestCommon.Show($"{methodName}-1: text", result, compare);

      text = "One, Two";
      result = LJCNetString.DelimitValues(text, "+", "-");
      compare = "+One-, +Two-";
      TestCommon.Show($"{methodName}-2: text", result, compare);

      text = "One-, +Two";
      result = LJCNetString.DelimitValues(text, "+", "-");
      compare = "+One-, +Two-";
      TestCommon.Show($"{methodName}-3: text", result, compare);
    }

    // Creates an exception string with outer and inner exception.
    private void ExceptionString()
    {
      var methodName = "ExceptionString()";

      var message = "The Main Message";
      var inner = new Exception("The Inner Message");
      var exception = new Exception(message, inner)
      {
        Source = "TestNetStringProgram"
      };
      var result = LJCNetString.ExceptionString(exception);
      var compare = "TestNetStringProgram\r\nThe Main Message\r\n";
      compare += "The Inner Message\r\n";
      TestCommon.Show($"{methodName}: exception", result, compare);
    }

    // Formats the column value for the SQL string.
    private void FormatValue()
    {
      var methodName = "FormatValue()";

      object? value = null;
      var result = LJCNetString.FormatValue(value, LJC.TypeString);
      var compare = "null";
      TestCommon.Show($"{methodName}-1: value", result, compare);

      string? text = null;
      result = LJCNetString.FormatValue(text, LJC.TypeString);
      compare = "null";
      TestCommon.Show($"{methodName}-2: text", result, compare);

      text = "What?";
      result = LJCNetString.FormatValue(text, LJC.TypeString);
      compare = "'What?'";
      TestCommon.Show($"{methodName}-3: text", result, compare);

      bool boolValue = false;
      result = LJCNetString.FormatValue(boolValue, LJC.TypeBoolean);
      compare = "0";
      TestCommon.Show($"{methodName}-4: boolValue", result, compare);

      var dateTime = new DateTime(2000, 1, 1);
      result = LJCNetString.FormatValue(dateTime, LJC.TypeDateTime);
      compare = "'2000/01/01 00:00:00'";
      TestCommon.Show($"{methodName}-5: dateTime", result, compare);

      dateTime = new DateTime(1752, 1, 1);
      result = LJCNetString.FormatValue(dateTime, LJC.TypeDateTime);
      compare = "null";
      TestCommon.Show($"{methodName}-6: dateTime", result, compare);
    }

    // Gets a column name with underscores converted to Pascal case.
    private void GetPropertyName()
    {
      var methodName = "GetPropertyName()";

      string? text = null;
      var result = LJCNetString.GetPropertyName(text);
      var compare = "No Result";
      TestCommon.Show($"{methodName}-1: text", result, compare);

      text = "makepropertyname";
      result = LJCNetString.GetPropertyName(text);
      compare = "Makepropertyname";
      TestCommon.Show($"{methodName}-2: text", result, compare);

      text = "make_property_name";
      result = LJCNetString.GetPropertyName(text);
      compare = "MakePropertyName";
      TestCommon.Show($"{methodName}-3: text", result, compare);
    }

    // Gets the Search Property name.
    private void GetSearchName()
    {
      var methodName = "GetSearchName()";

      var text = "TableName.ColumnName";
      var result = LJCNetString.GetSearchName(text);
      var compare = "ColumnName";
      TestCommon.Show($"{methodName}-1: text", result, compare);

      text = "ColumnName";
      result = LJCNetString.GetSearchName(text);
      compare = "ColumnName";
      TestCommon.Show($"{methodName}-2: text", result, compare);
    }

    // Initializes a string to the trimmed value or null.
    private void InitString()
    {
      var methodName = "InitString()";

      string? text = null;
      string? result = LJCNetString.InitString(text);
      string compare = "No Result";
      TestCommon.Show($"{methodName}-1 text", result, compare);

      text = "  ";
      result = LJCNetString.InitString(text);
      compare = "No Result";
      TestCommon.Show($"{methodName}-2 text", result, compare);

      text = " What? ";
      result = LJCNetString.InitString(text);
      compare = "What?";
      TestCommon.Show($"{methodName}-3 text", result, compare);
    }

    // Scrubs extra blanks from the comma delimited string.
    private void ScrubDelimitedValues()
    {
      var methodName = "ScrubDelimitedValues()";

      string? text = null;
      string result = LJCNetString.ScrubDelimitedValues(text);
      string compare = "No Result";
      TestCommon.Show($"{methodName}-1 text", result, compare);

      text = "  One , Two ";
      result = LJCNetString.ScrubDelimitedValues(text);
      compare = "One, Two";
      TestCommon.Show($"{methodName}-2 text", result, compare);

      text = "  One  Two ";
      result = LJCNetString.ScrubDelimitedValues(text);
      compare = "One  Two";
      TestCommon.Show($"{methodName}-3 text", result, compare);
    }

    // Split a string on a single separator without empty entries.
    private void SplitSeparator()
    {
      var methodName = "SplitSeparator()";

      string? text = null;
      string[]? values = LJCNetString.Split(text);
      string? result = null;
      if (values != null)
      {
        result = string.Concat(values);
      }
      string compare = "No Result";
      TestCommon.Show($"{methodName}-1 text", result, compare);

      text = " One , Two ";
      values = LJCNetString.Split(text);
      result = null;
      if (values != null)
      {
        result = string.Concat(values);
      }
      compare = " One  Two ";
      TestCommon.Show($"{methodName}-2 text", result, compare);

      text = "One| Two";
      values = LJCNetString.Split(text, "|");
      result = null;
      if (values != null)
      {
        result = string.Concat(values);
      }
      compare = "One Two";
      TestCommon.Show($"{methodName}-3 text", result, compare);
    }

    // Split a string on multiple separators without empty entries.
    private void SplitSeparators()
    {
      var methodName = "SplitSeparators()";

      string? text = null;
      string[] separators = [",", "|"];
      string[]? values = LJCNetString.Split(text, separators);
      string? result = null;
      if (values != null)
      {
        result = string.Concat(values);
      }
      string compare = "No Result";
      TestCommon.Show($"{methodName}-1 text", result, compare);

      text = " One , Two | Three";
      values = LJCNetString.Split(text, separators);
      result = null;
      if (values != null)
      {
        result = string.Concat(values);
      }
      compare = " One  Two  Three";
      TestCommon.Show($"{methodName}-2 text", result, compare);
    }

    // Truncates a text string to the specified length.
    private void Truncate()
    {
      var methodName = "Truncate()";

      string? text = null;
      string? result = LJCNetString.Truncate(text, 2);
      string compare = "No Result";
      TestCommon.Show($"{methodName}-1 text", result, compare);

      text = "Test";
      result = LJCNetString.Truncate(text, 5);
      compare = "Test";
      TestCommon.Show($"{methodName}-2 text", result, compare);

      text = "Test";
      result = LJCNetString.Truncate(text, 3);
      compare = "Tes";
      TestCommon.Show($"{methodName}-3 text", result, compare);
    }
    #endregion

    #region Soundex Test Methods

    // Creates a letter based soundex value.
    private void CreateLSoundex()
    {
      var methodName = "CreateLSoundex()";

      string? text = null;
      string? result = LJCNetString.CreateLSoundex(text);
      string compare = "No Result";
      TestCommon.Show($"{methodName}-1 text", result, compare);

      text = "Rattan";
      result = LJCNetString.CreateLSoundex(text);
      compare = "RTN";
      TestCommon.Show($"{methodName}-2 text", result, compare);
    }

    // Creates a Phonetic based soundex value.
    private void CreatePSoundex()
    {
      var methodName = "CreatePSoundex()";

      string? text = null;
      string? result = LJCNetString.CreatePSoundex(text);
      string compare = "No Result";
      TestCommon.Show($"{methodName}-1 text", result, compare);

      text = "Psychology";
      result = LJCNetString.CreatePSoundex(text);
      compare = "SCHLGY";
      TestCommon.Show($"{methodName}-2 text", result, compare);

      text = "Carol";
      result = LJCNetString.CreatePSoundex(text);
      compare = "KRL";
      TestCommon.Show($"{methodName}-3 text", result, compare);

      text = "Ceiling";
      result = LJCNetString.CreatePSoundex(text);
      compare = "SLNG";
      TestCommon.Show($"{methodName}-4 text", result, compare);
    }

    // Creates a US Census soundex value.
    private void Soundex()
    {
      var methodName = "Soundex()";

      var text = "Clark";
      var result = LJCNetString.Soundex(text);
      var compare = "C462";
      TestCommon.Show($"{methodName}-1 text", result, compare);

      text = "Klum";
      result = LJCNetString.Soundex(text);
      compare = "K450";
      TestCommon.Show($"{methodName}-2 text", result, compare);

      text = "Rodriguez";
      result = LJCNetString.Soundex(text);
      compare = "R362";
      TestCommon.Show($"{methodName}-3 text", result, compare);
    }

    // Checks if the letter is a soundex skipped letter.
    private void IsSoundexLetter()
    {
      var methodName = "IsSoundexLetter()";

      // Blanks are not included.
      string text = " ";
      int index = 0;
      bool value = LJCNetString.IsSoundexLetter(text, index);
      string result = value.ToString();
      string compare = "False";
      TestCommon.Show($"{methodName}-1 text", result, compare);

      text = "tt";
      index = 1;
      value = LJCNetString.IsSoundexLetter(text, index);
      result = value.ToString();
      compare = "False";
      TestCommon.Show($"{methodName}-2 text", result, compare);

      text = "st";
      index = 1;
      value = LJCNetString.IsSoundexLetter(text, index);
      result = value.ToString();
      compare = "True";
      TestCommon.Show($"{methodName}-3 text", result, compare);

      text = "a";
      index = 0;
      value = LJCNetString.IsSoundexLetter(text, index);
      result = value.ToString();
      compare = "False";
      TestCommon.Show($"{methodName}-4 text", result, compare);
    }

    // Creates a Phonetic character from the supplied text starting at the
    private void Phonetic()
    {
      var methodName = "Phonetic()";

      // If text is null.
      string? text = null;
      int index = 0;
      bool value = LJCNetString.Phonetic(text, ref index, out char? letter);
      // Letter is not converted.
      string? result = value.ToString();
      string compare = "False";
      TestCommon.Show($"{methodName}-1 text", result, compare);
      // Sequence is NOT converted.
      result = letter.ToString();
      compare = "No Result";
      TestCommon.Show($"{methodName}-2 text", result, compare);

      // Sequence is "PS" + Vowel "AEIOUY".
      text = "Psychology";
      index = 0;
      value = LJCNetString.Phonetic(text, ref index, out letter);
      // Sequence is converted.
      result = value.ToString();
      compare = "True";
      TestCommon.Show($"{methodName}-3 text", result, compare);
      // Phonetic letter is "S".
      result = letter.ToString();
      compare = "S";
      TestCommon.Show($"{methodName}-4 text", result, compare);

      // Sequence is "C" + Vowel "AOU".
      text = "Carol";
      index = 0;
      value = LJCNetString.Phonetic(text, ref index, out letter);
      // Sequence is converted.
      result = value.ToString();
      compare = "True";
      TestCommon.Show($"{methodName}-5 text", result, compare);
      // Phonetic letter is "K".
      result = letter.ToString();
      compare = "K";
      TestCommon.Show($"{methodName}-6 text", result, compare);

      text = "Ceiling";
      index = 0;
      value = LJCNetString.Phonetic(text, ref index, out letter);
      // Sequence is converted.
      result = value.ToString();
      compare = "True";
      TestCommon.Show($"{methodName}-7 text", result, compare);
      // Phonetic letter is "S".
      result = letter.ToString();
      compare = "S";
      TestCommon.Show($"{methodName}-8 text", result, compare);
    }
    #endregion

    #region Other Test Methods

    // Adds the missing argument name to the message.
    private void AddObjectArgError()
    {
      var methodName = "AddObjectArgError()";

      string message = "";
      object? arg = null;
      string name = nameof(arg);
      string errorContext = "AddObjectArgError()";
      LJCNetString.AddObjectArgError(ref message, arg, name, errorContext);
      string result = message;
      string compare = "AddObjectArgError()\r\narg is missing.\r\n";
      TestCommon.Show($"{methodName}-1 message", result, compare);

      message = "";
      arg = "  ";
      name = nameof(arg);
      LJCNetString.AddObjectArgError(ref message, arg, name, errorContext);
      result = message;
      compare = "AddObjectArgError()\r\narg is missing.\r\n";
      TestCommon.Show($"{methodName}-2 message", result, compare);

      message = "";
      arg = " Now What?  ";
      name = nameof(arg);
      LJCNetString.AddObjectArgError(ref message, arg, name, errorContext);
      result = message;
      compare = "No Result";
      TestCommon.Show($"{methodName}-3 message", result, compare);
    }

    // Throws an ArgumentException if the provided message has a value.
    private void ThrowArgError()
    {
      var methodName = "ThrowArgError()";

      string message = "";
      object? arg = null;
      string name = nameof(arg);
      string errorContext = "ThrowArgError()";
      LJCNetString.AddObjectArgError(ref message, arg, name, errorContext);
      string result = $"Missing or invalid arguments:\r\n{message.Trim()}";
      string compare = "Missing or invalid arguments:\r\n";
      compare += "ThrowArgError()\r\n";
      compare += "arg is missing.";
      TestCommon.Show($"{methodName} message", result, compare);
    }
    #endregion
  }
}
