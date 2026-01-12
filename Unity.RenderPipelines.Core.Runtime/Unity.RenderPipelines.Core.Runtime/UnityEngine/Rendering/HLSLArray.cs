using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x02000111 RID: 273
	public class HLSLArray : Attribute
	{
		// Token: 0x06000CF6 RID: 3318 RVA: 0x0003D680 File Offset: 0x0003B880
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 869100, RefRangeEnd = 869104, XrefRangeStart = 869100, XrefRangeEnd = 869104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HLSLArray(int arraySize, Type elementType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HLSLArray>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref arraySize;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(elementType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HLSLArray.NativeMethodInfoPtr__ctor_Public_Void_Int32_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CF7 RID: 3319 RVA: 0x0003D6F8 File Offset: 0x0003B8F8
		// Note: this type is marked as 'beforefieldinit'.
		static HLSLArray()
		{
			Il2CppClassPointerStore<HLSLArray>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "HLSLArray");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HLSLArray>.NativeClassPtr);
			HLSLArray.NativeFieldInfoPtr_arraySize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HLSLArray>.NativeClassPtr, "arraySize");
			HLSLArray.NativeFieldInfoPtr_elementType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HLSLArray>.NativeClassPtr, "elementType");
			HLSLArray.NativeMethodInfoPtr__ctor_Public_Void_Int32_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HLSLArray>.NativeClassPtr, 100664599);
		}

		// Token: 0x06000CF8 RID: 3320 RVA: 0x000020D4 File Offset: 0x000002D4
		public HLSLArray(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06000CF9 RID: 3321 RVA: 0x0003D764 File Offset: 0x0003B964
		// (set) Token: 0x06000CFA RID: 3322 RVA: 0x0003D78C File Offset: 0x0003B98C
		public unsafe int arraySize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HLSLArray.NativeFieldInfoPtr_arraySize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HLSLArray.NativeFieldInfoPtr_arraySize)) = value;
			}
		}

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06000CFB RID: 3323 RVA: 0x0003D7B0 File Offset: 0x0003B9B0
		// (set) Token: 0x06000CFC RID: 3324 RVA: 0x0003D7E4 File Offset: 0x0003B9E4
		public unsafe Type elementType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HLSLArray.NativeFieldInfoPtr_elementType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HLSLArray.NativeFieldInfoPtr_elementType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000968 RID: 2408
		private static readonly IntPtr NativeFieldInfoPtr_arraySize;

		// Token: 0x04000969 RID: 2409
		private static readonly IntPtr NativeFieldInfoPtr_elementType;

		// Token: 0x0400096A RID: 2410
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Type_0;
	}
}
