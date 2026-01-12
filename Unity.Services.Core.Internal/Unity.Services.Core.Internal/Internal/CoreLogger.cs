using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Unity.Services.Core.Internal
{
	// Token: 0x02000011 RID: 17
	public static class CoreLogger : Object
	{
		// Token: 0x06000036 RID: 54 RVA: 0x00002D18 File Offset: 0x00000F18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159450, XrefRangeEnd = 1159462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LogWarning(Object message)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreLogger.NativeMethodInfoPtr_LogWarning_Public_Static_Void_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002D64 File Offset: 0x00000F64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1159474, RefRangeEnd = 1159475, XrefRangeStart = 1159462, XrefRangeEnd = 1159474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LogError(Object message)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreLogger.NativeMethodInfoPtr_LogError_Public_Static_Void_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002DB0 File Offset: 0x00000FB0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1159487, RefRangeEnd = 1159488, XrefRangeStart = 1159475, XrefRangeEnd = 1159487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LogException(Exception exception)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exception);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreLogger.NativeMethodInfoPtr_LogException_Public_Static_Void_Exception_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002DFC File Offset: 0x00000FFC
		// Note: this type is marked as 'beforefieldinit'.
		static CoreLogger()
		{
			Il2CppClassPointerStore<CoreLogger>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Internal.dll", "Unity.Services.Core.Internal", "CoreLogger");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CoreLogger>.NativeClassPtr);
			CoreLogger.NativeMethodInfoPtr_LogWarning_Public_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreLogger>.NativeClassPtr, 100663316);
			CoreLogger.NativeMethodInfoPtr_LogError_Public_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreLogger>.NativeClassPtr, 100663317);
			CoreLogger.NativeMethodInfoPtr_LogException_Public_Static_Void_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreLogger>.NativeClassPtr, 100663318);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002E68 File Offset: 0x00001068
		public CoreLogger(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000016 RID: 22
		private static readonly IntPtr NativeMethodInfoPtr_LogWarning_Public_Static_Void_Object_0;

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeMethodInfoPtr_LogError_Public_Static_Void_Object_0;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeMethodInfoPtr_LogException_Public_Static_Void_Exception_0;
	}
}
