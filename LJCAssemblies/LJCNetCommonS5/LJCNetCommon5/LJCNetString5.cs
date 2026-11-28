// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// LJCNetString.cs
using System.Text;

namespace LJCNetCommon5
{
  // Contains common string related static methods.
  /// <include file='Doc/LJCNetString.xml'
  ///  path='members/LJCNetString/*'/>
  public class LJCNetString
  {
    #region Constants

    // The "compare" object is equal to the "compareto" object.
    /// <include file='Doc/LJCNetString.xml'
    ///  path='members/CompareEqual/*'/>
    public const int CompareEqual = 0;

    // The "compare" object is greater than the "compareto" object.
    /// <include file='Doc/LJCNetString.xml'
    ///  path='members/CompareGreater/*'/>
    public const int CompareGreater = 1;

    // The "compare" object is less than the "compareto" object.
    /// <include file='Doc/LJCNetString.xml'
    ///  path='members/CompareLess/*'/>
    public const int CompareLess = -1;

    // The "compare" object and "compareto" object are not both null.
    /// <include file='Doc/LJCNetString.xml'
    ///  path='members/CompareNotNullOrEqual/*'/>
    public const int CompareNotNullOrEqual = -2;

    // The "compare" object and "compareto" object are not both null.
    /// <include file='Doc/LJCNetString.xml'
    ///  path='members/CompareNotNullOrEqual/*'/>
    public const int CompareNotNullFinal = -2;
    #endregion

    #region Checking String Values

    // Checks a string value for digits.
    /// <include file='Doc/LJCNetString.xml'
    ///  path='members/IsDigits/*'/>
    public static bool IsDigits(string? text)
    {
      string textTrim;
      bool retValue = true;

      if (!LJC.HasText(text))
      {
        retValue = false;
      }
      else
      {
        textTrim = text.Trim();
        foreach (char digit in textTrim)
        {
          if (!char.IsDigit(digit))
          {
            retValue = false;
            break;
          }
        }
      }
      return retValue;
    }

    // Do an Ignore Case string compare.
    /// <include file='Doc/LJCNetString.xml'
    ///  path='members/IsEqual/*'/>
    public static bool IsEqual(string? stringA, string? stringB)
    {
      bool retValue = false;

      if (stringA != null)
      {
        retValue = stringA.Equals(stringB
          , System.StringComparison.InvariantCultureIgnoreCase);
      }

      if (null == stringA
        && null == stringB)
      {
        retValue = true;
      }
      return retValue;
    }

    /// <include file='Doc/LJCNetString.xml'
    ///  path='members/IsFinalNullCompare/*'/>
    public static bool IsFinalNullCompare(int compareValue)
    {
      bool retValue = true;

      if (CompareNotNullFinal == compareValue)
      {
        retValue = false;
      }
      return retValue;
    }

    // Gets the case insensitive index of the findText.
    /// <include file='Doc/LJCNetString.xml'
    ///  path='members/IndexOf/*'/>
    public static int IndexOf(string text, string findText)
    {
      var retIndex = -1;

      if (LJC.HasText(text)
        && LJC.HasText(findText))
      {
        StringComparison comparison = StringComparison.InvariantCultureIgnoreCase;
        retIndex = text.IndexOf(findText, comparison);
      }
      return retIndex;
    }
    #endregion

    #region Formatting a String

    // Adds a value to a comma delimited string.
    /// <include file='Doc/LJCNetString.xml'
    ///  path='members/AddDelimitedValue/*'/>
    public static void AddDelimitedValue(ref string? target, string value)
    {
      if (LJC.HasText(target))
      {
        target += ", ";
      }
      if (value != null)
      {
        value = value.Trim();
      }
      target += value;
    }

