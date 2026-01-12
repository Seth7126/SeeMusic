using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x0200026E RID: 622
	public sealed class SparselyPopulatedArrayAddInfo<T> : ValueType where T : class
	{
		// Token: 0x06001E2C RID: 7724 RVA: 0x000B31AC File Offset: 0x000B13AC
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 560081, RefRangeEnd = 560105, XrefRangeStart = 560081, XrefRangeEnd = 560105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SparselyPopulatedArrayAddInfo(SparselyPopulatedArrayFragment<T> source, int index)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SparselyPopulatedArrayAddInfo<T>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SparselyPopulatedArrayAddInfo<T>.NativeMethodInfoPtr__ctor_Internal_Void_SparselyPopulatedArrayFragment_1_T_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x06001E2D RID: 7725 RVA: 0x000B3228 File Offset: 0x000B1428
		public unsafe SparselyPopulatedArrayFragment<T> Source
		{
			[CallerCount(88)]
			[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SparselyPopulatedArrayAddInfo<T>.NativeMethodInfoPtr_get_Source_Internal_get_SparselyPopulatedArrayFragment_1_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SparselyPopulatedArrayFragment<T>>(intPtr3) : null;
			}
		}

		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x06001E2E RID: 7726 RVA: 0x000B3284 File Offset: 0x000B1484
		public unsafe int Index
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SparselyPopulatedArrayAddInfo<T>.NativeMethodInfoPtr_get_Index_Internal_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001E2F RID: 7727 RVA: 0x000B32DC File Offset: 0x000B14DC
		// Note: this type is marked as 'beforefieldinit'.
		static SparselyPopulatedArrayAddInfo()
		{
			Il2CppClassPointerStore<SparselyPopulatedArrayAddInfo<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "SparselyPopulatedArrayAddInfo`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SparselyPopulatedArrayAddInfo<T>>.NativeClassPtr);
			SparselyPopulatedArrayAddInfo<T>.NativeFieldInfoPtr__source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SparselyPopulatedArrayAddInfo<T>>.NativeClassPtr, "_source");
			SparselyPopulatedArrayAddInfo<T>.NativeFieldInfoPtr__index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SparselyPopulatedArrayAddInfo<T>>.NativeClassPtr, "_index");
			SparselyPopulatedArrayAddInfo<T>.NativeMethodInfoPtr__ctor_Internal_Void_SparselyPopulatedArrayFragment_1_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SparselyPopulatedArrayAddInfo<T>>.NativeClassPtr, 100667918);
			SparselyPopulatedArrayAddInfo<T>.NativeMethodInfoPtr_get_Source_Internal_get_SparselyPopulatedArrayFragment_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SparselyPopulatedArrayAddInfo<T>>.NativeClassPtr, 100667919);
			SparselyPopulatedArrayAddInfo<T>.NativeMethodInfoPtr_get_Index_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SparselyPopulatedArrayAddInfo<T>>.NativeClassPtr, 100667920);
		}

		// Token: 0x06001E30 RID: 7728 RVA: 0x00007B0B File Offset: 0x00005D0B
		public SparselyPopulatedArrayAddInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001E31 RID: 7729 RVA: 0x000B33AB File Offset: 0x000B15AB
		public SparselyPopulatedArrayAddInfo()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SparselyPopulatedArrayAddInfo<T>>.NativeClassPtr))
		{
		}

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x06001E32 RID: 7730 RVA: 0x000B33C0 File Offset: 0x000B15C0
		// (set) Token: 0x06001E33 RID: 7731 RVA: 0x000B33F4 File Offset: 0x000B15F4
		public unsafe SparselyPopulatedArrayFragment<T> _source
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SparselyPopulatedArrayAddInfo<T>.NativeFieldInfoPtr__source);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SparselyPopulatedArrayFragment<T>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SparselyPopulatedArrayAddInfo<T>.NativeFieldInfoPtr__source), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x06001E34 RID: 7732 RVA: 0x000B341C File Offset: 0x000B161C
		// (set) Token: 0x06001E35 RID: 7733 RVA: 0x000B3444 File Offset: 0x000B1644
		public unsafe int _index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SparselyPopulatedArrayAddInfo<T>.NativeFieldInfoPtr__index);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SparselyPopulatedArrayAddInfo<T>.NativeFieldInfoPtr__index)) = value;
			}
		}

		// Token: 0x04001D5B RID: 7515
		private static readonly IntPtr NativeFieldInfoPtr__source;

		// Token: 0x04001D5C RID: 7516
		private static readonly IntPtr NativeFieldInfoPtr__index;

		// Token: 0x04001D5D RID: 7517
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_SparselyPopulatedArrayFragment_1_T_Int32_0;

		// Token: 0x04001D5E RID: 7518
		private static readonly IntPtr NativeMethodInfoPtr_get_Source_Internal_get_SparselyPopulatedArrayFragment_1_T_0;

		// Token: 0x04001D5F RID: 7519
		private static readonly IntPtr NativeMethodInfoPtr_get_Index_Internal_get_Int32_0;
	}
}
