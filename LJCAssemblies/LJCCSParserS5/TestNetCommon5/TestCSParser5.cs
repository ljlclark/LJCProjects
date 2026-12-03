// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// TestCSParser5.cs
using LJCCSParser5;
using LJCNetCommon5;
using System;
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
        "class ClassName {",
        // One Modifier
        "internal class ClassName\r\n{",
        "private class\r\nClassName\r\n{",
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
          var lines = LJCNetString.Split(item);
          var beginStatement = CSParser.BeginStatement(lines);

          string? name;

          // Get the syntax and name with CSParser.
          //var csParser = new CSParser();
          //name = csParser.ClassName(beginStatement);
          name = CSParser.SimpleClassName(beginStatement, out _);
          var result = name;
          var compare = "ClassName";
          TestCommon.Write($"{methodName}:{index}-1", result, compare);

          // Get the syntax and name with Roslyn.
          name = CSParser.TreeClassName(beginStatement, out _);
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
        "void MethodName() {var x = null",
        // One Modifier
        "internal void\r\n MethodName()\r\n{",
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
          var lines = LJCNetString.Split(item);
          var beginStatement = CSParser.BeginStatement(lines);

          string? name;

          // Get the syntax and name with CSParser.
          var csParser = new CSParser();
          name = csParser.MethodName(beginStatement);
          var result = name;
          var compare = "MethodName";
          TestCommon.Write($"{methodName}:{index}-1", result, compare);

          // Get the syntax and name with Roslyn.
          name = CSParser.TreeMethodName(beginStatement, out _);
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
      var propertyList = new List<string>
      {
        "void Property {",
        "void Property",
        "{",
        // One Modifier
        "internal void Property {",
        "internal void Property",
        "{",
        "private void Property {",
        "protected void Property {",
        "public void Property {",
        "static void Property {",
      };

      var csParser = new CSParser();
      for (int index = 0; index < propertyList.Count; index++)
      {
        var line = propertyList[index];
        if (line != "{")
        {
          string? nextLine = null;
          if (index < propertyList.Count - 1)
          {
            nextLine = propertyList[index + 1];
          }
          var result = csParser.PropertyName(line, nextLine);
          var compare = "Property";
          TestCommon.Write($"PropertyName(){index}", result, compare);
        }
      }
    }
    #endregion
  }
}
