// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// TestAssemblyReflect5.cs
using LJCNetCommon5;

namespace TestNetCommon5
{
  // Provides LJCAssemblyReflect test methods.
  internal class TestAssemblyReflect
  {
    #region Properties

    // Gets or sets the TestCommon object.
    private LJCTestCommon TestCommon { get; set; } = null!;
    #endregion

    #region Constructor Methods

    // Initializes an object instance.
    public TestAssemblyReflect(bool showNotImplemented)
    {
      TestCommon = new LJCTestCommon("LJCAssemblyReflect")
      {
        ShowNotImplemented = showNotImplemented,
      };
      Run();
    }

    // Runs the tests.
    private void Run()
    {
      // Static Test Methods
      ParmNames();
      ParmTypeNames();

      // Method Test Methods
      GetFieldInfo();
      GetMethodInfo();
      ParmMethodInfo();
      ParmMethodInfosWithCount();
      ParmMethodInfoWithParms();

      // Set Reflection Property Test Methods
      SetAssembly();
      SetConstructorInfo();
      SetFieldInfo();
      SetIndexerInfo();
      SetMethodInfo();
      SetPropertyInfo();
      SetTypeReference();

      // Get Syntax Test Methods
      GetConstructorSyntax();
      GetFieldSyntax();
      GetGenericTypeSyntax();
      GetMethodSyntax();
      GetPropertySyntax();
      GetTypeSyntax();

      // Check Type Test Methods
      IsProperty();
      IsOverride();
      IsPublic();
    }
    #endregion

    #region Static Test Methods

