// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// LJCParams5.cs
using LJCNetCommon5;
using LJCTextDataReader5;

namespace LJCCSParser5
{
  // Represents a collection of name usage items.
  /// <include file='Doc/LJCParams5.xml'
  ///  path='members/LJCParams/*'/>
  public class LJCParams : List<LJCParam>
  {
    #region Constructor Methods

    /// <include file='Doc/LJCParams5.xml'
    ///  path='members/Constructor/*'/>
    public LJCParams()
    {
    }
    #endregion

    #region Collection Data Methods

    // Creates and adds an item.
    /// <include file='Doc/LJCParams5.xml'
    ///  path='members/Add/*'/>
    public LJCParam? Add(string? name, string typeName
      , string? text = null)
    {
      LJCParam? retName;

      if (!LJC.HasText(text))
      {
        text = $"The {typeName} value";
      }

      retName = new LJCParam()
      {
        Name = name,
        TypeName = typeName,
        Text = text,
      };

      var searchName = new LJCParam()
      {
        Name = name,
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
    /// <include file='Doc/LJCParams5.xml'
    ///  path='members/GetUnique/*'/>
    public LJCParam? GetUnique(string name, string typeName)
    {
      LJCParam? retVarName = null;

      typeName = typeName.Replace("?", "");
      var searchName = new LJCParam()
      {
        Name = name,
        TypeName = typeName,
      };
      var searchIndex = BinarySearch(searchName);
      if (searchIndex > 0)
      {
        retVarName = this[searchIndex];
      }
      return retVarName;
    }

    /// <include file='Doc/LJCParams5.xml'
    ///  path='members/LoadFile/*'/>
    public void LoadFile(string fileSpec = "_CodeParams5.txt")
    {
      var dataReader = new LJCTextDataReader();
      dataReader.LJCSetFile(fileSpec);
      while (dataReader.Read())
      {
        var param = CreateParam(dataReader);
        Add(param);
      }
      Sort();
    }

    // Creates and returns the Param object.
    private static LJCParam CreateParam(LJCTextDataReader dataReader)
    {
      var retParam = new LJCParam
      {
        Name = dataReader.GetString("Name"),
        TypeName = dataReader.GetString("TypeName"),
        Text = dataReader.GetString("Text")
      };
      return retParam;
    }
    #endregion
  }
}
