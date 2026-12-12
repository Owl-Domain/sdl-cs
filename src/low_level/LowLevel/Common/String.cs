namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// 	Represents a raw UTF-8 <see langword="string"/> that is used in the SDL3 binding signatures.
	/// </summary>
	/// <remarks>
	/// This should only ever be used for the signatures as a conversion helper,
	/// you should not carry around these in your code for long.
	/// </remarks>
	[NativeMarshalling(typeof(StringMarshaller))]
	[StructLayout(LayoutKind.Explicit)]
	public readonly unsafe ref struct String : IPointer
	{
		#region Nested types
		private enum StringKind : byte
		{
			Pointer,
			String,
			Span,
		}
		#endregion

		#region Fields
		[FieldOffset(0), DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly StringKind _kind;

		[FieldOffset(1), DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly byte* _pointer;
		#endregion

		#region Properties
		/// <summary>Get the length of the string in terms of UTF-8 bytes.</summary>
		public int Length
		{
			get
			{
				if (_pointer is null)
					return 0;

				int length = 0;
				while (_pointer[length] is not 0)
					length++;

				return length;
			}
		}

		/// <summary>Gets the contents of the string as a pointer to a UTF-8 encoded string.</summary>
		public byte* AsPointer => _pointer;

		/// <summary>Gets the contents of the string as a C# <see langword="string"/>.</summary>
		public string? AsString => Marshal.PtrToStringUTF8(AsSafePointer);

		/// <summary>Gets the contents of the string as a span of UTF-8 bytes.</summary>
		public ReadOnlySpan<byte> AsSpan => _pointer is null ? [] : new(_pointer, Length);

		/// <inheritdoc cref="IPointer.IsValid"/>
		public nint AsSafePointer => new(_pointer);

		/// <inheritdoc/>
		public bool IsValid => _pointer is not null;
		#endregion

		#region Default properties
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		void* IPointer.Pointer => AsPointer;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		nint IPointer.SafePointer => AsSafePointer;
		#endregion

		#region Constructors
		/// <summary>Creates a new <see cref="String"/> value from a raw <paramref name="pointer"/>.</summary>
		/// <param name="pointer">The raw pointer to the UTF-8 string.</param>
		public String(byte* pointer)
		{
			_kind = StringKind.Pointer;
			_pointer = pointer;
		}

		/// <summary>Creates a new <see cref="String"/> value from a <see langword="byte"/> <paramref name="span"/>.</summary>
		/// <param name="span">The span containing the bytes to the UTF-8 string.</param>
		public String(ReadOnlySpan<byte> span)
		{
			_kind = StringKind.Span;
			fixed (byte* ptr = span)
			{
				nuint length = (nuint)span.Length;

				_pointer = (byte*)NativeMemory.Alloc(length);
				NativeMemory.Copy(ptr, _pointer, length);
			}
		}

		/// <summary>Creates a new <see cref="String"/> value from a C# <see langword="string"/>.</summary>
		/// <param name="value">The C# string.</param>
		public String(string? value)
		{
			_kind = StringKind.String;
			_pointer = value is null ? null : (byte*)Marshal.StringToCoTaskMemUTF8(value).ToPointer();
		}
		#endregion

		#region Methods
		/// <summary>Returns the <see cref="AsString"/> value.</summary>
		public override string? ToString() => AsString;
		internal void TryFree()
		{
			if (_pointer is null)
				return;

			if (_kind is StringKind.String)
				Marshal.FreeCoTaskMem(AsSafePointer);
			else if (_kind is StringKind.Span)
				NativeMemory.Free(_pointer);
		}
		#endregion

		#region From string operators
		/// <summary>Converts the <paramref name="value"/> into a C# <see langword="string"/>.</summary>
		/// <param name="value">The string value to convert.</param>
		public static implicit operator string?(String value) => value.AsString;

		/// <summary>Converts the <paramref name="value"/> into a raw byte pointer.</summary>
		/// <param name="value">The string value to convert.</param>
		public static implicit operator byte*(String value)
		{
			if (value._kind is StringKind.String or StringKind.Span)
				throw new InvalidOperationException($"Implicitly converting to a raw byte pointer from a C# string or a span is not allowed, and you're likely writing incorrect code.");

			return value.AsPointer;
		}

		/// <summary>Converts the <paramref name="value"/> into a byte span.</summary>
		/// <param name="value">The string value to convert.</param>
		public static implicit operator ReadOnlySpan<byte>(String value) => value.AsSpan;
		#endregion

		#region To string operators
		/// <summary>Converts the given raw byte <paramref name="pointer"/> into a <see cref="String"/>.</summary>
		/// <param name="pointer">The raw byte pointer to convert.</param>
		public static implicit operator String(byte* pointer) => new(pointer);

		/// <summary>Converts the given byte <paramref name="span"/> into a <see cref="String"/>.</summary>
		/// <param name="span">The byte span to convert.</param>
		public static implicit operator String(ReadOnlySpan<byte> span) => new(span);

		/// <summary>Converts the given C# <see langword="string"/> <paramref name="value"/> into a <see cref="String"/>.</summary>
		/// <param name="value">The C# <see langword="string"/> to convert.</param>
		public static implicit operator String(string? value) => new(value);
		#endregion
	}

	[CustomMarshaller(typeof(String), MarshalMode.Default, typeof(StringMarshaller))]
	internal static unsafe class StringMarshaller
	{
		#region Functions
		public static byte* ConvertToUnmanaged(String managed) => managed.AsPointer;
		public static String ConvertToManaged(byte* pointer) => new(pointer);
		public static void Free(String managed) => managed.TryFree();
		#endregion
	}
	#endregion
}
