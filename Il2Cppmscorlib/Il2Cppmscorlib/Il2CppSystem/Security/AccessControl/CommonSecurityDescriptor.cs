using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Security.Principal;

namespace Il2CppSystem.Security.AccessControl
{
	// Token: 0x02000407 RID: 1031
	public sealed class CommonSecurityDescriptor : GenericSecurityDescriptor
	{
		// Token: 0x0600323F RID: 12863 RVA: 0x00119FE0 File Offset: 0x001181E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317741, XrefRangeEnd = 1317748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CommonSecurityDescriptor(bool isContainer, bool isDS, Il2CppStructArray<byte> binaryForm, int offset)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CommonSecurityDescriptor>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isContainer;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isDS;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(binaryForm);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonSecurityDescriptor.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003240 RID: 12864 RVA: 0x0011A07C File Offset: 0x0011827C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317748, XrefRangeEnd = 1317779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CommonSecurityDescriptor(bool isContainer, bool isDS, ControlFlags flags, SecurityIdentifier owner, SecurityIdentifier group, SystemAcl systemAcl, DiscretionaryAcl discretionaryAcl)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CommonSecurityDescriptor>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isContainer;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isDS;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(owner);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(group);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(systemAcl);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discretionaryAcl);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonSecurityDescriptor.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_ControlFlags_SecurityIdentifier_SecurityIdentifier_SystemAcl_DiscretionaryAcl_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003241 RID: 12865 RVA: 0x0011A160 File Offset: 0x00118360
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1317824, RefRangeEnd = 1317827, XrefRangeStart = 1317779, XrefRangeEnd = 1317824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(bool isContainer, bool isDS, RawSecurityDescriptor rawSecurityDescriptor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isContainer;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isDS;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rawSecurityDescriptor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonSecurityDescriptor.NativeMethodInfoPtr_Init_Private_Void_Boolean_Boolean_RawSecurityDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003242 RID: 12866 RVA: 0x0011A1E0 File Offset: 0x001183E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317827, XrefRangeEnd = 1317857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(bool isContainer, bool isDS, ControlFlags flags, SecurityIdentifier owner, SecurityIdentifier group, SystemAcl systemAcl, DiscretionaryAcl discretionaryAcl)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isContainer;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isDS;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(owner);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(group);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(systemAcl);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(discretionaryAcl);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonSecurityDescriptor.NativeMethodInfoPtr_Init_Private_Void_Boolean_Boolean_ControlFlags_SecurityIdentifier_SecurityIdentifier_SystemAcl_DiscretionaryAcl_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000AD7 RID: 2775
		// (get) Token: 0x06003243 RID: 12867 RVA: 0x0011A2BC File Offset: 0x001184BC
		public unsafe override ControlFlags ControlFlags
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonSecurityDescriptor.NativeMethodInfoPtr_get_ControlFlags_Public_Virtual_get_ControlFlags_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000AD8 RID: 2776
		// (get) Token: 0x06003244 RID: 12868 RVA: 0x0011A30C File Offset: 0x0011850C
		// (set) Token: 0x06003245 RID: 12869 RVA: 0x0011A364 File Offset: 0x00118564
		public unsafe DiscretionaryAcl DiscretionaryAcl
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonSecurityDescriptor.NativeMethodInfoPtr_get_DiscretionaryAcl_Public_get_DiscretionaryAcl_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DiscretionaryAcl>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317857, XrefRangeEnd = 1317885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonSecurityDescriptor.NativeMethodInfoPtr_set_DiscretionaryAcl_Public_set_Void_DiscretionaryAcl_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000AD9 RID: 2777
		// (get) Token: 0x06003246 RID: 12870 RVA: 0x0011A3C0 File Offset: 0x001185C0
		public unsafe override GenericAcl InternalDacl
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonSecurityDescriptor.NativeMethodInfoPtr_get_InternalDacl_Internal_Virtual_get_GenericAcl_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GenericAcl>(intPtr3) : null;
			}
		}

