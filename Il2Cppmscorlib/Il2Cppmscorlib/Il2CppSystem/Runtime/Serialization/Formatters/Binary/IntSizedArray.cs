using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200050F RID: 1295
	[Serializable]
	public sealed class IntSizedArray : Object
	{
		// Token: 0x060040A4 RID: 16548 RVA: 0x001600E8 File Offset: 0x0015E2E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1333849, XrefRangeEnd = 1333857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IntSizedArray()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IntSizedArray>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IntSizedArray.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060040A5 RID: 16549 RVA: 0x00160134 File Offset: 0x0015E334
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1333857, XrefRangeEnd = 1333874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IntSizedArray(IntSizedArray sizedArray)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IntSizedArray>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sizedArray);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IntSizedArray.NativeMethodInfoPtr__ctor_Private_Void_IntSizedArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060040A6 RID: 16550 RVA: 0x00160198 File Offset: 0x0015E398
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1333874, XrefRangeEnd = 1333893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IntSizedArray.NativeMethodInfoPtr_Clone_Public_Virtual_Final_New_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x17000F6B RID: 3947
		public unsafe int this[int index]
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IntSizedArray.NativeMethodInfoPtr_get_Item_Internal_get_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1333893, XrefRangeEnd = 1333894, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IntSizedArray.NativeMethodInfoPtr_set_Item_Internal_set_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060040A9 RID: 16553 RVA: 0x001602BC File Offset: 0x0015E4BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1333911, RefRangeEnd = 1333912, XrefRangeStart = 1333894, XrefRangeEnd = 1333911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void IncreaseCapacity(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IntSizedArray.NativeMethodInfoPtr_IncreaseCapacity_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060040AA RID: 16554 RVA: 0x00160310 File Offset: 0x0015E510
		// Note: this type is marked as 'beforefieldinit'.
		static IntSizedArray()
		{
			Il2CppClassPointerStore<IntSizedArray>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization.Formatters.Binary", "IntSizedArray");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IntSizedArray>.NativeClassPtr);
			IntSizedArray.NativeFieldInfoPtr_objects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IntSizedArray>.NativeClassPtr, "objects");
			IntSizedArray.NativeFieldInfoPtr_negObjects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IntSizedArray>.NativeClassPtr, "negObjects");
			IntSizedArray.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IntSizedArray>.NativeClassPtr, 100671966);
			IntSizedArray.NativeMethodInfoPtr__ctor_Private_Void_IntSizedArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IntSizedArray>.NativeClassPtr, 100671967);
			IntSizedArray.NativeMethodInfoPtr_Clone_Public_Virtual_Final_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IntSizedArray>.NativeClassPtr, 100671968);
			IntSizedArray.NativeMethodInfoPtr_get_Item_Internal_get_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IntSizedArray>.NativeClassPtr, 100671969);
			IntSizedArray.NativeMethodInfoPtr_set_Item_Internal_set_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IntSizedArray>.NativeClassPtr, 100671970);
			IntSizedArray.NativeMethodInfoPtr_IncreaseCapacity_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IntSizedArray>.NativeClassPtr, 100671971);
		}

		// Token: 0x060040AB RID: 16555 RVA: 0x0000215C File Offset: 0x0000035C
		public IntSizedArray(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000F69 RID: 3945
		// (get) Token: 0x060040AC RID: 16556 RVA: 0x001603E0 File Offset: 0x0015E5E0
		// (set) Token: 0x060040AD RID: 16557 RVA: 0x00160414 File Offset: 0x0015E614
		public unsafe Il2CppStructArray<int> objects
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntSizedArray.NativeFieldInfoPtr_objects);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntSizedArray.NativeFieldInfoPtr_objects), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F6A RID: 3946
		// (get) Token: 0x060040AE RID: 16558 RVA: 0x0016043C File Offset: 0x0015E63C
		// (set) Token: 0x060040AF RID: 16559 RVA: 0x00160470 File Offset: 0x0015E670
		public unsafe Il2CppStructArray<int> negObjects
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntSizedArray.NativeFieldInfoPtr_negObjects);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntSizedArray.NativeFieldInfoPtr_negObjects), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400362B RID: 13867
		private static readonly IntPtr NativeFieldInfoPtr_objects;

		// Token: 0x0400362C RID: 13868
		private static readonly IntPtr NativeFieldInfoPtr_negObjects;

		// Token: 0x0400362D RID: 13869
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400362E RID: 13870
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_IntSizedArray_0;

		// Token: 0x0400362F RID: 13871
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_Virtual_Final_New_Object_0;

		// Token: 0x04003630 RID: 13872
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Internal_get_Int32_Int32_0;

		// Token: 0x04003631 RID: 13873
		private static readonly IntPtr NativeMethodInfoPtr_set_Item_Internal_set_Void_Int32_Int32_0;

		// Token: 0x04003632 RID: 13874
		private static readonly IntPtr NativeMethodInfoPtr_IncreaseCapacity_Internal_Void_Int32_0;
	}
}
