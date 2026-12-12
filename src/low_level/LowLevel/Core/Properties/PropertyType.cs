namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>Represents the type of an SDL property in a property object.</summary>
	/// <remarks>
	/// This <see langword="enum"/> is available since SDL 3.2.0 as <c>SDL_PropertyType</c>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_PropertyType"/>.
	/// </remarks>
	public enum PropertyType : int
	{
		/// <summary>The property type is invalid.</summary>
		Invalid,

		/// <summary>The property type is a raw pointer.</summary>
		Pointer,

		/// <summary>The property type is a UTF-8 string.</summary>
		String,

		/// <summary>The property type is a number.</summary>
		Number,

		/// <summary>The property type is a floating point number.</summary>
		Float,

		/// <summary>The property type is a boolean.</summary>
		Boolean,
	}
	#endregion
}
