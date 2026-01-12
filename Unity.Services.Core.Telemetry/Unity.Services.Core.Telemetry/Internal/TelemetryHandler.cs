using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Unity.Services.Core.Telemetry.Internal
{
	// Token: 0x0200000E RID: 14
	public class TelemetryHandler : Object
	{
		// Token: 0x0600005F RID: 95 RVA: 0x00003D3C File Offset: 0x00001F3C
		[CallerCount(941)]
		[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string FormatOperatingSystemInfo(string rawOsInfo)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(rawOsInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryHandler.NativeMethodInfoPtr_FormatOperatingSystemInfo_Internal_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00003D90 File Offset: 0x00001F90
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TelemetryHandler()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TelemetryHandler>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryHandler.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00003DDC File Offset: 0x00001FDC
		// Note: this type is marked as 'beforefieldinit'.
		static TelemetryHandler()
		{
			Il2CppClassPointerStore<TelemetryHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Telemetry.dll", "Unity.Services.Core.Telemetry.Internal", "TelemetryHandler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TelemetryHandler>.NativeClassPtr);
			TelemetryHandler.NativeMethodInfoPtr_FormatOperatingSystemInfo_Internal_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryHandler>.NativeClassPtr, 100663338);
			TelemetryHandler.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryHandler>.NativeClassPtr, 100663339);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x000022DB File Offset: 0x000004DB
		public TelemetryHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000038 RID: 56
		private static readonly IntPtr NativeMethodInfoPtr_FormatOperatingSystemInfo_Internal_Static_String_String_0;

		// Token: 0x04000039 RID: 57
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
