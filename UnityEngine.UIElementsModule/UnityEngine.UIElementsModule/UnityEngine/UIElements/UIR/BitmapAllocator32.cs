using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x0200032E RID: 814
	public sealed class BitmapAllocator32 : ValueType
	{
		// Token: 0x06002AF2 RID: 10994 RVA: 0x000C9510 File Offset: 0x000C7710
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 668270, RefRangeEnd = 668275, XrefRangeStart = 668253, XrefRangeEnd = 668270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Construct(int pageHeight, int entryWidth = 1, int entryHeight = 1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pageHeight;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref entryWidth;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref entryHeight;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitmapAllocator32.NativeMethodInfoPtr_Construct_Public_Void_Int32_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002AF3 RID: 10995 RVA: 0x000C9590 File Offset: 0x000C7790
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 668282, RefRangeEnd = 668287, XrefRangeStart = 668275, XrefRangeEnd = 668282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ForceFirstAlloc(ushort firstPageX, ushort firstPageY)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref firstPageX;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref firstPageY;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitmapAllocator32.NativeMethodInfoPtr_ForceFirstAlloc_Public_Void_UInt16_UInt16_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002AF4 RID: 10996 RVA: 0x000C95FC File Offset: 0x000C77FC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 668314, RefRangeEnd = 668319, XrefRangeStart = 668287, XrefRangeEnd = 668314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BMPAlloc Allocate(BaseShaderInfoStorage storage)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(storage);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitmapAllocator32.NativeMethodInfoPtr_Allocate_Public_BMPAlloc_BaseShaderInfoStorage_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002AF5 RID: 10997 RVA: 0x000C9668 File Offset: 0x000C7868
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 668336, RefRangeEnd = 668343, XrefRangeStart = 668319, XrefRangeEnd = 668336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Free(BMPAlloc alloc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref alloc;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitmapAllocator32.NativeMethodInfoPtr_Free_Public_Void_BMPAlloc_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000D6E RID: 3438
		// (get) Token: 0x06002AF6 RID: 10998 RVA: 0x000C96C4 File Offset: 0x000C78C4
		public unsafe int entryWidth
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 623728, RefRangeEnd = 623783, XrefRangeStart = 623728, XrefRangeEnd = 623783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitmapAllocator32.NativeMethodInfoPtr_get_entryWidth_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000D6F RID: 3439
		// (get) Token: 0x06002AF7 RID: 10999 RVA: 0x000C971C File Offset: 0x000C791C
		public unsafe int entryHeight
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitmapAllocator32.NativeMethodInfoPtr_get_entryHeight_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002AF8 RID: 11000 RVA: 0x000C9774 File Offset: 0x000C7974
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 668343, XrefRangeEnd = 668346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetAllocPageAtlasLocation(int page, out ushort x, out ushort y)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref page;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &x;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitmapAllocator32.NativeMethodInfoPtr_GetAllocPageAtlasLocation_Internal_Void_Int32_byref_UInt16_byref_UInt16_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002AF9 RID: 11001 RVA: 0x000C97F8 File Offset: 0x000C79F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 668346, RefRangeEnd = 668347, XrefRangeStart = 668346, XrefRangeEnd = 668346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte CountTrailingZeroes(uint val)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BitmapAllocator32.NativeMethodInfoPtr_CountTrailingZeroes_Private_Static_Byte_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002AFA RID: 11002 RVA: 0x000C984C File Offset: 0x000C7A4C
		// Note: this type is marked as 'beforefieldinit'.
		static BitmapAllocator32()
		{
			Il2CppClassPointerStore<BitmapAllocator32>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR", "BitmapAllocator32");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BitmapAllocator32>.NativeClassPtr);
			BitmapAllocator32.NativeFieldInfoPtr_m_PageHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BitmapAllocator32>.NativeClassPtr, "m_PageHeight");
			BitmapAllocator32.NativeFieldInfoPtr_m_Pages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BitmapAllocator32>.NativeClassPtr, "m_Pages");
			BitmapAllocator32.NativeFieldInfoPtr_m_AllocMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BitmapAllocator32>.NativeClassPtr, "m_AllocMap");
			BitmapAllocator32.NativeFieldInfoPtr_m_EntryWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BitmapAllocator32>.NativeClassPtr, "m_EntryWidth");
			BitmapAllocator32.NativeFieldInfoPtr_m_EntryHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BitmapAllocator32>.NativeClassPtr, "m_EntryHeight");
			BitmapAllocator32.NativeMethodInfoPtr_Construct_Public_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitmapAllocator32>.NativeClassPtr, 100668180);
			BitmapAllocator32.NativeMethodInfoPtr_ForceFirstAlloc_Public_Void_UInt16_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitmapAllocator32>.NativeClassPtr, 100668181);
			BitmapAllocator32.NativeMethodInfoPtr_Allocate_Public_BMPAlloc_BaseShaderInfoStorage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitmapAllocator32>.NativeClassPtr, 100668182);
			BitmapAllocator32.NativeMethodInfoPtr_Free_Public_Void_BMPAlloc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitmapAllocator32>.NativeClassPtr, 100668183);
			BitmapAllocator32.NativeMethodInfoPtr_get_entryWidth_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitmapAllocator32>.NativeClassPtr, 100668184);
			BitmapAllocator32.NativeMethodInfoPtr_get_entryHeight_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitmapAllocator32>.NativeClassPtr, 100668185);
			BitmapAllocator32.NativeMethodInfoPtr_GetAllocPageAtlasLocation_Internal_Void_Int32_byref_UInt16_byref_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitmapAllocator32>.NativeClassPtr, 100668186);
			BitmapAllocator32.NativeMethodInfoPtr_CountTrailingZeroes_Private_Static_Byte_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BitmapAllocator32>.NativeClassPtr, 100668187);
		}

		// Token: 0x06002AFB RID: 11003 RVA: 0x0000679C File Offset: 0x0000499C
		public BitmapAllocator32(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002AFC RID: 11004 RVA: 0x000C9980 File Offset: 0x000C7B80
		public BitmapAllocator32()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BitmapAllocator32>.NativeClassPtr))
		{
		}

		// Token: 0x17000D69 RID: 3433
		// (get) Token: 0x06002AFD RID: 11005 RVA: 0x000C9994 File Offset: 0x000C7B94
		// (set) Token: 0x06002AFE RID: 11006 RVA: 0x000C99BC File Offset: 0x000C7BBC
		public unsafe int m_PageHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BitmapAllocator32.NativeFieldInfoPtr_m_PageHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BitmapAllocator32.NativeFieldInfoPtr_m_PageHeight)) = value;
			}
		}

		// Token: 0x17000D6A RID: 3434
		// (get) Token: 0x06002AFF RID: 11007 RVA: 0x000C99E0 File Offset: 0x000C7BE0
		// (set) Token: 0x06002B00 RID: 11008 RVA: 0x000C9A14 File Offset: 0x000C7C14
		public unsafe List<BitmapAllocator32.Page> m_Pages
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BitmapAllocator32.NativeFieldInfoPtr_m_Pages);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<BitmapAllocator32.Page>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BitmapAllocator32.NativeFieldInfoPtr_m_Pages), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D6B RID: 3435
		// (get) Token: 0x06002B01 RID: 11009 RVA: 0x000C9A3C File Offset: 0x000C7C3C
		// (set) Token: 0x06002B02 RID: 11010 RVA: 0x000C9A70 File Offset: 0x000C7C70
		public unsafe List<uint> m_AllocMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BitmapAllocator32.NativeFieldInfoPtr_m_AllocMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<uint>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BitmapAllocator32.NativeFieldInfoPtr_m_AllocMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D6C RID: 3436
		// (get) Token: 0x06002B03 RID: 11011 RVA: 0x000C9A98 File Offset: 0x000C7C98
		// (set) Token: 0x06002B04 RID: 11012 RVA: 0x000C9AC0 File Offset: 0x000C7CC0
		public unsafe int m_EntryWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BitmapAllocator32.NativeFieldInfoPtr_m_EntryWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BitmapAllocator32.NativeFieldInfoPtr_m_EntryWidth)) = value;
			}
		}

		// Token: 0x17000D6D RID: 3437
		// (get) Token: 0x06002B05 RID: 11013 RVA: 0x000C9AE4 File Offset: 0x000C7CE4
		// (set) Token: 0x06002B06 RID: 11014 RVA: 0x000C9B0C File Offset: 0x000C7D0C
		public unsafe int m_EntryHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BitmapAllocator32.NativeFieldInfoPtr_m_EntryHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BitmapAllocator32.NativeFieldInfoPtr_m_EntryHeight)) = value;
			}
		}

		// Token: 0x04001DFD RID: 7677
		private static readonly IntPtr NativeFieldInfoPtr_m_PageHeight;

		// Token: 0x04001DFE RID: 7678
		private static readonly IntPtr NativeFieldInfoPtr_m_Pages;

		// Token: 0x04001DFF RID: 7679
		private static readonly IntPtr NativeFieldInfoPtr_m_AllocMap;

		// Token: 0x04001E00 RID: 7680
		private static readonly IntPtr NativeFieldInfoPtr_m_EntryWidth;

		// Token: 0x04001E01 RID: 7681
		private static readonly IntPtr NativeFieldInfoPtr_m_EntryHeight;

		// Token: 0x04001E02 RID: 7682
		private static readonly IntPtr NativeMethodInfoPtr_Construct_Public_Void_Int32_Int32_Int32_0;

		// Token: 0x04001E03 RID: 7683
		private static readonly IntPtr NativeMethodInfoPtr_ForceFirstAlloc_Public_Void_UInt16_UInt16_0;

		// Token: 0x04001E04 RID: 7684
		private static readonly IntPtr NativeMethodInfoPtr_Allocate_Public_BMPAlloc_BaseShaderInfoStorage_0;

		// Token: 0x04001E05 RID: 7685
		private static readonly IntPtr NativeMethodInfoPtr_Free_Public_Void_BMPAlloc_0;

		// Token: 0x04001E06 RID: 7686
		private static readonly IntPtr NativeMethodInfoPtr_get_entryWidth_Public_get_Int32_0;

		// Token: 0x04001E07 RID: 7687
		private static readonly IntPtr NativeMethodInfoPtr_get_entryHeight_Public_get_Int32_0;

		// Token: 0x04001E08 RID: 7688
		private static readonly IntPtr NativeMethodInfoPtr_GetAllocPageAtlasLocation_Internal_Void_Int32_byref_UInt16_byref_UInt16_0;

		// Token: 0x04001E09 RID: 7689
		private static readonly IntPtr NativeMethodInfoPtr_CountTrailingZeroes_Private_Static_Byte_UInt32_0;

		// Token: 0x04001E0A RID: 7690
		public const int kPageWidth = 32;

		// Token: 0x0200032F RID: 815
		[StructLayout(2)]
		public struct Page
		{
			// Token: 0x06002B07 RID: 11015 RVA: 0x000C9B30 File Offset: 0x000C7D30
			// Note: this type is marked as 'beforefieldinit'.
			static Page()
			{
				Il2CppClassPointerStore<BitmapAllocator32.Page>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BitmapAllocator32>.NativeClassPtr, "Page");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BitmapAllocator32.Page>.NativeClassPtr);
				BitmapAllocator32.Page.NativeFieldInfoPtr_x = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BitmapAllocator32.Page>.NativeClassPtr, "x");
				BitmapAllocator32.Page.NativeFieldInfoPtr_y = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BitmapAllocator32.Page>.NativeClassPtr, "y");
				BitmapAllocator32.Page.NativeFieldInfoPtr_freeSlots = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BitmapAllocator32.Page>.NativeClassPtr, "freeSlots");
			}

			// Token: 0x06002B08 RID: 11016 RVA: 0x000C9B97 File Offset: 0x000C7D97
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<BitmapAllocator32.Page>.NativeClassPtr, ref this));
			}

			// Token: 0x04001E0B RID: 7691
			private static readonly IntPtr NativeFieldInfoPtr_x;

			// Token: 0x04001E0C RID: 7692
			private static readonly IntPtr NativeFieldInfoPtr_y;

			// Token: 0x04001E0D RID: 7693
			private static readonly IntPtr NativeFieldInfoPtr_freeSlots;

			// Token: 0x04001E0E RID: 7694
			[FieldOffset(0)]
			public ushort x;

			// Token: 0x04001E0F RID: 7695
			[FieldOffset(2)]
			public ushort y;

			// Token: 0x04001E10 RID: 7696
			[FieldOffset(4)]
			public int freeSlots;
		}
	}
}
