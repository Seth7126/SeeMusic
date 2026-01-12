using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace TMPro
{
	// Token: 0x0200004E RID: 78
	public class TMP_FontAssetUtilities : Object
	{
		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000677 RID: 1655 RVA: 0x0001E4FC File Offset: 0x0001C6FC
		public unsafe static TMP_FontAssetUtilities instance
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 910625, XrefRangeEnd = 910629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_FontAssetUtilities.NativeMethodInfoPtr_get_instance_Public_Static_get_TMP_FontAssetUtilities_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TMP_FontAssetUtilities>(intPtr3) : null;
			}
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x0001E544 File Offset: 0x0001C744
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 910654, RefRangeEnd = 910667, XrefRangeStart = 910629, XrefRangeEnd = 910654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TMP_Character GetCharacterFromFontAsset(uint unicode, TMP_FontAsset sourceFontAsset, bool includeFallbacks, FontStyles fontStyle, FontWeight fontWeight, out bool isAlternativeTypeface)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref unicode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sourceFontAsset);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref includeFallbacks;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fontStyle;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fontWeight;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &isAlternativeTypeface;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_FontAssetUtilities.NativeMethodInfoPtr_GetCharacterFromFontAsset_Public_Static_TMP_Character_UInt32_TMP_FontAsset_Boolean_FontStyles_FontWeight_byref_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TMP_Character>(intPtr3) : null;
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x0001E604 File Offset: 0x0001C804
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 910708, RefRangeEnd = 910711, XrefRangeStart = 910667, XrefRangeEnd = 910708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TMP_Character GetCharacterFromFontAsset_Internal(uint unicode, TMP_FontAsset sourceFontAsset, bool includeFallbacks, FontStyles fontStyle, FontWeight fontWeight, out bool isAlternativeTypeface)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref unicode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sourceFontAsset);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref includeFallbacks;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fontStyle;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fontWeight;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &isAlternativeTypeface;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_FontAssetUtilities.NativeMethodInfoPtr_GetCharacterFromFontAsset_Internal_Private_Static_TMP_Character_UInt32_TMP_FontAsset_Boolean_FontStyles_FontWeight_byref_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TMP_Character>(intPtr3) : null;
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x0001E6C4 File Offset: 0x0001C8C4
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 910747, RefRangeEnd = 910753, XrefRangeStart = 910711, XrefRangeEnd = 910747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TMP_Character GetCharacterFromFontAssets(uint unicode, TMP_FontAsset sourceFontAsset, List<TMP_FontAsset> fontAssets, bool includeFallbacks, FontStyles fontStyle, FontWeight fontWeight, out bool isAlternativeTypeface)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref unicode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sourceFontAsset);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fontAssets);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref includeFallbacks;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fontStyle;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fontWeight;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &isAlternativeTypeface;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_FontAssetUtilities.NativeMethodInfoPtr_GetCharacterFromFontAssets_Public_Static_TMP_Character_UInt32_TMP_FontAsset_List_1_TMP_FontAsset_Boolean_FontStyles_FontWeight_byref_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TMP_Character>(intPtr3) : null;
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x0001E79C File Offset: 0x0001C99C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 910753, XrefRangeEnd = 910805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TMP_SpriteCharacter GetSpriteCharacterFromSpriteAsset(uint unicode, TMP_SpriteAsset spriteAsset, bool includeFallbacks)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref unicode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(spriteAsset);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref includeFallbacks;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_FontAssetUtilities.NativeMethodInfoPtr_GetSpriteCharacterFromSpriteAsset_Public_Static_TMP_SpriteCharacter_UInt32_TMP_SpriteAsset_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TMP_SpriteCharacter>(intPtr3) : null;
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x0001E820 File Offset: 0x0001CA20
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 910828, RefRangeEnd = 910830, XrefRangeStart = 910805, XrefRangeEnd = 910828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TMP_SpriteCharacter GetSpriteCharacterFromSpriteAsset_Internal(uint unicode, TMP_SpriteAsset spriteAsset, bool includeFallbacks)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref unicode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(spriteAsset);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref includeFallbacks;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_FontAssetUtilities.NativeMethodInfoPtr_GetSpriteCharacterFromSpriteAsset_Internal_Private_Static_TMP_SpriteCharacter_UInt32_TMP_SpriteAsset_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TMP_SpriteCharacter>(intPtr3) : null;
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x0001E8A4 File Offset: 0x0001CAA4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TMP_FontAssetUtilities()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_FontAssetUtilities>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_FontAssetUtilities.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x0001E8F0 File Offset: 0x0001CAF0
		// Note: this type is marked as 'beforefieldinit'.
		static TMP_FontAssetUtilities()
		{
			Il2CppClassPointerStore<TMP_FontAssetUtilities>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "TMP_FontAssetUtilities");
			TMP_FontAssetUtilities.NativeFieldInfoPtr_s_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_FontAssetUtilities>.NativeClassPtr, "s_Instance");
			TMP_FontAssetUtilities.NativeFieldInfoPtr_k_SearchedAssets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_FontAssetUtilities>.NativeClassPtr, "k_SearchedAssets");
			TMP_FontAssetUtilities.NativeFieldInfoPtr_k_IsFontEngineInitialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_FontAssetUtilities>.NativeClassPtr, "k_IsFontEngineInitialized");
			TMP_FontAssetUtilities.NativeMethodInfoPtr_get_instance_Public_Static_get_TMP_FontAssetUtilities_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_FontAssetUtilities>.NativeClassPtr, 100663903);
			TMP_FontAssetUtilities.NativeMethodInfoPtr_GetCharacterFromFontAsset_Public_Static_TMP_Character_UInt32_TMP_FontAsset_Boolean_FontStyles_FontWeight_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_FontAssetUtilities>.NativeClassPtr, 100663904);
			TMP_FontAssetUtilities.NativeMethodInfoPtr_GetCharacterFromFontAsset_Internal_Private_Static_TMP_Character_UInt32_TMP_FontAsset_Boolean_FontStyles_FontWeight_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_FontAssetUtilities>.NativeClassPtr, 100663905);
			TMP_FontAssetUtilities.NativeMethodInfoPtr_GetCharacterFromFontAssets_Public_Static_TMP_Character_UInt32_TMP_FontAsset_List_1_TMP_FontAsset_Boolean_FontStyles_FontWeight_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_FontAssetUtilities>.NativeClassPtr, 100663906);
			TMP_FontAssetUtilities.NativeMethodInfoPtr_GetSpriteCharacterFromSpriteAsset_Public_Static_TMP_SpriteCharacter_UInt32_TMP_SpriteAsset_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_FontAssetUtilities>.NativeClassPtr, 100663907);
			TMP_FontAssetUtilities.NativeMethodInfoPtr_GetSpriteCharacterFromSpriteAsset_Internal_Private_Static_TMP_SpriteCharacter_UInt32_TMP_SpriteAsset_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_FontAssetUtilities>.NativeClassPtr, 100663908);
			TMP_FontAssetUtilities.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_FontAssetUtilities>.NativeClassPtr, 100663909);
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x00002240 File Offset: 0x00000440
		public TMP_FontAssetUtilities(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000680 RID: 1664 RVA: 0x0001E9E0 File Offset: 0x0001CBE0
		// (set) Token: 0x06000681 RID: 1665 RVA: 0x0001EA0B File Offset: 0x0001CC0B
		public unsafe static TMP_FontAssetUtilities s_Instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TMP_FontAssetUtilities.NativeFieldInfoPtr_s_Instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_FontAssetUtilities>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_FontAssetUtilities.NativeFieldInfoPtr_s_Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000682 RID: 1666 RVA: 0x0001EA20 File Offset: 0x0001CC20
		// (set) Token: 0x06000683 RID: 1667 RVA: 0x0001EA4B File Offset: 0x0001CC4B
		public unsafe static HashSet<int> k_SearchedAssets
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TMP_FontAssetUtilities.NativeFieldInfoPtr_k_SearchedAssets, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_FontAssetUtilities.NativeFieldInfoPtr_k_SearchedAssets, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000684 RID: 1668 RVA: 0x0001EA60 File Offset: 0x0001CC60
		// (set) Token: 0x06000685 RID: 1669 RVA: 0x0001EA7E File Offset: 0x0001CC7E
		public unsafe static bool k_IsFontEngineInitialized
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(TMP_FontAssetUtilities.NativeFieldInfoPtr_k_IsFontEngineInitialized, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_FontAssetUtilities.NativeFieldInfoPtr_k_IsFontEngineInitialized, (void*)(&value));
			}
		}

		// Token: 0x040004A1 RID: 1185
		private static readonly IntPtr NativeFieldInfoPtr_s_Instance;

		// Token: 0x040004A2 RID: 1186
		private static readonly IntPtr NativeFieldInfoPtr_k_SearchedAssets;

		// Token: 0x040004A3 RID: 1187
		private static readonly IntPtr NativeFieldInfoPtr_k_IsFontEngineInitialized;

		// Token: 0x040004A4 RID: 1188
		private static readonly IntPtr NativeMethodInfoPtr_get_instance_Public_Static_get_TMP_FontAssetUtilities_0;

		// Token: 0x040004A5 RID: 1189
		private static readonly IntPtr NativeMethodInfoPtr_GetCharacterFromFontAsset_Public_Static_TMP_Character_UInt32_TMP_FontAsset_Boolean_FontStyles_FontWeight_byref_Boolean_0;

		// Token: 0x040004A6 RID: 1190
		private static readonly IntPtr NativeMethodInfoPtr_GetCharacterFromFontAsset_Internal_Private_Static_TMP_Character_UInt32_TMP_FontAsset_Boolean_FontStyles_FontWeight_byref_Boolean_0;

		// Token: 0x040004A7 RID: 1191
		private static readonly IntPtr NativeMethodInfoPtr_GetCharacterFromFontAssets_Public_Static_TMP_Character_UInt32_TMP_FontAsset_List_1_TMP_FontAsset_Boolean_FontStyles_FontWeight_byref_Boolean_0;

		// Token: 0x040004A8 RID: 1192
		private static readonly IntPtr NativeMethodInfoPtr_GetSpriteCharacterFromSpriteAsset_Public_Static_TMP_SpriteCharacter_UInt32_TMP_SpriteAsset_Boolean_0;

		// Token: 0x040004A9 RID: 1193
		private static readonly IntPtr NativeMethodInfoPtr_GetSpriteCharacterFromSpriteAsset_Internal_Private_Static_TMP_SpriteCharacter_UInt32_TMP_SpriteAsset_Boolean_0;

		// Token: 0x040004AA RID: 1194
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
