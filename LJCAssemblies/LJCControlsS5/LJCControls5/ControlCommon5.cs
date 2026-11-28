// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// ControlCommon5.cs

namespace LJCControls5
{
  // Provides common WinForm control methods.
  /// <include file='Doc/ControlCommon.xml'
  ///  path='members/ControlCommon/*'/>
  public class ControlCommon
  {
    // Calculates using a supplied text and control font.
    /// <include file='Doc/ControlCommon.xml'
    ///  path='members/AverageCharWidth1/*'/>
    public static int AverageCharWidth(Control control, string text)
    {
      int retValue;

      var textWidth = TextUnitWidth(control, text);
      retValue = textWidth / text.Length;
      return retValue;
    }

    // Calculates using text consisting of possible letters (A-Z) or (a-z).
    /// <include file='Doc/ControlCommon.xml'
    ///  path='members/AverageCharWidth2/*'/>
    public static int AverageCharWidth(Control control, int textLength
      , int estimatedCapsCount = 0)
    {
      int retValue;

      retValue = TextUnitWidth(control, textLength, estimatedCapsCount) / 26;
      return retValue;
    }

    // The text length in page units.
    /// <include file='Doc/ControlCommon.xml'
    ///  path='members/TextUnitWidth1/*'/>
    public static int TextUnitWidth(Control control, string text)
    {
      int retValue;

      var canvas = control.CreateGraphics();
      SizeF textSize = canvas.MeasureString(text, control.Font);
      retValue = (int)textSize.Width;
      return retValue;
    }

    // Calculates using text consisting of possible letters (A-Z) or (a-z).
    /// <include file='Doc/ControlCommon.xml'
    ///  path='members/TextUnitWidth2/*'/>
    public static int TextUnitWidth(Control control, int textLength
      , int estimatedCapsCount = 0)
    {
      int retValue;

      var upperAverage = AverageCharWidth(control
        , "ABCDEFGHIJKLMNOPQRSTUVWXYZ");
      var lowerAverage = AverageCharWidth(control
              , "abcdefghijklmnopqrstuvwxyz");

      retValue = upperAverage * estimatedCapsCount;
      retValue += lowerAverage * (textLength - estimatedCapsCount);
      return retValue;
    }
  }
}
