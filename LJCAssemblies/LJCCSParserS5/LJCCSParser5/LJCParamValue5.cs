// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// LJCParamValue5.cs
using LJCNetCommon5;

namespace LJCCSParser5
{
  // Represents variable name usage data.
  /// <include file='Doc/LJCParamValue5.xml'
  ///  path='members/LJCParamValue/*'/>
  public class LJCParamValue : IComparable<LJCParamValue>
  {
    #region Data Properties

    // The method parameter name value.
    /// <include file='Doc/LJCParamValue5.xml'
    ///  path='members/ParamName/*'/>
    public string? ParamName { get; set; }

    // The method parameter description text.
    /// <include file='Doc/LJCParamValue5.xml'
    ///  path='members/ParamText/*'/>
    public string? ParamText { get; set; }

    // The full type name value.
    /// <include file='Doc/LJCParamValue5.xml'
    ///  path='members/TypeName/*'/>
    public string? TypeName { get; set; }
    #endregion

    #region Constructor Methods

    // Initializes an object instance
    /// <include file='Doc/LJCParamValue5.xml'
    ///  path='members/Constructor/*'/>
    public LJCParamValue()
    {
    }

    // Initializes an object instance with the supplied values.
    /// <include file='Doc/LJCParamValue5.xml'
    ///  path='members/ParamConstructor/*'/>
    public LJCParamValue(string paramName, string typeName, string? paramText)
      : this()
    {
      ParamName = paramName;
      TypeName = typeName;
      ParamText = paramText;
    }
    #endregion

    #region Data Class Methods

    // The default sort and search method.
    /// <include file='Doc/LJCParamValue5.xml'
    ///  path='members/CompareTo/*'/>
    public int CompareTo(LJCParamValue? other)
    {
      int retValue;

      if (null == other)
      {
        retValue = LJCNetString.CompareGreater;
      }
      else
      {
        retValue = LJC.CompareNull(ParamName, other.ParamName);
        if (LJCNetString.CompareNotNullFinal == retValue)
        {
          // Not case sensitive.
          retValue = string.Compare(ParamName, other.ParamName, true);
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
