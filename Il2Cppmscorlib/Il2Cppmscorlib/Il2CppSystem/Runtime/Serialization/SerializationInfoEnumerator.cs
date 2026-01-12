using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.Serialization
{
	// Token: 0x020004B3 RID: 1203
	public sealed class SerializationInfoEnumerator : Object
	{
		// Token: 0x06003A3A RID: 14906 RVA: 0x00141A30 File Offset: 0x0013FC30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1326771, XrefRangeEnd = 1326775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SerializationInfoEnumerator(Il2CppStringArray members, Il2CppReferenceArray<Object> info, Il2CppReferenceArray<Type> types, int numItems)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SerializationInfoEnumerator>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(members);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(types);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numItems;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfoEnumerator.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStringArray_Il2CppReferenceArray_1_Object_Il2CppReferenceArray_1_Type_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003A3B RID: 14907 RVA: 0x00141AD8 File Offset: 0x0013FCD8
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 1326775, RefRangeEnd = 1326791, XrefRangeStart = 1326775, XrefRangeEnd = 1326775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfoEnumerator.NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000D6F RID: 3439
		// (get) Token: 0x06003A3C RID: 14908 RVA: 0x00141B28 File Offset: 0x0013FD28
		public unsafe Object System.Collections.IEnumerator.Current
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1326791, XrefRangeEnd = 1326795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfoEnumerator.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x17000D70 RID: 3440
		// (get) Token: 0x06003A3D RID: 14909 RVA: 0x00141B80 File Offset: 0x0013FD80
		public unsafe SerializationEntry Current
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 1326798, RefRangeEnd = 1326806, XrefRangeStart = 1326795, XrefRangeEnd = 1326798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfoEnumerator.NativeMethodInfoPtr_get_Current_Public_get_SerializationEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new SerializationEntry(intPtr);
			}
		}

		// Token: 0x06003A3E RID: 14910 RVA: 0x00141BCC File Offset: 0x0013FDCC
		[CallerCount(0)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfoEnumerator.NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000D71 RID: 3441
		// (get) Token: 0x06003A3F RID: 14911 RVA: 0x00141C10 File Offset: 0x0013FE10
		public unsafe string Name
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 1326806, RefRangeEnd = 1326822, XrefRangeStart = 1326806, XrefRangeEnd = 1326806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfoEnumerator.NativeMethodInfoPtr_get_Name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000D72 RID: 3442
		// (get) Token: 0x06003A40 RID: 14912 RVA: 0x00141C5C File Offset: 0x0013FE5C
		public unsafe Object Value
		{
			[CallerCount(19)]
			[CachedScanResults(RefRangeStart = 1326822, RefRangeEnd = 1326841, XrefRangeStart = 1326822, XrefRangeEnd = 1326822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfoEnumerator.NativeMethodInfoPtr_get_Value_Public_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x17000D73 RID: 3443
		// (get) Token: 0x06003A41 RID: 14913 RVA: 0x00141CB4 File Offset: 0x0013FEB4
		public unsafe Type ObjectType
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1326841, RefRangeEnd = 1326842, XrefRangeStart = 1326841, XrefRangeEnd = 1326841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfoEnumerator.NativeMethodInfoPtr_get_ObjectType_Public_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06003A42 RID: 14914 RVA: 0x00141D0C File Offset: 0x0013FF0C
		// Note: this type is marked as 'beforefieldinit'.
		static SerializationInfoEnumerator()
		{
			Il2CppClassPointerStore<SerializationInfoEnumerator>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization", "SerializationInfoEnumerator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SerializationInfoEnumerator>.NativeClassPtr);
			SerializationInfoEnumerator.NativeFieldInfoPtr__members = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationInfoEnumerator>.NativeClassPtr, "_members");
			SerializationInfoEnumerator.NativeFieldInfoPtr__data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationInfoEnumerator>.NativeClassPtr, "_data");
			SerializationInfoEnumerator.NativeFieldInfoPtr__types = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationInfoEnumerator>.NativeClassPtr, "_types");
			SerializationInfoEnumerator.NativeFieldInfoPtr__numItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationInfoEnumerator>.NativeClassPtr, "_numItems");
			SerializationInfoEnumerator.NativeFieldInfoPtr__currItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationInfoEnumerator>.NativeClassPtr, "_currItem");
			SerializationInfoEnumerator.NativeFieldInfoPtr__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationInfoEnumerator>.NativeClassPtr, "_current");
			SerializationInfoEnumerator.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStringArray_Il2CppReferenceArray_1_Object_Il2CppReferenceArray_1_Type_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfoEnumerator>.NativeClassPtr, 100671355);
			SerializationInfoEnumerator.NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfoEnumerator>.NativeClassPtr, 100671356);
			SerializationInfoEnumerator.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfoEnumerator>.NativeClassPtr, 100671357);
			SerializationInfoEnumerator.NativeMethodInfoPtr_get_Current_Public_get_SerializationEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfoEnumerator>.NativeClassPtr, 100671358);
			SerializationInfoEnumerator.NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfoEnumerator>.NativeClassPtr, 100671359);
			SerializationInfoEnumerator.NativeMethodInfoPtr_get_Name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfoEnumerator>.NativeClassPtr, 100671360);
			SerializationInfoEnumerator.NativeMethodInfoPtr_get_Value_Public_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfoEnumerator>.NativeClassPtr, 100671361);
			SerializationInfoEnumerator.NativeMethodInfoPtr_get_ObjectType_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfoEnumerator>.NativeClassPtr, 100671362);
		}

		// Token: 0x06003A43 RID: 14915 RVA: 0x0000215C File Offset: 0x0000035C
		public SerializationInfoEnumerator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D69 RID: 3433
		// (get) Token: 0x06003A44 RID: 14916 RVA: 0x00141E54 File Offset: 0x00140054
		// (set) Token: 0x06003A45 RID: 14917 RVA: 0x00141E88 File Offset: 0x00140088
		public unsafe Il2CppStringArray _members
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationInfoEnumerator.NativeFieldInfoPtr__members);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationInfoEnumerator.NativeFieldInfoPtr__members), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D6A RID: 3434
		// (get) Token: 0x06003A46 RID: 14918 RVA: 0x00141EB0 File Offset: 0x001400B0
		// (set) Token: 0x06003A47 RID: 14919 RVA: 0x00141EE4 File Offset: 0x001400E4
		public unsafe Il2CppReferenceArray<Object> _data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationInfoEnumerator.NativeFieldInfoPtr__data);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationInfoEnumerator.NativeFieldInfoPtr__data), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D6B RID: 3435
		// (get) Token: 0x06003A48 RID: 14920 RVA: 0x00141F0C File Offset: 0x0014010C
		// (set) Token: 0x06003A49 RID: 14921 RVA: 0x00141F40 File Offset: 0x00140140
		public unsafe Il2CppReferenceArray<Type> _types
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationInfoEnumerator.NativeFieldInfoPtr__types);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationInfoEnumerator.NativeFieldInfoPtr__types), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D6C RID: 3436
		// (get) Token: 0x06003A4A RID: 14922 RVA: 0x00141F68 File Offset: 0x00140168
		// (set) Token: 0x06003A4B RID: 14923 RVA: 0x00141F90 File Offset: 0x00140190
		public unsafe int _numItems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationInfoEnumerator.NativeFieldInfoPtr__numItems);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationInfoEnumerator.NativeFieldInfoPtr__numItems)) = value;
			}
		}

		// Token: 0x17000D6D RID: 3437
		// (get) Token: 0x06003A4C RID: 14924 RVA: 0x00141FB4 File Offset: 0x001401B4
		// (set) Token: 0x06003A4D RID: 14925 RVA: 0x00141FDC File Offset: 0x001401DC
		public unsafe int _currItem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationInfoEnumerator.NativeFieldInfoPtr__currItem);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationInfoEnumerator.NativeFieldInfoPtr__currItem)) = value;
			}
		}

		// Token: 0x17000D6E RID: 3438
		// (get) Token: 0x06003A4E RID: 14926 RVA: 0x00142000 File Offset: 0x00140200
		// (set) Token: 0x06003A4F RID: 14927 RVA: 0x00142028 File Offset: 0x00140228
		public unsafe bool _current
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationInfoEnumerator.NativeFieldInfoPtr__current);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationInfoEnumerator.NativeFieldInfoPtr__current)) = value;
			}
		}

		// Token: 0x04003199 RID: 12697
		private static readonly IntPtr NativeFieldInfoPtr__members;

		// Token: 0x0400319A RID: 12698
		private static readonly IntPtr NativeFieldInfoPtr__data;

		// Token: 0x0400319B RID: 12699
		private static readonly IntPtr NativeFieldInfoPtr__types;

		// Token: 0x0400319C RID: 12700
		private static readonly IntPtr NativeFieldInfoPtr__numItems;

		// Token: 0x0400319D RID: 12701
		private static readonly IntPtr NativeFieldInfoPtr__currItem;

		// Token: 0x0400319E RID: 12702
		private static readonly IntPtr NativeFieldInfoPtr__current;

		// Token: 0x0400319F RID: 12703
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStringArray_Il2CppReferenceArray_1_Object_Il2CppReferenceArray_1_Type_Int32_0;

		// Token: 0x040031A0 RID: 12704
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x040031A1 RID: 12705
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x040031A2 RID: 12706
		private static readonly IntPtr NativeMethodInfoPtr_get_Current_Public_get_SerializationEntry_0;

		// Token: 0x040031A3 RID: 12707
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Virtual_Final_New_Void_0;

		// Token: 0x040031A4 RID: 12708
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_get_String_0;

		// Token: 0x040031A5 RID: 12709
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_Object_0;

		// Token: 0x040031A6 RID: 12710
		private static readonly IntPtr NativeMethodInfoPtr_get_ObjectType_Public_get_Type_0;
	}
}
