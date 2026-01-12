using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Il2CppMono.Globalization.Unicode
{
	// Token: 0x02000052 RID: 82
	public class TailoringInfo : Object
	{
		// Token: 0x060001AD RID: 429 RVA: 0x0000B7C0 File Offset: 0x000099C0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1187572, RefRangeEnd = 1187574, XrefRangeStart = 1187571, XrefRangeEnd = 1187572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TailoringInfo(int lcid, int tailoringIndex, int tailoringCount, bool frenchSort)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TailoringInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lcid;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tailoringIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tailoringCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frenchSort;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TailoringInfo.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0000B858 File Offset: 0x00009A58
		// Note: this type is marked as 'beforefieldinit'.
		static TailoringInfo()
		{
			Il2CppClassPointerStore<TailoringInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Mono.Globalization.Unicode", "TailoringInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TailoringInfo>.NativeClassPtr);
			TailoringInfo.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TailoringInfo>.NativeClassPtr, "LCID");
			TailoringInfo.NativeFieldInfoPtr_TailoringIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TailoringInfo>.NativeClassPtr, "TailoringIndex");
			TailoringInfo.NativeFieldInfoPtr_TailoringCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TailoringInfo>.NativeClassPtr, "TailoringCount");
			TailoringInfo.NativeFieldInfoPtr_FrenchSort = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TailoringInfo>.NativeClassPtr, "FrenchSort");
			TailoringInfo.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TailoringInfo>.NativeClassPtr, 100663499);
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0000215C File Offset: 0x0000035C
		public TailoringInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x0000B8EC File Offset: 0x00009AEC
		// (set) Token: 0x060001B1 RID: 433 RVA: 0x0000B914 File Offset: 0x00009B14
		public unsafe int field_Public_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TailoringInfo.NativeFieldInfoPtr_field_Public_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TailoringInfo.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x0000B938 File Offset: 0x00009B38
		// (set) Token: 0x060001B3 RID: 435 RVA: 0x0000B960 File Offset: 0x00009B60
		public unsafe int TailoringIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TailoringInfo.NativeFieldInfoPtr_TailoringIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TailoringInfo.NativeFieldInfoPtr_TailoringIndex)) = value;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x0000B984 File Offset: 0x00009B84
		// (set) Token: 0x060001B5 RID: 437 RVA: 0x0000B9AC File Offset: 0x00009BAC
		public unsafe int TailoringCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TailoringInfo.NativeFieldInfoPtr_TailoringCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TailoringInfo.NativeFieldInfoPtr_TailoringCount)) = value;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x0000B9D0 File Offset: 0x00009BD0
		// (set) Token: 0x060001B7 RID: 439 RVA: 0x0000B9F8 File Offset: 0x00009BF8
		public unsafe bool FrenchSort
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TailoringInfo.NativeFieldInfoPtr_FrenchSort);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TailoringInfo.NativeFieldInfoPtr_FrenchSort)) = value;
			}
		}

		// Token: 0x0400029B RID: 667
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

		// Token: 0x0400029C RID: 668
		private static readonly IntPtr NativeFieldInfoPtr_TailoringIndex;

		// Token: 0x0400029D RID: 669
		private static readonly IntPtr NativeFieldInfoPtr_TailoringCount;

		// Token: 0x0400029E RID: 670
		private static readonly IntPtr NativeFieldInfoPtr_FrenchSort;

		// Token: 0x0400029F RID: 671
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Boolean_0;
	}
}
