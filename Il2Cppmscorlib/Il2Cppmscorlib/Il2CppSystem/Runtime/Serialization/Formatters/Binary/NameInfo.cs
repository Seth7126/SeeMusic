using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000513 RID: 1299
	public sealed class NameInfo : Object
	{
		// Token: 0x060040D9 RID: 16601 RVA: 0x00160E1C File Offset: 0x0015F01C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NameInfo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NameInfo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameInfo.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060040DA RID: 16602 RVA: 0x00160E68 File Offset: 0x0015F068
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1333954, XrefRangeEnd = 1333956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameInfo.NativeMethodInfoPtr_Init_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000F87 RID: 3975
		// (get) Token: 0x060040DB RID: 16603 RVA: 0x00160EAC File Offset: 0x0015F0AC
		public unsafe bool IsSealed
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1333956, XrefRangeEnd = 1333957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameInfo.NativeMethodInfoPtr_get_IsSealed_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000F88 RID: 3976
		// (get) Token: 0x060040DC RID: 16604 RVA: 0x00160EFC File Offset: 0x0015F0FC
		// (set) Token: 0x060040DD RID: 16605 RVA: 0x00160F48 File Offset: 0x0015F148
		public unsafe string NIname
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1333957, XrefRangeEnd = 1333958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameInfo.NativeMethodInfoPtr_get_NIname_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameInfo.NativeMethodInfoPtr_set_NIname_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060040DE RID: 16606 RVA: 0x00160FA4 File Offset: 0x0015F1A4
		// Note: this type is marked as 'beforefieldinit'.
		static NameInfo()
		{
			Il2CppClassPointerStore<NameInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization.Formatters.Binary", "NameInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NameInfo>.NativeClassPtr);
			NameInfo.NativeFieldInfoPtr_NIFullName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameInfo>.NativeClassPtr, "NIFullName");
			NameInfo.NativeFieldInfoPtr_NIobjectId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameInfo>.NativeClassPtr, "NIobjectId");
			NameInfo.NativeFieldInfoPtr_NIassemId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameInfo>.NativeClassPtr, "NIassemId");
			NameInfo.NativeFieldInfoPtr_NIprimitiveTypeEnum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameInfo>.NativeClassPtr, "NIprimitiveTypeEnum");
			NameInfo.NativeFieldInfoPtr_NItype = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameInfo>.NativeClassPtr, "NItype");
			NameInfo.NativeFieldInfoPtr_NIisSealed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameInfo>.NativeClassPtr, "NIisSealed");
			NameInfo.NativeFieldInfoPtr_NIisArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameInfo>.NativeClassPtr, "NIisArray");
			NameInfo.NativeFieldInfoPtr_NIisArrayItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameInfo>.NativeClassPtr, "NIisArrayItem");
			NameInfo.NativeFieldInfoPtr_NItransmitTypeOnObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameInfo>.NativeClassPtr, "NItransmitTypeOnObject");
			NameInfo.NativeFieldInfoPtr_NItransmitTypeOnMember = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameInfo>.NativeClassPtr, "NItransmitTypeOnMember");
			NameInfo.NativeFieldInfoPtr_NIisParentTypeOnObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameInfo>.NativeClassPtr, "NIisParentTypeOnObject");
			NameInfo.NativeFieldInfoPtr_NIarrayEnum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameInfo>.NativeClassPtr, "NIarrayEnum");
			NameInfo.NativeFieldInfoPtr_NIsealedStatusChecked = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameInfo>.NativeClassPtr, "NIsealedStatusChecked");
			NameInfo.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameInfo>.NativeClassPtr, 100671980);
			NameInfo.NativeMethodInfoPtr_Init_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameInfo>.NativeClassPtr, 100671981);
			NameInfo.NativeMethodInfoPtr_get_IsSealed_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameInfo>.NativeClassPtr, 100671982);
			NameInfo.NativeMethodInfoPtr_get_NIname_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameInfo>.NativeClassPtr, 100671983);
			NameInfo.NativeMethodInfoPtr_set_NIname_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameInfo>.NativeClassPtr, 100671984);
		}

		// Token: 0x060040DF RID: 16607 RVA: 0x0000215C File Offset: 0x0000035C
		public NameInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000F7A RID: 3962
		// (get) Token: 0x060040E0 RID: 16608 RVA: 0x0016113C File Offset: 0x0015F33C
		// (set) Token: 0x060040E1 RID: 16609 RVA: 0x00161165 File Offset: 0x0015F365
		public unsafe string NIFullName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameInfo.NativeFieldInfoPtr_NIFullName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameInfo.NativeFieldInfoPtr_NIFullName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F7B RID: 3963
		// (get) Token: 0x060040E2 RID: 16610 RVA: 0x0016118C File Offset: 0x0015F38C
		// (set) Token: 0x060040E3 RID: 16611 RVA: 0x001611B4 File Offset: 0x0015F3B4
		public unsafe long NIobjectId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameInfo.NativeFieldInfoPtr_NIobjectId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameInfo.NativeFieldInfoPtr_NIobjectId)) = value;
			}
		}

		// Token: 0x17000F7C RID: 3964
		// (get) Token: 0x060040E4 RID: 16612 RVA: 0x001611D8 File Offset: 0x0015F3D8
		// (set) Token: 0x060040E5 RID: 16613 RVA: 0x00161200 File Offset: 0x0015F400
		public unsafe long NIassemId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameInfo.NativeFieldInfoPtr_NIassemId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameInfo.NativeFieldInfoPtr_NIassemId)) = value;
			}
		}

		// Token: 0x17000F7D RID: 3965
		// (get) Token: 0x060040E6 RID: 16614 RVA: 0x00161224 File Offset: 0x0015F424
		// (set) Token: 0x060040E7 RID: 16615 RVA: 0x0016124C File Offset: 0x0015F44C
		public unsafe InternalPrimitiveTypeE NIprimitiveTypeEnum
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameInfo.NativeFieldInfoPtr_NIprimitiveTypeEnum);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameInfo.NativeFieldInfoPtr_NIprimitiveTypeEnum)) = value;
			}
		}

		// Token: 0x17000F7E RID: 3966
		// (get) Token: 0x060040E8 RID: 16616 RVA: 0x00161270 File Offset: 0x0015F470
		// (set) Token: 0x060040E9 RID: 16617 RVA: 0x001612A4 File Offset: 0x0015F4A4
		public unsafe Type NItype
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameInfo.NativeFieldInfoPtr_NItype);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameInfo.NativeFieldInfoPtr_NItype), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F7F RID: 3967
		// (get) Token: 0x060040EA RID: 16618 RVA: 0x001612CC File Offset: 0x0015F4CC
		// (set) Token: 0x060040EB RID: 16619 RVA: 0x001612F4 File Offset: 0x0015F4F4
		public unsafe bool NIisSealed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameInfo.NativeFieldInfoPtr_NIisSealed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameInfo.NativeFieldInfoPtr_NIisSealed)) = value;
			}
		}

		// Token: 0x17000F80 RID: 3968
		// (get) Token: 0x060040EC RID: 16620 RVA: 0x00161318 File Offset: 0x0015F518
		// (set) Token: 0x060040ED RID: 16621 RVA: 0x00161340 File Offset: 0x0015F540
		public unsafe bool NIisArray
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameInfo.NativeFieldInfoPtr_NIisArray);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameInfo.NativeFieldInfoPtr_NIisArray)) = value;
			}
		}

		// Token: 0x17000F81 RID: 3969
		// (get) Token: 0x060040EE RID: 16622 RVA: 0x00161364 File Offset: 0x0015F564
		// (set) Token: 0x060040EF RID: 16623 RVA: 0x0016138C File Offset: 0x0015F58C
		public unsafe bool NIisArrayItem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameInfo.NativeFieldInfoPtr_NIisArrayItem);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameInfo.NativeFieldInfoPtr_NIisArrayItem)) = value;
			}
		}

		// Token: 0x17000F82 RID: 3970
		// (get) Token: 0x060040F0 RID: 16624 RVA: 0x001613B0 File Offset: 0x0015F5B0
		// (set) Token: 0x060040F1 RID: 16625 RVA: 0x001613D8 File Offset: 0x0015F5D8
		public unsafe bool NItransmitTypeOnObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameInfo.NativeFieldInfoPtr_NItransmitTypeOnObject);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameInfo.NativeFieldInfoPtr_NItransmitTypeOnObject)) = value;
			}
		}

		// Token: 0x17000F83 RID: 3971
		// (get) Token: 0x060040F2 RID: 16626 RVA: 0x001613FC File Offset: 0x0015F5FC
		// (set) Token: 0x060040F3 RID: 16627 RVA: 0x00161424 File Offset: 0x0015F624
		public unsafe bool NItransmitTypeOnMember
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameInfo.NativeFieldInfoPtr_NItransmitTypeOnMember);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameInfo.NativeFieldInfoPtr_NItransmitTypeOnMember)) = value;
			}
		}

		// Token: 0x17000F84 RID: 3972
		// (get) Token: 0x060040F4 RID: 16628 RVA: 0x00161448 File Offset: 0x0015F648
		// (set) Token: 0x060040F5 RID: 16629 RVA: 0x00161470 File Offset: 0x0015F670
		public unsafe bool NIisParentTypeOnObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameInfo.NativeFieldInfoPtr_NIisParentTypeOnObject);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameInfo.NativeFieldInfoPtr_NIisParentTypeOnObject)) = value;
			}
		}

		// Token: 0x17000F85 RID: 3973
		// (get) Token: 0x060040F6 RID: 16630 RVA: 0x00161494 File Offset: 0x0015F694
		// (set) Token: 0x060040F7 RID: 16631 RVA: 0x001614BC File Offset: 0x0015F6BC
		public unsafe InternalArrayTypeE NIarrayEnum
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameInfo.NativeFieldInfoPtr_NIarrayEnum);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameInfo.NativeFieldInfoPtr_NIarrayEnum)) = value;
			}
		}

		// Token: 0x17000F86 RID: 3974
		// (get) Token: 0x060040F8 RID: 16632 RVA: 0x001614E0 File Offset: 0x0015F6E0
		// (set) Token: 0x060040F9 RID: 16633 RVA: 0x00161508 File Offset: 0x0015F708
		public unsafe bool NIsealedStatusChecked
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameInfo.NativeFieldInfoPtr_NIsealedStatusChecked);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameInfo.NativeFieldInfoPtr_NIsealedStatusChecked)) = value;
			}
		}

		// Token: 0x04003648 RID: 13896
		private static readonly IntPtr NativeFieldInfoPtr_NIFullName;

		// Token: 0x04003649 RID: 13897
		private static readonly IntPtr NativeFieldInfoPtr_NIobjectId;

		// Token: 0x0400364A RID: 13898
		private static readonly IntPtr NativeFieldInfoPtr_NIassemId;

		// Token: 0x0400364B RID: 13899
		private static readonly IntPtr NativeFieldInfoPtr_NIprimitiveTypeEnum;

		// Token: 0x0400364C RID: 13900
		private static readonly IntPtr NativeFieldInfoPtr_NItype;

		// Token: 0x0400364D RID: 13901
		private static readonly IntPtr NativeFieldInfoPtr_NIisSealed;

		// Token: 0x0400364E RID: 13902
		private static readonly IntPtr NativeFieldInfoPtr_NIisArray;

		// Token: 0x0400364F RID: 13903
		private static readonly IntPtr NativeFieldInfoPtr_NIisArrayItem;

		// Token: 0x04003650 RID: 13904
		private static readonly IntPtr NativeFieldInfoPtr_NItransmitTypeOnObject;

		// Token: 0x04003651 RID: 13905
		private static readonly IntPtr NativeFieldInfoPtr_NItransmitTypeOnMember;

		// Token: 0x04003652 RID: 13906
		private static readonly IntPtr NativeFieldInfoPtr_NIisParentTypeOnObject;

		// Token: 0x04003653 RID: 13907
		private static readonly IntPtr NativeFieldInfoPtr_NIarrayEnum;

		// Token: 0x04003654 RID: 13908
		private static readonly IntPtr NativeFieldInfoPtr_NIsealedStatusChecked;

		// Token: 0x04003655 RID: 13909
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04003656 RID: 13910
		private static readonly IntPtr NativeMethodInfoPtr_Init_Internal_Void_0;

		// Token: 0x04003657 RID: 13911
		private static readonly IntPtr NativeMethodInfoPtr_get_IsSealed_Public_get_Boolean_0;

		// Token: 0x04003658 RID: 13912
		private static readonly IntPtr NativeMethodInfoPtr_get_NIname_Public_get_String_0;

		// Token: 0x04003659 RID: 13913
		private static readonly IntPtr NativeMethodInfoPtr_set_NIname_Public_set_Void_String_0;
	}
}
