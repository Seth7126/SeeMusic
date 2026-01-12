using System;
using Il2CppInterop.Runtime;

namespace UnityEngine.Diagnostics
{
	// Token: 0x02000C47 RID: 3143
	public static class Utils
	{
		// Token: 0x06003C5C RID: 15452 RVA: 0x000B4E78 File Offset: 0x000B3078
		public static void ForceCrash(ForcedCrashCategory crashCategory)
		{
			Utils.ForceCrashDelegateField(crashCategory);
		}

		// Token: 0x06003C5E RID: 15454 RVA: 0x000B4EC6 File Offset: 0x000B30C6
		public static void NativeAssert(string message)
		{
			Utils.NativeAssertDelegateField(IL2CPP.ManagedStringToIl2Cpp(message));
		}

		// Token: 0x06003C5F RID: 15455 RVA: 0x000B4EDB File Offset: 0x000B30DB
		public static void NativeError(string message)
		{
			Utils.NativeErrorDelegateField(IL2CPP.ManagedStringToIl2Cpp(message));
		}

		// Token: 0x06003C60 RID: 15456 RVA: 0x000B4EF0 File Offset: 0x000B30F0
		public static void NativeWarning(string message)
		{
			Utils.NativeWarningDelegateField(IL2CPP.ManagedStringToIl2Cpp(message));
		}

		// Token: 0x040026A8 RID: 9896
		private static readonly Utils.ForceCrashDelegate ForceCrashDelegateField = IL2CPP.ResolveICall<Utils.ForceCrashDelegate>("UnityEngine.Diagnostics.Utils::ForceCrash");

		// Token: 0x040026A9 RID: 9897
		private static readonly Utils.NativeAssertDelegate NativeAssertDelegateField = IL2CPP.ResolveICall<Utils.NativeAssertDelegate>("UnityEngine.Diagnostics.Utils::NativeAssert");

		// Token: 0x040026AA RID: 9898
		private static readonly Utils.NativeErrorDelegate NativeErrorDelegateField = IL2CPP.ResolveICall<Utils.NativeErrorDelegate>("UnityEngine.Diagnostics.Utils::NativeError");

		// Token: 0x040026AB RID: 9899
		private static readonly Utils.NativeWarningDelegate NativeWarningDelegateField = IL2CPP.ResolveICall<Utils.NativeWarningDelegate>("UnityEngine.Diagnostics.Utils::NativeWarning");

		// Token: 0x02000C48 RID: 3144
		// (Invoke) Token: 0x06003C62 RID: 15458
		private delegate void ForceCrashDelegate(ForcedCrashCategory crashCategory);

		// Token: 0x02000C49 RID: 3145
		// (Invoke) Token: 0x06003C64 RID: 15460
		private delegate void NativeAssertDelegate(IntPtr message);

		// Token: 0x02000C4A RID: 3146
		// (Invoke) Token: 0x06003C66 RID: 15462
		private delegate void NativeErrorDelegate(IntPtr message);

		// Token: 0x02000C4B RID: 3147
		// (Invoke) Token: 0x06003C68 RID: 15464
		private delegate void NativeWarningDelegate(IntPtr message);
	}
}
