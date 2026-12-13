// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// TestAttribute5.cs
using LJCNetCommon5;

namespace TestNetCommon5
{
  // Provides LJCAttribute test methods.
  internal class TestAttribute
  {
    #region Properties

    // Gets or sets the TestCommon object.
    private LJCTestCommon TestCommon { get; set; } = null!;
    #endregion

    #region Constructor Methods

    // Initializes an object instance.
    public TestAttribute()
    {
      TestCommon = new LJCTestCommon("LJCAttribute")
      {
        ShowNotImplemented = true,
      };
      Run();
    }

    // Runs the tests.
    private void Run()
    {
      // Constructor Test Methods
      Constructor();
    }
    #endregion

    #region Constructor Test Methods

    // Initializes an object instance.
    private void Constructor()
    {
      var methodName = "Constructor()";

      var attrib = new LJCAttribute("Name", "Value");
      var result = attrib.Name;
      var compare = "Name";
      TestCommon.Write($"{methodName}-1", result, compare);

      result = attrib.Value;
      compare = "Value";
      TestCommon.Write($"{methodName}-2", result, compare);
    }
    #endregion
  }
}
