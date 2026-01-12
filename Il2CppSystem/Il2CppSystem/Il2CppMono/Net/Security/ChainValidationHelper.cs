using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMono.Security.Interface;
using Il2CppSystem;
using Il2CppSystem.Net;
using Il2CppSystem.Net.Security;
using Il2CppSystem.Security.Cryptography.X509Certificates;

namespace Il2CppMono.Net.Security
{
	// Token: 0x0200004F RID: 79
	public class ChainValidationHelper : Object
	{
		// Token: 0x06000235 RID: 565 RVA: 0x0000C550 File Offset: 0x0000A750
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 561428, XrefRangeEnd = 561432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ChainValidationHelper GetInternalValidator(SslStream owner, MobileTlsProvider provider, MonoTlsSettings settings)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(owner);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(settings);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChainValidationHelper.NativeMethodInfoPtr_GetInternalValidator_Internal_Static_ChainValidationHelper_SslStream_MobileTlsProvider_MonoTlsSettings_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ChainValidationHelper>(intPtr3) : null;
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000C5E0 File Offset: 0x0000A7E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 561432, XrefRangeEnd = 561437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ChainValidationHelper Create(MobileTlsProvider provider, ref MonoTlsSettings settings, MonoTlsStream stream)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(settings);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stream);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ChainValidationHelper.NativeMethodInfoPtr_Create_Internal_Static_ChainValidationHelper_MobileTlsProvider_byref_MonoTlsSettings_MonoTlsStream_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			settings = ((intPtr4 == 0) ? null : new MonoTlsSettings(intPtr4));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<ChainValidationHelper>(intPtr5) : null;
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000C690 File Offset: 0x0000A890
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 561504, RefRangeEnd = 561508, XrefRangeStart = 561437, XrefRangeEnd = 561504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ChainValidationHelper(SslStream owner, MobileTlsProvider provider, MonoTlsSettings settings, bool cloneSettings, MonoTlsStream stream)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ChainValidationHelper>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(owner);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(settings);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cloneSettings;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stream);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChainValidationHelper.NativeMethodInfoPtr__ctor_Private_Void_SslStream_MobileTlsProvider_MonoTlsSettings_Boolean_MonoTlsStream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0000C750 File Offset: 0x0000A950
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 561508, XrefRangeEnd = 561523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ServerCertValidationCallback GetValidationCallback(MonoTlsSettings settings)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(settings);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChainValidationHelper.NativeMethodInfoPtr_GetValidationCallback_Private_Static_ServerCertValidationCallback_MonoTlsSettings_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ServerCertValidationCallback>(intPtr3) : null;
			}
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000C7B0 File Offset: 0x0000A9B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 561523, XrefRangeEnd = 561525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static X509Certificate DefaultSelectionCallback(string targetHost, X509CertificateCollection localCertificates, X509Certificate remoteCertificate, Il2CppStringArray acceptableIssuers)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(targetHost);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(localCertificates);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(remoteCertificate);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(acceptableIssuers);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChainValidationHelper.NativeMethodInfoPtr_DefaultSelectionCallback_Private_Static_X509Certificate_String_X509CertificateCollection_X509Certificate_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Certificate>(intPtr3) : null;
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x0600023A RID: 570 RVA: 0x0000C858 File Offset: 0x0000AA58
		public unsafe virtual MonoTlsSettings Settings
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChainValidationHelper.NativeMethodInfoPtr_get_Settings_Public_Virtual_Final_New_get_MonoTlsSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MonoTlsSettings>(intPtr3) : null;
			}
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0000C8B0 File Offset: 0x0000AAB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 561525, XrefRangeEnd = 561526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool SelectClientCertificate(string targetHost, X509CertificateCollection localCertificates, X509Certificate remoteCertificate, Il2CppStringArray acceptableIssuers, out X509Certificate clientCertificate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(targetHost);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(localCertificates);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(remoteCertificate);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(acceptableIssuers);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ChainValidationHelper.NativeMethodInfoPtr_SelectClientCertificate_Public_Virtual_Final_New_Boolean_String_X509CertificateCollection_X509Certificate_Il2CppStringArray_byref_X509Certificate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			clientCertificate = ((intPtr4 == 0) ? null : new X509Certificate(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0000C990 File Offset: 0x0000AB90
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 561528, RefRangeEnd = 561533, XrefRangeStart = 561526, XrefRangeEnd = 561528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValidationResult ValidateCertificate(string host, bool serverMode, X509Certificate leaf, X509Chain chain)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(host);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref serverMode;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(leaf);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(chain);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChainValidationHelper.NativeMethodInfoPtr_ValidateCertificate_Public_ValidationResult_String_Boolean_X509Certificate_X509Chain_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ValidationResult>(intPtr3) : null;
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000CA40 File Offset: 0x0000AC40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 561537, RefRangeEnd = 561538, XrefRangeStart = 561533, XrefRangeEnd = 561537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValidationResult ValidateChain(string host, bool server, X509Certificate leaf, X509Chain chain, X509CertificateCollection certs, SslPolicyErrors errors)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(host);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref server;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(leaf);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(chain);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(certs);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref errors;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChainValidationHelper.NativeMethodInfoPtr_ValidateChain_Private_ValidationResult_String_Boolean_X509Certificate_X509Chain_X509CertificateCollection_SslPolicyErrors_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ValidationResult>(intPtr3) : null;
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000CB1C File Offset: 0x0000AD1C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 561570, RefRangeEnd = 561571, XrefRangeStart = 561538, XrefRangeEnd = 561570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValidationResult ValidateChain(string host, bool server, X509Certificate leaf, ref X509Chain chain, X509CertificateCollection certs, SslPolicyErrors errors)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(host);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref server;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(leaf);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(chain);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(certs);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref errors;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ChainValidationHelper.NativeMethodInfoPtr_ValidateChain_Private_ValidationResult_String_Boolean_X509Certificate_byref_X509Chain_X509CertificateCollection_SslPolicyErrors_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			chain = ((intPtr4 == 0) ? null : new X509Chain(intPtr4));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<ValidationResult>(intPtr5) : null;
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000CC18 File Offset: 0x0000AE18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 561576, RefRangeEnd = 561577, XrefRangeStart = 561571, XrefRangeEnd = 561576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool InvokeCallback(X509Certificate leaf, X509Chain chain, SslPolicyErrors errors)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(leaf);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(chain);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref errors;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChainValidationHelper.NativeMethodInfoPtr_InvokeCallback_Private_Boolean_X509Certificate_X509Chain_SslPolicyErrors_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000CCAC File Offset: 0x0000AEAC
		// Note: this type is marked as 'beforefieldinit'.
		static ChainValidationHelper()
		{
			Il2CppClassPointerStore<ChainValidationHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Mono.Net.Security", "ChainValidationHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ChainValidationHelper>.NativeClassPtr);
			ChainValidationHelper.NativeFieldInfoPtr_owner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChainValidationHelper>.NativeClassPtr, "owner");
			ChainValidationHelper.NativeFieldInfoPtr_settings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChainValidationHelper>.NativeClassPtr, "settings");
			ChainValidationHelper.NativeFieldInfoPtr_provider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChainValidationHelper>.NativeClassPtr, "provider");
			ChainValidationHelper.NativeFieldInfoPtr_certValidationCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChainValidationHelper>.NativeClassPtr, "certValidationCallback");
			ChainValidationHelper.NativeFieldInfoPtr_certSelectionCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChainValidationHelper>.NativeClassPtr, "certSelectionCallback");
			ChainValidationHelper.NativeFieldInfoPtr_tlsStream = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChainValidationHelper>.NativeClassPtr, "tlsStream");
			ChainValidationHelper.NativeFieldInfoPtr_request = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChainValidationHelper>.NativeClassPtr, "request");
			ChainValidationHelper.NativeMethodInfoPtr_GetInternalValidator_Internal_Static_ChainValidationHelper_SslStream_MobileTlsProvider_MonoTlsSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChainValidationHelper>.NativeClassPtr, 100663505);
			ChainValidationHelper.NativeMethodInfoPtr_Create_Internal_Static_ChainValidationHelper_MobileTlsProvider_byref_MonoTlsSettings_MonoTlsStream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChainValidationHelper>.NativeClassPtr, 100663506);
			ChainValidationHelper.NativeMethodInfoPtr__ctor_Private_Void_SslStream_MobileTlsProvider_MonoTlsSettings_Boolean_MonoTlsStream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChainValidationHelper>.NativeClassPtr, 100663507);
			ChainValidationHelper.NativeMethodInfoPtr_GetValidationCallback_Private_Static_ServerCertValidationCallback_MonoTlsSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChainValidationHelper>.NativeClassPtr, 100663508);
			ChainValidationHelper.NativeMethodInfoPtr_DefaultSelectionCallback_Private_Static_X509Certificate_String_X509CertificateCollection_X509Certificate_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChainValidationHelper>.NativeClassPtr, 100663509);
			ChainValidationHelper.NativeMethodInfoPtr_get_Settings_Public_Virtual_Final_New_get_MonoTlsSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChainValidationHelper>.NativeClassPtr, 100663510);
			ChainValidationHelper.NativeMethodInfoPtr_SelectClientCertificate_Public_Virtual_Final_New_Boolean_String_X509CertificateCollection_X509Certificate_Il2CppStringArray_byref_X509Certificate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChainValidationHelper>.NativeClassPtr, 100663511);
			ChainValidationHelper.NativeMethodInfoPtr_ValidateCertificate_Public_ValidationResult_String_Boolean_X509Certificate_X509Chain_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChainValidationHelper>.NativeClassPtr, 100663512);
			ChainValidationHelper.NativeMethodInfoPtr_ValidateChain_Private_ValidationResult_String_Boolean_X509Certificate_X509Chain_X509CertificateCollection_SslPolicyErrors_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChainValidationHelper>.NativeClassPtr, 100663513);
			ChainValidationHelper.NativeMethodInfoPtr_ValidateChain_Private_ValidationResult_String_Boolean_X509Certificate_byref_X509Chain_X509CertificateCollection_SslPolicyErrors_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChainValidationHelper>.NativeClassPtr, 100663514);
			ChainValidationHelper.NativeMethodInfoPtr_InvokeCallback_Private_Boolean_X509Certificate_X509Chain_SslPolicyErrors_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChainValidationHelper>.NativeClassPtr, 100663515);
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0000257C File Offset: 0x0000077C
		public ChainValidationHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000242 RID: 578 RVA: 0x0000CE44 File Offset: 0x0000B044
		// (set) Token: 0x06000243 RID: 579 RVA: 0x0000CE78 File Offset: 0x0000B078
		public unsafe WeakReference<SslStream> owner
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChainValidationHelper.NativeFieldInfoPtr_owner);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeakReference<SslStream>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChainValidationHelper.NativeFieldInfoPtr_owner), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000244 RID: 580 RVA: 0x0000CEA0 File Offset: 0x0000B0A0
		// (set) Token: 0x06000245 RID: 581 RVA: 0x0000CED4 File Offset: 0x0000B0D4
		public unsafe MonoTlsSettings settings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChainValidationHelper.NativeFieldInfoPtr_settings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoTlsSettings>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChainValidationHelper.NativeFieldInfoPtr_settings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000246 RID: 582 RVA: 0x0000CEFC File Offset: 0x0000B0FC
		// (set) Token: 0x06000247 RID: 583 RVA: 0x0000CF30 File Offset: 0x0000B130
		public unsafe MobileTlsProvider provider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChainValidationHelper.NativeFieldInfoPtr_provider);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MobileTlsProvider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChainValidationHelper.NativeFieldInfoPtr_provider), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000248 RID: 584 RVA: 0x0000CF58 File Offset: 0x0000B158
		// (set) Token: 0x06000249 RID: 585 RVA: 0x0000CF8C File Offset: 0x0000B18C
		public unsafe ServerCertValidationCallback certValidationCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChainValidationHelper.NativeFieldInfoPtr_certValidationCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ServerCertValidationCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChainValidationHelper.NativeFieldInfoPtr_certValidationCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600024A RID: 586 RVA: 0x0000CFB4 File Offset: 0x0000B1B4
		// (set) Token: 0x0600024B RID: 587 RVA: 0x0000CFE8 File Offset: 0x0000B1E8
		public unsafe LocalCertSelectionCallback certSelectionCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChainValidationHelper.NativeFieldInfoPtr_certSelectionCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalCertSelectionCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChainValidationHelper.NativeFieldInfoPtr_certSelectionCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600024C RID: 588 RVA: 0x0000D010 File Offset: 0x0000B210
		// (set) Token: 0x0600024D RID: 589 RVA: 0x0000D044 File Offset: 0x0000B244
		public unsafe MonoTlsStream tlsStream
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChainValidationHelper.NativeFieldInfoPtr_tlsStream);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoTlsStream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChainValidationHelper.NativeFieldInfoPtr_tlsStream), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x0600024E RID: 590 RVA: 0x0000D06C File Offset: 0x0000B26C
		// (set) Token: 0x0600024F RID: 591 RVA: 0x0000D0A0 File Offset: 0x0000B2A0
		public unsafe HttpWebRequest request
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChainValidationHelper.NativeFieldInfoPtr_request);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HttpWebRequest>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChainValidationHelper.NativeFieldInfoPtr_request), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000175 RID: 373
		private static readonly IntPtr NativeFieldInfoPtr_owner;

		// Token: 0x04000176 RID: 374
		private static readonly IntPtr NativeFieldInfoPtr_settings;

		// Token: 0x04000177 RID: 375
		private static readonly IntPtr NativeFieldInfoPtr_provider;

		// Token: 0x04000178 RID: 376
		private static readonly IntPtr NativeFieldInfoPtr_certValidationCallback;

		// Token: 0x04000179 RID: 377
		private static readonly IntPtr NativeFieldInfoPtr_certSelectionCallback;

		// Token: 0x0400017A RID: 378
		private static readonly IntPtr NativeFieldInfoPtr_tlsStream;

		// Token: 0x0400017B RID: 379
		private static readonly IntPtr NativeFieldInfoPtr_request;

		// Token: 0x0400017C RID: 380
		private static readonly IntPtr NativeMethodInfoPtr_GetInternalValidator_Internal_Static_ChainValidationHelper_SslStream_MobileTlsProvider_MonoTlsSettings_0;

		// Token: 0x0400017D RID: 381
		private static readonly IntPtr NativeMethodInfoPtr_Create_Internal_Static_ChainValidationHelper_MobileTlsProvider_byref_MonoTlsSettings_MonoTlsStream_0;

		// Token: 0x0400017E RID: 382
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_SslStream_MobileTlsProvider_MonoTlsSettings_Boolean_MonoTlsStream_0;

		// Token: 0x0400017F RID: 383
		private static readonly IntPtr NativeMethodInfoPtr_GetValidationCallback_Private_Static_ServerCertValidationCallback_MonoTlsSettings_0;

		// Token: 0x04000180 RID: 384
		private static readonly IntPtr NativeMethodInfoPtr_DefaultSelectionCallback_Private_Static_X509Certificate_String_X509CertificateCollection_X509Certificate_Il2CppStringArray_0;

		// Token: 0x04000181 RID: 385
		private static readonly IntPtr NativeMethodInfoPtr_get_Settings_Public_Virtual_Final_New_get_MonoTlsSettings_0;

		// Token: 0x04000182 RID: 386
		private static readonly IntPtr NativeMethodInfoPtr_SelectClientCertificate_Public_Virtual_Final_New_Boolean_String_X509CertificateCollection_X509Certificate_Il2CppStringArray_byref_X509Certificate_0;

		// Token: 0x04000183 RID: 387
		private static readonly IntPtr NativeMethodInfoPtr_ValidateCertificate_Public_ValidationResult_String_Boolean_X509Certificate_X509Chain_0;

		// Token: 0x04000184 RID: 388
		private static readonly IntPtr NativeMethodInfoPtr_ValidateChain_Private_ValidationResult_String_Boolean_X509Certificate_X509Chain_X509CertificateCollection_SslPolicyErrors_0;

		// Token: 0x04000185 RID: 389
		private static readonly IntPtr NativeMethodInfoPtr_ValidateChain_Private_ValidationResult_String_Boolean_X509Certificate_byref_X509Chain_X509CertificateCollection_SslPolicyErrors_0;

		// Token: 0x04000186 RID: 390
		private static readonly IntPtr NativeMethodInfoPtr_InvokeCallback_Private_Boolean_X509Certificate_X509Chain_SslPolicyErrors_0;

		// Token: 0x02000050 RID: 80
		[ObfuscatedName("Mono.Net.Security.ChainValidationHelper/<>c__DisplayClass11_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedMoseUnique : Object
		{
			// Token: 0x06000250 RID: 592 RVA: 0x0000D0C8 File Offset: 0x0000B2C8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedMoseUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ChainValidationHelper.ObjectCompilerGeneratedNPrivateSealedMoseUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChainValidationHelper.ObjectCompilerGeneratedNPrivateSealedMoseUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000251 RID: 593 RVA: 0x0000D114 File Offset: 0x0000B314
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 561417, XrefRangeEnd = 561428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetValidationCallback_b__0(Object s, X509Certificate c, X509Chain ch, SslPolicyErrors e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(c);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ch);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref e;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChainValidationHelper.ObjectCompilerGeneratedNPrivateSealedMoseUnique.NativeMethodInfoPtr__GetValidationCallback_b__0_Internal_Boolean_Object_X509Certificate_X509Chain_SslPolicyErrors_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000252 RID: 594 RVA: 0x0000D1C0 File Offset: 0x0000B3C0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedMoseUnique()
			{
				Il2CppClassPointerStore<ChainValidationHelper.ObjectCompilerGeneratedNPrivateSealedMoseUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ChainValidationHelper>.NativeClassPtr, "<>c__DisplayClass11_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ChainValidationHelper.ObjectCompilerGeneratedNPrivateSealedMoseUnique>.NativeClassPtr);
				ChainValidationHelper.ObjectCompilerGeneratedNPrivateSealedMoseUnique.NativeFieldInfoPtr_settings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChainValidationHelper.ObjectCompilerGeneratedNPrivateSealedMoseUnique>.NativeClassPtr, "settings");
				ChainValidationHelper.ObjectCompilerGeneratedNPrivateSealedMoseUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChainValidationHelper.ObjectCompilerGeneratedNPrivateSealedMoseUnique>.NativeClassPtr, 100663516);
				ChainValidationHelper.ObjectCompilerGeneratedNPrivateSealedMoseUnique.NativeMethodInfoPtr__GetValidationCallback_b__0_Internal_Boolean_Object_X509Certificate_X509Chain_SslPolicyErrors_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChainValidationHelper.ObjectCompilerGeneratedNPrivateSealedMoseUnique>.NativeClassPtr, 100663517);
			}

			// Token: 0x06000253 RID: 595 RVA: 0x0000257C File Offset: 0x0000077C
			public ObjectCompilerGeneratedNPrivateSealedMoseUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000093 RID: 147
			// (get) Token: 0x06000254 RID: 596 RVA: 0x0000D228 File Offset: 0x0000B428
			// (set) Token: 0x06000255 RID: 597 RVA: 0x0000D25C File Offset: 0x0000B45C
			public unsafe MonoTlsSettings settings
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChainValidationHelper.ObjectCompilerGeneratedNPrivateSealedMoseUnique.NativeFieldInfoPtr_settings);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MonoTlsSettings>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChainValidationHelper.ObjectCompilerGeneratedNPrivateSealedMoseUnique.NativeFieldInfoPtr_settings), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000187 RID: 391
			private static readonly IntPtr NativeFieldInfoPtr_settings;

			// Token: 0x04000188 RID: 392
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000189 RID: 393
			private static readonly IntPtr NativeMethodInfoPtr__GetValidationCallback_b__0_Internal_Boolean_Object_X509Certificate_X509Chain_SslPolicyErrors_0;
		}
	}
}
