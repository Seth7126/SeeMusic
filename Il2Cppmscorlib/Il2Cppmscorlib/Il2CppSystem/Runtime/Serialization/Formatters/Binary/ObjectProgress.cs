using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x020004FD RID: 1277
	public sealed class ObjectProgress : Object
	{
		// Token: 0x06003D6D RID: 15725 RVA: 0x00151338 File Offset: 0x0014F538
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1329916, XrefRangeEnd = 1329923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectProgress()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectProgress>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectProgress.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003D6E RID: 15726 RVA: 0x00151384 File Offset: 0x0014F584
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1329935, RefRangeEnd = 1329936, XrefRangeStart = 1329923, XrefRangeEnd = 1329935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectProgress.NativeMethodInfoPtr_Init_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003D6F RID: 15727 RVA: 0x001513C8 File Offset: 0x0014F5C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1329936, RefRangeEnd = 1329937, XrefRangeStart = 1329936, XrefRangeEnd = 1329936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ArrayCountIncrement(int value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectProgress.NativeMethodInfoPtr_ArrayCountIncrement_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003D70 RID: 15728 RVA: 0x0015141C File Offset: 0x0014F61C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1329941, RefRangeEnd = 1329942, XrefRangeStart = 1329937, XrefRangeEnd = 1329941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetNext(out BinaryTypeEnum outBinaryTypeEnum, out Object outTypeInformation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &outBinaryTypeEnum;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ObjectProgress.NativeMethodInfoPtr_GetNext_Internal_Boolean_byref_BinaryTypeEnum_byref_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			outTypeInformation = ((intPtr4 == 0) ? null : new Object(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06003D71 RID: 15729 RVA: 0x001514B0 File Offset: 0x0014F6B0
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectProgress()
		{
			Il2CppClassPointerStore<ObjectProgress>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization.Formatters.Binary", "ObjectProgress");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectProgress>.NativeClassPtr);
			ObjectProgress.NativeFieldInfoPtr_opRecordIdCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectProgress>.NativeClassPtr, "opRecordIdCount");
			ObjectProgress.NativeFieldInfoPtr_isInitial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectProgress>.NativeClassPtr, "isInitial");
			ObjectProgress.NativeFieldInfoPtr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectProgress>.NativeClassPtr, "count");
			ObjectProgress.NativeFieldInfoPtr_expectedType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectProgress>.NativeClassPtr, "expectedType");
			ObjectProgress.NativeFieldInfoPtr_expectedTypeInformation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectProgress>.NativeClassPtr, "expectedTypeInformation");
			ObjectProgress.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectProgress>.NativeClassPtr, "name");
			ObjectProgress.NativeFieldInfoPtr_objectTypeEnum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectProgress>.NativeClassPtr, "objectTypeEnum");
			ObjectProgress.NativeFieldInfoPtr_memberTypeEnum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectProgress>.NativeClassPtr, "memberTypeEnum");
			ObjectProgress.NativeFieldInfoPtr_memberValueEnum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectProgress>.NativeClassPtr, "memberValueEnum");
			ObjectProgress.NativeFieldInfoPtr_dtType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectProgress>.NativeClassPtr, "dtType");
			ObjectProgress.NativeFieldInfoPtr_numItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectProgress>.NativeClassPtr, "numItems");
			ObjectProgress.NativeFieldInfoPtr_binaryTypeEnum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectProgress>.NativeClassPtr, "binaryTypeEnum");
			ObjectProgress.NativeFieldInfoPtr_typeInformation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectProgress>.NativeClassPtr, "typeInformation");
			ObjectProgress.NativeFieldInfoPtr_nullCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectProgress>.NativeClassPtr, "nullCount");
			ObjectProgress.NativeFieldInfoPtr_memberLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectProgress>.NativeClassPtr, "memberLength");
			ObjectProgress.NativeFieldInfoPtr_binaryTypeEnumA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectProgress>.NativeClassPtr, "binaryTypeEnumA");
			ObjectProgress.NativeFieldInfoPtr_typeInformationA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectProgress>.NativeClassPtr, "typeInformationA");
			ObjectProgress.NativeFieldInfoPtr_memberNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectProgress>.NativeClassPtr, "memberNames");
			ObjectProgress.NativeFieldInfoPtr_memberTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectProgress>.NativeClassPtr, "memberTypes");
			ObjectProgress.NativeFieldInfoPtr_pr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectProgress>.NativeClassPtr, "pr");
			ObjectProgress.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectProgress>.NativeClassPtr, 100671706);
			ObjectProgress.NativeMethodInfoPtr_Init_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectProgress>.NativeClassPtr, 100671707);
			ObjectProgress.NativeMethodInfoPtr_ArrayCountIncrement_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectProgress>.NativeClassPtr, 100671708);
			ObjectProgress.NativeMethodInfoPtr_GetNext_Internal_Boolean_byref_BinaryTypeEnum_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectProgress>.NativeClassPtr, 100671709);
		}

		// Token: 0x06003D72 RID: 15730 RVA: 0x0000215C File Offset: 0x0000035C
		public ObjectProgress(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E52 RID: 3666
		// (get) Token: 0x06003D73 RID: 15731 RVA: 0x001516C0 File Offset: 0x0014F8C0
		// (set) Token: 0x06003D74 RID: 15732 RVA: 0x001516DE File Offset: 0x0014F8DE
		public unsafe static int opRecordIdCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ObjectProgress.NativeFieldInfoPtr_opRecordIdCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObjectProgress.NativeFieldInfoPtr_opRecordIdCount, (void*)(&value));
			}
		}

		// Token: 0x17000E53 RID: 3667
		// (get) Token: 0x06003D75 RID: 15733 RVA: 0x001516F0 File Offset: 0x0014F8F0
		// (set) Token: 0x06003D76 RID: 15734 RVA: 0x00151718 File Offset: 0x0014F918
		public unsafe bool isInitial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectProgress.NativeFieldInfoPtr_isInitial);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectProgress.NativeFieldInfoPtr_isInitial)) = value;
			}
		}

		// Token: 0x17000E54 RID: 3668
		// (get) Token: 0x06003D77 RID: 15735 RVA: 0x0015173C File Offset: 0x0014F93C
		// (set) Token: 0x06003D78 RID: 15736 RVA: 0x00151764 File Offset: 0x0014F964
		public unsafe int count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectProgress.NativeFieldInfoPtr_count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectProgress.NativeFieldInfoPtr_count)) = value;
			}
		}

		// Token: 0x17000E55 RID: 3669
		// (get) Token: 0x06003D79 RID: 15737 RVA: 0x00151788 File Offset: 0x0014F988
		// (set) Token: 0x06003D7A RID: 15738 RVA: 0x001517B0 File Offset: 0x0014F9B0
		public unsafe BinaryTypeEnum expectedType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectProgress.NativeFieldInfoPtr_expectedType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectProgress.NativeFieldInfoPtr_expectedType)) = value;
			}
		}

		// Token: 0x17000E56 RID: 3670
		// (get) Token: 0x06003D7B RID: 15739 RVA: 0x001517D4 File Offset: 0x0014F9D4
		// (set) Token: 0x06003D7C RID: 15740 RVA: 0x00151808 File Offset: 0x0014FA08
		public unsafe Object expectedTypeInformation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectProgress.NativeFieldInfoPtr_expectedTypeInformation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectProgress.NativeFieldInfoPtr_expectedTypeInformation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E57 RID: 3671
		// (get) Token: 0x06003D7D RID: 15741 RVA: 0x00151830 File Offset: 0x0014FA30
		// (set) Token: 0x06003D7E RID: 15742 RVA: 0x00151859 File Offset: 0x0014FA59
		public unsafe string name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectProgress.NativeFieldInfoPtr_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectProgress.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000E58 RID: 3672
		// (get) Token: 0x06003D7F RID: 15743 RVA: 0x00151880 File Offset: 0x0014FA80
		// (set) Token: 0x06003D80 RID: 15744 RVA: 0x001518A8 File Offset: 0x0014FAA8
		public unsafe InternalObjectTypeE objectTypeEnum
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectProgress.NativeFieldInfoPtr_objectTypeEnum);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectProgress.NativeFieldInfoPtr_objectTypeEnum)) = value;
			}
		}

		// Token: 0x17000E59 RID: 3673
		// (get) Token: 0x06003D81 RID: 15745 RVA: 0x001518CC File Offset: 0x0014FACC
		// (set) Token: 0x06003D82 RID: 15746 RVA: 0x001518F4 File Offset: 0x0014FAF4
		public unsafe InternalMemberTypeE memberTypeEnum
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectProgress.NativeFieldInfoPtr_memberTypeEnum);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectProgress.NativeFieldInfoPtr_memberTypeEnum)) = value;
			}
		}

		// Token: 0x17000E5A RID: 3674
		// (get) Token: 0x06003D83 RID: 15747 RVA: 0x00151918 File Offset: 0x0014FB18
		// (set) Token: 0x06003D84 RID: 15748 RVA: 0x00151940 File Offset: 0x0014FB40
		public unsafe InternalMemberValueE memberValueEnum
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectProgress.NativeFieldInfoPtr_memberValueEnum);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectProgress.NativeFieldInfoPtr_memberValueEnum)) = value;
			}
		}

		// Token: 0x17000E5B RID: 3675
		// (get) Token: 0x06003D85 RID: 15749 RVA: 0x00151964 File Offset: 0x0014FB64
		// (set) Token: 0x06003D86 RID: 15750 RVA: 0x00151998 File Offset: 0x0014FB98
		public unsafe Type dtType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectProgress.NativeFieldInfoPtr_dtType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectProgress.NativeFieldInfoPtr_dtType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E5C RID: 3676
		// (get) Token: 0x06003D87 RID: 15751 RVA: 0x001519C0 File Offset: 0x0014FBC0
		// (set) Token: 0x06003D88 RID: 15752 RVA: 0x001519E8 File Offset: 0x0014FBE8
		public unsafe int numItems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectProgress.NativeFieldInfoPtr_numItems);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectProgress.NativeFieldInfoPtr_numItems)) = value;
			}
		}

		// Token: 0x17000E5D RID: 3677
		// (get) Token: 0x06003D89 RID: 15753 RVA: 0x00151A0C File Offset: 0x0014FC0C
		// (set) Token: 0x06003D8A RID: 15754 RVA: 0x00151A34 File Offset: 0x0014FC34
		public unsafe BinaryTypeEnum binaryTypeEnum
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectProgress.NativeFieldInfoPtr_binaryTypeEnum);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectProgress.NativeFieldInfoPtr_binaryTypeEnum)) = value;
			}
		}

		// Token: 0x17000E5E RID: 3678
		// (get) Token: 0x06003D8B RID: 15755 RVA: 0x00151A58 File Offset: 0x0014FC58
		// (set) Token: 0x06003D8C RID: 15756 RVA: 0x00151A8C File Offset: 0x0014FC8C
		public unsafe Object typeInformation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectProgress.NativeFieldInfoPtr_typeInformation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectProgress.NativeFieldInfoPtr_typeInformation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E5F RID: 3679
		// (get) Token: 0x06003D8D RID: 15757 RVA: 0x00151AB4 File Offset: 0x0014FCB4
		// (set) Token: 0x06003D8E RID: 15758 RVA: 0x00151ADC File Offset: 0x0014FCDC
		public unsafe int nullCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectProgress.NativeFieldInfoPtr_nullCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectProgress.NativeFieldInfoPtr_nullCount)) = value;
			}
		}

		// Token: 0x17000E60 RID: 3680
		// (get) Token: 0x06003D8F RID: 15759 RVA: 0x00151B00 File Offset: 0x0014FD00
		// (set) Token: 0x06003D90 RID: 15760 RVA: 0x00151B28 File Offset: 0x0014FD28
		public unsafe int memberLength
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectProgress.NativeFieldInfoPtr_memberLength);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectProgress.NativeFieldInfoPtr_memberLength)) = value;
			}
		}

		// Token: 0x17000E61 RID: 3681
		// (get) Token: 0x06003D91 RID: 15761 RVA: 0x00151B4C File Offset: 0x0014FD4C
		// (set) Token: 0x06003D92 RID: 15762 RVA: 0x00151B80 File Offset: 0x0014FD80
		public unsafe Il2CppStructArray<BinaryTypeEnum> binaryTypeEnumA
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectProgress.NativeFieldInfoPtr_binaryTypeEnumA);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<BinaryTypeEnum>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectProgress.NativeFieldInfoPtr_binaryTypeEnumA), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E62 RID: 3682
		// (get) Token: 0x06003D93 RID: 15763 RVA: 0x00151BA8 File Offset: 0x0014FDA8
		// (set) Token: 0x06003D94 RID: 15764 RVA: 0x00151BDC File Offset: 0x0014FDDC
		public unsafe Il2CppReferenceArray<Object> typeInformationA
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectProgress.NativeFieldInfoPtr_typeInformationA);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectProgress.NativeFieldInfoPtr_typeInformationA), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E63 RID: 3683
		// (get) Token: 0x06003D95 RID: 15765 RVA: 0x00151C04 File Offset: 0x0014FE04
		// (set) Token: 0x06003D96 RID: 15766 RVA: 0x00151C38 File Offset: 0x0014FE38
		public unsafe Il2CppStringArray memberNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectProgress.NativeFieldInfoPtr_memberNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectProgress.NativeFieldInfoPtr_memberNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E64 RID: 3684
		// (get) Token: 0x06003D97 RID: 15767 RVA: 0x00151C60 File Offset: 0x0014FE60
		// (set) Token: 0x06003D98 RID: 15768 RVA: 0x00151C94 File Offset: 0x0014FE94
		public unsafe Il2CppReferenceArray<Type> memberTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectProgress.NativeFieldInfoPtr_memberTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectProgress.NativeFieldInfoPtr_memberTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E65 RID: 3685
		// (get) Token: 0x06003D99 RID: 15769 RVA: 0x00151CBC File Offset: 0x0014FEBC
		// (set) Token: 0x06003D9A RID: 15770 RVA: 0x00151CF0 File Offset: 0x0014FEF0
		public unsafe ParseRecord pr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectProgress.NativeFieldInfoPtr_pr);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseRecord>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectProgress.NativeFieldInfoPtr_pr), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003422 RID: 13346
		private static readonly IntPtr NativeFieldInfoPtr_opRecordIdCount;

		// Token: 0x04003423 RID: 13347
		private static readonly IntPtr NativeFieldInfoPtr_isInitial;

		// Token: 0x04003424 RID: 13348
		private static readonly IntPtr NativeFieldInfoPtr_count;

		// Token: 0x04003425 RID: 13349
		private static readonly IntPtr NativeFieldInfoPtr_expectedType;

		// Token: 0x04003426 RID: 13350
		private static readonly IntPtr NativeFieldInfoPtr_expectedTypeInformation;

		// Token: 0x04003427 RID: 13351
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x04003428 RID: 13352
		private static readonly IntPtr NativeFieldInfoPtr_objectTypeEnum;

		// Token: 0x04003429 RID: 13353
		private static readonly IntPtr NativeFieldInfoPtr_memberTypeEnum;

		// Token: 0x0400342A RID: 13354
		private static readonly IntPtr NativeFieldInfoPtr_memberValueEnum;

		// Token: 0x0400342B RID: 13355
		private static readonly IntPtr NativeFieldInfoPtr_dtType;

		// Token: 0x0400342C RID: 13356
		private static readonly IntPtr NativeFieldInfoPtr_numItems;

		// Token: 0x0400342D RID: 13357
		private static readonly IntPtr NativeFieldInfoPtr_binaryTypeEnum;

		// Token: 0x0400342E RID: 13358
		private static readonly IntPtr NativeFieldInfoPtr_typeInformation;

		// Token: 0x0400342F RID: 13359
		private static readonly IntPtr NativeFieldInfoPtr_nullCount;

		// Token: 0x04003430 RID: 13360
		private static readonly IntPtr NativeFieldInfoPtr_memberLength;

		// Token: 0x04003431 RID: 13361
		private static readonly IntPtr NativeFieldInfoPtr_binaryTypeEnumA;

		// Token: 0x04003432 RID: 13362
		private static readonly IntPtr NativeFieldInfoPtr_typeInformationA;

		// Token: 0x04003433 RID: 13363
		private static readonly IntPtr NativeFieldInfoPtr_memberNames;

		// Token: 0x04003434 RID: 13364
		private static readonly IntPtr NativeFieldInfoPtr_memberTypes;

		// Token: 0x04003435 RID: 13365
		private static readonly IntPtr NativeFieldInfoPtr_pr;

		// Token: 0x04003436 RID: 13366
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04003437 RID: 13367
		private static readonly IntPtr NativeMethodInfoPtr_Init_Internal_Void_0;

		// Token: 0x04003438 RID: 13368
		private static readonly IntPtr NativeMethodInfoPtr_ArrayCountIncrement_Internal_Void_Int32_0;

		// Token: 0x04003439 RID: 13369
		private static readonly IntPtr NativeMethodInfoPtr_GetNext_Internal_Boolean_byref_BinaryTypeEnum_byref_Object_0;
	}
}