    // Adds delimiters to one or more values.
    /// <include file='Doc/LJCNetString.xml'
    ///  path='members/DelimitValues/*'/>
    public static string DelimitValues(string? values, string beginDelimiter
      , string endDelimiter)
    {
      string retName = "";

      if (LJC.HasText(values))
      {
        var names = Split(values, ",");
        if (LJC.HasListItems(names))
        {
          foreach (var name in names)
          {
            if (LJC.HasText(retName))
            {
              retName += ", ";
            }
            var tempName = name.Trim();
            if (!tempName.StartsWith(beginDelimiter))
            {
              retName += beginDelimiter;
            }
            retName += tempName;
            if (!tempName.EndsWith(endDelimiter))
            {
              retName += endDelimiter;
            }
          }
        }
      }
      return retName;
    }

    // Creates an exception string with outer and inner exception.
    /// <include file='Doc/LJCNetString.xml'
    ///  path='members/ExceptionString/*'/>
    public static string ExceptionString(Exception e)
    {
      string retValue;

      retValue = $"{e.Source}\r\n{e.Message}\r\n";
      if (null != e.InnerException)
      {
        retValue += $"{e.InnerException.Message}\r\n";
      }
      return retValue;
    }

    // Formats the column value for the SQL string.
    /// <include file='Doc/LJCNetString.xml'
    ///  path='members/FormatValue/*'/>
    public static string? FormatValue(object? value, string? dataTypeName)
    {
      string? retValue = "null";

      if (value != null)
      {
        retValue = value.ToString();

        switch (dataTypeName)
        {
          case LJC.TypeBoolean:
          case "bool":
            if (IsEqual(retValue?.ToLower(), "true"))
            {
              retValue = "1";
            }
            if (IsEqual(retValue?.ToLower(), "false"))
            {
              retValue = "0";
            }
            break;

          case LJC.TypeDateTime:
            DateTime dateTime = Convert.ToDateTime(value);
            if (LJC.IsDbMinDate(dateTime))
            {
              retValue = "null";
            }
            else
            {
              retValue = $"'{dateTime:yyyy/MM/dd HH:mm:ss}'";
            }
            break;

          case LJC.TypeString:
          case "string":
            if (retValue != null
              && retValue != "null")
            {
              retValue = retValue.Replace("'", "''");
              retValue = $"'{retValue}'";
            }
            break;
        }
      }
      return retValue;
    }

    // Gets a column name with underscores converted to Pascal case.
    /// <include file='Doc/LJCNetString.xml'
    ///  path='members/GetPropertyName/*'/>
    public static string? GetPropertyName(string? name)
    {
      StringBuilder builder;
      bool makeUpper = false;
      string? retVal = null;

      if (LJC.HasText(name))
      {
        builder = new StringBuilder(64);
        foreach (char ch in name)
        {
          if (builder.Length == 0
            || makeUpper)
          {
            makeUpper = false;
            builder.Append(char.ToUpper(ch));
          }
          else
          {
            makeUpper = false;
            if (ch == '_')
            {
              makeUpper = true;
            }
            else
            {
              builder.Append(ch);
            }
          }
        }
        retVal = builder.ToString();
      }
      return retVal;
    }

    // Gets the Search Property name.
    /// <include file='Doc/LJCNetString.xml'
    ///  path='members/GetSearchName/*'/>
    public static string GetSearchName(string columnName)
    {
      var retValue = columnName;

      var index = columnName.IndexOf('.');
      if (index > -1)
      {
        // Get property name from qualified name.
        retValue = columnName[(index + 1)..];
      }
      return retValue;
    }

    // Initializes a string to the trimmed value or null.
    /// <include file='Doc/LJCNetString.xml'
    ///  path='members/InitString/*'/>
    public static string? InitString(string? value)
    {
      string? retVal = null;

      if (LJC.HasText(value))
      {
        retVal = value.Trim();
      }
      return retVal;
    }

