using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Security.Cryptography.X509Certificates;

namespace Il2CppMono.Security.Interface
{
	// Token: 0x02000044 RID: 68
	public sealed class MonoTlsSettings : Object
	{
		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000314 RID: 788 RVA: 0x000105D0 File Offset: 0x0000E7D0
		// (set) Token: 0x06000315 RID: 789 RVA: 0x00010628 File Offset: 0x0000E828
		public unsafe MonoRemoteCertificateValidationCallback RemoteCertificateValidationCallback
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsSettings.NativeMethodInfoPtr_get_RemoteCertificateValidationCallback_Public_get_MonoRemoteCertificateValidationCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoRemoteCertificateValidationCallback>(intPtr3) : null;
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsSettings.NativeMethodInfoPtr_set_RemoteCertificateValidationCallback_Public_set_Void_MonoRemoteCertificateValidationCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000316 RID: 790 RVA: 0x00010684 File Offset: 0x0000E884
		// (set) Token: 0x06000317 RID: 791 RVA: 0x000106DC File Offset: 0x0000E8DC
		public unsafe MonoLocalCertificateSelectionCallback ClientCertificateSelectionCallback
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsSettings.NativeMethodInfoPtr_get_ClientCertificateSelectionCallback_Public_get_MonoLocalCertificateSelectionCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoLocalCertificateSelectionCallback>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsSettings.NativeMethodInfoPtr_set_ClientCertificateSelectionCallback_Public_set_Void_MonoLocalCertificateSelectionCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000318 RID: 792 RVA: 0x00010738 File Offset: 0x0000E938
		// (set) Token: 0x06000319 RID: 793 RVA: 0x00010784 File Offset: 0x0000E984
		public unsafe Nullable<bool> UseServicePointManagerCallback
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsSettings.NativeMethodInfoPtr_get_UseServicePointManagerCallback_Public_get_Nullable_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<bool>(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsSettings.NativeMethodInfoPtr_set_UseServicePointManagerCallback_Public_set_Void_Nullable_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x0600031A RID: 794 RVA: 0x000107E4 File Offset: 0x0000E9E4
		public unsafe bool CallbackNeedsCertificateChain
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsSettings.NativeMethodInfoPtr_get_CallbackNeedsCertificateChain_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x0600031B RID: 795 RVA: 0x00010834 File Offset: 0x0000EA34
		// (set) Token: 0x0600031C RID: 796 RVA: 0x00010880 File Offset: 0x0000EA80
		public unsafe Nullable<DateTime> CertificateValidationTime
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsSettings.NativeMethodInfoPtr_get_CertificateValidationTime_Public_get_Nullable_1_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<DateTime>(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsSettings.NativeMethodInfoPtr_set_CertificateValidationTime_Public_set_Void_Nullable_1_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x0600031D RID: 797 RVA: 0x000108E0 File Offset: 0x0000EAE0
		// (set) Token: 0x0600031E RID: 798 RVA: 0x00010938 File Offset: 0x0000EB38
		public unsafe X509CertificateCollection TrustAnchors
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsSettings.NativeMethodInfoPtr_get_TrustAnchors_Public_get_X509CertificateCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsSettings.NativeMethodInfoPtr_set_TrustAnchors_Public_set_Void_X509CertificateCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x0600031F RID: 799 RVA: 0x00010994 File Offset: 0x0000EB94
		// (set) Token: 0x06000320 RID: 800 RVA: 0x000109EC File Offset: 0x0000EBEC
		public unsafe Object UserSettings
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsSettings.NativeMethodInfoPtr_get_UserSettings_Public_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsSettings.NativeMethodInfoPtr_set_UserSettings_Public_set_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000321 RID: 801 RVA: 0x00010A48 File Offset: 0x0000EC48
		// (set) Token: 0x06000322 RID: 802 RVA: 0x00010AA0 File Offset: 0x0000ECA0
		public unsafe Il2CppStringArray CertificateSearchPaths
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsSettings.NativeMethodInfoPtr_get_CertificateSearchPaths_Internal_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsSettings.NativeMethodInfoPtr_set_CertificateSearchPaths_Internal_set_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000323 RID: 803 RVA: 0x00010AFC File Offset: 0x0000ECFC
		// (set) Token: 0x06000324 RID: 804 RVA: 0x00010B4C File Offset: 0x0000ED4C
		public unsafe bool SendCloseNotify
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsSettings.NativeMethodInfoPtr_get_SendCloseNotify_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsSettings.NativeMethodInfoPtr_set_SendCloseNotify_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000325 RID: 805 RVA: 0x00010BA0 File Offset: 0x0000EDA0
		// (set) Token: 0x06000326 RID: 806 RVA: 0x00010BF8 File Offset: 0x0000EDF8
		public unsafe Il2CppStringArray ClientCertificateIssuers
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsSettings.NativeMethodInfoPtr_get_ClientCertificateIssuers_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsSettings.NativeMethodInfoPtr_set_ClientCertificateIssuers_Public_set_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000327 RID: 807 RVA: 0x00010C54 File Offset: 0x0000EE54
		// (set) Token: 0x06000328 RID: 808 RVA: 0x00010CA4 File Offset: 0x0000EEA4
		public unsafe bool DisallowUnauthenticatedCertificateRequest
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsSettings.NativeMethodInfoPtr_get_DisallowUnauthenticatedCertificateRequest_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsSettings.NativeMethodInfoPtr_set_DisallowUnauthenticatedCertificateRequest_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000329 RID: 809 RVA: 0x00010CF8 File Offset: 0x0000EEF8
		// (set) Token: 0x0600032A RID: 810 RVA: 0x00010D44 File Offset: 0x0000EF44
		public unsafe Nullable<TlsProtocols> EnabledProtocols
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsSettings.NativeMethodInfoPtr_get_EnabledProtocols_Public_get_Nullable_1_TlsProtocols_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<TlsProtocols>(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsSettings.NativeMethodInfoPtr_set_EnabledProtocols_Public_set_Void_Nullable_1_TlsProtocols_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x0600032B RID: 811 RVA: 0x00010DA4 File Offset: 0x0000EFA4
		// (set) Token: 0x0600032C RID: 812 RVA: 0x00010DFC File Offset: 0x0000EFFC
		public unsafe Il2CppStructArray<CipherSuiteCode> EnabledCiphers
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsSettings.NativeMethodInfoPtr_get_EnabledCiphers_Public_get_Il2CppStructArray_1_CipherSuiteCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<CipherSuiteCode>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsSettings.NativeMethodInfoPtr_set_EnabledCiphers_Public_set_Void_Il2CppStructArray_1_CipherSuiteCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600032D RID: 813 RVA: 0x00010E58 File Offset: 0x0000F058
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1106337, XrefRangeEnd = 1106338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoTlsSettings()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsSettings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x0600032E RID: 814 RVA: 0x00010EA4 File Offset: 0x0000F0A4
		public unsafe static MonoTlsSettings DefaultSettings
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1106345, RefRangeEnd = 1106346, XrefRangeStart = 1106338, XrefRangeEnd = 1106345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsSettings.NativeMethodInfoPtr_get_DefaultSettings_Public_Static_get_MonoTlsSettings_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoTlsSettings>(intPtr3) : null;
			}
		}

		// Token: 0x0600032F RID: 815 RVA: 0x00010EEC File Offset: 0x0000F0EC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1106357, RefRangeEnd = 1106359, XrefRangeStart = 1106346, XrefRangeEnd = 1106357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MonoTlsSettings CopyDefaultSettings()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsSettings.NativeMethodInfoPtr_CopyDefaultSettings_Public_Static_MonoTlsSettings_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoTlsSettings>(intPtr3) : null;
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000330 RID: 816 RVA: 0x00010F34 File Offset: 0x0000F134
		public unsafe ICertificateValidator CertificateValidator
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsSettings.NativeMethodInfoPtr_get_CertificateValidator_Public_get_ICertificateValidator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICertificateValidator>(intPtr3) : null;
			}
		}

