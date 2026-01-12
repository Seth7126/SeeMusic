using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Il2CppMono.Security.Interface
{
	// Token: 0x0200003E RID: 62
	public class MonoTlsConnectionInfo : Object
	{
		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060002EA RID: 746 RVA: 0x0000FA40 File Offset: 0x0000DC40
		// (set) Token: 0x060002EB RID: 747 RVA: 0x0000FA90 File Offset: 0x0000DC90
		public unsafe CipherSuiteCode CipherSuiteCode
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 398939, RefRangeEnd = 398960, XrefRangeStart = 398939, XrefRangeEnd = 398960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsConnectionInfo.NativeMethodInfoPtr_get_CipherSuiteCode_Public_get_CipherSuiteCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 398960, RefRangeEnd = 398961, XrefRangeStart = 398960, XrefRangeEnd = 398961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsConnectionInfo.NativeMethodInfoPtr_set_CipherSuiteCode_Public_set_Void_CipherSuiteCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060002EC RID: 748 RVA: 0x0000FAE4 File Offset: 0x0000DCE4
		// (set) Token: 0x060002ED RID: 749 RVA: 0x0000FB34 File Offset: 0x0000DD34
		public unsafe TlsProtocols ProtocolVersion
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsConnectionInfo.NativeMethodInfoPtr_get_ProtocolVersion_Public_get_TlsProtocols_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 442484, RefRangeEnd = 442492, XrefRangeStart = 442484, XrefRangeEnd = 442492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsConnectionInfo.NativeMethodInfoPtr_set_ProtocolVersion_Public_set_Void_TlsProtocols_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000106 RID: 262
		// (set) Token: 0x060002EE RID: 750 RVA: 0x0000FB88 File Offset: 0x0000DD88
		public unsafe string PeerDomainName
		{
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsConnectionInfo.NativeMethodInfoPtr_set_PeerDomainName_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0000FBE4 File Offset: 0x0000DDE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1106314, XrefRangeEnd = 1106323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MonoTlsConnectionInfo.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x0000FC3C File Offset: 0x0000DE3C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoTlsConnectionInfo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoTlsConnectionInfo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsConnectionInfo.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x0000FC88 File Offset: 0x0000DE88
		// Note: this type is marked as 'beforefieldinit'.
		static MonoTlsConnectionInfo()
		{
			Il2CppClassPointerStore<MonoTlsConnectionInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Mono.Security.dll", "Mono.Security.Interface", "MonoTlsConnectionInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoTlsConnectionInfo>.NativeClassPtr);
			MonoTlsConnectionInfo.NativeFieldInfoPtr_field_Private_CipherSuiteCode_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsConnectionInfo>.NativeClassPtr, "<CipherSuiteCode>k__BackingField");
			MonoTlsConnectionInfo.NativeFieldInfoPtr_field_Private_TlsProtocols_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsConnectionInfo>.NativeClassPtr, "<ProtocolVersion>k__BackingField");
			MonoTlsConnectionInfo.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsConnectionInfo>.NativeClassPtr, "<PeerDomainName>k__BackingField");
			MonoTlsConnectionInfo.NativeMethodInfoPtr_get_CipherSuiteCode_Public_get_CipherSuiteCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsConnectionInfo>.NativeClassPtr, 100663623);
			MonoTlsConnectionInfo.NativeMethodInfoPtr_set_CipherSuiteCode_Public_set_Void_CipherSuiteCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsConnectionInfo>.NativeClassPtr, 100663624);
			MonoTlsConnectionInfo.NativeMethodInfoPtr_get_ProtocolVersion_Public_get_TlsProtocols_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsConnectionInfo>.NativeClassPtr, 100663625);
			MonoTlsConnectionInfo.NativeMethodInfoPtr_set_ProtocolVersion_Public_set_Void_TlsProtocols_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsConnectionInfo>.NativeClassPtr, 100663626);
			MonoTlsConnectionInfo.NativeMethodInfoPtr_set_PeerDomainName_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsConnectionInfo>.NativeClassPtr, 100663627);
			MonoTlsConnectionInfo.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsConnectionInfo>.NativeClassPtr, 100663628);
			MonoTlsConnectionInfo.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsConnectionInfo>.NativeClassPtr, 100663629);
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x00002190 File Offset: 0x00000390
		public MonoTlsConnectionInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x0000FD80 File Offset: 0x0000DF80
		// (set) Token: 0x060002F4 RID: 756 RVA: 0x0000FDA8 File Offset: 0x0000DFA8
		public unsafe CipherSuiteCode field_Private_CipherSuiteCode_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsConnectionInfo.NativeFieldInfoPtr_field_Private_CipherSuiteCode_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsConnectionInfo.NativeFieldInfoPtr_field_Private_CipherSuiteCode_0)) = value;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060002F5 RID: 757 RVA: 0x0000FDCC File Offset: 0x0000DFCC
		// (set) Token: 0x060002F6 RID: 758 RVA: 0x0000FDF4 File Offset: 0x0000DFF4
		public unsafe TlsProtocols field_Private_TlsProtocols_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsConnectionInfo.NativeFieldInfoPtr_field_Private_TlsProtocols_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsConnectionInfo.NativeFieldInfoPtr_field_Private_TlsProtocols_0)) = value;
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x0000FE18 File Offset: 0x0000E018
		// (set) Token: 0x060002F8 RID: 760 RVA: 0x0000FE41 File Offset: 0x0000E041
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsConnectionInfo.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoTlsConnectionInfo.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400031E RID: 798
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_CipherSuiteCode_0;

		// Token: 0x0400031F RID: 799
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_TlsProtocols_0;

		// Token: 0x04000320 RID: 800
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04000321 RID: 801
		private static readonly IntPtr NativeMethodInfoPtr_get_CipherSuiteCode_Public_get_CipherSuiteCode_0;

		// Token: 0x04000322 RID: 802
		private static readonly IntPtr NativeMethodInfoPtr_set_CipherSuiteCode_Public_set_Void_CipherSuiteCode_0;

		// Token: 0x04000323 RID: 803
		private static readonly IntPtr NativeMethodInfoPtr_get_ProtocolVersion_Public_get_TlsProtocols_0;

		// Token: 0x04000324 RID: 804
		private static readonly IntPtr NativeMethodInfoPtr_set_ProtocolVersion_Public_set_Void_TlsProtocols_0;

		// Token: 0x04000325 RID: 805
		private static readonly IntPtr NativeMethodInfoPtr_set_PeerDomainName_Public_set_Void_String_0;

		// Token: 0x04000326 RID: 806
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000327 RID: 807
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
