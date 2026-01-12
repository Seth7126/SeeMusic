using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMono.Security.Interface;
using Il2CppSystem;
using Il2CppSystem.Security.Cryptography.X509Certificates;

namespace Il2CppMono.Net.Security
{
	// Token: 0x02000061 RID: 97
	public static class SystemCertificateValidator : Object
	{
		// Token: 0x060003A8 RID: 936 RVA: 0x00013918 File Offset: 0x00011B18
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool NeedsChain(MonoTlsSettings settings)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(settings);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemCertificateValidator.NativeMethodInfoPtr_NeedsChain_Internal_Static_Boolean_MonoTlsSettings_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x00013970 File Offset: 0x00011B70
		// Note: this type is marked as 'beforefieldinit'.
		static SystemCertificateValidator()
		{
			Il2CppClassPointerStore<SystemCertificateValidator>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Mono.Net.Security", "SystemCertificateValidator");
			SystemCertificateValidator.NativeFieldInfoPtr_is_macosx = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SystemCertificateValidator>.NativeClassPtr, "is_macosx");
			SystemCertificateValidator.NativeFieldInfoPtr_s_flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SystemCertificateValidator>.NativeClassPtr, "s_flags");
			SystemCertificateValidator.NativeMethodInfoPtr_NeedsChain_Internal_Static_Boolean_MonoTlsSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemCertificateValidator>.NativeClassPtr, 100663662);
		}

		// Token: 0x060003AA RID: 938 RVA: 0x0000257C File Offset: 0x0000077C
		public SystemCertificateValidator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060003AB RID: 939 RVA: 0x000139D4 File Offset: 0x00011BD4
		// (set) Token: 0x060003AC RID: 940 RVA: 0x000139F2 File Offset: 0x00011BF2
		public unsafe static bool is_macosx
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(SystemCertificateValidator.NativeFieldInfoPtr_is_macosx, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SystemCertificateValidator.NativeFieldInfoPtr_is_macosx, (void*)(&value));
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060003AD RID: 941 RVA: 0x00013A04 File Offset: 0x00011C04
		// (set) Token: 0x060003AE RID: 942 RVA: 0x00013A22 File Offset: 0x00011C22
		public unsafe static X509KeyUsageFlags s_flags
		{
			get
			{
				X509KeyUsageFlags x509KeyUsageFlags;
				IL2CPP.il2cpp_field_static_get_value(SystemCertificateValidator.NativeFieldInfoPtr_s_flags, (void*)(&x509KeyUsageFlags));
				return x509KeyUsageFlags;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SystemCertificateValidator.NativeFieldInfoPtr_s_flags, (void*)(&value));
			}
		}

		// Token: 0x04000276 RID: 630
		private static readonly IntPtr NativeFieldInfoPtr_is_macosx;

		// Token: 0x04000277 RID: 631
		private static readonly IntPtr NativeFieldInfoPtr_s_flags;

		// Token: 0x04000278 RID: 632
		private static readonly IntPtr NativeMethodInfoPtr_NeedsChain_Internal_Static_Boolean_MonoTlsSettings_0;
	}
}
