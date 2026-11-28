// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// ControlValue5.cs

using LJCNetCommon5;

namespace LJCControls5
{
  // Represents a controls position and size.
  /// <include file='Doc/ControlValue.xml'
  ///  path='members/ControlValue/*'/>
  public class ControlValue : IComparable<ControlValue>
  {
    #region Properties

    // Gets or sets the controlName value.
    /// <include file='Doc/ControlValue.xml'
    ///  path='members/ControlName/*'/>
    public string ControlName { get; set; } = null!;

    // Gets or sets the Height value.
    /// <include file='Doc/ControlValue.xml'
    ///  path='members/Height/*'/>
    public int Height { get; set; }

    // Gets or sets the Left value.
    /// <include file='Doc/ControlValue.xml'
    ///  path='members/Left/*'/>
    public int Left { get; set; }

    // Gets or sets the Top value.
    /// <include file='Doc/ControlValue.xml'
    ///  path='members/Top/*'/>
    public int Top { get; set; }

    // Gets or sets the Width value.
    /// <include file='Doc/ControlValue.xml'
    ///  path='members/Width/*'/>
    public int Width { get; set; }
    #endregion

    #region Data Class Methods

    // The object identifier string.
    /// <include file='Doc/ControlValue.xml'
    ///  path='members/ToString/*'/>
    public override string ToString()
    {
      return $"{ControlName}";
    }

    // Provides the default IComparable Sort functionality.
    /// <include file='Doc/ControlValue.xml'
    ///  path='members/CompareTo/*'/>
    public int CompareTo(ControlValue? other)
    {
      int retValue;

      if (null == other)
      {
        // This object is larger than the "other" object.
        retValue = LJCNetString.CompareGreater;
      }
      else
      {
        // Not case sensitive.
        retValue = string.Compare(ControlName, other.ControlName, true);
      }
      return retValue;
    }
    #endregion
  }
}
