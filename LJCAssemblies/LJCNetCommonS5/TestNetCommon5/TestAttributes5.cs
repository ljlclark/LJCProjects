// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// TestAttributes5.cs
using LJCNetCommon5;

namespace TestNetCommon5
{
  // Provides LJCAttributes test methods.
  internal class TestAttributes
  {
    #region Properties

    // Gets or sets the TestCommon object.
    private LJCTestCommon TestCommon { get; set; } = null!;
    #endregion

    #region Constructor Methods

    // Initializes an object instance.
    public TestAttributes(bool showNotImplemented)
    {
      TestCommon = new LJCTestCommon("LJCAttributes")
      {
        ShowNotImplemented = showNotImplemented,
      };
      Run();
    }

    // Runs the tests.
    private void Run()
    {
      // Collection Methods
      Add();
    }
    #endregion

    #region Collection Methods

    // Creates and adds an Attribute.
    private void Add()
    {
      var methodName = "Add()";

      var attribs = new LJCAttributes();
      var name = "id";
      // Test Method
      attribs.Add(name, "idValue");
      var attrib = attribs[0];
      var result = attrib.Name;
      var compare = "id";
      TestCommon.Show($"{methodName}", result, compare);
    }
    #endregion
  }
}
