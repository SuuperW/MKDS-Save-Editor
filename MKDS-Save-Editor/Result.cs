using System;
using System.Runtime.CompilerServices;

namespace MKDS_Save_Editor
{
	internal class Result<T>
	{
		public readonly T value;
		public readonly Exception? error = null;

		public Result(T thing)
		{
			value = thing;
		}
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
		public Result(Exception error)
		{
			this.error = error;
		}
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
	}

	internal static class Result
	{
		public static Result<bool> Error(string error)
		{
			return new Result<bool>(new Exception(error));
		}
	}
}
