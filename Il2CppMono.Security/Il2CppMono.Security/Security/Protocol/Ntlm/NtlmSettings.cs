using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Il2CppMono.Security.Protocol.Ntlm
{
	// Token: 0x02000034 RID: 52
	public static class NtlmSettings : Object
	{
		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000294 RID: 660 RVA: 0x0000E360 File Offset: 0x0000C560
		public unsafe static NtlmAuthLevel DefaultAuthLevel
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1106066, XrefRangeEnd = 1106070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NtlmSettings.NativeMethodInfoPtr_get_DefaultAuthLevel_Public_Static_get_NtlmAuthLevel_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000295 RID: 661 RVA: 0x0000E3A4 File Offset: 0x0000C5A4
		// Note: this type is marked as 'beforefieldinit'.
		static NtlmSettings()
		{
			Il2CppClassPointerStore<NtlmSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("Mono.Security.dll", "Mono.Security.Protocol.Ntlm", "NtlmSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NtlmSettings>.NativeClassPtr);
			NtlmSettings.NativeFieldInfoPtr_defaultAuthLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NtlmSettings>.NativeClassPtr, "defaultAuthLevel");
			NtlmSettings.NativeMethodInfoPtr_get_DefaultAuthLevel_Public_Static_get_NtlmAuthLevel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NtlmSettings>.NativeClassPtr, 100663592);
		}

		// Token: 0x06000296 RID: 662 RVA: 0x00002190 File Offset: 0x00000390
		public NtlmSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000297 RID: 663 RVA: 0x0000E3FC File Offset: 0x0000C5FC
		// (set) Token: 0x06000298 RID: 664 RVA: 0x0000E41A File Offset: 0x0000C61A
		public unsafe static NtlmAuthLevel defaultAuthLevel
		{
			get
			{
				NtlmAuthLevel ntlmAuthLevel;
				IL2CPP.il2cpp_field_static_get_value(NtlmSettings.NativeFieldInfoPtr_defaultAuthLevel, (void*)(&ntlmAuthLevel));
				return ntlmAuthLevel;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NtlmSettings.NativeFieldInfoPtr_defaultAuthLevel, (void*)(&value));
			}
		}

		// Token: 0x040001C3 RID: 451
		private static readonly IntPtr NativeFieldInfoPtr_defaultAuthLevel;

		// Token: 0x040001C4 RID: 452
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultAuthLevel_Public_Static_get_NtlmAuthLevel_0;
	}
}
