namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// 	Represents a raw UTF-8 <see langword="string"/> that is owned by SDL3.
	/// </summary>
	[NativeMarshalling(typeof(StringMarshaller))]
	public readonly unsafe struct String
	{
		#region Properties
		/// <summary>The raw pointer to the UTF-8 string.</summary>
		public readonly byte* Pointer { get; }

		/// <summary>The marshalled <see langword="string"/> value.</summary>
		/// <remarks>This will convert the <see cref="Pointer"/> to the <see langword="string"/> value with each access, if necessary you should save the returned value.</remarks>
		public readonly string? AsString => Marshal.PtrToStringUTF8((nint)Pointer);

		/// <summary>Calculates the length of the UTF-8 string.</summary>
		public readonly int Length
		{
			get
			{
				if (Pointer is null)
					return 0;

				int length = 0;
				while (Pointer[length] is not 0)
					length++;

				return length;
			}
		}

		/// <summary>Gets the UTF-8 string as a readonly byte span.</summary>
		public readonly ReadOnlySpan<byte> AsSpan => new(Pointer, Length);
		#endregion

		#region Constructors
		/// <summary>Creates a new <see cref="String"/> value.</summary>
		/// <param name="pointer">The raw pointer to the UTF-8 string, this pointer should be owned by SDL3.</param>
		public String(byte* pointer) => Pointer = pointer;
		#endregion

		#region Methods
		/// <summary>Returns the <see cref="AsString"/> value.</summary>
		/// <returns>The <see cref="AsString"/> value.</returns>
		public override string? ToString() => AsString;
		#endregion

		#region Operators
		/// <summary>Implicitly converts the given <see cref="String"/> value to a <see langword="byte"/> pointer.</summary>
		/// <param name="value">The <see cref="String"/> value to convert.</param>
		public static implicit operator byte*(String value) => value.Pointer;

		/// <summary>Implicitly converts the given <see cref="String"/> value to a .NET <see langword="string"/>.</summary>
		/// <param name="value">The <see cref="String"/> value to convert.</param>
		public static implicit operator string?(String value) => value.AsString;
		#endregion
	}

	[CustomMarshaller(typeof(String), MarshalMode.Default, typeof(StringMarshaller))]
	internal static unsafe class StringMarshaller
	{
		#region Functions
		public static byte* ConvertToUnmanaged(String managed) => throw new NotSupportedException($"Only strings owned by SDL3 should be converted.");
		public static String ConvertToManaged(byte* pointer) => new(pointer);
		#endregion
	}
	#endregion
}
