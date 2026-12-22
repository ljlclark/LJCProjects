// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// LJCParamValue5.cs
using LJCNetCommon5;

namespace LJCCSParser5
{
  // Represents variable name usage data.
  /// <include file='Doc/LJCParam5.xml'
  ///  path='members/LJCParamValue/*'/>
  public class LJCParam : IComparable<LJCParam>
  {
    #region Data Properties

    // The method parameter name value.
    /// <include file='Doc/LJCParam5.xml'
    ///  path='members/Name/*'/>
    public string? Name { get; set; }

    // The method parameter description text.
    /// <include file='Doc/LJCParam5.xml'
    ///  path='members/Text/*'/>
    public string? Text { get; set; }

    // The full type name value.
    /// <include file='Doc/LJCParam5.xml'
    ///  path='members/TypeName/*'/>
    public string? TypeName { get; set; }
    #endregion

    #region Constructor Methods

    // Initializes an object instance
    /// <include file='Doc/LJCParam5.xml'
    ///  path='members/Constructor/*'/>
    public LJCParam()
    {
    }

    // Initializes an object instance with the supplied values.
    /// <include file='Doc/LJCParam5.xml'
    ///  path='members/ParamConstructor/*'/>
    public LJCParam(string name, string typeName, string? text)
      : this()
    {
      Name = name;
      TypeName = typeName;
      Text = text;
    }
    #endregion

    #region Data Class Methods

    // The default sort and search method.
    /// <include file='Doc/LJCParam5.xml'
    ///  path='members/CompareTo/*'/>
    public int CompareTo(LJCParam? other)
    {
      int retValue;

      if (null == other)
      {
        retValue = LJCNetString.CompareGreater;
      }
      else
      {
        retValue = LJC.CompareNull(Name, other.Name);
        if (LJCNetString.CompareNotNullFinal == retValue)
        {
          // Not case sensitive.
          retValue = string.Compare(Name, other.Name, true);
          if (LJCNetString.CompareEqual == retValue)
          {
            retValue = string.Compare(TypeName, other.TypeName, true);
          }
        }
      }
      return retValue;
    }
    #endregion
  }
}
