// Copyright (c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// RepeatItems.cs
using System.Collections.Generic;

namespace LJCGenTextLib
{
  // Represents a collection of RepeatItem objects.
  /// <include file='Doc/RepeatItems.xml'
  ///  path='items/RepeatItems/*'/>
  public class RepeatItems : List<RepeatItem>
  {
    #region Constructors

    // Initializes an object instance.
    /// <include file='../../LJCGenDoc/Common/Data.xml'
    ///  path='items/DefaultConstructor/*'/>
    public RepeatItems()
    {
    }
    #endregion

    #region Methods

    // Creates the RepeateItem object and adds it to the end of the collection.
    /// <include file='Doc/RepeatItems.xml'
    ///  path='items/Add/*'/>
    public RepeatItem Add(string name)
    {
      RepeatItem retValue;

      //if (LJCLJC.HasText(name))
      //{
      //	retValue = LJCSearchByName(name);
      //	if (null == retValue)
      //	{
      retValue = new RepeatItem()
      {
        Name = name
      };
      Add(retValue);
      //	}
      //}
      return retValue;
    }

    // Retrieve the collection element with name.
    /// <include file='../../LJCGenDoc/Common/Collection.xml'
    ///  path='items/LJCSearchName/*'/>
    public RepeatItem Retrieve(string name)
    {
      RepeatItem repeatItem;
      int index;
      RepeatItem retValue = null;

      if (Count != mPrevCount)
      {
        mPrevCount = Count;
        Sort();
      }

      repeatItem = new RepeatItem()
      {
        Name = name
      };
      index = base.BinarySearch(repeatItem);
      if (index > -1)
      {
        retValue = this[index];
      }
      return retValue;
    }
    #endregion

    #region Class Data

    private int mPrevCount;
    #endregion
  }
}
