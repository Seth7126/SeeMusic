using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem
{
	// Token: 0x020001C5 RID: 453
	public sealed class ByReference<T> : ValueType
	{
		// Token: 0x060015AF RID: 5551 RVA: 0x00085AA8 File Offset: 0x00083CA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1274887, XrefRangeEnd = 1274929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ByReference(ref T value)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ByReference<T>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(value);
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ByReference<T>.NativeMethodInfoPtr__ctor_Public_Void_byref_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				value = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr4, false, false));
			}
		}

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x060015B0 RID: 5552 RVA: 0x00085B34 File Offset: 0x00083D34
		public unsafe ref T Value
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1274929, XrefRangeEnd = 1274947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ByReference<T>.NativeMethodInfoPtr_get_Value_Public_get_byref_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ref T>(intPtr3) : null;
			}
		}

		// Token: 0x060015B1 RID: 5553 RVA: 0x00085B90 File Offset: 0x00083D90
		// Note: this type is marked as 'beforefieldinit'.
		static ByReference()
		{
			Il2CppClassPointerStore<ByReference<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "ByReference`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ByReference<T>>.NativeClassPtr);
			ByReference<T>.NativeFieldInfoPtr__value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ByReference<T>>.NativeClassPtr, "_value");
			ByReference<T>.NativeMethodInfoPtr__ctor_Public_Void_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ByReference<T>>.NativeClassPtr, 100666738);
			ByReference<T>.NativeMethodInfoPtr_get_Value_Public_get_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ByReference<T>>.NativeClassPtr, 100666739);
		}

		// Token: 0x060015B2 RID: 5554 RVA: 0x00007B0B File Offset: 0x00005D0B
		public ByReference(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060015B3 RID: 5555 RVA: 0x00085C37 File Offset: 0x00083E37
		public ByReference()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ByReference<T>>.NativeClassPtr))
		{
		}

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x060015B4 RID: 5556 RVA: 0x00085C4C File Offset: 0x00083E4C
		// (set) Token: 0x060015B5 RID: 5557 RVA: 0x00085C74 File Offset: 0x00083E74
		public unsafe IntPtr _value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ByReference<T>.NativeFieldInfoPtr__value);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ByReference<T>.NativeFieldInfoPtr__value)) = value;
			}
		}

		// Token: 0x0400140D RID: 5133
		private static readonly IntPtr NativeFieldInfoPtr__value;

		// Token: 0x0400140E RID: 5134
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_byref_T_0;

		// Token: 0x0400140F RID: 5135
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_byref_T_0;
	}
}
