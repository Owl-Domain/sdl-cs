namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Contains the known values for the <see cref="AppMetadata.Type"/>.
	/// </summary>
	public static class AppType
	{
		#region Constants
		/// <summary>Marks the executable as an application.</summary>
		/// <remarks>This is the default.</remarks>
		public const string Application = "application";

		/// <summary>Marks the executable as a game.</summary>
		public const string Game = "game";

		/// <summary>Marks the executable as a media player.</summary>
		public const string MediaPlayer = "mediaplayer";
		#endregion
	}
	#endregion
}
