using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Il2CppMono
{
	// Token: 0x02000038 RID: 56
	[StructLayout(2)]
	public struct RuntimeGPtrArrayHandle
	{
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x000071C4 File Offset: 0x000053C4
		public unsafe int Length
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 1187083, RefRangeEnd = 1187090, XrefRangeStart = 1187083, XrefRangeEnd = 1187083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeGPtrArrayHandle.NativeMethodInfoPtr_get_Length_Internal_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000010 RID: 16
		public unsafe IntPtr this[int i]
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 1187091, RefRangeEnd = 1187099, XrefRangeStart = 1187090, XrefRangeEnd = 1187091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref i;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeGPtrArrayHandle.NativeMethodInfoPtr_get_Item_Internal_get_IntPtr_Int32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x0000725C File Offset: 0x0000545C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1187099, RefRangeEnd = 1187101, XrefRangeStart = 1187099, XrefRangeEnd = 1187099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IntPtr Lookup(int i)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeGPtrArrayHandle.NativeMethodInfoPtr_Lookup_Internal_IntPtr_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x000072B0 File Offset: 0x000054B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1187101, XrefRangeEnd = 1187102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GPtrArrayFree(RuntimeStructs.GPtrArray* value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeGPtrArrayHandle.NativeMethodInfoPtr_GPtrArrayFree_Private_Static_Void_ptr_GPtrArray_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x000072FC File Offset: 0x000054FC
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 1187103, RefRangeEnd = 1187117, XrefRangeStart = 1187102, XrefRangeEnd = 1187103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DestroyAndFree(ref RuntimeGPtrArrayHandle h)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &h;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeGPtrArrayHandle.NativeMethodInfoPtr_DestroyAndFree_Internal_Static_Void_byref_RuntimeGPtrArrayHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00007344 File Offset: 0x00005544
		// Note: this type is marked as 'beforefieldinit'.
		static RuntimeGPtrArrayHandle()
		{
			Il2CppClassPointerStore<RuntimeGPtrArrayHandle>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Mono", "RuntimeGPtrArrayHandle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RuntimeGPtrArrayHandle>.NativeClassPtr);
			RuntimeGPtrArrayHandle.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeGPtrArrayHandle>.NativeClassPtr, "value");
			RuntimeGPtrArrayHandle.NativeMethodInfoPtr_get_Length_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeGPtrArrayHandle>.NativeClassPtr, 100663418);
			RuntimeGPtrArrayHandle.NativeMethodInfoPtr_get_Item_Internal_get_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeGPtrArrayHandle>.NativeClassPtr, 100663419);
			RuntimeGPtrArrayHandle.NativeMethodInfoPtr_Lookup_Internal_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeGPtrArrayHandle>.NativeClassPtr, 100663420);
			RuntimeGPtrArrayHandle.NativeMethodInfoPtr_GPtrArrayFree_Private_Static_Void_ptr_GPtrArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeGPtrArrayHandle>.NativeClassPtr, 100663421);
			RuntimeGPtrArrayHandle.NativeMethodInfoPtr_DestroyAndFree_Internal_Static_Void_byref_RuntimeGPtrArrayHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeGPtrArrayHandle>.NativeClassPtr, 100663422);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x000073EC File Offset: 0x000055EC
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RuntimeGPtrArrayHandle>.NativeClassPtr, ref this));
		}

		// Token: 0x040001E1 RID: 481
		private static readonly IntPtr NativeFieldInfoPtr_value;

		// Token: 0x040001E2 RID: 482
		private static readonly IntPtr NativeMethodInfoPtr_get_Length_Internal_get_Int32_0;

		// Token: 0x040001E3 RID: 483
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Internal_get_IntPtr_Int32_0;

		// Token: 0x040001E4 RID: 484
		private static readonly IntPtr NativeMethodInfoPtr_Lookup_Internal_IntPtr_Int32_0;

		// Token: 0x040001E5 RID: 485
		private static readonly IntPtr NativeMethodInfoPtr_GPtrArrayFree_Private_Static_Void_ptr_GPtrArray_0;

		// Token: 0x040001E6 RID: 486
		private static readonly IntPtr NativeMethodInfoPtr_DestroyAndFree_Internal_Static_Void_byref_RuntimeGPtrArrayHandle_0;

		// Token: 0x040001E7 RID: 487
		[FieldOffset(0)]
		public IntPtr value;
	}
}
