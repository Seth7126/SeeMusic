using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Buffers
{
	// Token: 0x02000748 RID: 1864
	public class ArrayPool<T> : Object
	{
		// Token: 0x17001740 RID: 5952
		// (get) Token: 0x06005B86 RID: 23430 RVA: 0x001F2F08 File Offset: 0x001F1108
		public unsafe static ArrayPool<T> Shared
		{
			[CallerCount(93)]
			[CachedScanResults(RefRangeStart = 649425, RefRangeEnd = 649518, XrefRangeStart = 649425, XrefRangeEnd = 649518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArrayPool<T>.NativeMethodInfoPtr_get_Shared_Public_Static_get_ArrayPool_1_T_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArrayPool<T>>(intPtr3) : null;
			}
		}

		// Token: 0x06005B87 RID: 23431 RVA: 0x001F2F50 File Offset: 0x001F1150
		[CallerCount(0)]
		public unsafe virtual Il2CppArrayBase<T> Rent(int minimumLength)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref minimumLength;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ArrayPool<T>.NativeMethodInfoPtr_Rent_Public_Abstract_Virtual_New_Il2CppArrayBase_1_T_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
			}
		}

		// Token: 0x06005B88 RID: 23432 RVA: 0x001F2FB8 File Offset: 0x001F11B8
		[CallerCount(0)]
		public unsafe virtual void Return(Il2CppArrayBase<T> array, bool clearArray = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearArray;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ArrayPool<T>.NativeMethodInfoPtr_Return_Public_Abstract_Virtual_New_Void_Il2CppArrayBase_1_T_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005B89 RID: 23433 RVA: 0x001F3030 File Offset: 0x001F1230
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ArrayPool()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ArrayPool<T>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArrayPool<T>.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005B8A RID: 23434 RVA: 0x001F307C File Offset: 0x001F127C
		// Note: this type is marked as 'beforefieldinit'.
		static ArrayPool()
		{
			Il2CppClassPointerStore<ArrayPool<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Buffers", "ArrayPool`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ArrayPool<T>>.NativeClassPtr);
			ArrayPool<T>.NativeFieldInfoPtr_field_Private_Static_ArrayPool_1_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ArrayPool<T>>.NativeClassPtr, "<Shared>k__BackingField");
			ArrayPool<T>.NativeMethodInfoPtr_get_Shared_Public_Static_get_ArrayPool_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArrayPool<T>>.NativeClassPtr, 100675584);
			ArrayPool<T>.NativeMethodInfoPtr_Rent_Public_Abstract_Virtual_New_Il2CppArrayBase_1_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArrayPool<T>>.NativeClassPtr, 100675585);
			ArrayPool<T>.NativeMethodInfoPtr_Return_Public_Abstract_Virtual_New_Void_Il2CppArrayBase_1_T_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArrayPool<T>>.NativeClassPtr, 100675586);
			ArrayPool<T>.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArrayPool<T>>.NativeClassPtr, 100675587);
		}

		// Token: 0x06005B8B RID: 23435 RVA: 0x0000215C File Offset: 0x0000035C
		public ArrayPool(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700173F RID: 5951
		// (get) Token: 0x06005B8C RID: 23436 RVA: 0x001F314C File Offset: 0x001F134C
		// (set) Token: 0x06005B8D RID: 23437 RVA: 0x001F3177 File Offset: 0x001F1377
		public unsafe static ArrayPool<T> field_Private_Static_ArrayPool_1_T_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ArrayPool<T>.NativeFieldInfoPtr_field_Private_Static_ArrayPool_1_T_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayPool<T>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ArrayPool<T>.NativeFieldInfoPtr_field_Private_Static_ArrayPool_1_T_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04004C85 RID: 19589
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_ArrayPool_1_T_0;

		// Token: 0x04004C86 RID: 19590
		private static readonly IntPtr NativeMethodInfoPtr_get_Shared_Public_Static_get_ArrayPool_1_T_0;

		// Token: 0x04004C87 RID: 19591
		private static readonly IntPtr NativeMethodInfoPtr_Rent_Public_Abstract_Virtual_New_Il2CppArrayBase_1_T_Int32_0;

		// Token: 0x04004C88 RID: 19592
		private static readonly IntPtr NativeMethodInfoPtr_Return_Public_Abstract_Virtual_New_Void_Il2CppArrayBase_1_T_Boolean_0;

		// Token: 0x04004C89 RID: 19593
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
