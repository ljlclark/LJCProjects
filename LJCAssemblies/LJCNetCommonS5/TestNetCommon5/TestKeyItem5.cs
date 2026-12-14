// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// TestKeyItem5.cs
using LJCNetCommon5;

namespace TestNetCommon5
{
  // Provides LJCKeyItem test methods.
  internal class TestKeyItem
  {
    #region Properties

    // Gets or sets the TestCommon object.
    private LJCTestCommon TestCommon { get; set; } = null!;
    #endregion

    #region Constructor Methods

    // Initializes an object instance.
    public TestKeyItem(bool showNotImplemented)
    {
      TestCommon = new LJCTestCommon("TestKeyItem")
      {
        ShowNotImplemented = showNotImplemented,
      };
      Run();
    }

    // Runs the test methods.
    private void Run()
    {
      // Constructor Test Methods
      ParmConstructor();

      // Data Test Methods
      Clone();
      ToStringMethod();

      // Search and Sort Test Methods
      CompareTo();
    }
    #endregion

    #region Constructor Test Methods

    // Initializes an object instance.
    private void ParmConstructor()
    {
      var methodName = "ParmConstructor()";

      // Test Method
      var keyItem = new LJCKeyItem("ID", 1, "The primary key.");

      var result = keyItem.PropertyName;
      var compare = "ID";
      TestCommon.Show($"{methodName}", result, compare);
    }
    #endregion

    #region Data Test Methods

    // Creates and returns a clone of this object.
    private void Clone()
    {
      var methodName = "Clone()";

      var keyItem = new LJCKeyItem("ID", 1, "The primary key.");

      // Test Method

      var result = "";
      var compare = "Not Implemented";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // The object string identifier.
    private void ToStringMethod()
    {
      var methodName = "ToStringMethod()";

      // Test Method

      var result = "";
      var compare = "Not Implemented";
      TestCommon.Show($"{methodName}", result, compare);
    }
    #endregion

    #region Search and Sort Test Methods

    // Provides the default Sort functionality.
    private void CompareTo()
    {
      var methodName = "CompareTo()";

      // Test Method

      var result = "";
      var compare = "Not Implemented";
      TestCommon.Show($"{methodName}", result, compare);
    }
    #endregion
  }
}
