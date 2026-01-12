using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Net.Security;
using Il2CppSystem.Security.Authentication;
using Il2CppSystem.Security.Cryptography.X509Certificates;

namespace Il2CppMono.Net.Security
{
	// Token: 0x0200005C RID: 92
	public sealed class MonoSslClientAuthenticationOptions : MonoSslAuthenticationOptions
	{
		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600034B RID: 843 RVA: 0x00012168 File Offset: 0x00010368
		public unsafe SslClientAuthenticationOptions Options
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoSslClientAuthenticationOptions.NativeMethodInfoPtr_get_Options_Public_get_SslClientAuthenticationOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SslClientAuthenticationOptions>(intPtr3) : null;
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x0600034C RID: 844 RVA: 0x000121C0 File Offset: 0x000103C0
		public unsafe override bool ServerMode
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoSslClientAuthenticationOptions.NativeMethodInfoPtr_get_ServerMode_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600034D RID: 845 RVA: 0x00012210 File Offset: 0x00010410
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 562185, RefRangeEnd = 562187, XrefRangeStart = 562178, XrefRangeEnd = 562185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoSslClientAuthenticationOptions()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoSslClientAuthenticationOptions>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoSslClientAuthenticationOptions.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x0600034E RID: 846 RVA: 0x0001225C File Offset: 0x0001045C
		public unsafe override bool AllowRenegotiation
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoSslClientAuthenticationOptions.NativeMethodInfoPtr_get_AllowRenegotiation_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000F8 RID: 248
		// (set) Token: 0x0600034F RID: 847 RVA: 0x000122AC File Offset: 0x000104AC
		public unsafe override X509RevocationMode CertificateRevocationCheckMode
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562187, XrefRangeEnd = 562189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoSslClientAuthenticationOptions.NativeMethodInfoPtr_set_CertificateRevocationCheckMode_Public_Virtual_set_Void_X509RevocationMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000F9 RID: 249
		// (set) Token: 0x06000350 RID: 848 RVA: 0x00012300 File Offset: 0x00010500
		public unsafe override EncryptionPolicy EncryptionPolicy
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562189, XrefRangeEnd = 562191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoSslClientAuthenticationOptions.NativeMethodInfoPtr_set_EncryptionPolicy_Public_Virtual_set_Void_EncryptionPolicy_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000351 RID: 849 RVA: 0x00012354 File Offset: 0x00010554
		// (set) Token: 0x06000352 RID: 850 RVA: 0x000123A4 File Offset: 0x000105A4
		public unsafe override SslProtocols EnabledSslProtocols
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 43162, RefRangeEnd = 43173, XrefRangeStart = 43162, XrefRangeEnd = 43173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoSslClientAuthenticationOptions.NativeMethodInfoPtr_get_EnabledSslProtocols_Public_Virtual_get_SslProtocols_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoSslClientAuthenticationOptions.NativeMethodInfoPtr_set_EnabledSslProtocols_Public_Virtual_set_Void_SslProtocols_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000353 RID: 851 RVA: 0x000123F8 File Offset: 0x000105F8
		// (set) Token: 0x06000354 RID: 852 RVA: 0x00012444 File Offset: 0x00010644
		public unsafe override string TargetHost
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoSslClientAuthenticationOptions.NativeMethodInfoPtr_get_TargetHost_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562191, XrefRangeEnd = 562193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoSslClientAuthenticationOptions.NativeMethodInfoPtr_set_TargetHost_Public_Virtual_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000355 RID: 853 RVA: 0x000124A0 File Offset: 0x000106A0
		public unsafe override bool ClientCertificateRequired
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562193, XrefRangeEnd = 562199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoSslClientAuthenticationOptions.NativeMethodInfoPtr_get_ClientCertificateRequired_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000356 RID: 854 RVA: 0x000124F0 File Offset: 0x000106F0
		// (set) Token: 0x06000357 RID: 855 RVA: 0x00012548 File Offset: 0x00010748
		public unsafe override X509CertificateCollection ClientCertificates
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoSslClientAuthenticationOptions.NativeMethodInfoPtr_get_ClientCertificates_Public_Virtual_get_X509CertificateCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509CertificateCollection>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562199, XrefRangeEnd = 562201, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoSslClientAuthenticationOptions.NativeMethodInfoPtr_set_ClientCertificates_Public_Virtual_set_Void_X509CertificateCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000358 RID: 856 RVA: 0x000125A4 File Offset: 0x000107A4
		public unsafe override X509Certificate ServerCertificate
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562201, XrefRangeEnd = 562207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoSslClientAuthenticationOptions.NativeMethodInfoPtr_get_ServerCertificate_Public_Virtual_get_X509Certificate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Certificate>(intPtr3) : null;
			}
		}

		// Token: 0x06000359 RID: 857 RVA: 0x000125FC File Offset: 0x000107FC
		// Note: this type is marked as 'beforefieldinit'.
		static MonoSslClientAuthenticationOptions()
		{
			Il2CppClassPointerStore<MonoSslClientAuthenticationOptions>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Mono.Net.Security", "MonoSslClientAuthenticationOptions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoSslClientAuthenticationOptions>.NativeClassPtr);
			MonoSslClientAuthenticationOptions.NativeFieldInfoPtr_field_Private_SslClientAuthenticationOptions_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoSslClientAuthenticationOptions>.NativeClassPtr, "<Options>k__BackingField");
			MonoSslClientAuthenticationOptions.NativeMethodInfoPtr_get_Options_Public_get_SslClientAuthenticationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoSslClientAuthenticationOptions>.NativeClassPtr, 100663626);
			MonoSslClientAuthenticationOptions.NativeMethodInfoPtr_get_ServerMode_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoSslClientAuthenticationOptions>.NativeClassPtr, 100663627);
			MonoSslClientAuthenticationOptions.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoSslClientAuthenticationOptions>.NativeClassPtr, 100663628);
			MonoSslClientAuthenticationOptions.NativeMethodInfoPtr_get_AllowRenegotiation_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoSslClientAuthenticationOptions>.NativeClassPtr, 100663629);
			MonoSslClientAuthenticationOptions.NativeMethodInfoPtr_set_CertificateRevocationCheckMode_Public_Virtual_set_Void_X509RevocationMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoSslClientAuthenticationOptions>.NativeClassPtr, 100663630);
			MonoSslClientAuthenticationOptions.NativeMethodInfoPtr_set_EncryptionPolicy_Public_Virtual_set_Void_EncryptionPolicy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoSslClientAuthenticationOptions>.NativeClassPtr, 100663631);
			MonoSslClientAuthenticationOptions.NativeMethodInfoPtr_get_EnabledSslProtocols_Public_Virtual_get_SslProtocols_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoSslClientAuthenticationOptions>.NativeClassPtr, 100663632);
			MonoSslClientAuthenticationOptions.NativeMethodInfoPtr_set_EnabledSslProtocols_Public_Virtual_set_Void_SslProtocols_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoSslClientAuthenticationOptions>.NativeClassPtr, 100663633);
			MonoSslClientAuthenticationOptions.NativeMethodInfoPtr_get_TargetHost_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoSslClientAuthenticationOptions>.NativeClassPtr, 100663634);
			MonoSslClientAuthenticationOptions.NativeMethodInfoPtr_set_TargetHost_Public_Virtual_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoSslClientAuthenticationOptions>.NativeClassPtr, 100663635);
			MonoSslClientAuthenticationOptions.NativeMethodInfoPtr_get_ClientCertificateRequired_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoSslClientAuthenticationOptions>.NativeClassPtr, 100663636);
			MonoSslClientAuthenticationOptions.NativeMethodInfoPtr_get_ClientCertificates_Public_Virtual_get_X509CertificateCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoSslClientAuthenticationOptions>.NativeClassPtr, 100663637);
			MonoSslClientAuthenticationOptions.NativeMethodInfoPtr_set_ClientCertificates_Public_Virtual_set_Void_X509CertificateCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoSslClientAuthenticationOptions>.NativeClassPtr, 100663638);
			MonoSslClientAuthenticationOptions.NativeMethodInfoPtr_get_ServerCertificate_Public_Virtual_get_X509Certificate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoSslClientAuthenticationOptions>.NativeClassPtr, 100663639);
		}

		// Token: 0x0600035A RID: 858 RVA: 0x00012758 File Offset: 0x00010958
		public MonoSslClientAuthenticationOptions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x0600035B RID: 859 RVA: 0x00012764 File Offset: 0x00010964
		// (set) Token: 0x0600035C RID: 860 RVA: 0x00012798 File Offset: 0x00010998
		public unsafe SslClientAuthenticationOptions field_Private_SslClientAuthenticationOptions_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoSslClientAuthenticationOptions.NativeFieldInfoPtr_field_Private_SslClientAuthenticationOptions_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SslClientAuthenticationOptions>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoSslClientAuthenticationOptions.NativeFieldInfoPtr_field_Private_SslClientAuthenticationOptions_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400023C RID: 572
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_SslClientAuthenticationOptions_0;

		// Token: 0x0400023D RID: 573
		private static readonly IntPtr NativeMethodInfoPtr_get_Options_Public_get_SslClientAuthenticationOptions_0;

		// Token: 0x0400023E RID: 574
		private static readonly IntPtr NativeMethodInfoPtr_get_ServerMode_Public_Virtual_get_Boolean_0;

		// Token: 0x0400023F RID: 575
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000240 RID: 576
		private static readonly IntPtr NativeMethodInfoPtr_get_AllowRenegotiation_Public_Virtual_get_Boolean_0;

		// Token: 0x04000241 RID: 577
		private static readonly IntPtr NativeMethodInfoPtr_set_CertificateRevocationCheckMode_Public_Virtual_set_Void_X509RevocationMode_0;

		// Token: 0x04000242 RID: 578
		private static readonly IntPtr NativeMethodInfoPtr_set_EncryptionPolicy_Public_Virtual_set_Void_EncryptionPolicy_0;

		// Token: 0x04000243 RID: 579
		private static readonly IntPtr NativeMethodInfoPtr_get_EnabledSslProtocols_Public_Virtual_get_SslProtocols_0;

		// Token: 0x04000244 RID: 580
		private static readonly IntPtr NativeMethodInfoPtr_set_EnabledSslProtocols_Public_Virtual_set_Void_SslProtocols_0;

		// Token: 0x04000245 RID: 581
		private static readonly IntPtr NativeMethodInfoPtr_get_TargetHost_Public_Virtual_get_String_0;

		// Token: 0x04000246 RID: 582
		private static readonly IntPtr NativeMethodInfoPtr_set_TargetHost_Public_Virtual_set_Void_String_0;

		// Token: 0x04000247 RID: 583
		private static readonly IntPtr NativeMethodInfoPtr_get_ClientCertificateRequired_Public_Virtual_get_Boolean_0;

		// Token: 0x04000248 RID: 584
		private static readonly IntPtr NativeMethodInfoPtr_get_ClientCertificates_Public_Virtual_get_X509CertificateCollection_0;

		// Token: 0x04000249 RID: 585
		private static readonly IntPtr NativeMethodInfoPtr_set_ClientCertificates_Public_Virtual_set_Void_X509CertificateCollection_0;

		// Token: 0x0400024A RID: 586
		private static readonly IntPtr NativeMethodInfoPtr_get_ServerCertificate_Public_Virtual_get_X509Certificate_0;
	}
}
