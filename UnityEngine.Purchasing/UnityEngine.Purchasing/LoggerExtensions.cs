using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000033 RID: 51
	public static class LoggerExtensions : Object
	{
		// Token: 0x060001AB RID: 427 RVA: 0x0000A0C0 File Offset: 0x000082C0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1159125, RefRangeEnd = 1159131, XrefRangeStart = 1159120, XrefRangeEnd = 1159125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LogIAPWarning(this ILogger logger, string message)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(logger);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LoggerExtensions.NativeMethodInfoPtr_LogIAPWarning_Public_Static_Void_ILogger_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0000A124 File Offset: 0x00008324
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1159136, RefRangeEnd = 1159143, XrefRangeStart = 1159131, XrefRangeEnd = 1159136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LogIAPError(this ILogger logger, string message)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(logger);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LoggerExtensions.NativeMethodInfoPtr_LogIAPError_Public_Static_Void_ILogger_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0000A188 File Offset: 0x00008388
		// Note: this type is marked as 'beforefieldinit'.
		static LoggerExtensions()
		{
			Il2CppClassPointerStore<LoggerExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing", "LoggerExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LoggerExtensions>.NativeClassPtr);
			LoggerExtensions.NativeMethodInfoPtr_LogIAPWarning_Public_Static_Void_ILogger_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LoggerExtensions>.NativeClassPtr, 100663486);
			LoggerExtensions.NativeMethodInfoPtr_LogIAPError_Public_Static_Void_ILogger_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LoggerExtensions>.NativeClassPtr, 100663487);
		}

		// Token: 0x060001AE RID: 430 RVA: 0x000027B0 File Offset: 0x000009B0
		public LoggerExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000128 RID: 296
		private static readonly IntPtr NativeMethodInfoPtr_LogIAPWarning_Public_Static_Void_ILogger_String_0;

		// Token: 0x04000129 RID: 297
		private static readonly IntPtr NativeMethodInfoPtr_LogIAPError_Public_Static_Void_ILogger_String_0;
	}
}
