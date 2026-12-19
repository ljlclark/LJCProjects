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
      SetVarNames();
    }

    // Sets the param object list.
    private void SetVarNames()
    {
      Add("csParser", "LJCCSParser", "The CS parser object.");
      Add("index", "int", "The index value.");
      Add("name", "string", "The item name.");
      Add("text", "string", "The text value.");
      Sort();
    }
    #endregion

    #region Collection Data Methods

    // Creates and adds an item.
    /// <include file='Doc/LJCParamValues5.xml'
    ///  path='members/Add/*'/>
    public LJCParamValue? Add(string? paramName, string typeName
      , string? paramText = null, string? shortName = null)
    {
      LJCParamValue? retName;

      if (!LJC.HasText(paramText))
      {
        paramText = $"The {typeName} value";
      }

      if (!LJC.HasText(shortName))
      {
        shortName = null;
        if (typeName.StartsWith("LJC"))
        {
          shortName = typeName[3..];
        }
      }

      retName = new LJCParamValue()
      {
        ParamName = paramName,
        TypeName = typeName,
        ParamText = paramText,
        ShortName = shortName,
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
    public LJCParamValue? GetUnique(string paramName)
    {
      LJCParamValue? retVarName = null;

      var searchName = new LJCParamValue()
      {
        ParamName = paramName,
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
