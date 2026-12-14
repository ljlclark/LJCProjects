// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// TestDBMessageProgram5.cs

namespace TestNetCommon5
{
  // The entry class.
  internal class Program
  {
    // The entry method.
    static void Main()
    {
      var showNotImplemented = true;

      _ = new TestArgError(showNotImplemented);
      _ = new TestAssemblyReflect(false);
      _ = new TestAttribute(showNotImplemented);
      _ = new TestAttributes(showNotImplemented);
      _ = new TestDataColumn(false);
      _ = new TestDataColumns(showNotImplemented);
      _ = new TestDataValue(showNotImplemented);
      _ = new TestDataValues(showNotImplemented);
      _ = new TestHTMLBuilder2(showNotImplemented);
      _ = new TestKeyItem(false);
      _ = new TestKeyItems(showNotImplemented);
      _ = new TestLJC(showNotImplemented);
      _ = new TestNetString(showNotImplemented);
      _ = new TestPropertyDelegate(showNotImplemented);
      _ = new TestPropertyDelegates(showNotImplemented);
      _ = new TestReflect(showNotImplemented);
      _ = new TestTextBuilder(showNotImplemented);
      _ = new TestTextParser(showNotImplemented);
    }
  }
}
