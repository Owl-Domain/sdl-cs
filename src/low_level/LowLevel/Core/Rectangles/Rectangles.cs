namespace OwlDomain.SDL3;

unsafe partial class SDL
{
	#region Rectangle union functions
	/// <summary>Calculates the union of the two rectangles.</summary>
	/// <param name="a">The first rectangle.</param>
	/// <param name="b">The second rectangle.</param>
	/// <param name="result">The union of the <paramref name="a"/> and <paramref name="b"/> rectangles.</param>
	/// <returns><see langword="true"/> on success, <see langword="false"/> otherwise, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetRectUnion</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetRectUnion"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetRectUnion")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool GetRectangleUnion(in Rectangle a, in Rectangle b, out Rectangle result);

	/// <summary>Calculates the union of the two rectangles.</summary>
	/// <param name="a">The first rectangle.</param>
	/// <param name="b">The second rectangle.</param>
	/// <param name="result">The union of the <paramref name="a"/> and <paramref name="b"/> rectangles.</param>
	/// <returns><see langword="true"/> on success, <see langword="false"/> otherwise, call <see cref="GetError"/> for more information.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetRectUnionFloat</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetRectUnionFloat"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetRectUnionFloat")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool GetRectangleUnionFloat(in FRectangle a, in FRectangle b, out FRectangle result);

	/// <inheritdoc cref="GetRectangleUnionFloat(in FRectangle, in FRectangle, out FRectangle)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool GetRectangleUnion(in FRectangle a, in FRectangle b, out FRectangle result)
	{
		return GetRectangleUnionFloat(a, b, out result);
	}
	#endregion

	#region Rectangle intersection functions
	/// <summary>Determines whether the two rectangles intersect.</summary>
	/// <param name="a">The first rectangle.</param>
	/// <param name="b">The second rectangle.</param>
	/// <returns><see langword="true"/> if the two rectangles intersect, <see langword="false"/> otherwise.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_HasRectIntersection</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_HasRectIntersection"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_HasRectIntersection")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool HasRectangleIntersection(in Rectangle a, in Rectangle b);

	/// <summary>Determines whether the two rectangles intersect.</summary>
	/// <param name="a">The first rectangle.</param>
	/// <param name="b">The second rectangle.</param>
	/// <returns><see langword="true"/> if the two rectangles intersect, <see langword="false"/> otherwise.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_HasRectIntersectionFloat</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_HasRectIntersectionFloat"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_HasRectIntersectionFloat")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool HasRectangleIntersectionFloat(in FRectangle a, in FRectangle b);

	/// <inheritdoc cref="HasRectangleIntersectionFloat(in FRectangle, in FRectangle)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool HasRectangleIntersection(in FRectangle a, in FRectangle b) => HasRectangleIntersectionFloat(a, b);

	/// <summary>Gets the intersection of the two rectangles.</summary>
	/// <param name="a">The first rectangle.</param>
	/// <param name="b">The second rectangle.</param>
	/// <param name="result">The intersection of the two rectangles.</param>
	/// <returns><see langword="true"/> if the two rectangles intersect, <see langword="false"/> otherwise.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetRectIntersection</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetRectIntersection"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetRectIntersection")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool GetRectangleIntersection(in Rectangle a, in Rectangle b, out Rectangle result);

	/// <summary>Gets the intersection of the two rectangles.</summary>
	/// <param name="a">The first rectangle.</param>
	/// <param name="b">The second rectangle.</param>
	/// <param name="result">The intersection of the two rectangles.</param>
	/// <returns><see langword="true"/> if the two rectangles intersect, <see langword="false"/> otherwise.</returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetRectIntersectionFloat</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetRectIntersectionFloat"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetRectIntersectionFloat")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool GetRectangleIntersectionFloat(in FRectangle a, in FRectangle b, out FRectangle result);

	/// <inheritdoc cref="GetRectangleIntersectionFloat(in FRectangle, in FRectangle, out FRectangle)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool GetRectangleIntersection(in FRectangle a, in FRectangle b, out FRectangle result)
	{
		return GetRectangleIntersectionFloat(a, b, out result);
	}
	#endregion

