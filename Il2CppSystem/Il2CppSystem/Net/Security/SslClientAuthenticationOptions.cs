using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Security.Authentication;
using Il2CppSystem.Security.Cryptography.X509Certificates;

namespace Il2CppSystem.Net.Security
{
	// Token: 0x02000274 RID: 628
	public class SslClientAuthenticationOptions : Object
	{
		// Token: 0x17000BFF RID: 3071
		// (get) Token: 0x060025E5 RID: 9701 RVA: 0x000BCB54 File Offset: 0x000BAD54
		public unsafe bool AllowRenegotiation
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SslClientAuthenticationOptions.NativeMethodInfoPtr_get_AllowRenegotiation_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000C00 RID: 3072
		// (set) Token: 0x060025E6 RID: 9702 RVA: 0x000BCBA4 File Offset: 0x000BADA4
		public unsafe LocalCertificateSelectionCallback LocalCertificateSelectionCallback
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SslClientAuthenticationOptions.NativeMethodInfoPtr_set_LocalCertificateSelectionCallback_Public_set_Void_LocalCertificateSelectionCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000C01 RID: 3073
		// (get) Token: 0x060025E7 RID: 9703 RVA: 0x000BCC00 File Offset: 0x000BAE00
		// (set) Token: 0x060025E8 RID: 9704 RVA: 0x000BCC4C File Offset: 0x000BAE4C
		public unsafe string TargetHost
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SslClientAuthenticationOptions.NativeMethodInfoPtr_get_TargetHost_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SslClientAuthenticationOptions.NativeMethodInfoPtr_set_TargetHost_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000C02 RID: 3074
		// (get) Token: 0x060025E9 RID: 9705 RVA: 0x000BCCA8 File Offset: 0x000BAEA8
		// (set) Token: 0x060025EA RID: 9706 RVA: 0x000BCD00 File Offset: 0x000BAF00
		public unsafe X509CertificateCollection ClientCertificates
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SslClientAuthenticationOptions.NativeMethodInfoPtr_get_ClientCertificates_Public_get_X509CertificateCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509CertificateCollection>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SslClientAuthenticationOptions.NativeMethodInfoPtr_set_ClientCertificates_Public_set_Void_X509CertificateCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000C03 RID: 3075
		// (set) Token: 0x060025EB RID: 9707 RVA: 0x000BCD5C File Offset: 0x000BAF5C
		public unsafe X509RevocationMode CertificateRevocationCheckMode
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 605750, RefRangeEnd = 605751, XrefRangeStart = 605750, XrefRangeEnd = 605750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SslClientAuthenticationOptions.NativeMethodInfoPtr_set_CertificateRevocationCheckMode_Public_set_Void_X509RevocationMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000C04 RID: 3076
		// (set) Token: 0x060025EC RID: 9708 RVA: 0x000BCDB0 File Offset: 0x000BAFB0
		public unsafe EncryptionPolicy EncryptionPolicy
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 605751, RefRangeEnd = 605752, XrefRangeStart = 605751, XrefRangeEnd = 605751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SslClientAuthenticationOptions.NativeMethodInfoPtr_set_EncryptionPolicy_Public_set_Void_EncryptionPolicy_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000C05 RID: 3077
		// (get) Token: 0x060025ED RID: 9709 RVA: 0x000BCE04 File Offset: 0x000BB004
		// (set) Token: 0x060025EE RID: 9710 RVA: 0x000BCE54 File Offset: 0x000BB054
		public unsafe SslProtocols EnabledSslProtocols
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SslClientAuthenticationOptions.NativeMethodInfoPtr_get_EnabledSslProtocols_Public_get_SslProtocols_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SslClientAuthenticationOptions.NativeMethodInfoPtr_set_EnabledSslProtocols_Public_set_Void_SslProtocols_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060025EF RID: 9711 RVA: 0x000BCEA8 File Offset: 0x000BB0A8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 605753, RefRangeEnd = 605755, XrefRangeStart = 605752, XrefRangeEnd = 605753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SslClientAuthenticationOptions()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SslClientAuthenticationOptions>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SslClientAuthenticationOptions.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025F0 RID: 9712 RVA: 0x000BCEF4 File Offset: 0x000BB0F4
		// Note: this type is marked as 'beforefieldinit'.
		static SslClientAuthenticationOptions()
		{
			Il2CppClassPointerStore<SslClientAuthenticationOptions>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Security", "SslClientAuthenticationOptions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SslClientAuthenticationOptions>.NativeClassPtr);
			SslClientAuthenticationOptions.NativeFieldInfoPtr__encryptionPolicy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SslClientAuthenticationOptions>.NativeClassPtr, "_encryptionPolicy");
			SslClientAuthenticationOptions.NativeFieldInfoPtr__checkCertificateRevocation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SslClientAuthenticationOptions>.NativeClassPtr, "_checkCertificateRevocation");
			SslClientAuthenticationOptions.NativeFieldInfoPtr__enabledSslProtocols = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SslClientAuthenticationOptions>.NativeClassPtr, "_enabledSslProtocols");
			SslClientAuthenticationOptions.NativeFieldInfoPtr__allowRenegotiation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SslClientAuthenticationOptions>.NativeClassPtr, "_allowRenegotiation");
			SslClientAuthenticationOptions.NativeFieldInfoPtr_field_Private_LocalCertificateSelectionCallback_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SslClientAuthenticationOptions>.NativeClassPtr, "<LocalCertificateSelectionCallback>k__BackingField");
			SslClientAuthenticationOptions.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SslClientAuthenticationOptions>.NativeClassPtr, "<TargetHost>k__BackingField");
			SslClientAuthenticationOptions.NativeFieldInfoPtr_field_Private_X509CertificateCollection_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SslClientAuthenticationOptions>.NativeClassPtr, "<ClientCertificates>k__BackingField");
			SslClientAuthenticationOptions.NativeMethodInfoPtr_get_AllowRenegotiation_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SslClientAuthenticationOptions>.NativeClassPtr, 100667781);
			SslClientAuthenticationOptions.NativeMethodInfoPtr_set_LocalCertificateSelectionCallback_Public_set_Void_LocalCertificateSelectionCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SslClientAuthenticationOptions>.NativeClassPtr, 100667782);
			SslClientAuthenticationOptions.NativeMethodInfoPtr_get_TargetHost_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SslClientAuthenticationOptions>.NativeClassPtr, 100667783);
			SslClientAuthenticationOptions.NativeMethodInfoPtr_set_TargetHost_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SslClientAuthenticationOptions>.NativeClassPtr, 100667784);
			SslClientAuthenticationOptions.NativeMethodInfoPtr_get_ClientCertificates_Public_get_X509CertificateCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SslClientAuthenticationOptions>.NativeClassPtr, 100667785);
			SslClientAuthenticationOptions.NativeMethodInfoPtr_set_ClientCertificates_Public_set_Void_X509CertificateCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SslClientAuthenticationOptions>.NativeClassPtr, 100667786);
			SslClientAuthenticationOptions.NativeMethodInfoPtr_set_CertificateRevocationCheckMode_Public_set_Void_X509RevocationMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SslClientAuthenticationOptions>.NativeClassPtr, 100667787);
			SslClientAuthenticationOptions.NativeMethodInfoPtr_set_EncryptionPolicy_Public_set_Void_EncryptionPolicy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SslClientAuthenticationOptions>.NativeClassPtr, 100667788);
			SslClientAuthenticationOptions.NativeMethodInfoPtr_get_EnabledSslProtocols_Public_get_SslProtocols_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SslClientAuthenticationOptions>.NativeClassPtr, 100667789);
			SslClientAuthenticationOptions.NativeMethodInfoPtr_set_EnabledSslProtocols_Public_set_Void_SslProtocols_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SslClientAuthenticationOptions>.NativeClassPtr, 100667790);
			SslClientAuthenticationOptions.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SslClientAuthenticationOptions>.NativeClassPtr, 100667791);
		}

		// Token: 0x060025F1 RID: 9713 RVA: 0x0000257C File Offset: 0x0000077C
		public SslClientAuthenticationOptions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000BF8 RID: 3064
		// (get) Token: 0x060025F2 RID: 9714 RVA: 0x000BD08C File Offset: 0x000BB28C
		// (set) Token: 0x060025F3 RID: 9715 RVA: 0x000BD0B4 File Offset: 0x000BB2B4
		public unsafe EncryptionPolicy _encryptionPolicy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SslClientAuthenticationOptions.NativeFieldInfoPtr__encryptionPolicy);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SslClientAuthenticationOptions.NativeFieldInfoPtr__encryptionPolicy)) = value;
			}
		}

		// Token: 0x17000BF9 RID: 3065
		// (get) Token: 0x060025F4 RID: 9716 RVA: 0x000BD0D8 File Offset: 0x000BB2D8
		// (set) Token: 0x060025F5 RID: 9717 RVA: 0x000BD100 File Offset: 0x000BB300
		public unsafe X509RevocationMode _checkCertificateRevocation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SslClientAuthenticationOptions.NativeFieldInfoPtr__checkCertificateRevocation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SslClientAuthenticationOptions.NativeFieldInfoPtr__checkCertificateRevocation)) = value;
			}
		}

		// Token: 0x17000BFA RID: 3066
		// (get) Token: 0x060025F6 RID: 9718 RVA: 0x000BD124 File Offset: 0x000BB324
		// (set) Token: 0x060025F7 RID: 9719 RVA: 0x000BD14C File Offset: 0x000BB34C
		public unsafe SslProtocols _enabledSslProtocols
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SslClientAuthenticationOptions.NativeFieldInfoPtr__enabledSslProtocols);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SslClientAuthenticationOptions.NativeFieldInfoPtr__enabledSslProtocols)) = value;
			}
		}

		// Token: 0x17000BFB RID: 3067
		// (get) Token: 0x060025F8 RID: 9720 RVA: 0x000BD170 File Offset: 0x000BB370
		// (set) Token: 0x060025F9 RID: 9721 RVA: 0x000BD198 File Offset: 0x000BB398
		public unsafe bool _allowRenegotiation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SslClientAuthenticationOptions.NativeFieldInfoPtr__allowRenegotiation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SslClientAuthenticationOptions.NativeFieldInfoPtr__allowRenegotiation)) = value;
			}
		}

		// Token: 0x17000BFC RID: 3068
		// (get) Token: 0x060025FA RID: 9722 RVA: 0x000BD1BC File Offset: 0x000BB3BC
		// (set) Token: 0x060025FB RID: 9723 RVA: 0x000BD1F0 File Offset: 0x000BB3F0
		public unsafe LocalCertificateSelectionCallback field_Private_LocalCertificateSelectionCallback_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SslClientAuthenticationOptions.NativeFieldInfoPtr_field_Private_LocalCertificateSelectionCallback_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalCertificateSelectionCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SslClientAuthenticationOptions.NativeFieldInfoPtr_field_Private_LocalCertificateSelectionCallback_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BFD RID: 3069
		// (get) Token: 0x060025FC RID: 9724 RVA: 0x000BD218 File Offset: 0x000BB418
		// (set) Token: 0x060025FD RID: 9725 RVA: 0x000BD241 File Offset: 0x000BB441
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SslClientAuthenticationOptions.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SslClientAuthenticationOptions.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000BFE RID: 3070
		// (get) Token: 0x060025FE RID: 9726 RVA: 0x000BD268 File Offset: 0x000BB468
		// (set) Token: 0x060025FF RID: 9727 RVA: 0x000BD29C File Offset: 0x000BB49C
		public unsafe X509CertificateCollection field_Private_X509CertificateCollection_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SslClientAuthenticationOptions.NativeFieldInfoPtr_field_Private_X509CertificateCollection_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<X509CertificateCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SslClientAuthenticationOptions.NativeFieldInfoPtr_field_Private_X509CertificateCollection_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001E3F RID: 7743
		private static readonly IntPtr NativeFieldInfoPtr__encryptionPolicy;

		// Token: 0x04001E40 RID: 7744
		private static readonly IntPtr NativeFieldInfoPtr__checkCertificateRevocation;

		// Token: 0x04001E41 RID: 7745
		private static readonly IntPtr NativeFieldInfoPtr__enabledSslProtocols;

		// Token: 0x04001E42 RID: 7746
		private static readonly IntPtr NativeFieldInfoPtr__allowRenegotiation;

		// Token: 0x04001E43 RID: 7747
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_LocalCertificateSelectionCallback_0;

		// Token: 0x04001E44 RID: 7748
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04001E45 RID: 7749
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_X509CertificateCollection_0;

		// Token: 0x04001E46 RID: 7750
		private static readonly IntPtr NativeMethodInfoPtr_get_AllowRenegotiation_Public_get_Boolean_0;

		// Token: 0x04001E47 RID: 7751
		private static readonly IntPtr NativeMethodInfoPtr_set_LocalCertificateSelectionCallback_Public_set_Void_LocalCertificateSelectionCallback_0;

		// Token: 0x04001E48 RID: 7752
		private static readonly IntPtr NativeMethodInfoPtr_get_TargetHost_Public_get_String_0;

		// Token: 0x04001E49 RID: 7753
		private static readonly IntPtr NativeMethodInfoPtr_set_TargetHost_Public_set_Void_String_0;

		// Token: 0x04001E4A RID: 7754
		private static readonly IntPtr NativeMethodInfoPtr_get_ClientCertificates_Public_get_X509CertificateCollection_0;

		// Token: 0x04001E4B RID: 7755
		private static readonly IntPtr NativeMethodInfoPtr_set_ClientCertificates_Public_set_Void_X509CertificateCollection_0;

		// Token: 0x04001E4C RID: 7756
		private static readonly IntPtr NativeMethodInfoPtr_set_CertificateRevocationCheckMode_Public_set_Void_X509RevocationMode_0;

		// Token: 0x04001E4D RID: 7757
		private static readonly IntPtr NativeMethodInfoPtr_set_EncryptionPolicy_Public_set_Void_EncryptionPolicy_0;

		// Token: 0x04001E4E RID: 7758
		private static readonly IntPtr NativeMethodInfoPtr_get_EnabledSslProtocols_Public_get_SslProtocols_0;

		// Token: 0x04001E4F RID: 7759
		private static readonly IntPtr NativeMethodInfoPtr_set_EnabledSslProtocols_Public_set_Void_SslProtocols_0;

		// Token: 0x04001E50 RID: 7760
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
