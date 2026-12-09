namespace OwlDomain.SDL3;

partial class SDL
{
	#region Nested types
	/// <summary>
	/// Contains the known app metadata property names, to use with <see cref="SetAppMetadataProperty(string, string?)"/> functions.
	/// </summary>
	public static class AppMetadata
	{
		#region Constants
		/// <summary>The application name.</summary>
		public const string Name = "SDL.app.metadata.name";

		/// <summary>The application version.</summary>
		/// <remarks>Any version format is allowed for this property.</remarks>
		public const string Version = "SDL.app.metadata.version";

		/// <summary>The application id.</summary>
		/// <remarks>
		/// This much be in a reverse-domain format like <c>org.owldomain.sdl_game</c>.
		/// <br/>
		/// If you plan to package your application in a container such as <see href="https://flatpak.org/">Flatpak</see>,
		/// then the app id should match the name of your Flatpak container.
		/// </remarks>
		public const string Identifier = "SDL.app.metadata.identifier";

		/// <summary>The human-readable name of the creator/developer/maker of this app, like <c>OwlDomain</c>.</summary>
		public const string Creator = "SDL.app.metadata.creator";

		/// <summary>The human-readable copyright notice of the creator/developer/maker of this app, like <c>© OwlDomain 2026</c>.</summary>
		/// <remarks>This should be a single line, not the fully copyright notice text.</remarks>
		public const string Copyright = "SDL.app.metadata.copyright";

		/// <summary>The url to the app on the web, like a product page, a storefront, or something like a git repository page.</summary>
		public const string Url = "SDL.app.metadata.url";

		/// <summary>The type of the application.</summary>
		/// <remarks>Use <see cref="AppType"/> to access the known values for this property.</remarks>
		public const string Type = "SDL.app.metadata.type";
		#endregion
	}
	#endregion
}