	#region Rectangle enclosure functions
	/// <summary>Gets the smallest rectangle that encloses all of the given <paramref name="points"/>.</summary>
	/// <param name="points">The points to enclose.</param>
	/// <param name="count">The amount of <paramref name="points"/> to enclose.</param>
	/// <param name="clip">The rectangle to use for clipping, or <see langword="null"/> to enclose all of the given <paramref name="points"/>.</param>
	/// <param name="result">The rectangle that encloses all of the given <paramref name="points"/>.</param>
	/// <returns>
	/// <see langword="true"/> if any of the <paramref name="points"/> were enclosed, or <see langword="false"/>
	/// if all of the points were outside of the <paramref name="clip"/> rectangle.
	/// </returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetRectEnclosingPoints</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetRectEnclosingPoints"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetRectEnclosingPoints")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool GetRectangleEnclosingPoints(Rectangle* points, int count, Rectangle* clip, out Rectangle result);

	/// <inheritdoc cref="GetRectangleEnclosingPoints(Rectangle*, int, Rectangle*, out Rectangle)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool GetRectangleEnclosingPoints(Rectangle* points, int count, Rectangle clip, out Rectangle result)
	{
		return GetRectangleEnclosingPoints(points, count, &clip, out result);
	}

	/// <summary>Gets the smallest rectangle that encloses all of the given <paramref name="points"/>.</summary>
	/// <param name="points">The points to enclose.</param>
	/// <param name="clip">The rectangle to use for clipping, or <see langword="null"/> to enclose all of the given <paramref name="points"/>.</param>
	/// <param name="result">The rectangle that encloses all of the given <paramref name="points"/>.</param>
	/// <returns>
	/// <see langword="true"/> if any of the <paramref name="points"/> were enclosed, or <see langword="false"/>
	/// if all of the points were outside of the <paramref name="clip"/> rectangle.
	/// </returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetRectEnclosingPoints</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetRectEnclosingPoints"/>.
	/// </remarks>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool GetRectangleEnclosingPoints(ReadOnlySpan<Rectangle> points, Rectangle* clip, out Rectangle result)
	{
		fixed (Rectangle* pointsPtr = points)
			return GetRectangleEnclosingPoints(pointsPtr, points.Length, clip, out result);
	}

	/// <inheritdoc cref="GetRectangleEnclosingPoints(ReadOnlySpan{Rectangle}, Rectangle*, out Rectangle)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool GetRectangleEnclosingPoints(ReadOnlySpan<Rectangle> points, Rectangle clip, out Rectangle result)
	{
		fixed (Rectangle* pointsPtr = points)
			return GetRectangleEnclosingPoints(pointsPtr, points.Length, &clip, out result);
	}

	/// <summary>Gets the smallest rectangle that encloses all of the given <paramref name="points"/>.</summary>
	/// <param name="points">The points to enclose.</param>
	/// <param name="count">The amount of <paramref name="points"/> to enclose.</param>
	/// <param name="clip">The rectangle to use for clipping, or <see langword="null"/> to enclose all of the given <paramref name="points"/>.</param>
	/// <param name="result">The rectangle that encloses all of the given <paramref name="points"/>.</param>
	/// <returns>
	/// <see langword="true"/> if any of the <paramref name="points"/> were enclosed, or <see langword="false"/>
	/// if all of the points were outside of the <paramref name="clip"/> rectangle.
	/// </returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetRectEnclosingPointsFloat</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetRectEnclosingPointsFloat"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetRectEnclosingPointsFloat")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool GetRectangleEnclosingPointsFloat(FRectangle* points, int count, FRectangle* clip, out FRectangle result);

	/// <inheritdoc cref="GetRectangleEnclosingPointsFloat(FRectangle*, int, FRectangle*, out FRectangle)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool GetRectangleEnclosingPointsFloat(FRectangle* points, int count, FRectangle clip, out FRectangle result)
	{
		return GetRectangleEnclosingPointsFloat(points, count, &clip, out result);
	}

	/// <summary>Gets the smallest rectangle that encloses all of the given <paramref name="points"/>.</summary>
	/// <param name="points">The points to enclose.</param>
	/// <param name="clip">The rectangle to use for clipping, or <see langword="null"/> to enclose all of the given <paramref name="points"/>.</param>
	/// <param name="result">The rectangle that encloses all of the given <paramref name="points"/>.</param>
	/// <returns>
	/// <see langword="true"/> if any of the <paramref name="points"/> were enclosed, or <see langword="false"/>
	/// if all of the points were outside of the <paramref name="clip"/> rectangle.
	/// </returns>
	/// <remarks>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetRectEnclosingPointsFloat</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetRectEnclosingPointsFloat"/>.
	/// </remarks>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool GetRectangleEnclosingPointsFloat(ReadOnlySpan<FRectangle> points, FRectangle* clip, out FRectangle result)
	{
		fixed (FRectangle* pointsPtr = points)
			return GetRectangleEnclosingPointsFloat(pointsPtr, points.Length, clip, out result);
	}

