// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// TestTextParser5.cs
using LJCNetCommon5;

namespace TestNetCommon5
{
  // Provides LJCTextParser test methods.
  internal class TestTextParser
  {
    #region Properties

    // Gets or sets the TestCommon object.
    private LJCTestCommon TestCommon { get; set; } = null!;

    private const bool NoIndent = false;
    private const bool NoNewLine = false;
    #endregion

    #region Constructor Methods

    // Initializes an object instance.
    public TestTextParser(bool showNotImplemented)
    {
      TestCommon = new LJCTestCommon("TestTextParser")
      {
        ShowNotImplemented = showNotImplemented,
      };
      Run();
    }

    // Runs the test methods.
    private void Run()
    {
      // Delimited String Test Methods
      DelimitedString1();
      DelimitedString2();
      DelimitedString3();
      DelimitedString4();
      DelimitedString5();
      //DelimitedString6();
      DelimitedString7();
      StringWithDelimiters();

      // Find Tag Test Methods
      FindTag();
      RemoveSection();
      RemoveTags();
    }
    #endregion

    #region Delimited String Test Methods

    // Begin delimiter only.
    private void DelimitedString1()
    {
      var methodName = "DelimitedString1()";

      var line = "<comment>";
      var beginDelimiter = "<comment>";

      var textParser = new LJCParser();
      var text = textParser.DelimitedString(line, beginDelimiter);
      var result = $"{text}, {textParser.BeginIndex}, {textParser.EndIndex}";
      result += $", {textParser.StartIndex}";
      var compare = ", 9, 9, -1";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Begin delimiter and text.
    private void DelimitedString2()
    {
      var methodName = "DelimitedString2()";

      var line = "<comment>This is a comment.";
      var beginDelimiter = "<comment>";

      var parser = new LJCParser();
      var text = parser.DelimitedString(line, beginDelimiter);
      var result = $"{text}, {parser.BeginIndex}, {parser.EndIndex}";
      result += $", {parser.StartIndex}";
      var compare = "This is a comment., 9, 27, -1";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Text only.
    private void DelimitedString3()
    {
      var methodName = "DelimitedString3()";

      var line = "This is a comment.";

      var parser = new LJCParser();
      var text = parser.DelimitedString(line);
      var result = $"{text}, {parser.BeginIndex}, {parser.EndIndex}";
      result += $", {parser.StartIndex}";
      var compare = "This is a comment., 0, 18, -1";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Text and end delimiter.
    private void DelimitedString4()
    {
      var methodName = "DelimitedString4()";

      var line = "This is a comment.</comment>";
      var endDelimiter = "</comment>";

      var parser = new LJCParser();
      var text = parser.DelimitedString(line, null, endDelimiter);
      var result = $"{text}, {parser.BeginIndex}, {parser.EndIndex}";
      result += $", {parser.StartIndex}";
      var compare = "This is a comment., 0, 18, -1";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // End delimiter only.
    private void DelimitedString5()
    {
      var methodName = "DelimitedString5()";

      var line = "</comment>";
      var endDelimiter = "</comment>";

      var parser = new LJCParser();
      var text = parser.DelimitedString(line, null, endDelimiter);
      var result = $"{text}, {parser.BeginIndex}, {parser.EndIndex}";
      result += $", {parser.StartIndex}";
      var compare = ", 0, 0, -1";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Multiple delimited values.
    private void DelimitedString6()
    {
      var methodName = "DelimitedString6()";

      var line = "Value (One), (Two)";
      var beginDelimiter = "(";
      var endDelimiter = ")";

      var parser = new LJCParser();
      var first = true;
      while (parser.StartIndex >= 0)
      {
        var text = parser.DelimitedString(line, beginDelimiter, endDelimiter);
        var result = $"{text}, {parser.BeginIndex}, {parser.EndIndex}";
        result += $", {parser.StartIndex}";
        string compare;
        if (first)
        {
          compare = "One, 7, 9, 11";
        }
        else
        {
          compare = "Two, 14, 16, -1";
        }
        first = false;
        TestCommon.Show($"{methodName}", result, compare);
      }
    }

    // Both delimiters.
    private void DelimitedString7()
    {
      var methodName = "DelimitedString7()";

      var line = "Value (One)";
      var beginDelimiter = "(";
      var endDelimiter = ")";

      var parser = new LJCParser();
      var text = parser.DelimitedString(line, beginDelimiter, endDelimiter);
      var result = $"{text}, {parser.StartIndex}";
      var compare = "One, -1";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Retrieves a string including the supplied delimiters.
    private void StringWithDelimiters()
    {
      var methodName = "StringWithDelimiters()";

      var line = "Value (One)";
      var beginDelimiter = "(";
      var endDelimiter = ")";

      var parser = new LJCParser();
      var text = parser.StringWithDelimiters(line, beginDelimiter, endDelimiter);
      var result = $"{text}, {parser.StartIndex}";
      var compare = "(One), -1";
      TestCommon.Show($"{methodName}", result, compare);
    }
    #endregion

    #region Find Tag Test Methods

    // Finds the first tag in a text value.
    private void FindTag()
    {
      var methodName = "FindTag()";

      var line = "<comment>A comment.</comment>";

      var textParser = new LJCParser();
      string findTagName = "";
      var result = textParser.FindTag(line, ref findTagName);
      var compare = "<comment>";
      TestCommon.Show($"{methodName}-1", result, compare);
      result = findTagName;
      compare = "comment";
      TestCommon.Show($"{methodName}-2", result, compare);

      line = "<comment name=\"What?\">A comment.</comment>";
      findTagName = "";
      result = textParser.FindTag(line, ref findTagName);
      compare = "<comment>";
      TestCommon.Show("$\"{methodName}-3", result, compare);
      result = findTagName;
      compare = "comment";
      TestCommon.Show($"{methodName}-4", result, compare);

      findTagName = "/";
      result = textParser.FindTag(line, ref findTagName);
      compare = "</comment>";
      TestCommon.Show($"{methodName}-5", result, compare);
      result = findTagName;
      compare = "/comment";
      TestCommon.Show($"{methodName}-6", result, compare);
    }

    // Removes a section from a text value.
    private void RemoveSection()
    {
      var methodName = "RemoveSection()";

      var line = "<comment>A comment.</comment>";

      var textParser = new LJCParser();
      var beginIndex = 0;
      var endIndex = 8;
      var result = textParser.RemoveSection(line, beginIndex, endIndex);
      var compare = "A comment.</comment>";
      TestCommon.Show($"{methodName}-1", result, compare);

      beginIndex = 19;
      endIndex = 28;
      result = textParser.RemoveSection(line, beginIndex, endIndex);
      compare = "<comment>A comment.";
      TestCommon.Show($"{methodName}-2", result, compare);
    }

    // Removes tags from a text value.
    private void RemoveTags()
    {
      //var methodName = "RemoveTags()";

      //var line = "<comment>A comment.</comment>";

      //var textParser = new LJCParser();
      //var result = textParser.RemoveTags(line);
      //var compare = "A comment.";
      //TestCommon.Show($"{methodName}", result, compare);
    }
    #endregion
  }
}
