namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// An enumeration of possible return values from the hit test callback.<br/>
	/// </summary>
	/// <remarks>
	/// This <see langword="enum"/> is available since SDL 3.2.0 as <c>SDL_HitTestResult</c>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_HitTestResult"/>.
	/// </remarks>
	public enum HitTestResult : int
	{
		/// <summary>The hit region is normal and has no special properties.</summary>
		Normal,

		/// <summary>The hit region can drag the entire window.</summary>
		Draggable,

		/// <summary>The hit region is the resizable top-left corner of the window.</summary>
		ResizeTopLeft,

		/// <summary>The hit region is the resizable top edge of the window.</summary>
		ResizeTop,

		/// <summary>The hit region is the resizable top-right corner of the window.</summary>
		ResizeTopRight,

		/// <summary>The hit region is the resizable right edge of the window.</summary>
		ResizeRight,

		/// <summary>The hit region is the resizable bottom-right corner of the window.</summary>
		ResizeBottomRight,

		/// <summary>The hit region is the resizable bottom edge of the window.</summary>
		ResizeBottom,

		/// <summary>The hit region is the resizable bottom-left corner of the window.</summary>
		ResizeBottomLeft,

		/// <summary>The hit region is the resizable left edge of the window.</summary>
		ResizeLeft,
	}
	#endregion
}