	/// <inheritdoc cref="GetRectangleEnclosingPointsFloat(ReadOnlySpan{FRectangle}, FRectangle*, out FRectangle)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool GetRectangleEnclosingPointsFloat(ReadOnlySpan<FRectangle> points, FRectangle clip, out FRectangle result)
	{
		fixed (FRectangle* pointsPtr = points)
			return GetRectangleEnclosingPointsFloat(pointsPtr, points.Length, &clip, out result);
	}

	/// <inheritdoc cref="GetRectangleEnclosingPointsFloat(FRectangle*, int, FRectangle*, out FRectangle)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool GetRectangleEnclosingPoints(FRectangle* points, int count, FRectangle* clip, out FRectangle result)
	{
		return GetRectangleEnclosingPointsFloat(points, count, clip, out result);
	}

	/// <inheritdoc cref="GetRectangleEnclosingPointsFloat(FRectangle*, int, FRectangle, out FRectangle)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool GetRectangleEnclosingPoints(FRectangle* points, int count, FRectangle clip, out FRectangle result)
	{
		return GetRectangleEnclosingPointsFloat(points, count, clip, out result);
	}

	/// <inheritdoc cref="GetRectangleEnclosingPointsFloat(ReadOnlySpan{FRectangle}, FRectangle*, out FRectangle)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool GetRectangleEnclosingPoints(ReadOnlySpan<FRectangle> points, FRectangle* clip, out FRectangle result)
	{
		return GetRectangleEnclosingPointsFloat(points, clip, out result);
	}

	/// <inheritdoc cref="GetRectangleEnclosingPointsFloat(ReadOnlySpan{FRectangle}, FRectangle, out FRectangle)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool GetRectangleEnclosingPoints(ReadOnlySpan<FRectangle> points, FRectangle clip, out FRectangle result)
	{
		return GetRectangleEnclosingPointsFloat(points, clip, out result);
	}
	#endregion

	#region Rectangle and line intersection functions
	/// <summary>Calculates the intersection of the <paramref name="rectangle"/> and the given points.</summary>
	/// <param name="rectangle">The rectangle to use.</param>
	/// <param name="x1">The starting X coordinate of the line.</param>
	/// <param name="y1">The starting Y coordinate of the line.</param>
	/// <param name="x2">The ending X coordinate of the line.</param>
	/// <param name="y2">The ending Y coordinate of the line.</param>
	/// <returns><see langword="true"/> if there's an intersection, <see langword="false"/> otherwise.</returns>
	/// <remarks>
	/// This function is used to clip a line segment to a rectangle.
	/// A line segment contained entirely within the rectangle or that does not intersect will remain unchanged.
	/// A line segment that crosses the rectangle at either or both ends will be clipped to the boundary of the rectangle and the new coordinates saved
	/// in <paramref name="x1"/>, <paramref name="y1"/>, <paramref name="x2"/> and <paramref name="y2"/> as necessary.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetRectAndLineIntersection</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetRectAndLineIntersection"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetRectAndLineIntersection")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool GetRectangleAndLineIntersection(in Rectangle rectangle, ref int x1, ref int y1, ref int x2, ref int y2);

	/// <summary>Calculates the intersection of the <paramref name="rectangle"/> and the given points.</summary>
	/// <param name="rectangle">The rectangle to use.</param>
	/// <param name="start">The start of the line.</param>
	/// <param name="end">The end of the line.</param>
	/// <returns><see langword="true"/> if there's an intersection, <see langword="false"/> otherwise.</returns>
	/// <remarks>
	/// This function is used to clip a line segment to a rectangle.
	/// A line segment contained entirely within the rectangle or that does not intersect will remain unchanged.
	/// A line segment that crosses the rectangle at either or both ends will be clipped to the boundary of the rectangle and the new coordinates saved
	/// in the <paramref name="start"/> and <paramref name="end"/> points as necessary.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetRectAndLineIntersection</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetRectAndLineIntersection"/>.
	/// </remarks>
	public static bool GetRectangleAndLineIntersection(Rectangle rectangle, ref Point start, ref Point end)
	{
		int x1 = start.X;
		int y1 = start.Y;
		int x2 = end.X;
		int y2 = end.Y;

		if (GetRectangleAndLineIntersection(rectangle, ref x1, ref y1, ref x2, ref y2) is false)
			return false;

		start = new(x1, y1);
		end = new(x2, y2);

		return true;
	}

