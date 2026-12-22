// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// LJCSourceValue5.cs
using LJCNetCommon5;

namespace LJCCSParser5
{
  // Represents source file declaration values.
  /// <include file='Doc/LJCSourceValue.xml'
  ///  path='members/LJCSourceValue/*'/>
  public class LJCSourceValue
  {
    #region Properties

    // Gets or sets an indicator if the method has a return value.
    /// <include file='Doc/LJCSourceValue.xml'
    ///  path='members/HasReturn/*'/>
    public bool HasReturn { get; set; }

    // Gets or sets the declaration name.
    /// <include file='Doc/LJCSourceValue.xml'
    ///  path='members/Name/*'/>
    public string? Name { get; set; }

    // Gets or sets the declaration parameters.
    /// <include file='Doc/LJCSourceValue.xml'
    ///  path='members/Parameters/*'/>
    public LJCParams Parameters { get; set; }

    // Gets or sets the declaration summary.
    /// <include file='Doc/LJCSourceValue.xml'
    ///  path='members/Summary/*'/>
    public string Summary { get; set; } = null!;

    // Gets or sets the declaration syntax.
    /// <include file='Doc/LJCSourceValue.xml'
    ///  path='members/Syntax/*'/>
    public string? Syntax { get; set; }
    #endregion

    #region Constructor Methods

    // Initializes a new object instance.
    /// <include file='Doc/LJCSourceValue.xml'
    ///  path='members/Constructor/*'/>
    public LJCSourceValue()
    {
      Parameters = [];
    }

    // Initializes a new object instance with the supplied values.
    /// <include file='Doc/LJCSourceValue.xml'
    ///  path='members/ParamConstructor/*'/>
    public LJCSourceValue(string? name, string summary, string? syntax
      , bool hasReturn = false, LJCParams? parameters = null) : this()
    {
      Name = name;
      Summary = summary;
      Syntax = syntax;
      HasReturn = hasReturn;
      if (LJC.HasListItems(parameters))
      {
        Parameters = parameters;
      }
    }
    #endregion
  }
}
