using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x0200039E RID: 926
	public sealed class KeySizes : Object
	{
		// Token: 0x1700096B RID: 2411
		// (get) Token: 0x06002D05 RID: 11525 RVA: 0x0010017C File Offset: 0x000FE37C
		public unsafe int MinSize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeySizes.NativeMethodInfoPtr_get_MinSize_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700096C RID: 2412
		// (get) Token: 0x06002D06 RID: 11526 RVA: 0x001001CC File Offset: 0x000FE3CC
		public unsafe int MaxSize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeySizes.NativeMethodInfoPtr_get_MaxSize_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700096D RID: 2413
		// (get) Token: 0x06002D07 RID: 11527 RVA: 0x0010021C File Offset: 0x000FE41C
		public unsafe int SkipSize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeySizes.NativeMethodInfoPtr_get_SkipSize_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002D08 RID: 11528 RVA: 0x0010026C File Offset: 0x000FE46C
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 694237, RefRangeEnd = 694245, XrefRangeStart = 694237, XrefRangeEnd = 694245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KeySizes(int minSize, int maxSize, int skipSize)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KeySizes>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref minSize;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxSize;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref skipSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeySizes.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D09 RID: 11529 RVA: 0x001002F0 File Offset: 0x000FE4F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1312135, XrefRangeEnd = 1312136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsLegal(int keySize)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref keySize;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeySizes.NativeMethodInfoPtr_IsLegal_Internal_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002D0A RID: 11530 RVA: 0x00100354 File Offset: 0x000FE554
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1312138, RefRangeEnd = 1312139, XrefRangeStart = 1312136, XrefRangeEnd = 1312138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsLegalKeySize(Il2CppReferenceArray<KeySizes> legalKeys, int size)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(legalKeys);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeySizes.NativeMethodInfoPtr_IsLegalKeySize_Internal_Static_Boolean_Il2CppReferenceArray_1_KeySizes_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002D0B RID: 11531 RVA: 0x001003C0 File Offset: 0x000FE5C0
		// Note: this type is marked as 'beforefieldinit'.
		static KeySizes()
		{
			Il2CppClassPointerStore<KeySizes>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "KeySizes");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KeySizes>.NativeClassPtr);
			KeySizes.NativeFieldInfoPtr_m_minSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeySizes>.NativeClassPtr, "m_minSize");
			KeySizes.NativeFieldInfoPtr_m_maxSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeySizes>.NativeClassPtr, "m_maxSize");
			KeySizes.NativeFieldInfoPtr_m_skipSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeySizes>.NativeClassPtr, "m_skipSize");
			KeySizes.NativeMethodInfoPtr_get_MinSize_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeySizes>.NativeClassPtr, 100669708);
			KeySizes.NativeMethodInfoPtr_get_MaxSize_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeySizes>.NativeClassPtr, 100669709);
			KeySizes.NativeMethodInfoPtr_get_SkipSize_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeySizes>.NativeClassPtr, 100669710);
			KeySizes.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeySizes>.NativeClassPtr, 100669711);
			KeySizes.NativeMethodInfoPtr_IsLegal_Internal_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeySizes>.NativeClassPtr, 100669712);
			KeySizes.NativeMethodInfoPtr_IsLegalKeySize_Internal_Static_Boolean_Il2CppReferenceArray_1_KeySizes_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeySizes>.NativeClassPtr, 100669713);
		}

		// Token: 0x06002D0C RID: 11532 RVA: 0x0000215C File Offset: 0x0000035C
		public KeySizes(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000968 RID: 2408
		// (get) Token: 0x06002D0D RID: 11533 RVA: 0x001004A4 File Offset: 0x000FE6A4
		// (set) Token: 0x06002D0E RID: 11534 RVA: 0x001004CC File Offset: 0x000FE6CC
		public unsafe int m_minSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeySizes.NativeFieldInfoPtr_m_minSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeySizes.NativeFieldInfoPtr_m_minSize)) = value;
			}
		}

		// Token: 0x17000969 RID: 2409
		// (get) Token: 0x06002D0F RID: 11535 RVA: 0x001004F0 File Offset: 0x000FE6F0
		// (set) Token: 0x06002D10 RID: 11536 RVA: 0x00100518 File Offset: 0x000FE718
		public unsafe int m_maxSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeySizes.NativeFieldInfoPtr_m_maxSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeySizes.NativeFieldInfoPtr_m_maxSize)) = value;
			}
		}

		// Token: 0x1700096A RID: 2410
		// (get) Token: 0x06002D11 RID: 11537 RVA: 0x0010053C File Offset: 0x000FE73C
		// (set) Token: 0x06002D12 RID: 11538 RVA: 0x00100564 File Offset: 0x000FE764
		public unsafe int m_skipSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeySizes.NativeFieldInfoPtr_m_skipSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeySizes.NativeFieldInfoPtr_m_skipSize)) = value;
			}
		}

		// Token: 0x040027D8 RID: 10200
		private static readonly IntPtr NativeFieldInfoPtr_m_minSize;

		// Token: 0x040027D9 RID: 10201
		private static readonly IntPtr NativeFieldInfoPtr_m_maxSize;

		// Token: 0x040027DA RID: 10202
		private static readonly IntPtr NativeFieldInfoPtr_m_skipSize;

		// Token: 0x040027DB RID: 10203
		private static readonly IntPtr NativeMethodInfoPtr_get_MinSize_Public_get_Int32_0;

		// Token: 0x040027DC RID: 10204
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxSize_Public_get_Int32_0;

		// Token: 0x040027DD RID: 10205
		private static readonly IntPtr NativeMethodInfoPtr_get_SkipSize_Public_get_Int32_0;

		// Token: 0x040027DE RID: 10206
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0;

		// Token: 0x040027DF RID: 10207
		private static readonly IntPtr NativeMethodInfoPtr_IsLegal_Internal_Boolean_Int32_0;

		// Token: 0x040027E0 RID: 10208
		private static readonly IntPtr NativeMethodInfoPtr_IsLegalKeySize_Internal_Static_Boolean_Il2CppReferenceArray_1_KeySizes_Int32_0;
	}
}
