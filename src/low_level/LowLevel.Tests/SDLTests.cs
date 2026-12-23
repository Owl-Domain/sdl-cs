using OwlDomain.SDL3.LowLevel.Tests.Info;

namespace OwlDomain.SDL3.LowLevel.Tests;

[TestClass]
public sealed class SDLTests
{
	#region Tests
	[DynamicData(nameof(GetNativeFunctions), DynamicDataDisplayName = nameof(GetDisplayName))]
	[TestMethod]
	public void HasExpectedCallingConvention(MethodInfo method)
	{
		UnmanagedCallConvAttribute? attribute = method.GetCustomAttribute<UnmanagedCallConvAttribute>();
		Assert.IsNotNull(attribute, $"The function '{method.Name}' didn't have the '{nameof(UnmanagedCallConvAttribute)}' attribute.");

		Assert.IsNotNull(attribute.CallConvs, $"The function '{method.Name}' didn't have any calling conventions set.");
		Assert.IsNotEmpty(attribute.CallConvs, $"The function '{method.Name}' didn't have any calling conventions set.");

		Assert.Contains(typeof(CallConvCdecl), attribute.CallConvs, $"The function '{method.Name}' didn't have the C declaration calling convention.");
	}

	[DynamicData(nameof(GetNativeFunctions), DynamicDataDisplayName = nameof(GetDisplayName))]
	[TestMethod]
	public void EntryPointExists(MethodInfo method)
	{
		LibraryImportAttribute? attribute = method.GetCustomAttribute<LibraryImportAttribute>();
		Assert.IsNotNull(attribute, $"The function '{method.Name}' didn't have the '{nameof(LibraryImportAttribute)}' attribute.");
		Assert.IsNotNull(attribute.EntryPoint, $"The function '{method.Name}' didn't have an entry point value.");

		if (SDLNameInfo.Names.Functions.ContainsKey(attribute.EntryPoint) is false)
			Assert.Fail($"The function '{method.Name}' had an SDL3 entry point '{attribute.EntryPoint}' which didn't exist.");
	}

	[DynamicData(nameof(GetNativeFunctions), DynamicDataDisplayName = nameof(GetDisplayName))]
	[TestMethod]
	public void FunctionNameMatchesEntryPoint(MethodInfo method)
	{
		LibraryImportAttribute? attribute = method.GetCustomAttribute<LibraryImportAttribute>();
		Assert.IsNotNull(attribute, $"The function '{method.Name}' didn't have the '{nameof(LibraryImportAttribute)}' attribute.");
		Assert.IsNotNull(attribute.EntryPoint, $"The function '{method.Name}' didn't have an entry point value.");

		if (SDLNameInfo.Names.Functions.ContainsKey(attribute.EntryPoint) is false)
			Assert.Inconclusive($"The function '{method.Name}' had an SDL3 entry point '{attribute.EntryPoint}' which didn't exist.");

		if (IsNameSimilarEnough(method.Name, attribute.EntryPoint) is false)
			Assert.Fail($"The function '{method.Name}' had an SDL3 entry point '{attribute.EntryPoint}' which was too different.");
	}

	[DynamicData(nameof(GetNativeFunctions), DynamicDataDisplayName = nameof(GetDisplayName))]
	[TestMethod]
	public void HasExpectedLibraryName(MethodInfo method)
	{
		LibraryImportAttribute? attribute = method.GetCustomAttribute<LibraryImportAttribute>();
		Assert.IsNotNull(attribute, $"The function '{method.Name}' didn't have the '{nameof(LibraryImportAttribute)}' attribute.");
		Assert.IsNotNull(attribute.EntryPoint, $"The function '{method.Name}' didn't have an entry point value.");

		Assert.AreEqual(SDL.LibName, attribute.LibraryName);
	}
	#endregion

	#region Helpers
	[ExcludeFromCodeCoverage(Justification = "Called by testing framework.")]
	public static string GetDisplayName(MethodInfo testMethod, object[] data)
	{
		MethodInfo target = (MethodInfo)data[0];
		return $"{testMethod.Name}({target.Name})";
	}

	[ExcludeFromCodeCoverage(Justification = "Called by testing framework.")]
	private static IEnumerable<TestDataRow<MethodInfo>> GetNativeFunctions()
	{
		Type type = typeof(SDL);
		MethodInfo[] methods = type.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

		foreach (MethodInfo method in methods)
		{
			LibraryImportAttribute? attribute = method.GetCustomAttribute<LibraryImportAttribute>();
			if (attribute is null)
				continue;

			yield return new(method) { DisplayName = method.Name };
		}
	}

	private static bool IsNameSimilarEnough(string functionName, string entryPoint)
	{
		static string? TrimPrefix(string? value, string prefix)
		{
			if (value is not null && value.StartsWith(prefix))
				return value[prefix.Length..];

			return null;
		}

		static bool Check(string functionName, string attempt)
		{
			if (functionName == attempt)
				return true;

			if (functionName.Equals(attempt, StringComparison.OrdinalIgnoreCase))
				return true;

			return false;
		}

		static string MakeReplacements(string value)
		{
			return value.Replace("Rectangle", "Rect");
		}

		functionName = functionName.Trim('_');

		ReadOnlySpan<string?> checks =
		[
			entryPoint,
			entryPoint.Replace("_", ""),
			TrimPrefix(entryPoint, "SDL_"),
			TrimPrefix(entryPoint, "SDL_")?.Replace("_", ""),
		];

		foreach (string? check in checks)
		{
			if (check is null)
				continue;

			if (Check(functionName, check))
				return true;

			string modifiedFunction = MakeReplacements(functionName);
			string modifiedCheck = MakeReplacements(check);

			if (Check(modifiedFunction, modifiedCheck))
				return true;
		}

		return false;
	}
	#endregion
}
