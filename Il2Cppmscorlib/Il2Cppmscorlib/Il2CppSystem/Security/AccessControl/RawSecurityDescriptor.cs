using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Security.Principal;

namespace Il2CppSystem.Security.AccessControl
{
	// Token: 0x02000419 RID: 1049
	public sealed class RawSecurityDescriptor : GenericSecurityDescriptor
	{
		// Token: 0x06003337 RID: 13111 RVA: 0x0011FD0C File Offset: 0x0011DF0C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1318619, RefRangeEnd = 1318622, XrefRangeStart = 1318600, XrefRangeEnd = 1318619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RawSecurityDescriptor(Il2CppStructArray<byte> binaryForm, int offset)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RawSecurityDescriptor>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binaryForm);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RawSecurityDescriptor.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000B28 RID: 2856
		// (get) Token: 0x06003338 RID: 13112 RVA: 0x0011FD84 File Offset: 0x0011DF84
		public unsafe override ControlFlags ControlFlags
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RawSecurityDescriptor.NativeMethodInfoPtr_get_ControlFlags_Public_Virtual_get_ControlFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000B29 RID: 2857
		// (get) Token: 0x06003339 RID: 13113 RVA: 0x0011FDD4 File Offset: 0x0011DFD4
		public unsafe RawAcl DiscretionaryAcl
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RawSecurityDescriptor.NativeMethodInfoPtr_get_DiscretionaryAcl_Public_get_RawAcl_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RawAcl>(intPtr3) : null;
			}
		}

		// Token: 0x17000B2A RID: 2858
		// (get) Token: 0x0600333A RID: 13114 RVA: 0x0011FE2C File Offset: 0x0011E02C
		// (set) Token: 0x0600333B RID: 13115 RVA: 0x0011FE84 File Offset: 0x0011E084
		public unsafe override SecurityIdentifier Group
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RawSecurityDescriptor.NativeMethodInfoPtr_get_Group_Public_Virtual_get_SecurityIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SecurityIdentifier>(intPtr3) : null;
			}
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RawSecurityDescriptor.NativeMethodInfoPtr_set_Group_Public_Virtual_set_Void_SecurityIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B2B RID: 2859
		// (get) Token: 0x0600333C RID: 13116 RVA: 0x0011FEE0 File Offset: 0x0011E0E0
		// (set) Token: 0x0600333D RID: 13117 RVA: 0x0011FF38 File Offset: 0x0011E138
		public unsafe override SecurityIdentifier Owner
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RawSecurityDescriptor.NativeMethodInfoPtr_get_Owner_Public_Virtual_get_SecurityIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SecurityIdentifier>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RawSecurityDescriptor.NativeMethodInfoPtr_set_Owner_Public_Virtual_set_Void_SecurityIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B2C RID: 2860
		// (get) Token: 0x0600333E RID: 13118 RVA: 0x0011FF94 File Offset: 0x0011E194
		public unsafe byte ResourceManagerControl
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RawSecurityDescriptor.NativeMethodInfoPtr_get_ResourceManagerControl_Public_get_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000B2D RID: 2861
		// (get) Token: 0x0600333F RID: 13119 RVA: 0x0011FFE4 File Offset: 0x0011E1E4
		public unsafe RawAcl SystemAcl
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RawSecurityDescriptor.NativeMethodInfoPtr_get_SystemAcl_Public_get_RawAcl_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RawAcl>(intPtr3) : null;
			}
		}

		// Token: 0x17000B2E RID: 2862
		// (get) Token: 0x06003340 RID: 13120 RVA: 0x0012003C File Offset: 0x0011E23C
		public unsafe override GenericAcl InternalDacl
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RawSecurityDescriptor.NativeMethodInfoPtr_get_InternalDacl_Internal_Virtual_get_GenericAcl_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GenericAcl>(intPtr3) : null;
			}
		}

		// Token: 0x17000B2F RID: 2863
		// (get) Token: 0x06003341 RID: 13121 RVA: 0x00120094 File Offset: 0x0011E294
		public unsafe override GenericAcl InternalSacl
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RawSecurityDescriptor.NativeMethodInfoPtr_get_InternalSacl_Internal_Virtual_get_GenericAcl_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GenericAcl>(intPtr3) : null;
			}
		}

		// Token: 0x17000B30 RID: 2864
		// (get) Token: 0x06003342 RID: 13122 RVA: 0x001200EC File Offset: 0x0011E2EC
		public unsafe override byte InternalReservedField
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RawSecurityDescriptor.NativeMethodInfoPtr_get_InternalReservedField_Internal_Virtual_get_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003343 RID: 13123 RVA: 0x0012013C File Offset: 0x0011E33C
		[CallerCount(0)]
		public unsafe ushort ReadUShort(Il2CppStructArray<byte> buffer, int offset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RawSecurityDescriptor.NativeMethodInfoPtr_ReadUShort_Private_UInt16_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003344 RID: 13124 RVA: 0x001201B8 File Offset: 0x0011E3B8
		[CallerCount(0)]
		public unsafe int ReadInt(Il2CppStructArray<byte> buffer, int offset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RawSecurityDescriptor.NativeMethodInfoPtr_ReadInt_Private_Int32_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003345 RID: 13125 RVA: 0x00120234 File Offset: 0x0011E434
		// Note: this type is marked as 'beforefieldinit'.
		static RawSecurityDescriptor()
		{
			Il2CppClassPointerStore<RawSecurityDescriptor>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.AccessControl", "RawSecurityDescriptor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RawSecurityDescriptor>.NativeClassPtr);
			RawSecurityDescriptor.NativeFieldInfoPtr_control_flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RawSecurityDescriptor>.NativeClassPtr, "control_flags");
			RawSecurityDescriptor.NativeFieldInfoPtr_owner_sid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RawSecurityDescriptor>.NativeClassPtr, "owner_sid");
			RawSecurityDescriptor.NativeFieldInfoPtr_group_sid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RawSecurityDescriptor>.NativeClassPtr, "group_sid");
			RawSecurityDescriptor.NativeFieldInfoPtr_system_acl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RawSecurityDescriptor>.NativeClassPtr, "system_acl");
			RawSecurityDescriptor.NativeFieldInfoPtr_discretionary_acl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RawSecurityDescriptor>.NativeClassPtr, "discretionary_acl");
			RawSecurityDescriptor.NativeFieldInfoPtr_resourcemgr_control = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RawSecurityDescriptor>.NativeClassPtr, "resourcemgr_control");
			RawSecurityDescriptor.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RawSecurityDescriptor>.NativeClassPtr, 100670527);
			RawSecurityDescriptor.NativeMethodInfoPtr_get_ControlFlags_Public_Virtual_get_ControlFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RawSecurityDescriptor>.NativeClassPtr, 100670528);
			RawSecurityDescriptor.NativeMethodInfoPtr_get_DiscretionaryAcl_Public_get_RawAcl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RawSecurityDescriptor>.NativeClassPtr, 100670529);
			RawSecurityDescriptor.NativeMethodInfoPtr_get_Group_Public_Virtual_get_SecurityIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RawSecurityDescriptor>.NativeClassPtr, 100670530);
			RawSecurityDescriptor.NativeMethodInfoPtr_set_Group_Public_Virtual_set_Void_SecurityIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RawSecurityDescriptor>.NativeClassPtr, 100670531);
			RawSecurityDescriptor.NativeMethodInfoPtr_get_Owner_Public_Virtual_get_SecurityIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RawSecurityDescriptor>.NativeClassPtr, 100670532);
			RawSecurityDescriptor.NativeMethodInfoPtr_set_Owner_Public_Virtual_set_Void_SecurityIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RawSecurityDescriptor>.NativeClassPtr, 100670533);
			RawSecurityDescriptor.NativeMethodInfoPtr_get_ResourceManagerControl_Public_get_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RawSecurityDescriptor>.NativeClassPtr, 100670534);
			RawSecurityDescriptor.NativeMethodInfoPtr_get_SystemAcl_Public_get_RawAcl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RawSecurityDescriptor>.NativeClassPtr, 100670535);
			RawSecurityDescriptor.NativeMethodInfoPtr_get_InternalDacl_Internal_Virtual_get_GenericAcl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RawSecurityDescriptor>.NativeClassPtr, 100670536);
			RawSecurityDescriptor.NativeMethodInfoPtr_get_InternalSacl_Internal_Virtual_get_GenericAcl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RawSecurityDescriptor>.NativeClassPtr, 100670537);
			RawSecurityDescriptor.NativeMethodInfoPtr_get_InternalReservedField_Internal_Virtual_get_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RawSecurityDescriptor>.NativeClassPtr, 100670538);
			RawSecurityDescriptor.NativeMethodInfoPtr_ReadUShort_Private_UInt16_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RawSecurityDescriptor>.NativeClassPtr, 100670539);
			RawSecurityDescriptor.NativeMethodInfoPtr_ReadInt_Private_Int32_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RawSecurityDescriptor>.NativeClassPtr, 100670540);
		}

		// Token: 0x06003346 RID: 13126 RVA: 0x0011AA80 File Offset: 0x00118C80
		public RawSecurityDescriptor(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B22 RID: 2850
		// (get) Token: 0x06003347 RID: 13127 RVA: 0x001203F4 File Offset: 0x0011E5F4
		// (set) Token: 0x06003348 RID: 13128 RVA: 0x0012041C File Offset: 0x0011E61C
		public unsafe ControlFlags control_flags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RawSecurityDescriptor.NativeFieldInfoPtr_control_flags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RawSecurityDescriptor.NativeFieldInfoPtr_control_flags)) = value;
			}
		}

		// Token: 0x17000B23 RID: 2851
		// (get) Token: 0x06003349 RID: 13129 RVA: 0x00120440 File Offset: 0x0011E640
		// (set) Token: 0x0600334A RID: 13130 RVA: 0x00120474 File Offset: 0x0011E674
		public unsafe SecurityIdentifier owner_sid
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RawSecurityDescriptor.NativeFieldInfoPtr_owner_sid);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SecurityIdentifier>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RawSecurityDescriptor.NativeFieldInfoPtr_owner_sid), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B24 RID: 2852
		// (get) Token: 0x0600334B RID: 13131 RVA: 0x0012049C File Offset: 0x0011E69C
		// (set) Token: 0x0600334C RID: 13132 RVA: 0x001204D0 File Offset: 0x0011E6D0
		public unsafe SecurityIdentifier group_sid
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RawSecurityDescriptor.NativeFieldInfoPtr_group_sid);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SecurityIdentifier>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RawSecurityDescriptor.NativeFieldInfoPtr_group_sid), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B25 RID: 2853
		// (get) Token: 0x0600334D RID: 13133 RVA: 0x001204F8 File Offset: 0x0011E6F8
		// (set) Token: 0x0600334E RID: 13134 RVA: 0x0012052C File Offset: 0x0011E72C
		public unsafe RawAcl system_acl
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RawSecurityDescriptor.NativeFieldInfoPtr_system_acl);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RawAcl>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RawSecurityDescriptor.NativeFieldInfoPtr_system_acl), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B26 RID: 2854
		// (get) Token: 0x0600334F RID: 13135 RVA: 0x00120554 File Offset: 0x0011E754
		// (set) Token: 0x06003350 RID: 13136 RVA: 0x00120588 File Offset: 0x0011E788
		public unsafe RawAcl discretionary_acl
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RawSecurityDescriptor.NativeFieldInfoPtr_discretionary_acl);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RawAcl>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RawSecurityDescriptor.NativeFieldInfoPtr_discretionary_acl), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B27 RID: 2855
		// (get) Token: 0x06003351 RID: 13137 RVA: 0x001205B0 File Offset: 0x0011E7B0
		// (set) Token: 0x06003352 RID: 13138 RVA: 0x001205D8 File Offset: 0x0011E7D8
		public unsafe byte resourcemgr_control
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RawSecurityDescriptor.NativeFieldInfoPtr_resourcemgr_control);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RawSecurityDescriptor.NativeFieldInfoPtr_resourcemgr_control)) = value;
			}
		}

		// Token: 0x04002CF5 RID: 11509
		private static readonly IntPtr NativeFieldInfoPtr_control_flags;

		// Token: 0x04002CF6 RID: 11510
		private static readonly IntPtr NativeFieldInfoPtr_owner_sid;

		// Token: 0x04002CF7 RID: 11511
		private static readonly IntPtr NativeFieldInfoPtr_group_sid;

		// Token: 0x04002CF8 RID: 11512
		private static readonly IntPtr NativeFieldInfoPtr_system_acl;

		// Token: 0x04002CF9 RID: 11513
		private static readonly IntPtr NativeFieldInfoPtr_discretionary_acl;

		// Token: 0x04002CFA RID: 11514
		private static readonly IntPtr NativeFieldInfoPtr_resourcemgr_control;

		// Token: 0x04002CFB RID: 11515
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x04002CFC RID: 11516
		private static readonly IntPtr NativeMethodInfoPtr_get_ControlFlags_Public_Virtual_get_ControlFlags_0;

		// Token: 0x04002CFD RID: 11517
		private static readonly IntPtr NativeMethodInfoPtr_get_DiscretionaryAcl_Public_get_RawAcl_0;

		// Token: 0x04002CFE RID: 11518
		private static readonly IntPtr NativeMethodInfoPtr_get_Group_Public_Virtual_get_SecurityIdentifier_0;

		// Token: 0x04002CFF RID: 11519
		private static readonly IntPtr NativeMethodInfoPtr_set_Group_Public_Virtual_set_Void_SecurityIdentifier_0;

		// Token: 0x04002D00 RID: 11520
		private static readonly IntPtr NativeMethodInfoPtr_get_Owner_Public_Virtual_get_SecurityIdentifier_0;

		// Token: 0x04002D01 RID: 11521
		private static readonly IntPtr NativeMethodInfoPtr_set_Owner_Public_Virtual_set_Void_SecurityIdentifier_0;

		// Token: 0x04002D02 RID: 11522
		private static readonly IntPtr NativeMethodInfoPtr_get_ResourceManagerControl_Public_get_Byte_0;

		// Token: 0x04002D03 RID: 11523
		private static readonly IntPtr NativeMethodInfoPtr_get_SystemAcl_Public_get_RawAcl_0;

		// Token: 0x04002D04 RID: 11524
		private static readonly IntPtr NativeMethodInfoPtr_get_InternalDacl_Internal_Virtual_get_GenericAcl_0;

		// Token: 0x04002D05 RID: 11525
		private static readonly IntPtr NativeMethodInfoPtr_get_InternalSacl_Internal_Virtual_get_GenericAcl_0;

		// Token: 0x04002D06 RID: 11526
		private static readonly IntPtr NativeMethodInfoPtr_get_InternalReservedField_Internal_Virtual_get_Byte_0;

		// Token: 0x04002D07 RID: 11527
		private static readonly IntPtr NativeMethodInfoPtr_ReadUShort_Private_UInt16_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x04002D08 RID: 11528
		private static readonly IntPtr NativeMethodInfoPtr_ReadInt_Private_Int32_Il2CppStructArray_1_Byte_Int32_0;
	}
}
