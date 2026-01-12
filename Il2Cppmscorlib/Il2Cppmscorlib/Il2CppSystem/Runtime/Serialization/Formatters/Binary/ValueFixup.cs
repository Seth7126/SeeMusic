using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000511 RID: 1297
	public sealed class ValueFixup : Object
	{
		// Token: 0x060040B9 RID: 16569 RVA: 0x001606D4 File Offset: 0x0015E8D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1333939, XrefRangeEnd = 1333942, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValueFixup(Array arrayObj, Il2CppStructArray<int> indexMap)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ValueFixup>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arrayObj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(indexMap);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueFixup.NativeMethodInfoPtr__ctor_Internal_Void_Array_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060040BA RID: 16570 RVA: 0x00160750 File Offset: 0x0015E950
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1333942, XrefRangeEnd = 1333946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValueFixup(Object memberObject, string memberName, ReadObjectInfo objectInfo)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ValueFixup>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(memberObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(memberName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueFixup.NativeMethodInfoPtr__ctor_Internal_Void_Object_String_ReadObjectInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060040BB RID: 16571 RVA: 0x001607E4 File Offset: 0x0015E9E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1333946, XrefRangeEnd = 1333954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Fixup(ParseRecord record, ParseRecord parent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(record);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueFixup.NativeMethodInfoPtr_Fixup_Internal_Void_ParseRecord_ParseRecord_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060040BC RID: 16572 RVA: 0x00160858 File Offset: 0x0015EA58
		// Note: this type is marked as 'beforefieldinit'.
		static ValueFixup()
		{
			Il2CppClassPointerStore<ValueFixup>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization.Formatters.Binary", "ValueFixup");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ValueFixup>.NativeClassPtr);
			ValueFixup.NativeFieldInfoPtr_valueFixupEnum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueFixup>.NativeClassPtr, "valueFixupEnum");
			ValueFixup.NativeFieldInfoPtr_arrayObj = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueFixup>.NativeClassPtr, "arrayObj");
			ValueFixup.NativeFieldInfoPtr_indexMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueFixup>.NativeClassPtr, "indexMap");
			ValueFixup.NativeFieldInfoPtr_header = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueFixup>.NativeClassPtr, "header");
			ValueFixup.NativeFieldInfoPtr_memberObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueFixup>.NativeClassPtr, "memberObject");
			ValueFixup.NativeFieldInfoPtr_valueInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueFixup>.NativeClassPtr, "valueInfo");
			ValueFixup.NativeFieldInfoPtr_objectInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueFixup>.NativeClassPtr, "objectInfo");
			ValueFixup.NativeFieldInfoPtr_memberName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueFixup>.NativeClassPtr, "memberName");
			ValueFixup.NativeMethodInfoPtr__ctor_Internal_Void_Array_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueFixup>.NativeClassPtr, 100671976);
			ValueFixup.NativeMethodInfoPtr__ctor_Internal_Void_Object_String_ReadObjectInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueFixup>.NativeClassPtr, 100671977);
			ValueFixup.NativeMethodInfoPtr_Fixup_Internal_Void_ParseRecord_ParseRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueFixup>.NativeClassPtr, 100671978);
		}

		// Token: 0x060040BD RID: 16573 RVA: 0x0000215C File Offset: 0x0000035C
		public ValueFixup(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000F6E RID: 3950
		// (get) Token: 0x060040BE RID: 16574 RVA: 0x00160964 File Offset: 0x0015EB64
		// (set) Token: 0x060040BF RID: 16575 RVA: 0x0016098C File Offset: 0x0015EB8C
		public unsafe ValueFixupEnum valueFixupEnum
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueFixup.NativeFieldInfoPtr_valueFixupEnum);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueFixup.NativeFieldInfoPtr_valueFixupEnum)) = value;
			}
		}

		// Token: 0x17000F6F RID: 3951
		// (get) Token: 0x060040C0 RID: 16576 RVA: 0x001609B0 File Offset: 0x0015EBB0
		// (set) Token: 0x060040C1 RID: 16577 RVA: 0x001609E4 File Offset: 0x0015EBE4
		public unsafe Array arrayObj
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueFixup.NativeFieldInfoPtr_arrayObj);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Array>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueFixup.NativeFieldInfoPtr_arrayObj), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F70 RID: 3952
		// (get) Token: 0x060040C2 RID: 16578 RVA: 0x00160A0C File Offset: 0x0015EC0C
		// (set) Token: 0x060040C3 RID: 16579 RVA: 0x00160A40 File Offset: 0x0015EC40
		public unsafe Il2CppStructArray<int> indexMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueFixup.NativeFieldInfoPtr_indexMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueFixup.NativeFieldInfoPtr_indexMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F71 RID: 3953
		// (get) Token: 0x060040C4 RID: 16580 RVA: 0x00160A68 File Offset: 0x0015EC68
		// (set) Token: 0x060040C5 RID: 16581 RVA: 0x00160A9C File Offset: 0x0015EC9C
		public unsafe Object header
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueFixup.NativeFieldInfoPtr_header);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueFixup.NativeFieldInfoPtr_header), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F72 RID: 3954
		// (get) Token: 0x060040C6 RID: 16582 RVA: 0x00160AC4 File Offset: 0x0015ECC4
		// (set) Token: 0x060040C7 RID: 16583 RVA: 0x00160AF8 File Offset: 0x0015ECF8
		public unsafe Object memberObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueFixup.NativeFieldInfoPtr_memberObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueFixup.NativeFieldInfoPtr_memberObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F73 RID: 3955
		// (get) Token: 0x060040C8 RID: 16584 RVA: 0x00160B20 File Offset: 0x0015ED20
		// (set) Token: 0x060040C9 RID: 16585 RVA: 0x00160B4B File Offset: 0x0015ED4B
		public unsafe static MemberInfo valueInfo
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ValueFixup.NativeFieldInfoPtr_valueInfo, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MemberInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ValueFixup.NativeFieldInfoPtr_valueInfo, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F74 RID: 3956
		// (get) Token: 0x060040CA RID: 16586 RVA: 0x00160B60 File Offset: 0x0015ED60
		// (set) Token: 0x060040CB RID: 16587 RVA: 0x00160B94 File Offset: 0x0015ED94
		public unsafe ReadObjectInfo objectInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueFixup.NativeFieldInfoPtr_objectInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReadObjectInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueFixup.NativeFieldInfoPtr_objectInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F75 RID: 3957
		// (get) Token: 0x060040CC RID: 16588 RVA: 0x00160BBC File Offset: 0x0015EDBC
		// (set) Token: 0x060040CD RID: 16589 RVA: 0x00160BE5 File Offset: 0x0015EDE5
		public unsafe string memberName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueFixup.NativeFieldInfoPtr_memberName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueFixup.NativeFieldInfoPtr_memberName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04003638 RID: 13880
		private static readonly IntPtr NativeFieldInfoPtr_valueFixupEnum;

		// Token: 0x04003639 RID: 13881
		private static readonly IntPtr NativeFieldInfoPtr_arrayObj;

		// Token: 0x0400363A RID: 13882
		private static readonly IntPtr NativeFieldInfoPtr_indexMap;

		// Token: 0x0400363B RID: 13883
		private static readonly IntPtr NativeFieldInfoPtr_header;

		// Token: 0x0400363C RID: 13884
		private static readonly IntPtr NativeFieldInfoPtr_memberObject;

		// Token: 0x0400363D RID: 13885
		private static readonly IntPtr NativeFieldInfoPtr_valueInfo;

		// Token: 0x0400363E RID: 13886
		private static readonly IntPtr NativeFieldInfoPtr_objectInfo;

		// Token: 0x0400363F RID: 13887
		private static readonly IntPtr NativeFieldInfoPtr_memberName;

		// Token: 0x04003640 RID: 13888
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Array_Il2CppStructArray_1_Int32_0;

		// Token: 0x04003641 RID: 13889
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Object_String_ReadObjectInfo_0;

		// Token: 0x04003642 RID: 13890
		private static readonly IntPtr NativeMethodInfoPtr_Fixup_Internal_Void_ParseRecord_ParseRecord_0;
	}
}
