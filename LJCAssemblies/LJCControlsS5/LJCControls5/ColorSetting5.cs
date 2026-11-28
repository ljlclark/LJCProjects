// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// ColorSetting5.cs

namespace LJCControls5
{
  // Represents a text section syntax color setting.
  /// <include file='Doc/ColorSetting.xml'
  ///  path='members/ColorSetting/*'/>
  public class ColorSetting
  {
    #region Properties

    // Gets or sets the text begin index.
    /// <include file='Doc/ColorSetting.xml'
    ///  path='members/BeginIndex/*'/>
    public int BeginIndex { get; set; }

    // Gets or sets the text color.
    /// <include file='Doc/ColorSetting.xml'
    ///  path='members/Color/*'/>
    public Color Color { get; set; }

    // Gets or sets the line index value.
    /// <include file='Doc/ColorSetting.xml'
    ///  path='members/LineIndex/*'/>
    public int LineIndex { get; set; }

    // Gets or sets the text length.
    /// <include file='Doc/ColorSetting.xml'
    ///  path='members/TextLength/*'/>
    public int TextLength { get; set; }
    #endregion

    #region Constructor Methods

    // Initializes an object instance.
    /// <include file='Doc/ColorSetting.xml'
    ///  path='members/Constructor/*'/>
    public ColorSetting()
    {
    }

    // Initializes an object instance with the supplied values.
    /// <include file='Doc/ColorSetting.xml'
    ///  path='members/ParamConstructor/*'/>
    public ColorSetting(int lineIndex, int beginIndex, int textLength
      , Color color) : this()
    {
      LineIndex = lineIndex;
      BeginIndex = beginIndex;
      TextLength = textLength;
      Color = color;
    }
    #endregion

    #region Data Class Methods

    // The object identifier string.
    /// <include file='Doc/ColorSetting.xml'
    ///  path='members/ToString/*'/>
    public override string ToString()
    {
      return $"{LineIndex},{BeginIndex},{Color.Name}";
    }
    #endregion
  }
}