    // Scrubs extra blanks from the comma delimited string.
    /// <include file='Doc/LJCNetString.xml'
    ///  path='members/ScrubDelimitedValues/*'/>
    public static string ScrubDelimitedValues(string? values)
    {
      string retValues = "";

      if (LJC.HasText(values))
      {
        if (!values.Contains(','))
        {
          retValues = values.Trim();
        }
        else
        {
          string[]? items = Split(values, ",");
          if (LJC.HasArrayElements(items))
          {
            foreach (string item in items)
            {
              if (LJC.HasText(retValues))
              {
                retValues += ", ";
              }
              retValues += item.Trim();
            }
          }
        }
      }
      return retValues;
    }

    // Split a string on a single separator without empty entries.
    /// <include file='Doc/LJCNetString.xml'
    ///  path='members/Split/*'/>
    public static string[]? Split(string? text, string separator = ",")
    {
      string[]? retValues = null;

      if (LJC.HasText(text))
      {
        var separators = new string[] { separator };
        retValues = text.Split(separators
          , StringSplitOptions.RemoveEmptyEntries);
      }
      return retValues;
    }

    // Split a string on multiple separators without empty entries.
    /// <include file='Doc/LJCNetString.xml'
    ///  path='members/Split2/*'/>
    public static string[]? Split(string? text, string[] separators)
    {
      string[]? retValues = null;

      if (LJC.HasText(text))
      {
        retValues = text.Split(separators
          , StringSplitOptions.RemoveEmptyEntries);
      }
      return retValues;
    }

    // Truncates a text string to the specified length.
    /// <include file='Doc/LJCNetString.xml'
    ///  path='members/Truncate/*'/>
    public static string? Truncate(string? text, int length)
    {
      var retValue = text;

      if (LJC.HasText(text)
        && text.Length > length)
      {
        retValue = text[..length];
      }
      return retValue;
    }
    #endregion

    #region Soundex Methods

    // Creates a letter based soundex value.
    /// <include file='Doc/LJCNetString.xml'
    ///  path='members/CreateLSoundex/*'/>
    public static string? CreateLSoundex(string? text)
    {
      string? retValue = null;

      if (LJC.HasText(text))
      {
        var builder = new StringBuilder(64);

        text = text.ToUpper();
        for (int index = 0; index < text.Length; index++)
        {
          char letter = text[index];

          if (0 == index)
          {
            builder.Append(letter);
          }
          else
          {
            if (IsSoundexLetter(text, index))
            {
              builder.Append(letter);
            }
          }
        }
        retValue = builder.ToString();
      }
      return retValue;
    }

    // Creates a Phonetic based soundex value.
    /// <include file='Doc/LJCNetString.xml'
    ///  path='members/CreatePSoundex/*'/>
    public static string? CreatePSoundex(string? text)
    {
      string? retValue = null;

      if (LJC.HasText(text))
      {
        var builder = new StringBuilder(64);

        text = text.ToUpper();
        for (int index = 0; index < text.Length; index++)
        {
          char letter = text[index];
          if (Phonetic(text, ref index, out char? phonetic))
          {
            builder.Append(phonetic);
          }
          else
          {
            if (0 == index)
            {
              builder.Append(letter);
            }
            else
            {
              if (IsSoundexLetter(text, index))
              {
                builder.Append(letter);
              }
            }
          }
        }
        retValue = builder.ToString();
      }
      return retValue;
    }

    // Checks if the letter is a soundex skipped letter.
    /// <include file='Doc/LJCNetString.xml'
    ///  path='members/IsSoundexLetter/*'/>
    public static bool IsSoundexLetter(string? text, int index)
    {
      bool retValue = false;

      if (LJC.HasText(text)
        && index < text.Length)
      {
        text = text.ToUpper();
        char currentChar = text[index];
        char prevChar = ' ';
        if (index > 0)
        {
          prevChar = text[index - 1];
        }

        // Do not include blank or vowels.
        if (!" AEIOU".Contains(currentChar))
        {
          // Do not include double consonants.
          if (prevChar != ' '
            && prevChar != currentChar)
          {
            retValue = true;
          }
        }
      }
      return retValue;
    }

