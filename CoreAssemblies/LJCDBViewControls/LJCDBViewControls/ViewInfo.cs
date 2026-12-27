// Copyright(c) Lester J. Clark and Contributors.
// Licensed under the MIT License.
// ViewInfo.cs

namespace LJCDBViewControls
{
	/// <summary>Contains the current View information.</summary>
	public class ViewInfo
	{
		// Gets or sets the View DataID.
		public long DataID { get; set; }

    // Gets or sets the View TableID.
    public int TableID { get; set; }

    // Gets or sets the View TableName.
    public string TableName { get; set; }
	}
}
