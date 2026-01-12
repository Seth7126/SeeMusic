using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;
using UnityEngine.TextCore;

namespace TMPro
{
	// Token: 0x02000083 RID: 131
	public class TMP_SpriteAsset : TMP_Asset
	{
		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06000AD3 RID: 2771 RVA: 0x00030D74 File Offset: 0x0002EF74
		// (set) Token: 0x06000AD4 RID: 2772 RVA: 0x00030DC0 File Offset: 0x0002EFC0
		public unsafe string version
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAsset.NativeMethodInfoPtr_get_version_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAsset.NativeMethodInfoPtr_set_version_Internal_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06000AD5 RID: 2773 RVA: 0x00030E1C File Offset: 0x0002F01C
		// (set) Token: 0x06000AD6 RID: 2774 RVA: 0x00030E68 File Offset: 0x0002F068
		public unsafe FaceInfo faceInfo
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAsset.NativeMethodInfoPtr_get_faceInfo_Public_get_FaceInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new FaceInfo(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 915441, XrefRangeEnd = 915442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAsset.NativeMethodInfoPtr_set_faceInfo_Internal_set_Void_FaceInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06000AD7 RID: 2775 RVA: 0x00030EC8 File Offset: 0x0002F0C8
		// (set) Token: 0x06000AD8 RID: 2776 RVA: 0x00030F20 File Offset: 0x0002F120
		public unsafe List<TMP_SpriteCharacter> spriteCharacterTable
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 915443, RefRangeEnd = 915448, XrefRangeStart = 915442, XrefRangeEnd = 915443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAsset.NativeMethodInfoPtr_get_spriteCharacterTable_Public_get_List_1_TMP_SpriteCharacter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<TMP_SpriteCharacter>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAsset.NativeMethodInfoPtr_set_spriteCharacterTable_Internal_set_Void_List_1_TMP_SpriteCharacter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06000AD9 RID: 2777 RVA: 0x00030F7C File Offset: 0x0002F17C
		// (set) Token: 0x06000ADA RID: 2778 RVA: 0x00030FD4 File Offset: 0x0002F1D4
		public unsafe Dictionary<uint, TMP_SpriteCharacter> spriteCharacterLookupTable
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 915449, RefRangeEnd = 915451, XrefRangeStart = 915448, XrefRangeEnd = 915449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAsset.NativeMethodInfoPtr_get_spriteCharacterLookupTable_Public_get_Dictionary_2_UInt32_TMP_SpriteCharacter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<uint, TMP_SpriteCharacter>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAsset.NativeMethodInfoPtr_set_spriteCharacterLookupTable_Internal_set_Void_Dictionary_2_UInt32_TMP_SpriteCharacter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06000ADB RID: 2779 RVA: 0x00031030 File Offset: 0x0002F230
		// (set) Token: 0x06000ADC RID: 2780 RVA: 0x00031088 File Offset: 0x0002F288
		public unsafe List<TMP_SpriteGlyph> spriteGlyphTable
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAsset.NativeMethodInfoPtr_get_spriteGlyphTable_Public_get_List_1_TMP_SpriteGlyph_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<TMP_SpriteGlyph>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAsset.NativeMethodInfoPtr_set_spriteGlyphTable_Internal_set_Void_List_1_TMP_SpriteGlyph_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x000310E4 File Offset: 0x0002F2E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 915451, XrefRangeEnd = 915457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAsset.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x00031128 File Offset: 0x0002F328
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 915457, XrefRangeEnd = 915471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Material GetDefaultSpriteMaterial()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAsset.NativeMethodInfoPtr_GetDefaultSpriteMaterial_Private_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x00031180 File Offset: 0x0002F380
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 915567, RefRangeEnd = 915578, XrefRangeStart = 915471, XrefRangeEnd = 915567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateLookupTables()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAsset.NativeMethodInfoPtr_UpdateLookupTables_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AE0 RID: 2784 RVA: 0x000311C4 File Offset: 0x0002F3C4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 915582, RefRangeEnd = 915586, XrefRangeStart = 915578, XrefRangeEnd = 915582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetSpriteIndexFromHashcode(int hashCode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hashCode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAsset.NativeMethodInfoPtr_GetSpriteIndexFromHashcode_Public_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000AE1 RID: 2785 RVA: 0x00031228 File Offset: 0x0002F428
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 915590, RefRangeEnd = 915595, XrefRangeStart = 915586, XrefRangeEnd = 915590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetSpriteIndexFromUnicode(uint unicode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref unicode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAsset.NativeMethodInfoPtr_GetSpriteIndexFromUnicode_Public_Int32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000AE2 RID: 2786 RVA: 0x0003128C File Offset: 0x0002F48C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 915595, XrefRangeEnd = 915603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetSpriteIndexFromName(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAsset.NativeMethodInfoPtr_GetSpriteIndexFromName_Public_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000AE3 RID: 2787 RVA: 0x000312F4 File Offset: 0x0002F4F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 915603, XrefRangeEnd = 915641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TMP_SpriteAsset SearchForSpriteByUnicode(TMP_SpriteAsset spriteAsset, uint unicode, bool includeFallbacks, out int spriteIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(spriteAsset);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref unicode;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref includeFallbacks;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &spriteIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAsset.NativeMethodInfoPtr_SearchForSpriteByUnicode_Public_Static_TMP_SpriteAsset_TMP_SpriteAsset_UInt32_Boolean_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TMP_SpriteAsset>(intPtr3) : null;
		}

		// Token: 0x06000AE4 RID: 2788 RVA: 0x0003138C File Offset: 0x0002F58C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 915660, RefRangeEnd = 915665, XrefRangeStart = 915641, XrefRangeEnd = 915660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TMP_SpriteAsset SearchForSpriteByUnicodeInternal(List<TMP_SpriteAsset> spriteAssets, uint unicode, bool includeFallbacks, out int spriteIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(spriteAssets);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref unicode;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref includeFallbacks;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &spriteIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAsset.NativeMethodInfoPtr_SearchForSpriteByUnicodeInternal_Private_Static_TMP_SpriteAsset_List_1_TMP_SpriteAsset_UInt32_Boolean_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TMP_SpriteAsset>(intPtr3) : null;
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x00031424 File Offset: 0x0002F624
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 915668, RefRangeEnd = 915669, XrefRangeStart = 915665, XrefRangeEnd = 915668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TMP_SpriteAsset SearchForSpriteByUnicodeInternal(TMP_SpriteAsset spriteAsset, uint unicode, bool includeFallbacks, out int spriteIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(spriteAsset);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref unicode;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref includeFallbacks;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &spriteIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAsset.NativeMethodInfoPtr_SearchForSpriteByUnicodeInternal_Private_Static_TMP_SpriteAsset_TMP_SpriteAsset_UInt32_Boolean_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TMP_SpriteAsset>(intPtr3) : null;
		}

		// Token: 0x06000AE6 RID: 2790 RVA: 0x000314BC File Offset: 0x0002F6BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 915669, XrefRangeEnd = 915727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TMP_SpriteAsset SearchForSpriteByHashCode(TMP_SpriteAsset spriteAsset, int hashCode, bool includeFallbacks, out int spriteIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(spriteAsset);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hashCode;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref includeFallbacks;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &spriteIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAsset.NativeMethodInfoPtr_SearchForSpriteByHashCode_Public_Static_TMP_SpriteAsset_TMP_SpriteAsset_Int32_Boolean_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TMP_SpriteAsset>(intPtr3) : null;
		}

		// Token: 0x06000AE7 RID: 2791 RVA: 0x00031554 File Offset: 0x0002F754
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 915746, RefRangeEnd = 915749, XrefRangeStart = 915727, XrefRangeEnd = 915746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TMP_SpriteAsset SearchForSpriteByHashCodeInternal(List<TMP_SpriteAsset> spriteAssets, int hashCode, bool searchFallbacks, out int spriteIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(spriteAssets);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hashCode;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref searchFallbacks;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &spriteIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAsset.NativeMethodInfoPtr_SearchForSpriteByHashCodeInternal_Private_Static_TMP_SpriteAsset_List_1_TMP_SpriteAsset_Int32_Boolean_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TMP_SpriteAsset>(intPtr3) : null;
		}

		// Token: 0x06000AE8 RID: 2792 RVA: 0x000315EC File Offset: 0x0002F7EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 915752, RefRangeEnd = 915753, XrefRangeStart = 915749, XrefRangeEnd = 915752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TMP_SpriteAsset SearchForSpriteByHashCodeInternal(TMP_SpriteAsset spriteAsset, int hashCode, bool searchFallbacks, out int spriteIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(spriteAsset);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hashCode;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref searchFallbacks;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &spriteIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAsset.NativeMethodInfoPtr_SearchForSpriteByHashCodeInternal_Private_Static_TMP_SpriteAsset_TMP_SpriteAsset_Int32_Boolean_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TMP_SpriteAsset>(intPtr3) : null;
		}

		// Token: 0x06000AE9 RID: 2793 RVA: 0x00031684 File Offset: 0x0002F884
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 915753, XrefRangeEnd = 915776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SortGlyphTable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAsset.NativeMethodInfoPtr_SortGlyphTable_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AEA RID: 2794 RVA: 0x000316C8 File Offset: 0x0002F8C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 915776, XrefRangeEnd = 915799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SortCharacterTable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAsset.NativeMethodInfoPtr_SortCharacterTable_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x0003170C File Offset: 0x0002F90C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 915799, XrefRangeEnd = 915845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SortGlyphAndCharacterTables()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAsset.NativeMethodInfoPtr_SortGlyphAndCharacterTables_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AEC RID: 2796 RVA: 0x00031750 File Offset: 0x0002F950
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 915924, RefRangeEnd = 915926, XrefRangeStart = 915845, XrefRangeEnd = 915924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpgradeSpriteAsset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAsset.NativeMethodInfoPtr_UpgradeSpriteAsset_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AED RID: 2797 RVA: 0x00031794 File Offset: 0x0002F994
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 915926, XrefRangeEnd = 915942, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TMP_SpriteAsset()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAsset.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AEE RID: 2798 RVA: 0x000317E0 File Offset: 0x0002F9E0
		// Note: this type is marked as 'beforefieldinit'.
		static TMP_SpriteAsset()
		{
			Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "TMP_SpriteAsset");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr);
			TMP_SpriteAsset.NativeFieldInfoPtr_m_NameLookup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, "m_NameLookup");
			TMP_SpriteAsset.NativeFieldInfoPtr_m_GlyphIndexLookup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, "m_GlyphIndexLookup");
			TMP_SpriteAsset.NativeFieldInfoPtr_m_Version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, "m_Version");
			TMP_SpriteAsset.NativeFieldInfoPtr_m_FaceInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, "m_FaceInfo");
			TMP_SpriteAsset.NativeFieldInfoPtr_spriteSheet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, "spriteSheet");
			TMP_SpriteAsset.NativeFieldInfoPtr_m_SpriteCharacterTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, "m_SpriteCharacterTable");
			TMP_SpriteAsset.NativeFieldInfoPtr_m_SpriteCharacterLookup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, "m_SpriteCharacterLookup");
			TMP_SpriteAsset.NativeFieldInfoPtr_m_SpriteGlyphTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, "m_SpriteGlyphTable");
			TMP_SpriteAsset.NativeFieldInfoPtr_m_SpriteGlyphLookup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, "m_SpriteGlyphLookup");
			TMP_SpriteAsset.NativeFieldInfoPtr_spriteInfoList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, "spriteInfoList");
			TMP_SpriteAsset.NativeFieldInfoPtr_fallbackSpriteAssets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, "fallbackSpriteAssets");
			TMP_SpriteAsset.NativeFieldInfoPtr_m_IsSpriteAssetLookupTablesDirty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, "m_IsSpriteAssetLookupTablesDirty");
			TMP_SpriteAsset.NativeFieldInfoPtr_k_searchedSpriteAssets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, "k_searchedSpriteAssets");
			TMP_SpriteAsset.NativeMethodInfoPtr_get_version_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, 100664337);
			TMP_SpriteAsset.NativeMethodInfoPtr_set_version_Internal_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, 100664338);
			TMP_SpriteAsset.NativeMethodInfoPtr_get_faceInfo_Public_get_FaceInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, 100664339);
			TMP_SpriteAsset.NativeMethodInfoPtr_set_faceInfo_Internal_set_Void_FaceInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, 100664340);
			TMP_SpriteAsset.NativeMethodInfoPtr_get_spriteCharacterTable_Public_get_List_1_TMP_SpriteCharacter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, 100664341);
			TMP_SpriteAsset.NativeMethodInfoPtr_set_spriteCharacterTable_Internal_set_Void_List_1_TMP_SpriteCharacter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, 100664342);
			TMP_SpriteAsset.NativeMethodInfoPtr_get_spriteCharacterLookupTable_Public_get_Dictionary_2_UInt32_TMP_SpriteCharacter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, 100664343);
			TMP_SpriteAsset.NativeMethodInfoPtr_set_spriteCharacterLookupTable_Internal_set_Void_Dictionary_2_UInt32_TMP_SpriteCharacter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, 100664344);
			TMP_SpriteAsset.NativeMethodInfoPtr_get_spriteGlyphTable_Public_get_List_1_TMP_SpriteGlyph_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, 100664345);
			TMP_SpriteAsset.NativeMethodInfoPtr_set_spriteGlyphTable_Internal_set_Void_List_1_TMP_SpriteGlyph_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, 100664346);
			TMP_SpriteAsset.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, 100664347);
			TMP_SpriteAsset.NativeMethodInfoPtr_GetDefaultSpriteMaterial_Private_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, 100664348);
			TMP_SpriteAsset.NativeMethodInfoPtr_UpdateLookupTables_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, 100664349);
			TMP_SpriteAsset.NativeMethodInfoPtr_GetSpriteIndexFromHashcode_Public_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, 100664350);
			TMP_SpriteAsset.NativeMethodInfoPtr_GetSpriteIndexFromUnicode_Public_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, 100664351);
			TMP_SpriteAsset.NativeMethodInfoPtr_GetSpriteIndexFromName_Public_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, 100664352);
			TMP_SpriteAsset.NativeMethodInfoPtr_SearchForSpriteByUnicode_Public_Static_TMP_SpriteAsset_TMP_SpriteAsset_UInt32_Boolean_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, 100664353);
			TMP_SpriteAsset.NativeMethodInfoPtr_SearchForSpriteByUnicodeInternal_Private_Static_TMP_SpriteAsset_List_1_TMP_SpriteAsset_UInt32_Boolean_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, 100664354);
			TMP_SpriteAsset.NativeMethodInfoPtr_SearchForSpriteByUnicodeInternal_Private_Static_TMP_SpriteAsset_TMP_SpriteAsset_UInt32_Boolean_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, 100664355);
			TMP_SpriteAsset.NativeMethodInfoPtr_SearchForSpriteByHashCode_Public_Static_TMP_SpriteAsset_TMP_SpriteAsset_Int32_Boolean_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, 100664356);
			TMP_SpriteAsset.NativeMethodInfoPtr_SearchForSpriteByHashCodeInternal_Private_Static_TMP_SpriteAsset_List_1_TMP_SpriteAsset_Int32_Boolean_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, 100664357);
			TMP_SpriteAsset.NativeMethodInfoPtr_SearchForSpriteByHashCodeInternal_Private_Static_TMP_SpriteAsset_TMP_SpriteAsset_Int32_Boolean_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, 100664358);
			TMP_SpriteAsset.NativeMethodInfoPtr_SortGlyphTable_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, 100664359);
			TMP_SpriteAsset.NativeMethodInfoPtr_SortCharacterTable_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, 100664360);
			TMP_SpriteAsset.NativeMethodInfoPtr_SortGlyphAndCharacterTables_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, 100664361);
			TMP_SpriteAsset.NativeMethodInfoPtr_UpgradeSpriteAsset_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, 100664362);
			TMP_SpriteAsset.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, 100664363);
		}

		// Token: 0x06000AEF RID: 2799 RVA: 0x0001A3AC File Offset: 0x000185AC
		public TMP_SpriteAsset(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06000AF0 RID: 2800 RVA: 0x00031B30 File Offset: 0x0002FD30
		// (set) Token: 0x06000AF1 RID: 2801 RVA: 0x00031B64 File Offset: 0x0002FD64
		public unsafe Dictionary<int, int> m_NameLookup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAsset.NativeFieldInfoPtr_m_NameLookup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAsset.NativeFieldInfoPtr_m_NameLookup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06000AF2 RID: 2802 RVA: 0x00031B8C File Offset: 0x0002FD8C
		// (set) Token: 0x06000AF3 RID: 2803 RVA: 0x00031BC0 File Offset: 0x0002FDC0
		public unsafe Dictionary<uint, int> m_GlyphIndexLookup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAsset.NativeFieldInfoPtr_m_GlyphIndexLookup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<uint, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAsset.NativeFieldInfoPtr_m_GlyphIndexLookup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06000AF4 RID: 2804 RVA: 0x00031BE8 File Offset: 0x0002FDE8
		// (set) Token: 0x06000AF5 RID: 2805 RVA: 0x00031C11 File Offset: 0x0002FE11
		public unsafe string m_Version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAsset.NativeFieldInfoPtr_m_Version);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAsset.NativeFieldInfoPtr_m_Version), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06000AF6 RID: 2806 RVA: 0x00031C38 File Offset: 0x0002FE38
		// (set) Token: 0x06000AF7 RID: 2807 RVA: 0x00031C6A File Offset: 0x0002FE6A
		public FaceInfo m_FaceInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAsset.NativeFieldInfoPtr_m_FaceInfo);
				return new FaceInfo(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAsset.NativeFieldInfoPtr_m_FaceInfo), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<FaceInfo>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06000AF8 RID: 2808 RVA: 0x00031CA0 File Offset: 0x0002FEA0
		// (set) Token: 0x06000AF9 RID: 2809 RVA: 0x00031CD4 File Offset: 0x0002FED4
		public unsafe Texture spriteSheet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAsset.NativeFieldInfoPtr_spriteSheet);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAsset.NativeFieldInfoPtr_spriteSheet), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06000AFA RID: 2810 RVA: 0x00031CFC File Offset: 0x0002FEFC
		// (set) Token: 0x06000AFB RID: 2811 RVA: 0x00031D30 File Offset: 0x0002FF30
		public unsafe List<TMP_SpriteCharacter> m_SpriteCharacterTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAsset.NativeFieldInfoPtr_m_SpriteCharacterTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TMP_SpriteCharacter>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAsset.NativeFieldInfoPtr_m_SpriteCharacterTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06000AFC RID: 2812 RVA: 0x00031D58 File Offset: 0x0002FF58
		// (set) Token: 0x06000AFD RID: 2813 RVA: 0x00031D8C File Offset: 0x0002FF8C
		public unsafe Dictionary<uint, TMP_SpriteCharacter> m_SpriteCharacterLookup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAsset.NativeFieldInfoPtr_m_SpriteCharacterLookup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<uint, TMP_SpriteCharacter>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAsset.NativeFieldInfoPtr_m_SpriteCharacterLookup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06000AFE RID: 2814 RVA: 0x00031DB4 File Offset: 0x0002FFB4
		// (set) Token: 0x06000AFF RID: 2815 RVA: 0x00031DE8 File Offset: 0x0002FFE8
		public unsafe List<TMP_SpriteGlyph> m_SpriteGlyphTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAsset.NativeFieldInfoPtr_m_SpriteGlyphTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TMP_SpriteGlyph>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAsset.NativeFieldInfoPtr_m_SpriteGlyphTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06000B00 RID: 2816 RVA: 0x00031E10 File Offset: 0x00030010
		// (set) Token: 0x06000B01 RID: 2817 RVA: 0x00031E44 File Offset: 0x00030044
		public unsafe Dictionary<uint, TMP_SpriteGlyph> m_SpriteGlyphLookup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAsset.NativeFieldInfoPtr_m_SpriteGlyphLookup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<uint, TMP_SpriteGlyph>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAsset.NativeFieldInfoPtr_m_SpriteGlyphLookup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06000B02 RID: 2818 RVA: 0x00031E6C File Offset: 0x0003006C
		// (set) Token: 0x06000B03 RID: 2819 RVA: 0x00031EA0 File Offset: 0x000300A0
		public unsafe List<TMP_Sprite> spriteInfoList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAsset.NativeFieldInfoPtr_spriteInfoList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TMP_Sprite>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAsset.NativeFieldInfoPtr_spriteInfoList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06000B04 RID: 2820 RVA: 0x00031EC8 File Offset: 0x000300C8
		// (set) Token: 0x06000B05 RID: 2821 RVA: 0x00031EFC File Offset: 0x000300FC
		public unsafe List<TMP_SpriteAsset> fallbackSpriteAssets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAsset.NativeFieldInfoPtr_fallbackSpriteAssets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TMP_SpriteAsset>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAsset.NativeFieldInfoPtr_fallbackSpriteAssets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06000B06 RID: 2822 RVA: 0x00031F24 File Offset: 0x00030124
		// (set) Token: 0x06000B07 RID: 2823 RVA: 0x00031F4C File Offset: 0x0003014C
		public unsafe bool m_IsSpriteAssetLookupTablesDirty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAsset.NativeFieldInfoPtr_m_IsSpriteAssetLookupTablesDirty);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_SpriteAsset.NativeFieldInfoPtr_m_IsSpriteAssetLookupTablesDirty)) = value;
			}
		}

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06000B08 RID: 2824 RVA: 0x00031F70 File Offset: 0x00030170
		// (set) Token: 0x06000B09 RID: 2825 RVA: 0x00031F9B File Offset: 0x0003019B
		public unsafe static HashSet<int> k_searchedSpriteAssets
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TMP_SpriteAsset.NativeFieldInfoPtr_k_searchedSpriteAssets, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_SpriteAsset.NativeFieldInfoPtr_k_searchedSpriteAssets, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000864 RID: 2148
		private static readonly IntPtr NativeFieldInfoPtr_m_NameLookup;

		// Token: 0x04000865 RID: 2149
		private static readonly IntPtr NativeFieldInfoPtr_m_GlyphIndexLookup;

		// Token: 0x04000866 RID: 2150
		private static readonly IntPtr NativeFieldInfoPtr_m_Version;

		// Token: 0x04000867 RID: 2151
		private static readonly IntPtr NativeFieldInfoPtr_m_FaceInfo;

		// Token: 0x04000868 RID: 2152
		private static readonly IntPtr NativeFieldInfoPtr_spriteSheet;

		// Token: 0x04000869 RID: 2153
		private static readonly IntPtr NativeFieldInfoPtr_m_SpriteCharacterTable;

		// Token: 0x0400086A RID: 2154
		private static readonly IntPtr NativeFieldInfoPtr_m_SpriteCharacterLookup;

		// Token: 0x0400086B RID: 2155
		private static readonly IntPtr NativeFieldInfoPtr_m_SpriteGlyphTable;

		// Token: 0x0400086C RID: 2156
		private static readonly IntPtr NativeFieldInfoPtr_m_SpriteGlyphLookup;

		// Token: 0x0400086D RID: 2157
		private static readonly IntPtr NativeFieldInfoPtr_spriteInfoList;

		// Token: 0x0400086E RID: 2158
		private static readonly IntPtr NativeFieldInfoPtr_fallbackSpriteAssets;

		// Token: 0x0400086F RID: 2159
		private static readonly IntPtr NativeFieldInfoPtr_m_IsSpriteAssetLookupTablesDirty;

		// Token: 0x04000870 RID: 2160
		private static readonly IntPtr NativeFieldInfoPtr_k_searchedSpriteAssets;

		// Token: 0x04000871 RID: 2161
		private static readonly IntPtr NativeMethodInfoPtr_get_version_Public_get_String_0;

		// Token: 0x04000872 RID: 2162
		private static readonly IntPtr NativeMethodInfoPtr_set_version_Internal_set_Void_String_0;

		// Token: 0x04000873 RID: 2163
		private static readonly IntPtr NativeMethodInfoPtr_get_faceInfo_Public_get_FaceInfo_0;

		// Token: 0x04000874 RID: 2164
		private static readonly IntPtr NativeMethodInfoPtr_set_faceInfo_Internal_set_Void_FaceInfo_0;

		// Token: 0x04000875 RID: 2165
		private static readonly IntPtr NativeMethodInfoPtr_get_spriteCharacterTable_Public_get_List_1_TMP_SpriteCharacter_0;

		// Token: 0x04000876 RID: 2166
		private static readonly IntPtr NativeMethodInfoPtr_set_spriteCharacterTable_Internal_set_Void_List_1_TMP_SpriteCharacter_0;

		// Token: 0x04000877 RID: 2167
		private static readonly IntPtr NativeMethodInfoPtr_get_spriteCharacterLookupTable_Public_get_Dictionary_2_UInt32_TMP_SpriteCharacter_0;

		// Token: 0x04000878 RID: 2168
		private static readonly IntPtr NativeMethodInfoPtr_set_spriteCharacterLookupTable_Internal_set_Void_Dictionary_2_UInt32_TMP_SpriteCharacter_0;

		// Token: 0x04000879 RID: 2169
		private static readonly IntPtr NativeMethodInfoPtr_get_spriteGlyphTable_Public_get_List_1_TMP_SpriteGlyph_0;

		// Token: 0x0400087A RID: 2170
		private static readonly IntPtr NativeMethodInfoPtr_set_spriteGlyphTable_Internal_set_Void_List_1_TMP_SpriteGlyph_0;

		// Token: 0x0400087B RID: 2171
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x0400087C RID: 2172
		private static readonly IntPtr NativeMethodInfoPtr_GetDefaultSpriteMaterial_Private_Material_0;

		// Token: 0x0400087D RID: 2173
		private static readonly IntPtr NativeMethodInfoPtr_UpdateLookupTables_Public_Void_0;

		// Token: 0x0400087E RID: 2174
		private static readonly IntPtr NativeMethodInfoPtr_GetSpriteIndexFromHashcode_Public_Int32_Int32_0;

		// Token: 0x0400087F RID: 2175
		private static readonly IntPtr NativeMethodInfoPtr_GetSpriteIndexFromUnicode_Public_Int32_UInt32_0;

		// Token: 0x04000880 RID: 2176
		private static readonly IntPtr NativeMethodInfoPtr_GetSpriteIndexFromName_Public_Int32_String_0;

		// Token: 0x04000881 RID: 2177
		private static readonly IntPtr NativeMethodInfoPtr_SearchForSpriteByUnicode_Public_Static_TMP_SpriteAsset_TMP_SpriteAsset_UInt32_Boolean_byref_Int32_0;

		// Token: 0x04000882 RID: 2178
		private static readonly IntPtr NativeMethodInfoPtr_SearchForSpriteByUnicodeInternal_Private_Static_TMP_SpriteAsset_List_1_TMP_SpriteAsset_UInt32_Boolean_byref_Int32_0;

		// Token: 0x04000883 RID: 2179
		private static readonly IntPtr NativeMethodInfoPtr_SearchForSpriteByUnicodeInternal_Private_Static_TMP_SpriteAsset_TMP_SpriteAsset_UInt32_Boolean_byref_Int32_0;

		// Token: 0x04000884 RID: 2180
		private static readonly IntPtr NativeMethodInfoPtr_SearchForSpriteByHashCode_Public_Static_TMP_SpriteAsset_TMP_SpriteAsset_Int32_Boolean_byref_Int32_0;

		// Token: 0x04000885 RID: 2181
		private static readonly IntPtr NativeMethodInfoPtr_SearchForSpriteByHashCodeInternal_Private_Static_TMP_SpriteAsset_List_1_TMP_SpriteAsset_Int32_Boolean_byref_Int32_0;

		// Token: 0x04000886 RID: 2182
		private static readonly IntPtr NativeMethodInfoPtr_SearchForSpriteByHashCodeInternal_Private_Static_TMP_SpriteAsset_TMP_SpriteAsset_Int32_Boolean_byref_Int32_0;

		// Token: 0x04000887 RID: 2183
		private static readonly IntPtr NativeMethodInfoPtr_SortGlyphTable_Public_Void_0;

		// Token: 0x04000888 RID: 2184
		private static readonly IntPtr NativeMethodInfoPtr_SortCharacterTable_Internal_Void_0;

		// Token: 0x04000889 RID: 2185
		private static readonly IntPtr NativeMethodInfoPtr_SortGlyphAndCharacterTables_Internal_Void_0;

		// Token: 0x0400088A RID: 2186
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeSpriteAsset_Private_Void_0;

		// Token: 0x0400088B RID: 2187
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000084 RID: 132
		[ObfuscatedName("TMPro.TMP_SpriteAsset/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique : global::Il2CppSystem.Object
		{
			// Token: 0x06000B0A RID: 2826 RVA: 0x00031FB0 File Offset: 0x000301B0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_SpriteAsset.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAsset.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B0B RID: 2827 RVA: 0x00031FFC File Offset: 0x000301FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe uint _SortGlyphTable_b__40_0(TMP_SpriteGlyph item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAsset.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique.NativeMethodInfoPtr__SortGlyphTable_b__40_0_Internal_UInt32_TMP_SpriteGlyph_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000B0C RID: 2828 RVA: 0x00032064 File Offset: 0x00030264
			[CallerCount(0)]
			public unsafe uint _SortCharacterTable_b__41_0(TMP_SpriteCharacter c)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(c);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_SpriteAsset.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique.NativeMethodInfoPtr__SortCharacterTable_b__41_0_Internal_UInt32_TMP_SpriteCharacter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000B0D RID: 2829 RVA: 0x000320CC File Offset: 0x000302CC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique()
			{
				Il2CppClassPointerStore<TMP_SpriteAsset.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TMP_SpriteAsset>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_SpriteAsset.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique>.NativeClassPtr);
				TMP_SpriteAsset.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_SpriteAsset.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique>.NativeClassPtr, "<>9");
				TMP_SpriteAsset.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique.NativeFieldInfoPtr___9__40_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_SpriteAsset.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique>.NativeClassPtr, "<>9__40_0");
				TMP_SpriteAsset.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique.NativeFieldInfoPtr___9__41_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_SpriteAsset.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique>.NativeClassPtr, "<>9__41_0");
				TMP_SpriteAsset.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAsset.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique>.NativeClassPtr, 100664365);
				TMP_SpriteAsset.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique.NativeMethodInfoPtr__SortGlyphTable_b__40_0_Internal_UInt32_TMP_SpriteGlyph_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAsset.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique>.NativeClassPtr, 100664366);
				TMP_SpriteAsset.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique.NativeMethodInfoPtr__SortCharacterTable_b__41_0_Internal_UInt32_TMP_SpriteCharacter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_SpriteAsset.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique>.NativeClassPtr, 100664367);
			}

			// Token: 0x06000B0E RID: 2830 RVA: 0x00002240 File Offset: 0x00000440
			public ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170003EC RID: 1004
			// (get) Token: 0x06000B0F RID: 2831 RVA: 0x00032170 File Offset: 0x00030370
			// (set) Token: 0x06000B10 RID: 2832 RVA: 0x0003219B File Offset: 0x0003039B
			public unsafe static TMP_SpriteAsset.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TMP_SpriteAsset.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_SpriteAsset.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TMP_SpriteAsset.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170003ED RID: 1005
			// (get) Token: 0x06000B11 RID: 2833 RVA: 0x000321B0 File Offset: 0x000303B0
			// (set) Token: 0x06000B12 RID: 2834 RVA: 0x000321DB File Offset: 0x000303DB
			public unsafe static Func<TMP_SpriteGlyph, uint> __9__40_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TMP_SpriteAsset.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique.NativeFieldInfoPtr___9__40_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TMP_SpriteGlyph, uint>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TMP_SpriteAsset.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique.NativeFieldInfoPtr___9__40_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170003EE RID: 1006
			// (get) Token: 0x06000B13 RID: 2835 RVA: 0x000321F0 File Offset: 0x000303F0
			// (set) Token: 0x06000B14 RID: 2836 RVA: 0x0003221B File Offset: 0x0003041B
			public unsafe static Func<TMP_SpriteCharacter, uint> __9__41_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TMP_SpriteAsset.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique.NativeFieldInfoPtr___9__41_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TMP_SpriteCharacter, uint>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TMP_SpriteAsset.ObjectCompilerGeneratedNPrivateSealedObFu2TMUIFu2TMUIUnique.NativeFieldInfoPtr___9__41_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400088C RID: 2188
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400088D RID: 2189
			private static readonly IntPtr NativeFieldInfoPtr___9__40_0;

			// Token: 0x0400088E RID: 2190
			private static readonly IntPtr NativeFieldInfoPtr___9__41_0;

			// Token: 0x0400088F RID: 2191
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000890 RID: 2192
			private static readonly IntPtr NativeMethodInfoPtr__SortGlyphTable_b__40_0_Internal_UInt32_TMP_SpriteGlyph_0;

			// Token: 0x04000891 RID: 2193
			private static readonly IntPtr NativeMethodInfoPtr__SortCharacterTable_b__41_0_Internal_UInt32_TMP_SpriteCharacter_0;
		}
	}
}
