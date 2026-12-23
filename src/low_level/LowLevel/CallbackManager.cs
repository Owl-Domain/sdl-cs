namespace OwlDomain.SDL3;

unsafe partial class SDL
{
	#region Nested types
	internal static class CallbackManager
	{
		#region Fields
		private static readonly Dictionary<nint, ManagedCleanupPropertyCallback> CleanupPropertyCallbacks = [];
		private static readonly Dictionary<nint, ManagedEnumeratePropertyCallback> EnumeratePropertyCallbacks = [];
		#endregion

		#region Cleanup property functions
		public static void* RegisterCleanupProperty(ManagedCleanupPropertyCallback callback)
		{
			lock (CleanupPropertyCallbacks)
			{
				void* marker = NativeMemory.Alloc(1);
				CleanupPropertyCallbacks.Add((nint)marker, callback);

				return marker;
			}
		}
		public static void CleanupProperty(void* userData, void* value)
		{
			lock (CleanupPropertyCallbacks)
			{
				if (CleanupPropertyCallbacks.Remove((nint)userData, out ManagedCleanupPropertyCallback? callback))
				{
					NativeMemory.Free(userData);
					callback.Invoke(value);
				}
			}
		}
		#endregion

		#region Enumerate property functions
		public static void* RegisterEnumerateProperty(ManagedEnumeratePropertyCallback callback)
		{
			lock (EnumeratePropertyCallbacks)
			{
				void* marker = NativeMemory.Alloc(1);
				EnumeratePropertyCallbacks.Add((nint)marker, callback);

				return marker;
			}
		}
		public static void EnumerateProperty(void* userData, PropertiesId properties, byte* name)
		{
			lock (EnumeratePropertyCallbacks)
			{
				if (EnumeratePropertyCallbacks.TryGetValue((nint)userData, out ManagedEnumeratePropertyCallback? callback))
				{
					string? actualName = Marshal.PtrToStringUTF8((nint)name);
					callback.Invoke(properties, actualName ?? "");
				}
			}
		}
		public static void UnregisterEnumerateProperty(void* userData)
		{
			lock (EnumeratePropertyCallbacks)
			{
				if (EnumeratePropertyCallbacks.Remove((nint)userData, out ManagedEnumeratePropertyCallback? callback))
					NativeMemory.Free(userData);
			}
		}
		#endregion
	}
	#endregion
}
