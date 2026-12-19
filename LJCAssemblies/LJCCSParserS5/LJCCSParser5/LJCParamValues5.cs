// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// LJCParamValues5.cs
using LJCNetCommon5;

namespace LJCCSParser5
{
  // Represents a collection of name usage items.
  /// <include file='Doc/LJCParamValues5.xml'
  ///  path='members/LJCParamValues/*'/>
  public class LJCParamValues : List<LJCParamValue>
  {
    #region Constructor Methods

    /// <include file='Doc/LJCParamValues5.xml'
    ///  path='members/Constructor/*'/>
    public LJCParamValues()
    {
    }
    #endregion

    #region Collection Data Methods

    // Creates and adds an item.
    /// <include file='Doc/LJCParamValues5.xml'
    ///  path='members/Add/*'/>
    public LJCParamValue? Add(string? paramName, string typeName
      , string? paramText = null)
    {
      LJCParamValue? retName;

      if (!LJC.HasText(paramText))
      {
        paramText = $"The {typeName} value";
      }

      retName = new LJCParamValue()
      {
        ParamName = paramName,
        TypeName = typeName,
        ParamText = paramText,
      };

      var searchName = new LJCParamValue()
      {
        ParamName = paramName,
      };
      var searchIndex = BinarySearch(searchName);
      if (searchIndex < 0)
      {
        searchIndex = ~searchIndex;
        Insert(searchIndex, retName);
      }
      return retName;
    }

    // Retrieves the matching item.
    /// <include file='Doc/LJCParamValues5.xml'
    ///  path='members/GetUnique/*'/>
    public LJCParamValue? GetUnique(string paramName, string typeName)
    {
      LJCParamValue? retVarName = null;

      var searchName = new LJCParamValue()
      {
        ParamName = paramName,
        TypeName = typeName,
      };
      var searchIndex = BinarySearch(searchName);
      if (searchIndex > 0)
      {
        retVarName = this[searchIndex];
      }
      return retVarName;
    }
    #endregion
  }
}
