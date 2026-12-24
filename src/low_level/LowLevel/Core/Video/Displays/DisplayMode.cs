namespace OwlDomain.SDL3;

unsafe partial class SDL
{
	#region Nested types
	[StructLayout(LayoutKind.Sequential)]
	private readonly struct DisplayModeData
	{
		#region Fields
		private readonly uint _displayId;
		public readonly PixelFormat Format;
		public readonly int Width, Height;
		public readonly float PixelDensity, RefreshRate;
		public readonly int RefreshRateNumerator, RefreshRateDenominator;
		private readonly void* _internal;
		#endregion

		#region Properties
		public readonly DisplayId DisplayId => new(_displayId);
		#endregion
	}

	/// <summary>
	/// Represents an SDL display mode handle.
	/// </summary>
	/// <remarks>
	/// This struct is available since SDL 3.2.0 as <c>SDL_DisplayMode</c>.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_DisplayMode"/>.
	/// </remarks>
	[NativeMarshalling(typeof(DisplayModeMarshaller))]
	[DebuggerDisplay($"{{{nameof(DebuggerDisplay)}(), nq}}")]
	public readonly partial struct DisplayMode : IPointer
	{
		#region Fields
		private readonly DisplayModeData* _data;
		#endregion

		#region Properties
		/// <inheritdoc/>
		public readonly void* Pointer => _data;

		/// <inheritdoc/>
		public readonly nint SafePointer => new(Pointer);

		/// <inheritdoc/>
		public readonly bool IsValid => Pointer is not null;

		/// <summary>The display this mode is associated with.</summary>
		public readonly DisplayId DisplayId => _data->DisplayId;

		/// <summary>The pixel format of the display mode.</summary>
		public readonly PixelFormat Format => _data->Format;

		/// <summary>The width of the display mode.</summary>
		public readonly int Width => _data->Width;

		/// <summary>The height of the display mode.</summary>
		public readonly int Height => _data->Height;

		/// <summary>The size of the display mode.</summary>
		public readonly Point Size => new(Width, Height);

		/// <summary>The scale converting the <see cref="Size"/> to pixels.</summary>
		/// <remarks>For example: a <c>1920x1080</c> display mode with <c>2.0</c> scale would have <c>3840x2160</c> pixels.</remarks>
		public readonly float PixelDensity => _data->PixelDensity;

		/// <summary>The refresh rate of the display mode.</summary>
		/// <remarks>A value of <c>0.0</c> means that the refresh rate is unspecified.</remarks>
		public readonly float RefreshRate => _data->RefreshRate;

		/// <summary>The precise refresh rate numerator.</summary>
		/// <remarks>A value of <c>0</c> means that the refresh rate numerator is unspecified.</remarks>
		public readonly int RefreshRateNumerator => _data->RefreshRateNumerator;

		/// <summary>The precise refresh rate denominator.</summary>
		public readonly int RefreshRateDenominator => _data->RefreshRateDenominator;
		#endregion

		#region Constructors
		/// <summary>Creates a new <see cref="DisplayMode"/>.</summary>
		/// <param name="pointer">The pointer to the SDL3 display mode.</param>
		public DisplayMode(void* pointer) => _data = (DisplayModeData*)pointer;
		#endregion

		#region Helpers
		[ExcludeFromCodeCoverage]
		private string DebuggerDisplay() => $"{nameof(DisplayMode)} {{ IsValid = ({IsValid}) }}";
		#endregion

		#region Operators
		/// <summary>Converts the given <paramref name="displayMode"/> to a raw pointer.</summary>
		/// <param name="displayMode">The DisplayMode to convert.</param>
		public static implicit operator void*(DisplayMode displayMode) => displayMode.Pointer;

		/// <summary>Converts the given <paramref name="displayMode"/> to a safe pointer.</summary>
		/// <param name="displayMode">The DisplayMode to convert.</param>
		public static implicit operator nint(DisplayMode displayMode) => displayMode.SafePointer;

		/// <summary>Converts the given <paramref name="displayMode"/> to a <see langword="bool"/> value depending on whether the DisplayMode is valid.</summary>
		/// <param name="displayMode">The DisplayMode to convert.</param>
		public static implicit operator bool(DisplayMode displayMode) => displayMode.IsValid;
		#endregion
	}

	[CustomMarshaller(typeof(DisplayMode), MarshalMode.Default, typeof(DisplayModeMarshaller))]
	internal static unsafe class DisplayModeMarshaller
	{
		#region Functions
		public static void* ConvertToUnmanaged(DisplayMode managed) => managed.Pointer;
		public static DisplayMode ConvertToManaged(void* pointer) => new(pointer);
		#endregion
	}
	#endregion
}