		// Token: 0x17000ADA RID: 2778
		// (get) Token: 0x06003247 RID: 12871 RVA: 0x0011A418 File Offset: 0x00118618
		// (set) Token: 0x06003248 RID: 12872 RVA: 0x0011A470 File Offset: 0x00118670
		public unsafe override SecurityIdentifier Group
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonSecurityDescriptor.NativeMethodInfoPtr_get_Group_Public_Virtual_get_SecurityIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonSecurityDescriptor.NativeMethodInfoPtr_set_Group_Public_Virtual_set_Void_SecurityIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000ADB RID: 2779
		// (get) Token: 0x06003249 RID: 12873 RVA: 0x0011A4CC File Offset: 0x001186CC
		public unsafe bool IsContainer
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonSecurityDescriptor.NativeMethodInfoPtr_get_IsContainer_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000ADC RID: 2780
		// (get) Token: 0x0600324A RID: 12874 RVA: 0x0011A51C File Offset: 0x0011871C
		public unsafe bool IsDS
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52573, RefRangeEnd = 52581, XrefRangeStart = 52573, XrefRangeEnd = 52581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonSecurityDescriptor.NativeMethodInfoPtr_get_IsDS_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000ADD RID: 2781
		// (get) Token: 0x0600324B RID: 12875 RVA: 0x0011A56C File Offset: 0x0011876C
		// (set) Token: 0x0600324C RID: 12876 RVA: 0x0011A5C4 File Offset: 0x001187C4
		public unsafe override SecurityIdentifier Owner
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonSecurityDescriptor.NativeMethodInfoPtr_get_Owner_Public_Virtual_get_SecurityIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonSecurityDescriptor.NativeMethodInfoPtr_set_Owner_Public_Virtual_set_Void_SecurityIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000ADE RID: 2782
		// (get) Token: 0x0600324D RID: 12877 RVA: 0x0011A620 File Offset: 0x00118820
		// (set) Token: 0x0600324E RID: 12878 RVA: 0x0011A678 File Offset: 0x00118878
		public unsafe SystemAcl SystemAcl
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonSecurityDescriptor.NativeMethodInfoPtr_get_SystemAcl_Public_get_SystemAcl_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SystemAcl>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317885, XrefRangeEnd = 1317887, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonSecurityDescriptor.NativeMethodInfoPtr_set_SystemAcl_Public_set_Void_SystemAcl_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000ADF RID: 2783
		// (get) Token: 0x0600324F RID: 12879 RVA: 0x0011A6D4 File Offset: 0x001188D4
		public unsafe override GenericAcl InternalSacl
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonSecurityDescriptor.NativeMethodInfoPtr_get_InternalSacl_Internal_Virtual_get_GenericAcl_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GenericAcl>(intPtr3) : null;
			}
		}

		// Token: 0x06003250 RID: 12880 RVA: 0x0011A72C File Offset: 0x0011892C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1317887, XrefRangeEnd = 1317909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PurgeAccessControl(SecurityIdentifier sid)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sid);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonSecurityDescriptor.NativeMethodInfoPtr_PurgeAccessControl_Public_Void_SecurityIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003251 RID: 12881 RVA: 0x0011A788 File Offset: 0x00118988
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 1317909, RefRangeEnd = 1317922, XrefRangeStart = 1317909, XrefRangeEnd = 1317909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckAclConsistency(CommonAcl acl)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(acl);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonSecurityDescriptor.NativeMethodInfoPtr_CheckAclConsistency_Private_Void_CommonAcl_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000AE0 RID: 2784
		// (get) Token: 0x06003252 RID: 12882 RVA: 0x0011A7E4 File Offset: 0x001189E4
		public unsafe override bool DaclIsUnmodifiedAefa
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CommonSecurityDescriptor.NativeMethodInfoPtr_get_DaclIsUnmodifiedAefa_Internal_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003253 RID: 12883 RVA: 0x0011A834 File Offset: 0x00118A34
		// Note: this type is marked as 'beforefieldinit'.
		static CommonSecurityDescriptor()
		{
			Il2CppClassPointerStore<CommonSecurityDescriptor>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.AccessControl", "CommonSecurityDescriptor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CommonSecurityDescriptor>.NativeClassPtr);
			CommonSecurityDescriptor.NativeFieldInfoPtr_is_container = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommonSecurityDescriptor>.NativeClassPtr, "is_container");
			CommonSecurityDescriptor.NativeFieldInfoPtr_is_ds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommonSecurityDescriptor>.NativeClassPtr, "is_ds");
			CommonSecurityDescriptor.NativeFieldInfoPtr_flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommonSecurityDescriptor>.NativeClassPtr, "flags");
			CommonSecurityDescriptor.NativeFieldInfoPtr_owner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommonSecurityDescriptor>.NativeClassPtr, "owner");
			CommonSecurityDescriptor.NativeFieldInfoPtr_group = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommonSecurityDescriptor>.NativeClassPtr, "group");
			CommonSecurityDescriptor.NativeFieldInfoPtr_system_acl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommonSecurityDescriptor>.NativeClassPtr, "system_acl");
			CommonSecurityDescriptor.NativeFieldInfoPtr_discretionary_acl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CommonSecurityDescriptor>.NativeClassPtr, "discretionary_acl");
			CommonSecurityDescriptor.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonSecurityDescriptor>.NativeClassPtr, 100670363);
			CommonSecurityDescriptor.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_ControlFlags_SecurityIdentifier_SecurityIdentifier_SystemAcl_DiscretionaryAcl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonSecurityDescriptor>.NativeClassPtr, 100670364);
			CommonSecurityDescriptor.NativeMethodInfoPtr_Init_Private_Void_Boolean_Boolean_RawSecurityDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonSecurityDescriptor>.NativeClassPtr, 100670365);
			CommonSecurityDescriptor.NativeMethodInfoPtr_Init_Private_Void_Boolean_Boolean_ControlFlags_SecurityIdentifier_SecurityIdentifier_SystemAcl_DiscretionaryAcl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonSecurityDescriptor>.NativeClassPtr, 100670366);
			CommonSecurityDescriptor.NativeMethodInfoPtr_get_ControlFlags_Public_Virtual_get_ControlFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonSecurityDescriptor>.NativeClassPtr, 100670367);
			CommonSecurityDescriptor.NativeMethodInfoPtr_get_DiscretionaryAcl_Public_get_DiscretionaryAcl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonSecurityDescriptor>.NativeClassPtr, 100670368);
			CommonSecurityDescriptor.NativeMethodInfoPtr_set_DiscretionaryAcl_Public_set_Void_DiscretionaryAcl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonSecurityDescriptor>.NativeClassPtr, 100670369);
			CommonSecurityDescriptor.NativeMethodInfoPtr_get_InternalDacl_Internal_Virtual_get_GenericAcl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonSecurityDescriptor>.NativeClassPtr, 100670370);
			CommonSecurityDescriptor.NativeMethodInfoPtr_get_Group_Public_Virtual_get_SecurityIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonSecurityDescriptor>.NativeClassPtr, 100670371);
			CommonSecurityDescriptor.NativeMethodInfoPtr_set_Group_Public_Virtual_set_Void_SecurityIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonSecurityDescriptor>.NativeClassPtr, 100670372);
			CommonSecurityDescriptor.NativeMethodInfoPtr_get_IsContainer_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonSecurityDescriptor>.NativeClassPtr, 100670373);
			CommonSecurityDescriptor.NativeMethodInfoPtr_get_IsDS_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonSecurityDescriptor>.NativeClassPtr, 100670374);
			CommonSecurityDescriptor.NativeMethodInfoPtr_get_Owner_Public_Virtual_get_SecurityIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonSecurityDescriptor>.NativeClassPtr, 100670375);
			CommonSecurityDescriptor.NativeMethodInfoPtr_set_Owner_Public_Virtual_set_Void_SecurityIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonSecurityDescriptor>.NativeClassPtr, 100670376);
			CommonSecurityDescriptor.NativeMethodInfoPtr_get_SystemAcl_Public_get_SystemAcl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonSecurityDescriptor>.NativeClassPtr, 100670377);
			CommonSecurityDescriptor.NativeMethodInfoPtr_set_SystemAcl_Public_set_Void_SystemAcl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonSecurityDescriptor>.NativeClassPtr, 100670378);
			CommonSecurityDescriptor.NativeMethodInfoPtr_get_InternalSacl_Internal_Virtual_get_GenericAcl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonSecurityDescriptor>.NativeClassPtr, 100670379);
			CommonSecurityDescriptor.NativeMethodInfoPtr_PurgeAccessControl_Public_Void_SecurityIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonSecurityDescriptor>.NativeClassPtr, 100670380);
			CommonSecurityDescriptor.NativeMethodInfoPtr_CheckAclConsistency_Private_Void_CommonAcl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonSecurityDescriptor>.NativeClassPtr, 100670381);
			CommonSecurityDescriptor.NativeMethodInfoPtr_get_DaclIsUnmodifiedAefa_Internal_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CommonSecurityDescriptor>.NativeClassPtr, 100670382);
		}

		// Token: 0x06003254 RID: 12884 RVA: 0x0011AA80 File Offset: 0x00118C80
		public CommonSecurityDescriptor(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000AD0 RID: 2768
		// (get) Token: 0x06003255 RID: 12885 RVA: 0x0011AA8C File Offset: 0x00118C8C
		// (set) Token: 0x06003256 RID: 12886 RVA: 0x0011AAB4 File Offset: 0x00118CB4
		public unsafe bool is_container
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonSecurityDescriptor.NativeFieldInfoPtr_is_container);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonSecurityDescriptor.NativeFieldInfoPtr_is_container)) = value;
			}
		}

		// Token: 0x17000AD1 RID: 2769
		// (get) Token: 0x06003257 RID: 12887 RVA: 0x0011AAD8 File Offset: 0x00118CD8
		// (set) Token: 0x06003258 RID: 12888 RVA: 0x0011AB00 File Offset: 0x00118D00
		public unsafe bool is_ds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonSecurityDescriptor.NativeFieldInfoPtr_is_ds);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonSecurityDescriptor.NativeFieldInfoPtr_is_ds)) = value;
			}
		}

		// Token: 0x17000AD2 RID: 2770
		// (get) Token: 0x06003259 RID: 12889 RVA: 0x0011AB24 File Offset: 0x00118D24
		// (set) Token: 0x0600325A RID: 12890 RVA: 0x0011AB4C File Offset: 0x00118D4C
		public unsafe ControlFlags flags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonSecurityDescriptor.NativeFieldInfoPtr_flags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonSecurityDescriptor.NativeFieldInfoPtr_flags)) = value;
			}
		}

		// Token: 0x17000AD3 RID: 2771
		// (get) Token: 0x0600325B RID: 12891 RVA: 0x0011AB70 File Offset: 0x00118D70
		// (set) Token: 0x0600325C RID: 12892 RVA: 0x0011ABA4 File Offset: 0x00118DA4
		public unsafe SecurityIdentifier owner
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonSecurityDescriptor.NativeFieldInfoPtr_owner);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SecurityIdentifier>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonSecurityDescriptor.NativeFieldInfoPtr_owner), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AD4 RID: 2772
		// (get) Token: 0x0600325D RID: 12893 RVA: 0x0011ABCC File Offset: 0x00118DCC
		// (set) Token: 0x0600325E RID: 12894 RVA: 0x0011AC00 File Offset: 0x00118E00
		public unsafe SecurityIdentifier group
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonSecurityDescriptor.NativeFieldInfoPtr_group);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SecurityIdentifier>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonSecurityDescriptor.NativeFieldInfoPtr_group), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AD5 RID: 2773
		// (get) Token: 0x0600325F RID: 12895 RVA: 0x0011AC28 File Offset: 0x00118E28
		// (set) Token: 0x06003260 RID: 12896 RVA: 0x0011AC5C File Offset: 0x00118E5C
		public unsafe SystemAcl system_acl
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonSecurityDescriptor.NativeFieldInfoPtr_system_acl);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SystemAcl>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonSecurityDescriptor.NativeFieldInfoPtr_system_acl), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AD6 RID: 2774
		// (get) Token: 0x06003261 RID: 12897 RVA: 0x0011AC84 File Offset: 0x00118E84
		// (set) Token: 0x06003262 RID: 12898 RVA: 0x0011ACB8 File Offset: 0x00118EB8
		public unsafe DiscretionaryAcl discretionary_acl
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonSecurityDescriptor.NativeFieldInfoPtr_discretionary_acl);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DiscretionaryAcl>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CommonSecurityDescriptor.NativeFieldInfoPtr_discretionary_acl), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002C19 RID: 11289
		private static readonly IntPtr NativeFieldInfoPtr_is_container;

		// Token: 0x04002C1A RID: 11290
		private static readonly IntPtr NativeFieldInfoPtr_is_ds;

		// Token: 0x04002C1B RID: 11291
		private static readonly IntPtr NativeFieldInfoPtr_flags;

		// Token: 0x04002C1C RID: 11292
		private static readonly IntPtr NativeFieldInfoPtr_owner;

		// Token: 0x04002C1D RID: 11293
		private static readonly IntPtr NativeFieldInfoPtr_group;

		// Token: 0x04002C1E RID: 11294
		private static readonly IntPtr NativeFieldInfoPtr_system_acl;

		// Token: 0x04002C1F RID: 11295
		private static readonly IntPtr NativeFieldInfoPtr_discretionary_acl;

		// Token: 0x04002C20 RID: 11296
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x04002C21 RID: 11297
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_ControlFlags_SecurityIdentifier_SecurityIdentifier_SystemAcl_DiscretionaryAcl_0;

		// Token: 0x04002C22 RID: 11298
		private static readonly IntPtr NativeMethodInfoPtr_Init_Private_Void_Boolean_Boolean_RawSecurityDescriptor_0;

		// Token: 0x04002C23 RID: 11299
		private static readonly IntPtr NativeMethodInfoPtr_Init_Private_Void_Boolean_Boolean_ControlFlags_SecurityIdentifier_SecurityIdentifier_SystemAcl_DiscretionaryAcl_0;

		// Token: 0x04002C24 RID: 11300
		private static readonly IntPtr NativeMethodInfoPtr_get_ControlFlags_Public_Virtual_get_ControlFlags_0;

		// Token: 0x04002C25 RID: 11301
		private static readonly IntPtr NativeMethodInfoPtr_get_DiscretionaryAcl_Public_get_DiscretionaryAcl_0;

		// Token: 0x04002C26 RID: 11302
		private static readonly IntPtr NativeMethodInfoPtr_set_DiscretionaryAcl_Public_set_Void_DiscretionaryAcl_0;

		// Token: 0x04002C27 RID: 11303
		private static readonly IntPtr NativeMethodInfoPtr_get_InternalDacl_Internal_Virtual_get_GenericAcl_0;

		// Token: 0x04002C28 RID: 11304
		private static readonly IntPtr NativeMethodInfoPtr_get_Group_Public_Virtual_get_SecurityIdentifier_0;

		// Token: 0x04002C29 RID: 11305
		private static readonly IntPtr NativeMethodInfoPtr_set_Group_Public_Virtual_set_Void_SecurityIdentifier_0;

		// Token: 0x04002C2A RID: 11306
		private static readonly IntPtr NativeMethodInfoPtr_get_IsContainer_Public_get_Boolean_0;

		// Token: 0x04002C2B RID: 11307
		private static readonly IntPtr NativeMethodInfoPtr_get_IsDS_Public_get_Boolean_0;

		// Token: 0x04002C2C RID: 11308
		private static readonly IntPtr NativeMethodInfoPtr_get_Owner_Public_Virtual_get_SecurityIdentifier_0;

		// Token: 0x04002C2D RID: 11309
		private static readonly IntPtr NativeMethodInfoPtr_set_Owner_Public_Virtual_set_Void_SecurityIdentifier_0;

		// Token: 0x04002C2E RID: 11310
		private static readonly IntPtr NativeMethodInfoPtr_get_SystemAcl_Public_get_SystemAcl_0;

		// Token: 0x04002C2F RID: 11311
		private static readonly IntPtr NativeMethodInfoPtr_set_SystemAcl_Public_set_Void_SystemAcl_0;

		// Token: 0x04002C30 RID: 11312
		private static readonly IntPtr NativeMethodInfoPtr_get_InternalSacl_Internal_Virtual_get_GenericAcl_0;

		// Token: 0x04002C31 RID: 11313
		private static readonly IntPtr NativeMethodInfoPtr_PurgeAccessControl_Public_Void_SecurityIdentifier_0;

		// Token: 0x04002C32 RID: 11314
		private static readonly IntPtr NativeMethodInfoPtr_CheckAclConsistency_Private_Void_CommonAcl_0;

		// Token: 0x04002C33 RID: 11315
		private static readonly IntPtr NativeMethodInfoPtr_get_DaclIsUnmodifiedAefa_Internal_Virtual_get_Boolean_0;
	}
}