	/// <summary>Calculates the intersection of the <paramref name="rectangle"/> and the given points.</summary>
	/// <param name="rectangle">The rectangle to use.</param>
	/// <param name="x1">The starting X coordinate of the line.</param>
	/// <param name="y1">The starting Y coordinate of the line.</param>
	/// <param name="x2">The ending X coordinate of the line.</param>
	/// <param name="y2">The ending Y coordinate of the line.</param>
	/// <returns><see langword="true"/> if there's an intersection, <see langword="false"/> otherwise.</returns>
	/// <remarks>
	/// This function is used to clip a line segment to a rectangle.
	/// A line segment contained entirely within the rectangle or that does not intersect will remain unchanged.
	/// A line segment that crosses the rectangle at either or both ends will be clipped to the boundary of the rectangle and the new coordinates saved
	/// in <paramref name="x1"/>, <paramref name="y1"/>, <paramref name="x2"/> and <paramref name="y2"/> as necessary.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetRectAndLineIntersectionFloat</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetRectAndLineIntersectionFloat"/>.
	/// </remarks>
	[LibraryImport(LibName, EntryPoint = "SDL_GetRectAndLineIntersectionFloat")]
	[UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
	[return: MarshalAs(BoolType)]
	public static partial bool GetRectangleAndLineIntersectionFloat(in FRectangle rectangle, ref float x1, ref float y1, ref float x2, ref float y2);

	/// <summary>Calculates the intersection of the <paramref name="rectangle"/> and the given points.</summary>
	/// <param name="rectangle">The rectangle to use.</param>
	/// <param name="start">The start of the line.</param>
	/// <param name="end">The end of the line.</param>
	/// <returns><see langword="true"/> if there's an intersection, <see langword="false"/> otherwise.</returns>
	/// <remarks>
	/// This function is used to clip a line segment to a rectangle.
	/// A line segment contained entirely within the rectangle or that does not intersect will remain unchanged.
	/// A line segment that crosses the rectangle at either or both ends will be clipped to the boundary of the rectangle and the new coordinates saved
	/// in the <paramref name="start"/> and <paramref name="end"/> points as necessary.<br/>
	/// <br/>
	/// This function is available since SDL 3.2.0 as <c>SDL_GetRectAndLineIntersectionFloat</c>, and it is thread-safe.<br/>
	/// <br/>
	/// Wiki: <seealso href="https://wiki.libsdl.org/SDL3/SDL_GetRectAndLineIntersectionFloat"/>.
	/// </remarks>
	public static bool GetRectangleAndLineIntersectionFloat(FRectangle rectangle, ref FPoint start, ref FPoint end)
	{
		float x1 = start.X;
		float y1 = start.Y;
		float x2 = end.X;
		float y2 = end.Y;

		if (GetRectangleAndLineIntersectionFloat(rectangle, ref x1, ref y1, ref x2, ref y2) is false)
			return false;

		start = new(x1, y1);
		end = new(x2, y2);

		return true;
	}

	/// <inheritdoc cref="GetRectangleAndLineIntersectionFloat(in FRectangle, ref float, ref float, ref float, ref float)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool GetRectangleAndLineIntersection(FRectangle rectangle, ref float x1, ref float y1, ref float x2, ref float y2)
	{
		return GetRectangleAndLineIntersection(rectangle, ref x1, ref y1, ref x2, ref y2);
	}

	/// <inheritdoc cref="GetRectangleAndLineIntersectionFloat(FRectangle, ref FPoint, ref FPoint)"/>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool GetRectangleAndLineIntersection(FRectangle rectangle, ref FPoint start, ref FPoint end)
	{
		return GetRectangleAndLineIntersection(rectangle, ref start, ref end);
	}
	#endregion
}
