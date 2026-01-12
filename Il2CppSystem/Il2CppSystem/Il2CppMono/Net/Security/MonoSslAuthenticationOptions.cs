using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Net.Security;
using Il2CppSystem.Security.Authentication;
using Il2CppSystem.Security.Cryptography.X509Certificates;

namespace Il2CppMono.Net.Security
{
	// Token: 0x0200005B RID: 91
	public class MonoSslAuthenticationOptions : Object
	{
		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000339 RID: 825 RVA: 0x00011A94 File Offset: 0x0000FC94
		public unsafe virtual bool ServerMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoSslAuthenticationOptions.NativeMethodInfoPtr_get_ServerMode_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x0600033A RID: 826 RVA: 0x00011AF0 File Offset: 0x0000FCF0
		public unsafe virtual bool AllowRenegotiation
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoSslAuthenticationOptions.NativeMethodInfoPtr_get_AllowRenegotiation_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x0600033B RID: 827 RVA: 0x00011B4C File Offset: 0x0000FD4C
		// (set) Token: 0x0600033C RID: 828 RVA: 0x00011BA8 File Offset: 0x0000FDA8
		public unsafe virtual SslProtocols EnabledSslProtocols
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoSslAuthenticationOptions.NativeMethodInfoPtr_get_EnabledSslProtocols_Public_Abstract_Virtual_New_get_SslProtocols_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoSslAuthenticationOptions.NativeMethodInfoPtr_set_EnabledSslProtocols_Public_Abstract_Virtual_New_set_Void_SslProtocols_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000ED RID: 237
		// (set) Token: 0x0600033D RID: 829 RVA: 0x00011C08 File Offset: 0x0000FE08
		public unsafe virtual EncryptionPolicy EncryptionPolicy
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoSslAuthenticationOptions.NativeMethodInfoPtr_set_EncryptionPolicy_Public_Abstract_Virtual_New_set_Void_EncryptionPolicy_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000EE RID: 238
		// (set) Token: 0x0600033E RID: 830 RVA: 0x00011C68 File Offset: 0x0000FE68
		public unsafe virtual X509RevocationMode CertificateRevocationCheckMode
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoSslAuthenticationOptions.NativeMethodInfoPtr_set_CertificateRevocationCheckMode_Public_Abstract_Virtual_New_set_Void_X509RevocationMode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x0600033F RID: 831 RVA: 0x00011CC8 File Offset: 0x0000FEC8
		// (set) Token: 0x06000340 RID: 832 RVA: 0x00011D20 File Offset: 0x0000FF20
		public unsafe virtual string TargetHost
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoSslAuthenticationOptions.NativeMethodInfoPtr_get_TargetHost_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoSslAuthenticationOptions.NativeMethodInfoPtr_set_TargetHost_Public_Abstract_Virtual_New_set_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000341 RID: 833 RVA: 0x00011D84 File Offset: 0x0000FF84
		public unsafe virtual X509Certificate ServerCertificate
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoSslAuthenticationOptions.NativeMethodInfoPtr_get_ServerCertificate_Public_Abstract_Virtual_New_get_X509Certificate_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509Certificate>(intPtr3) : null;
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000342 RID: 834 RVA: 0x00011DE8 File Offset: 0x0000FFE8
		// (set) Token: 0x06000343 RID: 835 RVA: 0x00011E4C File Offset: 0x0001004C
		public unsafe virtual X509CertificateCollection ClientCertificates
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoSslAuthenticationOptions.NativeMethodInfoPtr_get_ClientCertificates_Public_Abstract_Virtual_New_get_X509CertificateCollection_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<X509CertificateCollection>(intPtr3) : null;
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoSslAuthenticationOptions.NativeMethodInfoPtr_set_ClientCertificates_Public_Abstract_Virtual_New_set_Void_X509CertificateCollection_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000344 RID: 836 RVA: 0x00011EB0 File Offset: 0x000100B0
		public unsafe virtual bool ClientCertificateRequired
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoSslAuthenticationOptions.NativeMethodInfoPtr_get_ClientCertificateRequired_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000345 RID: 837 RVA: 0x00011F0C File Offset: 0x0001010C
		public unsafe ServerCertSelectionCallback ServerCertSelectionDelegate
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoSslAuthenticationOptions.NativeMethodInfoPtr_get_ServerCertSelectionDelegate_Internal_get_ServerCertSelectionCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ServerCertSelectionCallback>(intPtr3) : null;
			}
		}

		// Token: 0x06000346 RID: 838 RVA: 0x00011F64 File Offset: 0x00010164
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoSslAuthenticationOptions()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoSslAuthenticationOptions>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoSslAuthenticationOptions.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000347 RID: 839 RVA: 0x00011FB0 File Offset: 0x000101B0
		// Note: this type is marked as 'beforefieldinit'.
		static MonoSslAuthenticationOptions()
		{
			Il2CppClassPointerStore<MonoSslAuthenticationOptions>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Mono.Net.Security", "MonoSslAuthenticationOptions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoSslAuthenticationOptions>.NativeClassPtr);
			MonoSslAuthenticationOptions.NativeFieldInfoPtr_field_Private_ServerCertSelectionCallback_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoSslAuthenticationOptions>.NativeClassPtr, "<ServerCertSelectionDelegate>k__BackingField");
			MonoSslAuthenticationOptions.NativeMethodInfoPtr_get_ServerMode_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoSslAuthenticationOptions>.NativeClassPtr, 100663612);
			MonoSslAuthenticationOptions.NativeMethodInfoPtr_get_AllowRenegotiation_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoSslAuthenticationOptions>.NativeClassPtr, 100663613);
			MonoSslAuthenticationOptions.NativeMethodInfoPtr_get_EnabledSslProtocols_Public_Abstract_Virtual_New_get_SslProtocols_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoSslAuthenticationOptions>.NativeClassPtr, 100663614);
			MonoSslAuthenticationOptions.NativeMethodInfoPtr_set_EnabledSslProtocols_Public_Abstract_Virtual_New_set_Void_SslProtocols_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoSslAuthenticationOptions>.NativeClassPtr, 100663615);
			MonoSslAuthenticationOptions.NativeMethodInfoPtr_set_EncryptionPolicy_Public_Abstract_Virtual_New_set_Void_EncryptionPolicy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoSslAuthenticationOptions>.NativeClassPtr, 100663616);
			MonoSslAuthenticationOptions.NativeMethodInfoPtr_set_CertificateRevocationCheckMode_Public_Abstract_Virtual_New_set_Void_X509RevocationMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoSslAuthenticationOptions>.NativeClassPtr, 100663617);
			MonoSslAuthenticationOptions.NativeMethodInfoPtr_get_TargetHost_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoSslAuthenticationOptions>.NativeClassPtr, 100663618);
			MonoSslAuthenticationOptions.NativeMethodInfoPtr_set_TargetHost_Public_Abstract_Virtual_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoSslAuthenticationOptions>.NativeClassPtr, 100663619);
			MonoSslAuthenticationOptions.NativeMethodInfoPtr_get_ServerCertificate_Public_Abstract_Virtual_New_get_X509Certificate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoSslAuthenticationOptions>.NativeClassPtr, 100663620);
			MonoSslAuthenticationOptions.NativeMethodInfoPtr_get_ClientCertificates_Public_Abstract_Virtual_New_get_X509CertificateCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoSslAuthenticationOptions>.NativeClassPtr, 100663621);
			MonoSslAuthenticationOptions.NativeMethodInfoPtr_set_ClientCertificates_Public_Abstract_Virtual_New_set_Void_X509CertificateCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoSslAuthenticationOptions>.NativeClassPtr, 100663622);
			MonoSslAuthenticationOptions.NativeMethodInfoPtr_get_ClientCertificateRequired_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoSslAuthenticationOptions>.NativeClassPtr, 100663623);
			MonoSslAuthenticationOptions.NativeMethodInfoPtr_get_ServerCertSelectionDelegate_Internal_get_ServerCertSelectionCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoSslAuthenticationOptions>.NativeClassPtr, 100663624);
			MonoSslAuthenticationOptions.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoSslAuthenticationOptions>.NativeClassPtr, 100663625);
		}

		// Token: 0x06000348 RID: 840 RVA: 0x0000257C File Offset: 0x0000077C
		public MonoSslAuthenticationOptions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000349 RID: 841 RVA: 0x0001210C File Offset: 0x0001030C
		// (set) Token: 0x0600034A RID: 842 RVA: 0x00012140 File Offset: 0x00010340
		public unsafe ServerCertSelectionCallback field_Private_ServerCertSelectionCallback_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoSslAuthenticationOptions.NativeFieldInfoPtr_field_Private_ServerCertSelectionCallback_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ServerCertSelectionCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoSslAuthenticationOptions.NativeFieldInfoPtr_field_Private_ServerCertSelectionCallback_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400022D RID: 557
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ServerCertSelectionCallback_0;

		// Token: 0x0400022E RID: 558
		private static readonly IntPtr NativeMethodInfoPtr_get_ServerMode_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x0400022F RID: 559
		private static readonly IntPtr NativeMethodInfoPtr_get_AllowRenegotiation_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04000230 RID: 560
		private static readonly IntPtr NativeMethodInfoPtr_get_EnabledSslProtocols_Public_Abstract_Virtual_New_get_SslProtocols_0;

		// Token: 0x04000231 RID: 561
		private static readonly IntPtr NativeMethodInfoPtr_set_EnabledSslProtocols_Public_Abstract_Virtual_New_set_Void_SslProtocols_0;

		// Token: 0x04000232 RID: 562
		private static readonly IntPtr NativeMethodInfoPtr_set_EncryptionPolicy_Public_Abstract_Virtual_New_set_Void_EncryptionPolicy_0;

		// Token: 0x04000233 RID: 563
		private static readonly IntPtr NativeMethodInfoPtr_set_CertificateRevocationCheckMode_Public_Abstract_Virtual_New_set_Void_X509RevocationMode_0;

		// Token: 0x04000234 RID: 564
		private static readonly IntPtr NativeMethodInfoPtr_get_TargetHost_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x04000235 RID: 565
		private static readonly IntPtr NativeMethodInfoPtr_set_TargetHost_Public_Abstract_Virtual_New_set_Void_String_0;

		// Token: 0x04000236 RID: 566
		private static readonly IntPtr NativeMethodInfoPtr_get_ServerCertificate_Public_Abstract_Virtual_New_get_X509Certificate_0;

		// Token: 0x04000237 RID: 567
		private static readonly IntPtr NativeMethodInfoPtr_get_ClientCertificates_Public_Abstract_Virtual_New_get_X509CertificateCollection_0;

		// Token: 0x04000238 RID: 568
		private static readonly IntPtr NativeMethodInfoPtr_set_ClientCertificates_Public_Abstract_Virtual_New_set_Void_X509CertificateCollection_0;

		// Token: 0x04000239 RID: 569
		private static readonly IntPtr NativeMethodInfoPtr_get_ClientCertificateRequired_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x0400023A RID: 570
		private static readonly IntPtr NativeMethodInfoPtr_get_ServerCertSelectionDelegate_Internal_get_ServerCertSelectionCallback_0;

		// Token: 0x0400023B RID: 571
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
