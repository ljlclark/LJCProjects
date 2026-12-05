// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// TestCSParser5.cs
using LJCNetCommon5;
using System.Reflection;
using CSParser = LJCCSParser5.LJCCSParser;

namespace TestLJCCSParser5
{
  // Provides LJCCSParser test methods.
  internal class TestCSParser5
  {
    #region Properties

    // Gets or sets the TestCommon object.
    private LJCTestCommon TestCommon { get; set; } = null!;
    #endregion

    #region Constructor Methods

    // Initializes an object instance.
    public TestCSParser5()
    {
      TestCommon = new LJCTestCommon("LJCCSParser");
      Run();
    }

    // Runs the tests.
    private void Run()
    {
      // Method Test Methods
      ClassName();
      MethodName();
      PropertyName();
    }
    #endregion

    #region Method Test Methods

    // Attempts to parse a class name.
    private void ClassName()
    {
      var methodName = "ClassName()";

      var classList = new List<string>
      {
        // Using SimpleClassName()
        "class ClassName {",
        // One Modifier
        "internal class ClassName\r\n{",
        "private class\r\nClassName\r\n{",
        "public class ClassName\r\n{\r\n#region",
        // Using ClassName()
        "protected class ClassName\r\n{",
        "public class ClassName\r\n{",
        // Two Modifiers
        "private abstract class ClassName\r\n{", // nested
        "private protected class ClassName\r\n{", // nested
        "private sealed class ClassName\r\n{", // nested
        "private static class ClassName\r\n{", // nested
        "public abstract class ClassName\r\n{",
        "public sealed class ClassName\r\n{",
        "public static class ClassName\r\n{",
      };

      while (true)
      {
        if (!LJC.HasListItems(classList))
        {
          break;
        }

        for (int index = 0; index < classList.Count; index++)
        {
          var item = classList[index];

          // Create the statement beginning.
          var lines = LJCNetString.Split(item, "\r\n");
          var lineIndex = 0;
          var beginStatement = CSParser.BeginStatement(lines, ref lineIndex);

          string? name;

          // Get the syntax and name with CSParser.
          //var csParser = new CSParser();
          //name = csParser.ClassName(beginStatement);
          name = CSParser.SimpleClassName(beginStatement, out string syntax);
          if (LJC.HasText(syntax)) { } // Testing
          var result = name;
          var compare = "ClassName";
          TestCommon.Write($"{methodName}:{index}-1", result, compare);

          // Get the syntax and name with Roslyn.
          name = CSParser.TreeClassName(beginStatement, out syntax);
          if (LJC.HasText(syntax)) { } // Testing
          result = name;
          compare = "ClassName";
          TestCommon.Write($"{methodName}:{index}-2", result, compare);
        }
        break;
      }
    }

    // Attempts to parse a method name.
    private void MethodName()
    {
      var methodName = "MethodName()";

      var methodList = new List<string>
      {
        // Other Statements
        "if (true)\r\n{",
        "private int PropertyName\r\n{",
        // Methods
        "string? MethodName()\r\n{",
        "string[] MethodName()\r\n{",
        "string[]? MethodName()\r\n{",
        "void MethodName()\r\n{\r\n  var x = null;",
        // One Modifier
        "internal void\r\n MethodName(string name, int index)\r\n{",
        "private void\r\nMethodName()\r\n{",
        "protected void MethodName()\r\n{",
        "public void MethodName()\r\n{",
        "static void MethodName()\r\n{",
        // Two Modifiers
        "private protected void MethodName()\r\n{",
        "private static void MethodName()\r\n{",
        "protected internal void MethodName()\r\n{",
        "public abstract void MethodName()\r\n{",
        "public override void MethodName()\r\n{",
        "public protected void MethodName()\r\n{",
        "public static void MethodName()\r\n{",
        "public virtual void MethodName()\r\n{",
        // Three Modifiers
        "public override sealed void MethodName()\r\n{",
      };

      while (true)
      {
        if (!LJC.HasListItems(methodList))
        {
          break;
        }

        for (int index = 0; index < methodList.Count; index++)
        {
          var item = methodList[index];

          // Create the statement beginning.
          var lines = LJCNetString.Split(item, "\r\n");
          var lineIndex = 0;
          var beginStatement = CSParser.BeginStatement(lines, ref lineIndex);

          string? name;

          // Get the syntax and name with CSParser.
          var csParser = new CSParser();
          name = csParser.MethodName2(beginStatement, out string syntax);
          if (LJC.HasText(syntax)) { } // Testing
          var result = name;
          var compare = "MethodName";
          TestCommon.Write($"{methodName}:{index}-1", result, compare);

          // Get the syntax and name with Roslyn.
          name = CSParser.TreeMethodName(beginStatement, out syntax);
          if (LJC.HasText(syntax)) { } // Testing
          result = name;
          compare = "MethodName";
          TestCommon.Write($"{methodName}:{index}-2", result, compare);
        }
        break;
      }
    }

    // Attempts to parse a property name.
    private void PropertyName()
    {
      var methodName = "PropertyName()";

      var propertyList = new List<string>
      {
        // Other Statements
        "if (true)\r\n{",
        "private int MethodName()\r\n{",
        // Properties
        "void PropertyName {",
        "void PropertyName\r\n{",
        // One Modifier
        "internal void\r\nPropertyName\r\n{",
        "internal void PropertyName\r\n{",
        "private void PropertyName\r\n{",
        "protected void PropertyName\r\n{",
        "public void PropertyName\r\n{",
        "static void PropertyName\r\n{",
      };

      while (true)
      {
        if (!LJC.HasListItems(propertyList))
        {
          break;
        }

        for (int index = 0; index < propertyList.Count; index++)
        {
          var item = propertyList[index];

          // Create the statement beginning.
          var lines = LJCNetString.Split(item, "\r\n");
          var lineIndex = 0;
          var beginStatement = CSParser.BeginStatement(lines, ref lineIndex);

          var csParser = new CSParser();
          var name = csParser.PropertyName2(beginStatement, out string syntax);
          if (LJC.HasText(syntax)) { } // Testing
          var result = name;
          var compare = "PropertyName";
          TestCommon.Write($"{methodName}{index}", result, compare);

          // Get the syntax and name with Roslyn.
          name = CSParser.TreePropertyName(beginStatement, out syntax);
          if (LJC.HasText(syntax)) { } // Testing
          result = name;
          compare = "PropertyName";
          TestCommon.Write($"{methodName}:{index}-2", result, compare);
        }
        break;
      }
    }
    #endregion
  }
}
