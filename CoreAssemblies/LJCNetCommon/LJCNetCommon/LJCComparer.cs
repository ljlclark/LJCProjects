// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// LJCComparer.cs
using System.Collections.Generic;
using NetString = LJCNetCommon.LJCNetString;

namespace LJCNetCommon
{
  // Sort and search on standard object key values.
  /// <include file='Doc/LJCComparer.xml'
  ///  path='members/LJCComparer/*'/>
  public class LJCComparer : IComparer<object>
  {
    #region Properties

    // The property key names.
    /// <include file='Doc/LJCComparer.xml'
    ///  path='members/LJCPropertyNames/*'/>
    public List<string> LJCPropertyNames { get; set; }
    #endregion

    #region Constructor Methods

    // Initializes an object instance.
    /// <include file='Doc/LJCComparer.xml'
    ///  path='members/Constructor/*'/>
    public LJCComparer()
    {
    }

    // Initializes an object instance with the supplied values.
    /// <include file='Doc/LJCComparer.xml'
    ///  path='members/ParamConstructor/*'/>
    public LJCComparer(LJCDataValues keys) : this()
    {
      LJCPropertyNames = keys.LJCPropertyNames();
    }
    #endregion

    #region Methods

    // Compares two objects.
    /// <include file='Doc/LJCComparer.xml'
    ///  path='members/Compare/*'/>
    public int Compare(object x, object y)
    {
      int retValue;

      // Check for null objects.
      retValue = LJC.CompareNull(x, y);

      while (true)
      {
        // End if no compare property names
        // or one or both objects are null.
        if (!LJC.HasListItems(LJCPropertyNames)
          || NetString.IsFinalNullCompare(retValue))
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

          // Break "foreach" if one or both values are null.
          if (NetString.IsFinalNullCompare(retValue))
          {
            break;
          }
        }

        // End if one or both values are null.
        if (NetString.IsFinalNullCompare(retValue))
        {
          break;
        }

        // Compare property values.
        for (int index = 0; index < LJCPropertyNames.Count; index++)
        {
          var propertyName = LJCPropertyNames[index];
          var xValue = xReflect.GetString(propertyName);
          var yValue = yReflect.GetString(propertyName);

          if (xValue != null)
          {
            retValue = xValue.CompareTo(yValue);

            // Check if parent key is final.
            if (index < LJCPropertyNames.Count - 1
              && retValue != NetString.CompareEqual)
            {
              break;
            }
          }
        }
        break;
      }
      return retValue;
    }
    #endregion
  }
}