    // Gets parm names from method info.
    private void ParmNames()
    {
      var methodName = "ParmNames()";

      var assemblyName = "LJCNetCommon5.dll";
      var typeName = "LJCNetCommon5.LJCDataColumns";

      // Initialize Assembly and Type
      var reflect = new LJCAssemblyReflect();
      reflect.SetAssembly(assemblyName);
      reflect.SetTypeReference(typeName);

      var name = "Add";
      string[] parmNames =
      [
        "columnName",
        "position",
        "maxLength",
      ];
      var methodInfo = reflect.ParmMethodInfo(name, parmNames);

      var result = "False";
      if (methodInfo != null)
      {
        // Test Method
        var names = LJCAssemblyReflect.ParmNames(methodInfo);
        if (LJC.HasArrayElements(names))
        {
          result = "True";
        }
      }
      var compare = "True";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets parm method type names with parm names.
    private void ParmTypeNames()
    {
      var methodName = "ParmTypeNames()";

      var assemblyName = "LJCNetCommon5.dll";
      var typeName = "LJCNetCommon5.LJCDataColumns";

      // Initialize Assembly and Type
      var reflect = new LJCAssemblyReflect();
      reflect.SetAssembly(assemblyName);
      reflect.SetTypeReference(typeName);

      var name = "Add";
      string[] parmNames =
      [
        "columnName",
        "position",
        "maxLength",
      ];
      var methodInfo = reflect.ParmMethodInfo(name, parmNames);

      var result = "False";
      if (methodInfo != null)
      {
        // Test Method
        var typeNames = LJCAssemblyReflect.ParmTypeNames(methodInfo);
        if (LJC.HasArrayElements(typeNames))
        {
          result = "True";
        }
      }
      var compare = "True";
      TestCommon.Show($"{methodName}", result, compare);
    }
    #endregion

    #region Method Test Methods

    // Gets a field info object.
    private void GetFieldInfo()
    {
      var methodName = "GetFieldInfo()";

      var assemblyName = "LJCNetCommon5.dll";
      var typeName = "LJCNetCommon5.LJCDataColumns";

      // Initialize Assembly and Type
      var reflect = new LJCAssemblyReflect();
      reflect.SetAssembly(assemblyName);
      reflect.SetTypeReference(typeName);

      // Test Method
      string fieldName = "mTestField";
      var result = "False";
      var fieldInfo = reflect.GetFieldInfo(fieldName);
      if (fieldInfo != null)
      {
        result = "True";
      }
      var compare = "True";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets a parameterless method info object.
    private void GetMethodInfo()
    {
      var methodName = "GetMethodInfo()";

      var assemblyName = "LJCNetCommon5.dll";
      var typeName = "LJCNetCommon5.LJCDataColumns";

      // Initialize Assembly and Type
      var reflect = new LJCAssemblyReflect();
      reflect.SetAssembly(assemblyName);
      reflect.SetTypeReference(typeName);

      // Test Method
      var name = "Clone";
      var result = "False";
      var methodInfo = reflect.GetMethodInfo(name);
      if (methodInfo != null)
      {
        result = "True";
      }
      var compare = "True";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets a parameterized method info object.
    private void ParmMethodInfo()
    {
      var methodName = "ParmMethodInfo()";

      var assemblyName = "LJCNetCommon5.dll";
      var typeName = "LJCNetCommon5.LJCDataColumns";

      // Initialize Assembly and Type
      var reflect = new LJCAssemblyReflect();
      reflect.SetAssembly(assemblyName);
      reflect.SetTypeReference(typeName);

      var name = "Add";
      string[] parmNames =
      [
        "columnName",
        "position",
        "maxLength",
      ];

      // Test Method
      var methodInfo = reflect.ParmMethodInfo(name, parmNames);
      var result = "False";
      if (methodInfo != null)
      {
        result = "True";
      }
      var compare = "True";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets parm method infos with method name and parm count.
    private void ParmMethodInfosWithCount()
    {
      var methodName = "ParmMethodInfosWithCount()";

      var assemblyName = "LJCNetCommon5.dll";
      var typeName = "LJCNetCommon5.LJCDataColumns";

      // Initialize Assembly and Type
      var reflect = new LJCAssemblyReflect();
      reflect.SetAssembly(assemblyName);
      reflect.SetTypeReference(typeName);

      var name = "Add";
      var count = 3;

      // Test Method
      var methodInfos = reflect.ParmMethodInfosWithCount(name, count);
      var result = "False";
      if (methodInfos != null)
      {
        result = "True";
      }
      var compare = "True";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets parm method info with parm names.
    private void ParmMethodInfoWithParms()
    {
      var methodName = "ParmMethodInfoWithParms()";

      var assemblyName = "LJCNetCommon5.dll";
      var typeName = "LJCNetCommon5.LJCDataColumns";

      // Initialize Assembly and Type
      var reflect = new LJCAssemblyReflect();
      reflect.SetAssembly(assemblyName);
      reflect.SetTypeReference(typeName);

      var name = "Add";
      string[] parmNames =
      [
        "columnName",
        "position",
        "maxLength",
      ];

      // Test Method
      var methodInfo = reflect.ParmMethodInfoWithParms(name, parmNames);
      var result = "False";
      if (methodInfo != null)
      {
        result = "True";
      }
      var compare = "True";
      TestCommon.Show($"{methodName}", result, compare);
    }
    #endregion

    #region Set Reflection Property Test Methods

    // Retrieves the Assembly reference.
    private void SetAssembly()
    {
      var methodName = "SetAssembly()";

      var assemblyName = "LJCNetCommon5.dll";

      // Initialize Assembly
      var reflect = new LJCAssemblyReflect();

      // Test Method
      var assembly = reflect.SetAssembly(assemblyName);
      var value = assembly?.FullName;
      var tokens = LJCNetString.Split(value);
      string result = null;
      if (LJC.HasArrayElements(tokens))
      {
        result = tokens[0];
      }
      var compare = "LJCNetCommon5";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Set the ConstructorInfo reference.
    private void SetConstructorInfo()
    {
      var methodName = "SetConstructorInfo()";

      var assemblyName = "LJCNetCommon5.dll";
      var typeName = "LJCNetCommon5.LJCDataColumns";

      // Initialize Assembly and Type
      var reflect = new LJCAssemblyReflect();
      reflect.SetAssembly(assemblyName);
      reflect.SetTypeReference(typeName);

      // Test Method
      // Get default constructor.
      //var cstrInfo = reflect.SetConstructorInfo("LJCNetCommon5", null);
      var cstrInfo = reflect.SetConstructorInfo("LJCDataColumns", null);
      var result = cstrInfo?.DeclaringType?.Name;
      var compare = "LJCDataColumns";
      TestCommon.Show($"{methodName}-1", result, compare);

      // Test Method
      // Get constructor with "items" parameter.
      string[] parms =
      [
        "items",
      ];
      //cstrInfo = reflect.SetConstructorInfo("LJCNetCommon5", parms);
      cstrInfo = reflect.SetConstructorInfo("LJCDataColumns", parms);
      result = cstrInfo?.DeclaringType?.Name;
      compare = "LJCDataColumns";
      TestCommon.Show($"{methodName}-2", result, compare);
    }

    // Set the FieldInfo reference.
    private void SetFieldInfo()
    {
      var methodName = "SetFieldInfo()";

      var assemblyName = "LJCNetCommon5.dll";
      var typeName = "LJCNetCommon5.LJCDataColumns";

      // Initialize Assembly and Type
      var reflect = new LJCAssemblyReflect();
      reflect.SetAssembly(assemblyName);
      var typeReference = reflect.SetTypeReference(typeName);

      string result = null;
      string compare = "";
      var fieldInfos = typeReference?.GetFields();
      if (LJC.HasArrayElements(fieldInfos)
        && fieldInfos.Any(x => x.Name == "mTestField"))
      {
        var fieldInfo = typeReference?.GetField("mTestField");
        if (fieldInfo != null)
        {
          // Test Method
          reflect.SetFieldInfo(fieldInfo.Name);
          result = reflect.FieldInfo?.Name;
          compare = "mTestField";
        }
      }
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Gets the Indexer Property info.
    private void SetIndexerInfo()
    {
      var methodName = "SetIndexerInfo()";

      var assemblyName = "LJCNetCommon5.dll";
      var typeName = "LJCNetCommon5.LJCDataColumns";

      // Initialize Assembly, Type and Property
      var reflect = new LJCAssemblyReflect();
      reflect.SetAssembly(assemblyName);
      reflect.SetTypeReference(typeName);

      // Test Method
      string indexerName = "Item";
      string indexerSignature = "Item(System.String)";
      var propertyInfo = reflect.SetPropertyInfo(indexerName
        , indexerSignature);
      var result = propertyInfo?.Name;
      var compare = "Item";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Set the MethodInfo reference.
    private void SetMethodInfo()
    {
      var methodName = "SetMethodInfo()";

      var assemblyName = "LJCNetCommon5.dll";
      var typeName = "LJCNetCommon5.LJCDataColumns";

      // Initialize Assembly, Type and Method
      var reflect = new LJCAssemblyReflect();
      reflect.SetAssembly(assemblyName);
      reflect.SetTypeReference(typeName);

      // Test Method
      var methodInfo = reflect.SetMethodInfo("HasItems");
      var result = methodInfo?.Name;
      var compare = "HasItems";
      TestCommon.Show($"{methodName}-1", result, compare);

      // Test Method
      string[] parms =
      [
        "propertyName",
      ];
      methodInfo = reflect.SetMethodInfo("LJCGetBoolean", parms);
      result = methodInfo?.Name;
      compare = "LJCGetBoolean";
      TestCommon.Show($"{methodName}-2", result, compare);
    }

    // Set the PropertyInfo reference.
    private void SetPropertyInfo()
    {
      var methodName = "SetPropertyInfo()";

      var assemblyName = "LJCNetCommon5.dll";
      var typeName = "LJCNetCommon5.LJCDataColumns";

      // Initialize Assembly, Type and Property
      var reflect = new LJCAssemblyReflect();
      reflect.SetAssembly(assemblyName);
      reflect.SetTypeReference(typeName);

      // Test Method
      var propertyInfo = reflect.SetPropertyInfo("LJCDefaultFileName");
      var result = propertyInfo?.Name;
      var compare = "LJCDefaultFileName";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Set the Type reference.
    private void SetTypeReference()
    {
      var methodName = "SetTypeReference()";

      var assemblyName = "LJCNetCommon5.dll";
      var typeName = "LJCNetCommon5.LJCDataColumns";

      // Initialize Assembly
      var reflect = new LJCAssemblyReflect();
      reflect.SetAssembly(assemblyName);

      // Test Method
      var typeReference = reflect.SetTypeReference(typeName);
      var result = typeReference?.Name;
      var compare = "LJCDataColumns";
      TestCommon.Show($"{methodName}", result, compare);
    }
    #endregion

    #region Get Syntax Test Methods

    // Creates and returns the Constructor syntax.
    private void GetConstructorSyntax()
    {
      var methodName = "GetConstructorSyntax()";

      var assemblyName = "LJCNetCommon5.dll";
      var typeName = "LJCNetCommon5.LJCDataColumns";

      // Initialize Assembly, Type and Constructor
      var reflect = new LJCAssemblyReflect();
      reflect.SetAssembly(assemblyName);
      reflect.SetTypeReference(typeName);
      // Get constructor with "items" parameter.
      string[] parms =
      [
        "items",
      ];
      reflect.SetConstructorInfo("LJCDataColumns", parms);

      // Test Method
      var result = reflect.GetConstructorSyntax();
      var compare = "public LJCDataColumns(LJCDataColumns items)";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Creates and returns the Field syntax string.
    private void GetFieldSyntax()
    {
      var methodName = "GetFieldSyntax()";

      var assemblyName = "LJCNetCommon5.dll";
      var typeName = "LJCNetCommon5.LJCDataColumns";

      // Initialize Assembly, Type and Field
      var reflect = new LJCAssemblyReflect();
      reflect.SetAssembly(assemblyName);
      reflect.SetTypeReference(typeName);
      reflect.SetFieldInfo("mTestField");

      // Test Method
      var result = reflect.GetFieldSyntax();
      var compare = "public Int32 mTestField";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Creates and returns the Generic Type syntax.
    private void GetGenericTypeSyntax()
    {
      var methodName = "GetGenericTypeSyntax()";

      var assemblyName = "LJCNetCommon5.dll";
      var typeName = "LJCNetCommon5.LJCDataColumns";

      // Initialize Assembly, Type and Method
      var reflect = new LJCAssemblyReflect();
      reflect.SetAssembly(assemblyName);
      reflect.SetTypeReference(typeName);

      // Test Method

      var result = "";
      var compare = "Not Implemented";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Creates and returns the Method syntax.
    private void GetMethodSyntax()
    {
      var methodName = "GetMethodSyntax()";

      var assemblyName = "LJCNetCommon5.dll";
      var typeName = "LJCNetCommon5.LJCDataColumns";

      // Initialize Assembly, Type and Method
      var reflect = new LJCAssemblyReflect();
      reflect.SetAssembly(assemblyName);
      reflect.SetTypeReference(typeName);
      string[] parms =
      [
        "propertyName",
      ];
      reflect.SetMethodInfo("LJCGetBoolean", parms);

      // Test Method
      var result = reflect.GetMethodSyntax();
      var compare = "public Boolean LJCGetBoolean(String propertyName)";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Creates and returns the Property syntax.
    private void GetPropertySyntax()
    {
      var methodName = "GetPropertySyntax()";

      var assemblyName = "LJCNetCommon5.dll";
      var typeName = "LJCNetCommon5.LJCDataColumns";

      // Initialize Assembly, Type and Property
      var reflect = new LJCAssemblyReflect();
      reflect.SetAssembly(assemblyName);
      reflect.SetTypeReference(typeName);
      reflect.SetPropertyInfo("LJCDefaultFileName");

      // Test Method
      var result = reflect.GetPropertySyntax();
      var compare = "public static String LJCDefaultFileName";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Creates and returns the Type syntax.
    private void GetTypeSyntax()
    {
      var methodName = "GetTypeSyntax()";

      var assemblyName = "LJCNetCommon5.dll";
      var typeName = "LJCNetCommon5.LJCDataColumns";

      // Initialize Assembly and Type
      var reflect = new LJCAssemblyReflect();
      reflect.SetAssembly(assemblyName);
      reflect.SetTypeReference(typeName);

      // Test Method
      var result = reflect.GetTypeSyntax();
      var compare = "public class LJCDataColumns : List<LJCDataColumn>";
      TestCommon.Show($"{methodName}", result, compare);
    }
    #endregion

    #region Check Type Test Methods

    // Indicates if the Method is a property getter or setter.
    private void IsProperty()
    {
      var methodName = "IsProperty()";

      var assemblyName = "LJCNetCommon5.dll";
      var typeName = "LJCNetCommon5.LJCDataColumns";

      // Initialize Assembly, Type and Property
      var reflect = new LJCAssemblyReflect();
      reflect.SetAssembly(assemblyName);
      reflect.SetTypeReference(typeName);

      // Test Method

      var result = "";
      var compare = "Not Implemented";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Indicates if the method is "override".
    private void IsOverride()
    {
      var methodName = "IsOverride()";

      var assemblyName = "LJCNetCommon5.dll";
      var typeName = "LJCNetCommon5.LJCDataColumns";

      // Initialize Assembly and Type
      var reflect = new LJCAssemblyReflect();
      reflect.SetAssembly(assemblyName);
      reflect.SetTypeReference(typeName);

      var name = "ToString";
      var methodInfo = reflect.GetMethodInfo(name);

      // Test Method
      var result = "False";
      if (methodInfo != null)
      {
        var value = LJCAssemblyReflect.IsOverride(methodInfo);
        result = value.ToString();
      }
      var compare = "True";
      TestCommon.Show($"{methodName}", result, compare);
    }

    // Indicates if the method is "public".
    private void IsPublic()
    {
      var methodName = "IsPublic()";

      var assemblyName = "LJCNetCommon5.dll";
      var typeName = "LJCNetCommon5.LJCDataColumns";

      // Initialize Assembly and Type
      var reflect = new LJCAssemblyReflect();
      reflect.SetAssembly(assemblyName);
      reflect.SetTypeReference(typeName);

      var name = "Clone";
      var methodInfo = reflect.GetMethodInfo(name);

      // Test Method
      var result = "False";
      if (methodInfo != null)
      {
        var value = reflect.IsPublic(methodInfo);
        result = value.ToString();
      }
      var compare = "True";
      TestCommon.Show($"{methodName}", result, compare);
    }
    #endregion
  }
}
