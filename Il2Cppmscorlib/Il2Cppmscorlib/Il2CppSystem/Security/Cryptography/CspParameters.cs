using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x020003A2 RID: 930
	public sealed class CspParameters : Object
	{
		// Token: 0x17000973 RID: 2419
		// (get) Token: 0x06002D20 RID: 11552 RVA: 0x00100A60 File Offset: 0x000FEC60
		// (set) Token: 0x06002D21 RID: 11553 RVA: 0x00100AB0 File Offset: 0x000FECB0
		public unsafe CspProviderFlags Flags
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CspParameters.NativeMethodInfoPtr_get_Flags_Public_get_CspProviderFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1312213, RefRangeEnd = 1312219, XrefRangeStart = 1312213, XrefRangeEnd = 1312213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CspParameters.NativeMethodInfoPtr_set_Flags_Public_set_Void_CspProviderFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002D22 RID: 11554 RVA: 0x00100B04 File Offset: 0x000FED04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1312222, RefRangeEnd = 1312223, XrefRangeStart = 1312219, XrefRangeEnd = 1312222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CspParameters()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CspParameters>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CspParameters.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D23 RID: 11555 RVA: 0x00100B50 File Offset: 0x000FED50
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1312226, RefRangeEnd = 1312228, XrefRangeStart = 1312223, XrefRangeEnd = 1312226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CspParameters(int dwTypeIn)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CspParameters>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dwTypeIn;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CspParameters.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002D24 RID: 11556 RVA: 0x00100BB0 File Offset: 0x000FEDB0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1312231, RefRangeEnd = 1312234, XrefRangeStart = 1312228, XrefRangeEnd = 1312231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CspParameters(int dwTypeIn, string strProviderNameIn, string strContainerNameIn)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CspParameters>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dwTypeIn;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(strProviderNameIn);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(strContainerNameIn);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CspParameters.NativeMethodInfoPtr__ctor_Public_Void_Int32_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D25 RID: 11557 RVA: 0x00100C40 File Offset: 0x000FEE40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1312234, XrefRangeEnd = 1312237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CspParameters(int providerType, string providerName, string keyContainerName, CspProviderFlags flags)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CspParameters>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref providerType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(providerName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(keyContainerName);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CspParameters.NativeMethodInfoPtr__ctor_Internal_Void_Int32_String_String_CspProviderFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D26 RID: 11558 RVA: 0x00100CE0 File Offset: 0x000FEEE0
		// Note: this type is marked as 'beforefieldinit'.
		static CspParameters()
		{
			Il2CppClassPointerStore<CspParameters>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "CspParameters");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CspParameters>.NativeClassPtr);
			CspParameters.NativeFieldInfoPtr_ProviderType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CspParameters>.NativeClassPtr, "ProviderType");
			CspParameters.NativeFieldInfoPtr_ProviderName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CspParameters>.NativeClassPtr, "ProviderName");
			CspParameters.NativeFieldInfoPtr_KeyContainerName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CspParameters>.NativeClassPtr, "KeyContainerName");
			CspParameters.NativeFieldInfoPtr_KeyNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CspParameters>.NativeClassPtr, "KeyNumber");
			CspParameters.NativeFieldInfoPtr_m_flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CspParameters>.NativeClassPtr, "m_flags");
			CspParameters.NativeMethodInfoPtr_get_Flags_Public_get_CspProviderFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CspParameters>.NativeClassPtr, 100669723);
			CspParameters.NativeMethodInfoPtr_set_Flags_Public_set_Void_CspProviderFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CspParameters>.NativeClassPtr, 100669724);
			CspParameters.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CspParameters>.NativeClassPtr, 100669725);
			CspParameters.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CspParameters>.NativeClassPtr, 100669726);
			CspParameters.NativeMethodInfoPtr__ctor_Public_Void_Int32_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CspParameters>.NativeClassPtr, 100669727);
			CspParameters.NativeMethodInfoPtr__ctor_Internal_Void_Int32_String_String_CspProviderFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CspParameters>.NativeClassPtr, 100669728);
		}

		// Token: 0x06002D27 RID: 11559 RVA: 0x0000215C File Offset: 0x0000035C
		public CspParameters(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700096E RID: 2414
		// (get) Token: 0x06002D28 RID: 11560 RVA: 0x00100DEC File Offset: 0x000FEFEC
		// (set) Token: 0x06002D29 RID: 11561 RVA: 0x00100E14 File Offset: 0x000FF014
		public unsafe int ProviderType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CspParameters.NativeFieldInfoPtr_ProviderType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CspParameters.NativeFieldInfoPtr_ProviderType)) = value;
			}
		}

		// Token: 0x1700096F RID: 2415
		// (get) Token: 0x06002D2A RID: 11562 RVA: 0x00100E38 File Offset: 0x000FF038
		// (set) Token: 0x06002D2B RID: 11563 RVA: 0x00100E61 File Offset: 0x000FF061
		public unsafe string ProviderName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CspParameters.NativeFieldInfoPtr_ProviderName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CspParameters.NativeFieldInfoPtr_ProviderName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000970 RID: 2416
		// (get) Token: 0x06002D2C RID: 11564 RVA: 0x00100E88 File Offset: 0x000FF088
		// (set) Token: 0x06002D2D RID: 11565 RVA: 0x00100EB1 File Offset: 0x000FF0B1
		public unsafe string KeyContainerName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CspParameters.NativeFieldInfoPtr_KeyContainerName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CspParameters.NativeFieldInfoPtr_KeyContainerName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000971 RID: 2417
		// (get) Token: 0x06002D2E RID: 11566 RVA: 0x00100ED8 File Offset: 0x000FF0D8
		// (set) Token: 0x06002D2F RID: 11567 RVA: 0x00100F00 File Offset: 0x000FF100
		public unsafe int KeyNumber
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CspParameters.NativeFieldInfoPtr_KeyNumber);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CspParameters.NativeFieldInfoPtr_KeyNumber)) = value;
			}
		}

		// Token: 0x17000972 RID: 2418
		// (get) Token: 0x06002D30 RID: 11568 RVA: 0x00100F24 File Offset: 0x000FF124
		// (set) Token: 0x06002D31 RID: 11569 RVA: 0x00100F4C File Offset: 0x000FF14C
		public unsafe int m_flags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CspParameters.NativeFieldInfoPtr_m_flags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CspParameters.NativeFieldInfoPtr_m_flags)) = value;
			}
		}

		// Token: 0x040027F4 RID: 10228
		private static readonly IntPtr NativeFieldInfoPtr_ProviderType;

		// Token: 0x040027F5 RID: 10229
		private static readonly IntPtr NativeFieldInfoPtr_ProviderName;

		// Token: 0x040027F6 RID: 10230
		private static readonly IntPtr NativeFieldInfoPtr_KeyContainerName;

		// Token: 0x040027F7 RID: 10231
		private static readonly IntPtr NativeFieldInfoPtr_KeyNumber;

		// Token: 0x040027F8 RID: 10232
		private static readonly IntPtr NativeFieldInfoPtr_m_flags;

		// Token: 0x040027F9 RID: 10233
		private static readonly IntPtr NativeMethodInfoPtr_get_Flags_Public_get_CspProviderFlags_0;

		// Token: 0x040027FA RID: 10234
		private static readonly IntPtr NativeMethodInfoPtr_set_Flags_Public_set_Void_CspProviderFlags_0;

		// Token: 0x040027FB RID: 10235
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040027FC RID: 10236
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x040027FD RID: 10237
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_String_String_0;

		// Token: 0x040027FE RID: 10238
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_String_String_CspProviderFlags_0;
	}
}
