// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// ColorSettings5.cs

namespace LJCControls5
{
  // The Collection of ColorSetting items.
  /// <include file='Doc/ColorSettingss.xml'
  ///  path='members/ColorSettings/*'/>
  public class ColorSettings : List<ColorSetting>
  {
    #region Collection Data Methods

    // Creates and adds the object from the provided values.
    /// <include file='Doc/ColorSettings.xml'
    ///  path='members/Add/*'/>
    public ColorSetting Add(int lineIndex, int beginIndex, int textLength
      , Color color)
    {
      ColorSetting retValue;

      retValue = new ColorSetting(lineIndex, beginIndex, textLength, color);
      Add(retValue);
      return retValue;
    }
    #endregion
  }
}
