using System;
using System.Reflection;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Il2CppSystem.Collections.Generic
{
	// Token: 0x02000377 RID: 887
	[DefaultMember("Item")]
	public sealed class ArrayBuilder<T> : ValueType
	{
		// Token: 0x06001D9A RID: 7578 RVA: 0x000A6128 File Offset: 0x000A4328
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 877225, RefRangeEnd = 877230, XrefRangeStart = 877221, XrefRangeEnd = 877225, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ArrayBuilder(int capacity)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ArrayBuilder<T>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref capacity;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArrayBuilder<T>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001D9B RID: 7579 RVA: 0x000A618C File Offset: 0x000A438C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 877237, RefRangeEnd = 877238, XrefRangeStart = 877230, XrefRangeEnd = 877237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppArrayBase<T> ToArray()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArrayBuilder<T>.NativeMethodInfoPtr_ToArray_Public_Il2CppArrayBase_1_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
		}

		// Token: 0x06001D9C RID: 7580 RVA: 0x000A61DC File Offset: 0x000A43DC
		[CallerCount(30)]
		[CachedScanResults(RefRangeStart = 877241, RefRangeEnd = 877271, XrefRangeStart = 877238, XrefRangeEnd = 877241, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UncheckedAdd(T item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = item;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref item;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ArrayBuilder<T>.NativeMethodInfoPtr_UncheckedAdd_Public_Void_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x06001D9D RID: 7581 RVA: 0x000A6278 File Offset: 0x000A4478
		// Note: this type is marked as 'beforefieldinit'.
		static ArrayBuilder()
		{
			Il2CppClassPointerStore<ArrayBuilder<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("System.Core.dll", "System.Collections.Generic", "ArrayBuilder`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ArrayBuilder<T>>.NativeClassPtr);
			ArrayBuilder<T>.NativeFieldInfoPtr__array = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ArrayBuilder<T>>.NativeClassPtr, "_array");
			ArrayBuilder<T>.NativeFieldInfoPtr__count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ArrayBuilder<T>>.NativeClassPtr, "_count");
			ArrayBuilder<T>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArrayBuilder<T>>.NativeClassPtr, 100666977);
			ArrayBuilder<T>.NativeMethodInfoPtr_ToArray_Public_Il2CppArrayBase_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArrayBuilder<T>>.NativeClassPtr, 100666978);
			ArrayBuilder<T>.NativeMethodInfoPtr_UncheckedAdd_Public_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArrayBuilder<T>>.NativeClassPtr, 100666979);
		}

		// Token: 0x06001D9E RID: 7582 RVA: 0x0001C4B6 File Offset: 0x0001A6B6
		public ArrayBuilder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001D9F RID: 7583 RVA: 0x000A6347 File Offset: 0x000A4547
		public ArrayBuilder()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ArrayBuilder<T>>.NativeClassPtr))
		{
		}

		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x06001DA0 RID: 7584 RVA: 0x000A635C File Offset: 0x000A455C
		// (set) Token: 0x06001DA1 RID: 7585 RVA: 0x000A6385 File Offset: 0x000A4585
		public unsafe Il2CppArrayBase<T> _array
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ArrayBuilder<T>.NativeFieldInfoPtr__array);
				return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ArrayBuilder<T>.NativeFieldInfoPtr__array), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x06001DA2 RID: 7586 RVA: 0x000A63AC File Offset: 0x000A45AC
		// (set) Token: 0x06001DA3 RID: 7587 RVA: 0x000A63D4 File Offset: 0x000A45D4
		public unsafe int _count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ArrayBuilder<T>.NativeFieldInfoPtr__count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ArrayBuilder<T>.NativeFieldInfoPtr__count)) = value;
			}
		}

		// Token: 0x0400142A RID: 5162
		private static readonly IntPtr NativeFieldInfoPtr__array;

		// Token: 0x0400142B RID: 5163
		private static readonly IntPtr NativeFieldInfoPtr__count;

		// Token: 0x0400142C RID: 5164
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x0400142D RID: 5165
		private static readonly IntPtr NativeMethodInfoPtr_ToArray_Public_Il2CppArrayBase_1_T_0;

		// Token: 0x0400142E RID: 5166
		private static readonly IntPtr NativeMethodInfoPtr_UncheckedAdd_Public_Void_T_0;
	}
}