		// Token: 0x06000331 RID: 817 RVA: 0x00010F8C File Offset: 0x0000F18C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1106364, RefRangeEnd = 1106365, XrefRangeStart = 1106359, XrefRangeEnd = 1106364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoTlsSettings CloneWithValidator(ICertificateValidator validator)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(validator);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsSettings.NativeMethodInfoPtr_CloneWithValidator_Public_MonoTlsSettings_ICertificateValidator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoTlsSettings>(intPtr3) : null;
			}
		}

		// Token: 0x06000332 RID: 818 RVA: 0x00010FFC File Offset: 0x0000F1FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1106369, RefRangeEnd = 1106370, XrefRangeStart = 1106365, XrefRangeEnd = 1106369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoTlsSettings Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsSettings.NativeMethodInfoPtr_Clone_Public_MonoTlsSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoTlsSettings>(intPtr3) : null;
		}

		// Token: 0x06000333 RID: 819 RVA: 0x00011054 File Offset: 0x0000F254
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1106386, RefRangeEnd = 1106389, XrefRangeStart = 1106370, XrefRangeEnd = 1106386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoTlsSettings(MonoTlsSettings other)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsSettings.NativeMethodInfoPtr__ctor_Private_Void_MonoTlsSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000334 RID: 820 RVA: 0x000110B8 File Offset: 0x0000F2B8
		// Note: this type is marked as 'beforefieldinit'.
		static MonoTlsSettings()
		{
			Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("Mono.Security.dll", "Mono.Security.Interface", "MonoTlsSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr);
			MonoTlsSettings.NativeFieldInfoPtr_field_Private_MonoRemoteCertificateValidationCallback_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, "<RemoteCertificateValidationCallback>k__BackingField");
			MonoTlsSettings.NativeFieldInfoPtr_field_Private_MonoLocalCertificateSelectionCallback_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, "<ClientCertificateSelectionCallback>k__BackingField");
			MonoTlsSettings.NativeFieldInfoPtr_field_Private_Nullable_1_DateTime_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, "<CertificateValidationTime>k__BackingField");
			MonoTlsSettings.NativeFieldInfoPtr_field_Private_X509CertificateCollection_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, "<TrustAnchors>k__BackingField");
			MonoTlsSettings.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, "<UserSettings>k__BackingField");
			MonoTlsSettings.NativeFieldInfoPtr_field_Private_Il2CppStringArray_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, "<CertificateSearchPaths>k__BackingField");
			MonoTlsSettings.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, "<SendCloseNotify>k__BackingField");
			MonoTlsSettings.NativeFieldInfoPtr_field_Private_Il2CppStringArray_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, "<ClientCertificateIssuers>k__BackingField");
			MonoTlsSettings.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, "<DisallowUnauthenticatedCertificateRequest>k__BackingField");
			MonoTlsSettings.NativeFieldInfoPtr_field_Private_Nullable_1_TlsProtocols_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, "<EnabledProtocols>k__BackingField");
			MonoTlsSettings.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_CipherSuiteCode_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, "<EnabledCiphers>k__BackingField");
			MonoTlsSettings.NativeFieldInfoPtr_cloned = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, "cloned");
			MonoTlsSettings.NativeFieldInfoPtr_checkCertName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, "checkCertName");
			MonoTlsSettings.NativeFieldInfoPtr_checkCertRevocationStatus = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, "checkCertRevocationStatus");
			MonoTlsSettings.NativeFieldInfoPtr_useServicePointManagerCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, "useServicePointManagerCallback");
			MonoTlsSettings.NativeFieldInfoPtr_skipSystemValidators = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, "skipSystemValidators");
			MonoTlsSettings.NativeFieldInfoPtr_callbackNeedsChain = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, "callbackNeedsChain");
			MonoTlsSettings.NativeFieldInfoPtr_certificateValidator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, "certificateValidator");
			MonoTlsSettings.NativeFieldInfoPtr_defaultSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, "defaultSettings");
			MonoTlsSettings.NativeMethodInfoPtr_get_RemoteCertificateValidationCallback_Public_get_MonoRemoteCertificateValidationCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, 100663643);
			MonoTlsSettings.NativeMethodInfoPtr_set_RemoteCertificateValidationCallback_Public_set_Void_MonoRemoteCertificateValidationCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, 100663644);
			MonoTlsSettings.NativeMethodInfoPtr_get_ClientCertificateSelectionCallback_Public_get_MonoLocalCertificateSelectionCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, 100663645);
			MonoTlsSettings.NativeMethodInfoPtr_set_ClientCertificateSelectionCallback_Public_set_Void_MonoLocalCertificateSelectionCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, 100663646);
			MonoTlsSettings.NativeMethodInfoPtr_get_UseServicePointManagerCallback_Public_get_Nullable_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, 100663647);
			MonoTlsSettings.NativeMethodInfoPtr_set_UseServicePointManagerCallback_Public_set_Void_Nullable_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, 100663648);
			MonoTlsSettings.NativeMethodInfoPtr_get_CallbackNeedsCertificateChain_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, 100663649);
			MonoTlsSettings.NativeMethodInfoPtr_get_CertificateValidationTime_Public_get_Nullable_1_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, 100663650);
			MonoTlsSettings.NativeMethodInfoPtr_set_CertificateValidationTime_Public_set_Void_Nullable_1_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, 100663651);
			MonoTlsSettings.NativeMethodInfoPtr_get_TrustAnchors_Public_get_X509CertificateCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, 100663652);
			MonoTlsSettings.NativeMethodInfoPtr_set_TrustAnchors_Public_set_Void_X509CertificateCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, 100663653);
			MonoTlsSettings.NativeMethodInfoPtr_get_UserSettings_Public_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, 100663654);
			MonoTlsSettings.NativeMethodInfoPtr_set_UserSettings_Public_set_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, 100663655);
			MonoTlsSettings.NativeMethodInfoPtr_get_CertificateSearchPaths_Internal_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, 100663656);
			MonoTlsSettings.NativeMethodInfoPtr_set_CertificateSearchPaths_Internal_set_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, 100663657);
			MonoTlsSettings.NativeMethodInfoPtr_get_SendCloseNotify_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, 100663658);
			MonoTlsSettings.NativeMethodInfoPtr_set_SendCloseNotify_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, 100663659);
			MonoTlsSettings.NativeMethodInfoPtr_get_ClientCertificateIssuers_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, 100663660);
			MonoTlsSettings.NativeMethodInfoPtr_set_ClientCertificateIssuers_Public_set_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, 100663661);
			MonoTlsSettings.NativeMethodInfoPtr_get_DisallowUnauthenticatedCertificateRequest_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, 100663662);
			MonoTlsSettings.NativeMethodInfoPtr_set_DisallowUnauthenticatedCertificateRequest_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, 100663663);
			MonoTlsSettings.NativeMethodInfoPtr_get_EnabledProtocols_Public_get_Nullable_1_TlsProtocols_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, 100663664);
			MonoTlsSettings.NativeMethodInfoPtr_set_EnabledProtocols_Public_set_Void_Nullable_1_TlsProtocols_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, 100663665);
			MonoTlsSettings.NativeMethodInfoPtr_get_EnabledCiphers_Public_get_Il2CppStructArray_1_CipherSuiteCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, 100663666);
			MonoTlsSettings.NativeMethodInfoPtr_set_EnabledCiphers_Public_set_Void_Il2CppStructArray_1_CipherSuiteCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, 100663667);
			MonoTlsSettings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, 100663668);
			MonoTlsSettings.NativeMethodInfoPtr_get_DefaultSettings_Public_Static_get_MonoTlsSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, 100663669);
			MonoTlsSettings.NativeMethodInfoPtr_CopyDefaultSettings_Public_Static_MonoTlsSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, 100663670);
			MonoTlsSettings.NativeMethodInfoPtr_get_CertificateValidator_Public_get_ICertificateValidator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, 100663671);
			MonoTlsSettings.NativeMethodInfoPtr_CloneWithValidator_Public_MonoTlsSettings_ICertificateValidator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, 100663672);
			MonoTlsSettings.NativeMethodInfoPtr_Clone_Public_MonoTlsSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, 100663673);
			MonoTlsSettings.NativeMethodInfoPtr__ctor_Private_Void_MonoTlsSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsSettings>.NativeClassPtr, 100663674);
		}

		// Token: 0x06000335 RID: 821 RVA: 0x00002190 File Offset: 0x00000390
		public MonoTlsSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000336 RID: 822 RVA: 0x000114E4 File Offset: 0x0000F6E4
		// (set) Token: 0x06000337 RID: 823 RVA: 0x00011518 File Offset: 0x0000F718
		public unsafe MonoRemoteCertificateValidationCallback field_Private_MonoRemoteCertificateValidationCallback_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsSettings.NativeFieldInfoPtr_field_Private_MonoRemoteCertificateValidationCallback_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoRemoteCertificateValidationCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsSettings.NativeFieldInfoPtr_field_Private_MonoRemoteCertificateValidationCallback_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000338 RID: 824 RVA: 0x00011540 File Offset: 0x0000F740
		// (set) Token: 0x06000339 RID: 825 RVA: 0x00011574 File Offset: 0x0000F774
		public unsafe MonoLocalCertificateSelectionCallback field_Private_MonoLocalCertificateSelectionCallback_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsSettings.NativeFieldInfoPtr_field_Private_MonoLocalCertificateSelectionCallback_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoLocalCertificateSelectionCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsSettings.NativeFieldInfoPtr_field_Private_MonoLocalCertificateSelectionCallback_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x0600033A RID: 826 RVA: 0x0001159C File Offset: 0x0000F79C
		// (set) Token: 0x0600033B RID: 827 RVA: 0x000115D0 File Offset: 0x0000F7D0
		public unsafe Nullable<DateTime> field_Private_Nullable_1_DateTime_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsSettings.NativeFieldInfoPtr_field_Private_Nullable_1_DateTime_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<DateTime>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsSettings.NativeFieldInfoPtr_field_Private_Nullable_1_DateTime_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x0600033C RID: 828 RVA: 0x000115F8 File Offset: 0x0000F7F8
		// (set) Token: 0x0600033D RID: 829 RVA: 0x0001162C File Offset: 0x0000F82C
		public unsafe X509CertificateCollection field_Private_X509CertificateCollection_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsSettings.NativeFieldInfoPtr_field_Private_X509CertificateCollection_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<X509CertificateCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsSettings.NativeFieldInfoPtr_field_Private_X509CertificateCollection_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x0600033E RID: 830 RVA: 0x00011654 File Offset: 0x0000F854
		// (set) Token: 0x0600033F RID: 831 RVA: 0x00011688 File Offset: 0x0000F888
		public unsafe Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsSettings.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsSettings.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000340 RID: 832 RVA: 0x000116B0 File Offset: 0x0000F8B0
		// (set) Token: 0x06000341 RID: 833 RVA: 0x000116E4 File Offset: 0x0000F8E4
		public unsafe Il2CppStringArray field_Private_Il2CppStringArray_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsSettings.NativeFieldInfoPtr_field_Private_Il2CppStringArray_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsSettings.NativeFieldInfoPtr_field_Private_Il2CppStringArray_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000342 RID: 834 RVA: 0x0001170C File Offset: 0x0000F90C
		// (set) Token: 0x06000343 RID: 835 RVA: 0x00011734 File Offset: 0x0000F934
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsSettings.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsSettings.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000344 RID: 836 RVA: 0x00011758 File Offset: 0x0000F958
		// (set) Token: 0x06000345 RID: 837 RVA: 0x0001178C File Offset: 0x0000F98C
		public unsafe Il2CppStringArray field_Private_Il2CppStringArray_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsSettings.NativeFieldInfoPtr_field_Private_Il2CppStringArray_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsSettings.NativeFieldInfoPtr_field_Private_Il2CppStringArray_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000346 RID: 838 RVA: 0x000117B4 File Offset: 0x0000F9B4
		// (set) Token: 0x06000347 RID: 839 RVA: 0x000117DC File Offset: 0x0000F9DC
		public unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsSettings.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsSettings.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000348 RID: 840 RVA: 0x00011800 File Offset: 0x0000FA00
		// (set) Token: 0x06000349 RID: 841 RVA: 0x00011834 File Offset: 0x0000FA34
		public unsafe Nullable<TlsProtocols> field_Private_Nullable_1_TlsProtocols_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsSettings.NativeFieldInfoPtr_field_Private_Nullable_1_TlsProtocols_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<TlsProtocols>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsSettings.NativeFieldInfoPtr_field_Private_Nullable_1_TlsProtocols_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x0600034A RID: 842 RVA: 0x0001185C File Offset: 0x0000FA5C
		// (set) Token: 0x0600034B RID: 843 RVA: 0x00011890 File Offset: 0x0000FA90
		public unsafe Il2CppStructArray<CipherSuiteCode> field_Private_Il2CppStructArray_1_CipherSuiteCode_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsSettings.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_CipherSuiteCode_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<CipherSuiteCode>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsSettings.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_CipherSuiteCode_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x0600034C RID: 844 RVA: 0x000118B8 File Offset: 0x0000FAB8
		// (set) Token: 0x0600034D RID: 845 RVA: 0x000118E0 File Offset: 0x0000FAE0
		public unsafe bool cloned
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsSettings.NativeFieldInfoPtr_cloned);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsSettings.NativeFieldInfoPtr_cloned)) = value;
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x0600034E RID: 846 RVA: 0x00011904 File Offset: 0x0000FB04
		// (set) Token: 0x0600034F RID: 847 RVA: 0x0001192C File Offset: 0x0000FB2C
		public unsafe bool checkCertName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsSettings.NativeFieldInfoPtr_checkCertName);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsSettings.NativeFieldInfoPtr_checkCertName)) = value;
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000350 RID: 848 RVA: 0x00011950 File Offset: 0x0000FB50
		// (set) Token: 0x06000351 RID: 849 RVA: 0x00011978 File Offset: 0x0000FB78
		public unsafe bool checkCertRevocationStatus
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsSettings.NativeFieldInfoPtr_checkCertRevocationStatus);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsSettings.NativeFieldInfoPtr_checkCertRevocationStatus)) = value;
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000352 RID: 850 RVA: 0x0001199C File Offset: 0x0000FB9C
		// (set) Token: 0x06000353 RID: 851 RVA: 0x000119D0 File Offset: 0x0000FBD0
		public unsafe Nullable<bool> useServicePointManagerCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsSettings.NativeFieldInfoPtr_useServicePointManagerCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsSettings.NativeFieldInfoPtr_useServicePointManagerCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000354 RID: 852 RVA: 0x000119F8 File Offset: 0x0000FBF8
		// (set) Token: 0x06000355 RID: 853 RVA: 0x00011A20 File Offset: 0x0000FC20
		public unsafe bool skipSystemValidators
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsSettings.NativeFieldInfoPtr_skipSystemValidators);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsSettings.NativeFieldInfoPtr_skipSystemValidators)) = value;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000356 RID: 854 RVA: 0x00011A44 File Offset: 0x0000FC44
		// (set) Token: 0x06000357 RID: 855 RVA: 0x00011A6C File Offset: 0x0000FC6C
		public unsafe bool callbackNeedsChain
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsSettings.NativeFieldInfoPtr_callbackNeedsChain);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsSettings.NativeFieldInfoPtr_callbackNeedsChain)) = value;
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000358 RID: 856 RVA: 0x00011A90 File Offset: 0x0000FC90
		// (set) Token: 0x06000359 RID: 857 RVA: 0x00011AC4 File Offset: 0x0000FCC4
		public unsafe ICertificateValidator certificateValidator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsSettings.NativeFieldInfoPtr_certificateValidator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ICertificateValidator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsSettings.NativeFieldInfoPtr_certificateValidator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x0600035A RID: 858 RVA: 0x00011AEC File Offset: 0x0000FCEC
		// (set) Token: 0x0600035B RID: 859 RVA: 0x00011B17 File Offset: 0x0000FD17
		public unsafe static MonoTlsSettings defaultSettings
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MonoTlsSettings.NativeFieldInfoPtr_defaultSettings, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoTlsSettings>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MonoTlsSettings.NativeFieldInfoPtr_defaultSettings, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400033A RID: 826
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MonoRemoteCertificateValidationCallback_0;

		// Token: 0x0400033B RID: 827
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MonoLocalCertificateSelectionCallback_0;

		// Token: 0x0400033C RID: 828
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_DateTime_0;

		// Token: 0x0400033D RID: 829
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_X509CertificateCollection_0;

		// Token: 0x0400033E RID: 830
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x0400033F RID: 831
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStringArray_0;

		// Token: 0x04000340 RID: 832
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04000341 RID: 833
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStringArray_1;

		// Token: 0x04000342 RID: 834
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x04000343 RID: 835
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_TlsProtocols_0;

		// Token: 0x04000344 RID: 836
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_CipherSuiteCode_0;

		// Token: 0x04000345 RID: 837
		private static readonly IntPtr NativeFieldInfoPtr_cloned;

		// Token: 0x04000346 RID: 838
		private static readonly IntPtr NativeFieldInfoPtr_checkCertName;

		// Token: 0x04000347 RID: 839
		private static readonly IntPtr NativeFieldInfoPtr_checkCertRevocationStatus;

		// Token: 0x04000348 RID: 840
		private static readonly IntPtr NativeFieldInfoPtr_useServicePointManagerCallback;

		// Token: 0x04000349 RID: 841
		private static readonly IntPtr NativeFieldInfoPtr_skipSystemValidators;

		// Token: 0x0400034A RID: 842
		private static readonly IntPtr NativeFieldInfoPtr_callbackNeedsChain;

		// Token: 0x0400034B RID: 843
		private static readonly IntPtr NativeFieldInfoPtr_certificateValidator;

		// Token: 0x0400034C RID: 844
		private static readonly IntPtr NativeFieldInfoPtr_defaultSettings;

		// Token: 0x0400034D RID: 845
		private static readonly IntPtr NativeMethodInfoPtr_get_RemoteCertificateValidationCallback_Public_get_MonoRemoteCertificateValidationCallback_0;

		// Token: 0x0400034E RID: 846
		private static readonly IntPtr NativeMethodInfoPtr_set_RemoteCertificateValidationCallback_Public_set_Void_MonoRemoteCertificateValidationCallback_0;

		// Token: 0x0400034F RID: 847
		private static readonly IntPtr NativeMethodInfoPtr_get_ClientCertificateSelectionCallback_Public_get_MonoLocalCertificateSelectionCallback_0;

		// Token: 0x04000350 RID: 848
		private static readonly IntPtr NativeMethodInfoPtr_set_ClientCertificateSelectionCallback_Public_set_Void_MonoLocalCertificateSelectionCallback_0;

		// Token: 0x04000351 RID: 849
		private static readonly IntPtr NativeMethodInfoPtr_get_UseServicePointManagerCallback_Public_get_Nullable_1_Boolean_0;

		// Token: 0x04000352 RID: 850
		private static readonly IntPtr NativeMethodInfoPtr_set_UseServicePointManagerCallback_Public_set_Void_Nullable_1_Boolean_0;

		// Token: 0x04000353 RID: 851
		private static readonly IntPtr NativeMethodInfoPtr_get_CallbackNeedsCertificateChain_Public_get_Boolean_0;

		// Token: 0x04000354 RID: 852
		private static readonly IntPtr NativeMethodInfoPtr_get_CertificateValidationTime_Public_get_Nullable_1_DateTime_0;

		// Token: 0x04000355 RID: 853
		private static readonly IntPtr NativeMethodInfoPtr_set_CertificateValidationTime_Public_set_Void_Nullable_1_DateTime_0;

		// Token: 0x04000356 RID: 854
		private static readonly IntPtr NativeMethodInfoPtr_get_TrustAnchors_Public_get_X509CertificateCollection_0;

		// Token: 0x04000357 RID: 855
		private static readonly IntPtr NativeMethodInfoPtr_set_TrustAnchors_Public_set_Void_X509CertificateCollection_0;

		// Token: 0x04000358 RID: 856
		private static readonly IntPtr NativeMethodInfoPtr_get_UserSettings_Public_get_Object_0;

		// Token: 0x04000359 RID: 857
		private static readonly IntPtr NativeMethodInfoPtr_set_UserSettings_Public_set_Void_Object_0;

		// Token: 0x0400035A RID: 858
		private static readonly IntPtr NativeMethodInfoPtr_get_CertificateSearchPaths_Internal_get_Il2CppStringArray_0;

		// Token: 0x0400035B RID: 859
		private static readonly IntPtr NativeMethodInfoPtr_set_CertificateSearchPaths_Internal_set_Void_Il2CppStringArray_0;

		// Token: 0x0400035C RID: 860
		private static readonly IntPtr NativeMethodInfoPtr_get_SendCloseNotify_Internal_get_Boolean_0;

		// Token: 0x0400035D RID: 861
		private static readonly IntPtr NativeMethodInfoPtr_set_SendCloseNotify_Internal_set_Void_Boolean_0;

		// Token: 0x0400035E RID: 862
		private static readonly IntPtr NativeMethodInfoPtr_get_ClientCertificateIssuers_Public_get_Il2CppStringArray_0;

		// Token: 0x0400035F RID: 863
		private static readonly IntPtr NativeMethodInfoPtr_set_ClientCertificateIssuers_Public_set_Void_Il2CppStringArray_0;

		// Token: 0x04000360 RID: 864
		private static readonly IntPtr NativeMethodInfoPtr_get_DisallowUnauthenticatedCertificateRequest_Public_get_Boolean_0;

		// Token: 0x04000361 RID: 865
		private static readonly IntPtr NativeMethodInfoPtr_set_DisallowUnauthenticatedCertificateRequest_Public_set_Void_Boolean_0;

		// Token: 0x04000362 RID: 866
		private static readonly IntPtr NativeMethodInfoPtr_get_EnabledProtocols_Public_get_Nullable_1_TlsProtocols_0;

		// Token: 0x04000363 RID: 867
		private static readonly IntPtr NativeMethodInfoPtr_set_EnabledProtocols_Public_set_Void_Nullable_1_TlsProtocols_0;

		// Token: 0x04000364 RID: 868
		private static readonly IntPtr NativeMethodInfoPtr_get_EnabledCiphers_Public_get_Il2CppStructArray_1_CipherSuiteCode_0;

		// Token: 0x04000365 RID: 869
		private static readonly IntPtr NativeMethodInfoPtr_set_EnabledCiphers_Public_set_Void_Il2CppStructArray_1_CipherSuiteCode_0;

		// Token: 0x04000366 RID: 870
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000367 RID: 871
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultSettings_Public_Static_get_MonoTlsSettings_0;

		// Token: 0x04000368 RID: 872
		private static readonly IntPtr NativeMethodInfoPtr_CopyDefaultSettings_Public_Static_MonoTlsSettings_0;

		// Token: 0x04000369 RID: 873
		private static readonly IntPtr NativeMethodInfoPtr_get_CertificateValidator_Public_get_ICertificateValidator_0;

		// Token: 0x0400036A RID: 874
		private static readonly IntPtr NativeMethodInfoPtr_CloneWithValidator_Public_MonoTlsSettings_ICertificateValidator_0;

		// Token: 0x0400036B RID: 875
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_MonoTlsSettings_0;

		// Token: 0x0400036C RID: 876
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_MonoTlsSettings_0;
	}
}