    // Creates a Phonetic character from the supplied text starting at the
    // supplied index.
    /// <include file='Doc/LJCNetString.xml'
    ///  path='members/Phonetic/*'/>
    public static bool Phonetic(string? text, ref int index, out char? letter)
    {
      bool retValue = false;

      letter = null;

      // Index is in text and a next char is available.
      if (LJC.HasText(text)
        && index < text.Length - 1)
      {
        text = text.ToUpper();
        char currentChar = text[index];
        char nextChar = text[index + 1];
        switch (currentChar)
        {
          case 'P':
            switch (nextChar)
            {
              case 'H':
                retValue = true;
                letter = 'F';
                index++;
                break;

              case 'S':
                // Second char is available.
                if (text.Length > index + 2)
                {
                  var secondChar = text[index + 2];
                  if ("AEIOUY".Contains(secondChar))
                  {
                    retValue = true;
                    letter = 'S';
                    index += 2;
                  }
                }
                break;
            }
            break;

          case 'C':
            switch (nextChar)
            {
              case 'A':
              case 'O':
              case 'U':
                retValue = true;
                letter = 'K';
                index++;
                break;

              case 'E':
              case 'I':
              case 'Y':
                retValue = true;
                letter = 'S';
                index++;
                break;
            }
            break;
        }
      }
      return retValue;
    }

    // Creates a US Census soundex value.
    /// <include file='Doc/LJCNetString.xml'
    ///  path='members/Soundex/*'/>
    public static string? Soundex(string text)
    {
      string? retValue = null;

      if (LJC.HasText(text))
      {
        var tb = new LJCTextBuilder();
        var upperText = text.ToUpper().Trim();
        foreach (char letter in upperText)
        {
          // Keep the first letter.
          if (0 == tb.ToString().Length)
          {
            tb.AddText(letter.ToString());
          }
          else
          {
            if (!"AEIOUHWY".Contains(letter))
            {
              if ("BFPV".Contains(letter))
              {
                tb.AddText("1");
              }
              if ("CGJKQSXZ".Contains(letter))
              {
                tb.AddText("2");
              }
              if ("DT".Contains(letter))
              {
                tb.AddText("3");
              }
              if ("L".Contains(letter))
              {
                tb.AddText("4");
              }
              if ("MN".Contains(letter))
              {
                tb.AddText("5");
              }
              if ("R".Contains(letter))
              {
                tb.AddText("6");
              }
            }
          }
        }
        retValue = Truncate(tb.ToString(), 4);
        if (LJC.HasText(retValue)
          && retValue.Length < 4)
        {
          var addLength = 4 - retValue.Length;
          var addList = Enumerable.Repeat("0", addLength);
          var addValue = string.Concat(addList);
          retValue = $"{retValue}{addValue}";
        }
      }
      return retValue;
    }
    #endregion

    #region Other Methods

    // Adds the missing argument name to the message.
    /// <include file='Doc/LJCNetString.xml'
    ///  path='members/AddObjectArgError/*'/>
    public static void AddObjectArgError(ref string message, object? argument
      , string? name = null, string? errorContext = null)
    {
      bool missing = false;
      if (null == argument)
      {
        missing = true;
      }
      else
      {
        if (typeof(string) == argument.GetType())
        {
          if (!LJC.HasText(argument.ToString()))
          {
            missing = true;
          }
        }
      }

      if (missing)
      {
        if (LJC.HasText(errorContext))
        {
          message += $"{errorContext}\r\n";
        }
        if (!LJC.HasText(name))
        {
          name = "argument";
        }
        message += $"{name} is missing.\r\n";
      }
    }

    // Throws an ArgumentException if the provided message has a value.
    /// <include file='Doc/LJCNetString.xml'
    ///  path='members/ThrowArgError/*'/>
    public static void ThrowArgError(string? message)
    {
      if (LJC.HasText(message))
      {
        message = message.Trim();
        var argMessage = $"Missing or invalid arguments:\r\n{message}";
        throw new ArgumentException(argMessage);
      }
    }
    #endregion
  }
}
