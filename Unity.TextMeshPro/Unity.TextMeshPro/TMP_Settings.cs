using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace TMPro
{
	// Token: 0x0200007D RID: 125
	[Serializable]
	public class TMP_Settings : ScriptableObject
	{
		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06000988 RID: 2440 RVA: 0x0002C984 File Offset: 0x0002AB84
		public unsafe static string version
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 914439, XrefRangeEnd = 914441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_get_version_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06000989 RID: 2441 RVA: 0x0002C9C0 File Offset: 0x0002ABC0
		public unsafe static bool enableWordWrapping
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 914442, RefRangeEnd = 914443, XrefRangeStart = 914441, XrefRangeEnd = 914442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_get_enableWordWrapping_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x0600098A RID: 2442 RVA: 0x0002CA04 File Offset: 0x0002AC04
		public unsafe static bool enableKerning
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 914444, RefRangeEnd = 914445, XrefRangeStart = 914443, XrefRangeEnd = 914444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_get_enableKerning_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x0600098B RID: 2443 RVA: 0x0002CA48 File Offset: 0x0002AC48
		public unsafe static bool enableExtraPadding
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 914446, RefRangeEnd = 914447, XrefRangeStart = 914445, XrefRangeEnd = 914446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_get_enableExtraPadding_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x0600098C RID: 2444 RVA: 0x0002CA8C File Offset: 0x0002AC8C
		public unsafe static bool enableTintAllSprites
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 914448, RefRangeEnd = 914449, XrefRangeStart = 914447, XrefRangeEnd = 914448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_get_enableTintAllSprites_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x0600098D RID: 2445 RVA: 0x0002CAD0 File Offset: 0x0002ACD0
		public unsafe static bool enableParseEscapeCharacters
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 914450, RefRangeEnd = 914451, XrefRangeStart = 914449, XrefRangeEnd = 914450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_get_enableParseEscapeCharacters_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x0600098E RID: 2446 RVA: 0x0002CB14 File Offset: 0x0002AD14
		public unsafe static bool enableRaycastTarget
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 914452, RefRangeEnd = 914453, XrefRangeStart = 914451, XrefRangeEnd = 914452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_get_enableRaycastTarget_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x0600098F RID: 2447 RVA: 0x0002CB58 File Offset: 0x0002AD58
		public unsafe static bool getFontFeaturesAtRuntime
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 914454, RefRangeEnd = 914455, XrefRangeStart = 914453, XrefRangeEnd = 914454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_get_getFontFeaturesAtRuntime_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06000990 RID: 2448 RVA: 0x0002CB9C File Offset: 0x0002AD9C
		// (set) Token: 0x06000991 RID: 2449 RVA: 0x0002CBE0 File Offset: 0x0002ADE0
		public unsafe static int missingGlyphCharacter
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 914456, RefRangeEnd = 914460, XrefRangeStart = 914455, XrefRangeEnd = 914456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_get_missingGlyphCharacter_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 914460, XrefRangeEnd = 914461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_set_missingGlyphCharacter_Public_Static_set_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06000992 RID: 2450 RVA: 0x0002CC28 File Offset: 0x0002AE28
		public unsafe static bool warningsDisabled
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 914462, RefRangeEnd = 914468, XrefRangeStart = 914461, XrefRangeEnd = 914462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_get_warningsDisabled_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06000993 RID: 2451 RVA: 0x0002CC6C File Offset: 0x0002AE6C
		public unsafe static TMP_FontAsset defaultFontAsset
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 914469, RefRangeEnd = 914481, XrefRangeStart = 914468, XrefRangeEnd = 914469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_get_defaultFontAsset_Public_Static_get_TMP_FontAsset_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TMP_FontAsset>(intPtr3) : null;
			}
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000994 RID: 2452 RVA: 0x0002CCB4 File Offset: 0x0002AEB4
		public unsafe static string defaultFontAssetPath
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 914481, XrefRangeEnd = 914482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_get_defaultFontAssetPath_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06000995 RID: 2453 RVA: 0x0002CCF0 File Offset: 0x0002AEF0
		public unsafe static float defaultFontSize
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 914483, RefRangeEnd = 914484, XrefRangeStart = 914482, XrefRangeEnd = 914483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_get_defaultFontSize_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06000996 RID: 2454 RVA: 0x0002CD34 File Offset: 0x0002AF34
		public unsafe static float defaultTextAutoSizingMinRatio
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 914485, RefRangeEnd = 914486, XrefRangeStart = 914484, XrefRangeEnd = 914485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_get_defaultTextAutoSizingMinRatio_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06000997 RID: 2455 RVA: 0x0002CD78 File Offset: 0x0002AF78
		public unsafe static float defaultTextAutoSizingMaxRatio
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 914487, RefRangeEnd = 914488, XrefRangeStart = 914486, XrefRangeEnd = 914487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_get_defaultTextAutoSizingMaxRatio_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06000998 RID: 2456 RVA: 0x0002CDBC File Offset: 0x0002AFBC
		public unsafe static Vector2 defaultTextMeshProTextContainerSize
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 914489, RefRangeEnd = 914490, XrefRangeStart = 914488, XrefRangeEnd = 914489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_get_defaultTextMeshProTextContainerSize_Public_Static_get_Vector2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06000999 RID: 2457 RVA: 0x0002CE00 File Offset: 0x0002B000
		public unsafe static Vector2 defaultTextMeshProUITextContainerSize
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 914491, RefRangeEnd = 914492, XrefRangeStart = 914490, XrefRangeEnd = 914491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_get_defaultTextMeshProUITextContainerSize_Public_Static_get_Vector2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x0600099A RID: 2458 RVA: 0x0002CE44 File Offset: 0x0002B044
		public unsafe static bool autoSizeTextContainer
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 914493, RefRangeEnd = 914494, XrefRangeStart = 914492, XrefRangeEnd = 914493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_get_autoSizeTextContainer_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x0600099B RID: 2459 RVA: 0x0002CE88 File Offset: 0x0002B088
		// (set) Token: 0x0600099C RID: 2460 RVA: 0x0002CECC File Offset: 0x0002B0CC
		public unsafe static bool isTextObjectScaleStatic
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 914495, RefRangeEnd = 914496, XrefRangeStart = 914494, XrefRangeEnd = 914495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_get_isTextObjectScaleStatic_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 914496, XrefRangeEnd = 914497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_set_isTextObjectScaleStatic_Public_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x0600099D RID: 2461 RVA: 0x0002CF14 File Offset: 0x0002B114
		public unsafe static List<TMP_FontAsset> fallbackFontAssets
		{
			[CallerCount(15)]
			[CachedScanResults(RefRangeStart = 914498, RefRangeEnd = 914513, XrefRangeStart = 914497, XrefRangeEnd = 914498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_get_fallbackFontAssets_Public_Static_get_List_1_TMP_FontAsset_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<TMP_FontAsset>>(intPtr3) : null;
			}
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x0600099E RID: 2462 RVA: 0x0002CF5C File Offset: 0x0002B15C
		public unsafe static bool matchMaterialPreset
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 914514, RefRangeEnd = 914518, XrefRangeStart = 914513, XrefRangeEnd = 914514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_get_matchMaterialPreset_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x0600099F RID: 2463 RVA: 0x0002CFA0 File Offset: 0x0002B1A0
		public unsafe static TMP_SpriteAsset defaultSpriteAsset
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 914518, XrefRangeEnd = 914519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_get_defaultSpriteAsset_Public_Static_get_TMP_SpriteAsset_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TMP_SpriteAsset>(intPtr3) : null;
			}
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x060009A0 RID: 2464 RVA: 0x0002CFE8 File Offset: 0x0002B1E8
		public unsafe static string defaultSpriteAssetPath
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 914519, XrefRangeEnd = 914520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_get_defaultSpriteAssetPath_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x060009A1 RID: 2465 RVA: 0x0002D024 File Offset: 0x0002B224
		// (set) Token: 0x060009A2 RID: 2466 RVA: 0x0002D068 File Offset: 0x0002B268
		public unsafe static bool enableEmojiSupport
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 914520, XrefRangeEnd = 914521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_get_enableEmojiSupport_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 914521, XrefRangeEnd = 914522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_set_enableEmojiSupport_Public_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x060009A3 RID: 2467 RVA: 0x0002D0B0 File Offset: 0x0002B2B0
		// (set) Token: 0x060009A4 RID: 2468 RVA: 0x0002D0F4 File Offset: 0x0002B2F4
		public unsafe static uint missingCharacterSpriteUnicode
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 914522, XrefRangeEnd = 914523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_get_missingCharacterSpriteUnicode_Public_Static_get_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 914523, XrefRangeEnd = 914524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_set_missingCharacterSpriteUnicode_Public_Static_set_Void_UInt32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x060009A5 RID: 2469 RVA: 0x0002D13C File Offset: 0x0002B33C
		public unsafe static string defaultColorGradientPresetsPath
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 914524, XrefRangeEnd = 914525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_get_defaultColorGradientPresetsPath_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x060009A6 RID: 2470 RVA: 0x0002D178 File Offset: 0x0002B378
		public unsafe static TMP_StyleSheet defaultStyleSheet
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 914526, RefRangeEnd = 914528, XrefRangeStart = 914525, XrefRangeEnd = 914526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_get_defaultStyleSheet_Public_Static_get_TMP_StyleSheet_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TMP_StyleSheet>(intPtr3) : null;
			}
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x060009A7 RID: 2471 RVA: 0x0002D1C0 File Offset: 0x0002B3C0
		public unsafe static string styleSheetsResourcePath
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 914528, XrefRangeEnd = 914529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_get_styleSheetsResourcePath_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x060009A8 RID: 2472 RVA: 0x0002D1FC File Offset: 0x0002B3FC
		public unsafe static TextAsset leadingCharacters
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 914529, XrefRangeEnd = 914530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_get_leadingCharacters_Public_Static_get_TextAsset_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextAsset>(intPtr3) : null;
			}
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x060009A9 RID: 2473 RVA: 0x0002D244 File Offset: 0x0002B444
		public unsafe static TextAsset followingCharacters
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 914530, XrefRangeEnd = 914531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_get_followingCharacters_Public_Static_get_TextAsset_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextAsset>(intPtr3) : null;
			}
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x060009AA RID: 2474 RVA: 0x0002D28C File Offset: 0x0002B48C
		public unsafe static TMP_Settings.LineBreakingTable linebreakingRules
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 914551, RefRangeEnd = 914558, XrefRangeStart = 914531, XrefRangeEnd = 914551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_get_linebreakingRules_Public_Static_get_LineBreakingTable_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TMP_Settings.LineBreakingTable>(intPtr3) : null;
			}
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x060009AB RID: 2475 RVA: 0x0002D2D4 File Offset: 0x0002B4D4
		// (set) Token: 0x060009AC RID: 2476 RVA: 0x0002D318 File Offset: 0x0002B518
		public unsafe static bool useModernHangulLineBreakingRules
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 914559, RefRangeEnd = 914562, XrefRangeStart = 914558, XrefRangeEnd = 914559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_get_useModernHangulLineBreakingRules_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 914562, XrefRangeEnd = 914563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_set_useModernHangulLineBreakingRules_Public_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x060009AD RID: 2477 RVA: 0x0002D360 File Offset: 0x0002B560
		public unsafe static TMP_Settings instance
		{
			[CallerCount(56)]
			[CachedScanResults(RefRangeStart = 914578, RefRangeEnd = 914634, XrefRangeStart = 914563, XrefRangeEnd = 914578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_get_instance_Public_Static_get_TMP_Settings_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TMP_Settings>(intPtr3) : null;
			}
		}

		// Token: 0x060009AE RID: 2478 RVA: 0x0002D3A8 File Offset: 0x0002B5A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 914634, XrefRangeEnd = 914652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TMP_Settings LoadDefaultSettings()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_LoadDefaultSettings_Public_Static_TMP_Settings_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TMP_Settings>(intPtr3) : null;
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x0002D3F0 File Offset: 0x0002B5F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 914652, XrefRangeEnd = 914658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TMP_Settings GetSettings()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_GetSettings_Public_Static_TMP_Settings_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TMP_Settings>(intPtr3) : null;
		}

		// Token: 0x060009B0 RID: 2480 RVA: 0x0002D438 File Offset: 0x0002B638
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 914658, XrefRangeEnd = 914664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TMP_FontAsset GetFontAsset()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_GetFontAsset_Public_Static_TMP_FontAsset_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TMP_FontAsset>(intPtr3) : null;
		}

		// Token: 0x060009B1 RID: 2481 RVA: 0x0002D480 File Offset: 0x0002B680
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 914664, XrefRangeEnd = 914670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TMP_SpriteAsset GetSpriteAsset()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_GetSpriteAsset_Public_Static_TMP_SpriteAsset_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TMP_SpriteAsset>(intPtr3) : null;
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x0002D4C8 File Offset: 0x0002B6C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 914670, XrefRangeEnd = 914676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TMP_StyleSheet GetStyleSheet()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_GetStyleSheet_Public_Static_TMP_StyleSheet_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TMP_StyleSheet>(intPtr3) : null;
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x0002D510 File Offset: 0x0002B710
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 914676, XrefRangeEnd = 914694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LoadLinebreakingRules()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_LoadLinebreakingRules_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009B4 RID: 2484 RVA: 0x0002D544 File Offset: 0x0002B744
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 914709, RefRangeEnd = 914713, XrefRangeStart = 914694, XrefRangeEnd = 914709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Dictionary<int, char> GetCharacters(TextAsset file)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(file);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr_GetCharacters_Private_Static_Dictionary_2_Int32_Char_TextAsset_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<int, char>>(intPtr3) : null;
			}
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x0002D5A4 File Offset: 0x0002B7A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 914713, XrefRangeEnd = 914714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TMP_Settings()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x0002D5F0 File Offset: 0x0002B7F0
		// Note: this type is marked as 'beforefieldinit'.
		static TMP_Settings()
		{
			Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "TMP_Settings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr);
			TMP_Settings.NativeFieldInfoPtr_s_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, "s_Instance");
			TMP_Settings.NativeFieldInfoPtr_m_enableWordWrapping = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, "m_enableWordWrapping");
			TMP_Settings.NativeFieldInfoPtr_m_enableKerning = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, "m_enableKerning");
			TMP_Settings.NativeFieldInfoPtr_m_enableExtraPadding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, "m_enableExtraPadding");
			TMP_Settings.NativeFieldInfoPtr_m_enableTintAllSprites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, "m_enableTintAllSprites");
			TMP_Settings.NativeFieldInfoPtr_m_enableParseEscapeCharacters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, "m_enableParseEscapeCharacters");
			TMP_Settings.NativeFieldInfoPtr_m_EnableRaycastTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, "m_EnableRaycastTarget");
			TMP_Settings.NativeFieldInfoPtr_m_GetFontFeaturesAtRuntime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, "m_GetFontFeaturesAtRuntime");
			TMP_Settings.NativeFieldInfoPtr_m_missingGlyphCharacter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, "m_missingGlyphCharacter");
			TMP_Settings.NativeFieldInfoPtr_m_warningsDisabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, "m_warningsDisabled");
			TMP_Settings.NativeFieldInfoPtr_m_defaultFontAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, "m_defaultFontAsset");
			TMP_Settings.NativeFieldInfoPtr_m_defaultFontAssetPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, "m_defaultFontAssetPath");
			TMP_Settings.NativeFieldInfoPtr_m_defaultFontSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, "m_defaultFontSize");
			TMP_Settings.NativeFieldInfoPtr_m_defaultAutoSizeMinRatio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, "m_defaultAutoSizeMinRatio");
			TMP_Settings.NativeFieldInfoPtr_m_defaultAutoSizeMaxRatio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, "m_defaultAutoSizeMaxRatio");
			TMP_Settings.NativeFieldInfoPtr_m_defaultTextMeshProTextContainerSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, "m_defaultTextMeshProTextContainerSize");
			TMP_Settings.NativeFieldInfoPtr_m_defaultTextMeshProUITextContainerSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, "m_defaultTextMeshProUITextContainerSize");
			TMP_Settings.NativeFieldInfoPtr_m_autoSizeTextContainer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, "m_autoSizeTextContainer");
			TMP_Settings.NativeFieldInfoPtr_m_IsTextObjectScaleStatic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, "m_IsTextObjectScaleStatic");
			TMP_Settings.NativeFieldInfoPtr_m_fallbackFontAssets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, "m_fallbackFontAssets");
			TMP_Settings.NativeFieldInfoPtr_m_matchMaterialPreset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, "m_matchMaterialPreset");
			TMP_Settings.NativeFieldInfoPtr_m_defaultSpriteAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, "m_defaultSpriteAsset");
			TMP_Settings.NativeFieldInfoPtr_m_defaultSpriteAssetPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, "m_defaultSpriteAssetPath");
			TMP_Settings.NativeFieldInfoPtr_m_enableEmojiSupport = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, "m_enableEmojiSupport");
			TMP_Settings.NativeFieldInfoPtr_m_MissingCharacterSpriteUnicode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, "m_MissingCharacterSpriteUnicode");
			TMP_Settings.NativeFieldInfoPtr_m_defaultColorGradientPresetsPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, "m_defaultColorGradientPresetsPath");
			TMP_Settings.NativeFieldInfoPtr_m_defaultStyleSheet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, "m_defaultStyleSheet");
			TMP_Settings.NativeFieldInfoPtr_m_StyleSheetsResourcePath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, "m_StyleSheetsResourcePath");
			TMP_Settings.NativeFieldInfoPtr_m_leadingCharacters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, "m_leadingCharacters");
			TMP_Settings.NativeFieldInfoPtr_m_followingCharacters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, "m_followingCharacters");
			TMP_Settings.NativeFieldInfoPtr_m_linebreakingRules = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, "m_linebreakingRules");
			TMP_Settings.NativeFieldInfoPtr_m_UseModernHangulLineBreakingRules = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, "m_UseModernHangulLineBreakingRules");
			TMP_Settings.NativeMethodInfoPtr_get_version_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664267);
			TMP_Settings.NativeMethodInfoPtr_get_enableWordWrapping_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664268);
			TMP_Settings.NativeMethodInfoPtr_get_enableKerning_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664269);
			TMP_Settings.NativeMethodInfoPtr_get_enableExtraPadding_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664270);
			TMP_Settings.NativeMethodInfoPtr_get_enableTintAllSprites_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664271);
			TMP_Settings.NativeMethodInfoPtr_get_enableParseEscapeCharacters_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664272);
			TMP_Settings.NativeMethodInfoPtr_get_enableRaycastTarget_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664273);
			TMP_Settings.NativeMethodInfoPtr_get_getFontFeaturesAtRuntime_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664274);
			TMP_Settings.NativeMethodInfoPtr_get_missingGlyphCharacter_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664275);
			TMP_Settings.NativeMethodInfoPtr_set_missingGlyphCharacter_Public_Static_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664276);
			TMP_Settings.NativeMethodInfoPtr_get_warningsDisabled_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664277);
			TMP_Settings.NativeMethodInfoPtr_get_defaultFontAsset_Public_Static_get_TMP_FontAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664278);
			TMP_Settings.NativeMethodInfoPtr_get_defaultFontAssetPath_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664279);
			TMP_Settings.NativeMethodInfoPtr_get_defaultFontSize_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664280);
			TMP_Settings.NativeMethodInfoPtr_get_defaultTextAutoSizingMinRatio_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664281);
			TMP_Settings.NativeMethodInfoPtr_get_defaultTextAutoSizingMaxRatio_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664282);
			TMP_Settings.NativeMethodInfoPtr_get_defaultTextMeshProTextContainerSize_Public_Static_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664283);
			TMP_Settings.NativeMethodInfoPtr_get_defaultTextMeshProUITextContainerSize_Public_Static_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664284);
			TMP_Settings.NativeMethodInfoPtr_get_autoSizeTextContainer_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664285);
			TMP_Settings.NativeMethodInfoPtr_get_isTextObjectScaleStatic_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664286);
			TMP_Settings.NativeMethodInfoPtr_set_isTextObjectScaleStatic_Public_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664287);
			TMP_Settings.NativeMethodInfoPtr_get_fallbackFontAssets_Public_Static_get_List_1_TMP_FontAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664288);
			TMP_Settings.NativeMethodInfoPtr_get_matchMaterialPreset_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664289);
			TMP_Settings.NativeMethodInfoPtr_get_defaultSpriteAsset_Public_Static_get_TMP_SpriteAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664290);
			TMP_Settings.NativeMethodInfoPtr_get_defaultSpriteAssetPath_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664291);
			TMP_Settings.NativeMethodInfoPtr_get_enableEmojiSupport_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664292);
			TMP_Settings.NativeMethodInfoPtr_set_enableEmojiSupport_Public_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664293);
			TMP_Settings.NativeMethodInfoPtr_get_missingCharacterSpriteUnicode_Public_Static_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664294);
			TMP_Settings.NativeMethodInfoPtr_set_missingCharacterSpriteUnicode_Public_Static_set_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664295);
			TMP_Settings.NativeMethodInfoPtr_get_defaultColorGradientPresetsPath_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664296);
			TMP_Settings.NativeMethodInfoPtr_get_defaultStyleSheet_Public_Static_get_TMP_StyleSheet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664297);
			TMP_Settings.NativeMethodInfoPtr_get_styleSheetsResourcePath_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664298);
			TMP_Settings.NativeMethodInfoPtr_get_leadingCharacters_Public_Static_get_TextAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664299);
			TMP_Settings.NativeMethodInfoPtr_get_followingCharacters_Public_Static_get_TextAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664300);
			TMP_Settings.NativeMethodInfoPtr_get_linebreakingRules_Public_Static_get_LineBreakingTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664301);
			TMP_Settings.NativeMethodInfoPtr_get_useModernHangulLineBreakingRules_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664302);
			TMP_Settings.NativeMethodInfoPtr_set_useModernHangulLineBreakingRules_Public_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664303);
			TMP_Settings.NativeMethodInfoPtr_get_instance_Public_Static_get_TMP_Settings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664304);
			TMP_Settings.NativeMethodInfoPtr_LoadDefaultSettings_Public_Static_TMP_Settings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664305);
			TMP_Settings.NativeMethodInfoPtr_GetSettings_Public_Static_TMP_Settings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664306);
			TMP_Settings.NativeMethodInfoPtr_GetFontAsset_Public_Static_TMP_FontAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664307);
			TMP_Settings.NativeMethodInfoPtr_GetSpriteAsset_Public_Static_TMP_SpriteAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664308);
			TMP_Settings.NativeMethodInfoPtr_GetStyleSheet_Public_Static_TMP_StyleSheet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664309);
			TMP_Settings.NativeMethodInfoPtr_LoadLinebreakingRules_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664310);
			TMP_Settings.NativeMethodInfoPtr_GetCharacters_Private_Static_Dictionary_2_Int32_Char_TextAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664311);
			TMP_Settings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, 100664312);
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x0000F6D8 File Offset: 0x0000D8D8
		public TMP_Settings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x060009B8 RID: 2488 RVA: 0x0002DC38 File Offset: 0x0002BE38
		// (set) Token: 0x060009B9 RID: 2489 RVA: 0x0002DC63 File Offset: 0x0002BE63
		public unsafe static TMP_Settings s_Instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TMP_Settings.NativeFieldInfoPtr_s_Instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_Settings>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_Settings.NativeFieldInfoPtr_s_Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x060009BA RID: 2490 RVA: 0x0002DC78 File Offset: 0x0002BE78
		// (set) Token: 0x060009BB RID: 2491 RVA: 0x0002DCA0 File Offset: 0x0002BEA0
		public unsafe bool m_enableWordWrapping
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_enableWordWrapping);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_enableWordWrapping)) = value;
			}
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x060009BC RID: 2492 RVA: 0x0002DCC4 File Offset: 0x0002BEC4
		// (set) Token: 0x060009BD RID: 2493 RVA: 0x0002DCEC File Offset: 0x0002BEEC
		public unsafe bool m_enableKerning
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_enableKerning);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_enableKerning)) = value;
			}
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x060009BE RID: 2494 RVA: 0x0002DD10 File Offset: 0x0002BF10
		// (set) Token: 0x060009BF RID: 2495 RVA: 0x0002DD38 File Offset: 0x0002BF38
		public unsafe bool m_enableExtraPadding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_enableExtraPadding);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_enableExtraPadding)) = value;
			}
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x060009C0 RID: 2496 RVA: 0x0002DD5C File Offset: 0x0002BF5C
		// (set) Token: 0x060009C1 RID: 2497 RVA: 0x0002DD84 File Offset: 0x0002BF84
		public unsafe bool m_enableTintAllSprites
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_enableTintAllSprites);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_enableTintAllSprites)) = value;
			}
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x060009C2 RID: 2498 RVA: 0x0002DDA8 File Offset: 0x0002BFA8
		// (set) Token: 0x060009C3 RID: 2499 RVA: 0x0002DDD0 File Offset: 0x0002BFD0
		public unsafe bool m_enableParseEscapeCharacters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_enableParseEscapeCharacters);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_enableParseEscapeCharacters)) = value;
			}
		}

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x060009C4 RID: 2500 RVA: 0x0002DDF4 File Offset: 0x0002BFF4
		// (set) Token: 0x060009C5 RID: 2501 RVA: 0x0002DE1C File Offset: 0x0002C01C
		public unsafe bool m_EnableRaycastTarget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_EnableRaycastTarget);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_EnableRaycastTarget)) = value;
			}
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x060009C6 RID: 2502 RVA: 0x0002DE40 File Offset: 0x0002C040
		// (set) Token: 0x060009C7 RID: 2503 RVA: 0x0002DE68 File Offset: 0x0002C068
		public unsafe bool m_GetFontFeaturesAtRuntime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_GetFontFeaturesAtRuntime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_GetFontFeaturesAtRuntime)) = value;
			}
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x060009C8 RID: 2504 RVA: 0x0002DE8C File Offset: 0x0002C08C
		// (set) Token: 0x060009C9 RID: 2505 RVA: 0x0002DEB4 File Offset: 0x0002C0B4
		public unsafe int m_missingGlyphCharacter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_missingGlyphCharacter);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_missingGlyphCharacter)) = value;
			}
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x060009CA RID: 2506 RVA: 0x0002DED8 File Offset: 0x0002C0D8
		// (set) Token: 0x060009CB RID: 2507 RVA: 0x0002DF00 File Offset: 0x0002C100
		public unsafe bool m_warningsDisabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_warningsDisabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_warningsDisabled)) = value;
			}
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x060009CC RID: 2508 RVA: 0x0002DF24 File Offset: 0x0002C124
		// (set) Token: 0x060009CD RID: 2509 RVA: 0x0002DF58 File Offset: 0x0002C158
		public unsafe TMP_FontAsset m_defaultFontAsset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_defaultFontAsset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_FontAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_defaultFontAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x060009CE RID: 2510 RVA: 0x0002DF80 File Offset: 0x0002C180
		// (set) Token: 0x060009CF RID: 2511 RVA: 0x0002DFA9 File Offset: 0x0002C1A9
		public unsafe string m_defaultFontAssetPath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_defaultFontAssetPath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_defaultFontAssetPath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x060009D0 RID: 2512 RVA: 0x0002DFD0 File Offset: 0x0002C1D0
		// (set) Token: 0x060009D1 RID: 2513 RVA: 0x0002DFF8 File Offset: 0x0002C1F8
		public unsafe float m_defaultFontSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_defaultFontSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_defaultFontSize)) = value;
			}
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x060009D2 RID: 2514 RVA: 0x0002E01C File Offset: 0x0002C21C
		// (set) Token: 0x060009D3 RID: 2515 RVA: 0x0002E044 File Offset: 0x0002C244
		public unsafe float m_defaultAutoSizeMinRatio
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_defaultAutoSizeMinRatio);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_defaultAutoSizeMinRatio)) = value;
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x060009D4 RID: 2516 RVA: 0x0002E068 File Offset: 0x0002C268
		// (set) Token: 0x060009D5 RID: 2517 RVA: 0x0002E090 File Offset: 0x0002C290
		public unsafe float m_defaultAutoSizeMaxRatio
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_defaultAutoSizeMaxRatio);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_defaultAutoSizeMaxRatio)) = value;
			}
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x060009D6 RID: 2518 RVA: 0x0002E0B4 File Offset: 0x0002C2B4
		// (set) Token: 0x060009D7 RID: 2519 RVA: 0x0002E0DC File Offset: 0x0002C2DC
		public unsafe Vector2 m_defaultTextMeshProTextContainerSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_defaultTextMeshProTextContainerSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_defaultTextMeshProTextContainerSize)) = value;
			}
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x060009D8 RID: 2520 RVA: 0x0002E100 File Offset: 0x0002C300
		// (set) Token: 0x060009D9 RID: 2521 RVA: 0x0002E128 File Offset: 0x0002C328
		public unsafe Vector2 m_defaultTextMeshProUITextContainerSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_defaultTextMeshProUITextContainerSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_defaultTextMeshProUITextContainerSize)) = value;
			}
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x060009DA RID: 2522 RVA: 0x0002E14C File Offset: 0x0002C34C
		// (set) Token: 0x060009DB RID: 2523 RVA: 0x0002E174 File Offset: 0x0002C374
		public unsafe bool m_autoSizeTextContainer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_autoSizeTextContainer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_autoSizeTextContainer)) = value;
			}
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x060009DC RID: 2524 RVA: 0x0002E198 File Offset: 0x0002C398
		// (set) Token: 0x060009DD RID: 2525 RVA: 0x0002E1C0 File Offset: 0x0002C3C0
		public unsafe bool m_IsTextObjectScaleStatic
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_IsTextObjectScaleStatic);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_IsTextObjectScaleStatic)) = value;
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x060009DE RID: 2526 RVA: 0x0002E1E4 File Offset: 0x0002C3E4
		// (set) Token: 0x060009DF RID: 2527 RVA: 0x0002E218 File Offset: 0x0002C418
		public unsafe List<TMP_FontAsset> m_fallbackFontAssets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_fallbackFontAssets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TMP_FontAsset>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_fallbackFontAssets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x060009E0 RID: 2528 RVA: 0x0002E240 File Offset: 0x0002C440
		// (set) Token: 0x060009E1 RID: 2529 RVA: 0x0002E268 File Offset: 0x0002C468
		public unsafe bool m_matchMaterialPreset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_matchMaterialPreset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_matchMaterialPreset)) = value;
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x060009E2 RID: 2530 RVA: 0x0002E28C File Offset: 0x0002C48C
		// (set) Token: 0x060009E3 RID: 2531 RVA: 0x0002E2C0 File Offset: 0x0002C4C0
		public unsafe TMP_SpriteAsset m_defaultSpriteAsset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_defaultSpriteAsset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_SpriteAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_defaultSpriteAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x060009E4 RID: 2532 RVA: 0x0002E2E8 File Offset: 0x0002C4E8
		// (set) Token: 0x060009E5 RID: 2533 RVA: 0x0002E311 File Offset: 0x0002C511
		public unsafe string m_defaultSpriteAssetPath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_defaultSpriteAssetPath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_defaultSpriteAssetPath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x060009E6 RID: 2534 RVA: 0x0002E338 File Offset: 0x0002C538
		// (set) Token: 0x060009E7 RID: 2535 RVA: 0x0002E360 File Offset: 0x0002C560
		public unsafe bool m_enableEmojiSupport
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_enableEmojiSupport);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_enableEmojiSupport)) = value;
			}
		}

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x060009E8 RID: 2536 RVA: 0x0002E384 File Offset: 0x0002C584
		// (set) Token: 0x060009E9 RID: 2537 RVA: 0x0002E3AC File Offset: 0x0002C5AC
		public unsafe uint m_MissingCharacterSpriteUnicode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_MissingCharacterSpriteUnicode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_MissingCharacterSpriteUnicode)) = value;
			}
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x060009EA RID: 2538 RVA: 0x0002E3D0 File Offset: 0x0002C5D0
		// (set) Token: 0x060009EB RID: 2539 RVA: 0x0002E3F9 File Offset: 0x0002C5F9
		public unsafe string m_defaultColorGradientPresetsPath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_defaultColorGradientPresetsPath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_defaultColorGradientPresetsPath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x060009EC RID: 2540 RVA: 0x0002E420 File Offset: 0x0002C620
		// (set) Token: 0x060009ED RID: 2541 RVA: 0x0002E454 File Offset: 0x0002C654
		public unsafe TMP_StyleSheet m_defaultStyleSheet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_defaultStyleSheet);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_StyleSheet>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_defaultStyleSheet), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x060009EE RID: 2542 RVA: 0x0002E47C File Offset: 0x0002C67C
		// (set) Token: 0x060009EF RID: 2543 RVA: 0x0002E4A5 File Offset: 0x0002C6A5
		public unsafe string m_StyleSheetsResourcePath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_StyleSheetsResourcePath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_StyleSheetsResourcePath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x060009F0 RID: 2544 RVA: 0x0002E4CC File Offset: 0x0002C6CC
		// (set) Token: 0x060009F1 RID: 2545 RVA: 0x0002E500 File Offset: 0x0002C700
		public unsafe TextAsset m_leadingCharacters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_leadingCharacters);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_leadingCharacters), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x060009F2 RID: 2546 RVA: 0x0002E528 File Offset: 0x0002C728
		// (set) Token: 0x060009F3 RID: 2547 RVA: 0x0002E55C File Offset: 0x0002C75C
		public unsafe TextAsset m_followingCharacters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_followingCharacters);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_followingCharacters), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x060009F4 RID: 2548 RVA: 0x0002E584 File Offset: 0x0002C784
		// (set) Token: 0x060009F5 RID: 2549 RVA: 0x0002E5B8 File Offset: 0x0002C7B8
		public unsafe TMP_Settings.LineBreakingTable m_linebreakingRules
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_linebreakingRules);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_Settings.LineBreakingTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_linebreakingRules), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x060009F6 RID: 2550 RVA: 0x0002E5E0 File Offset: 0x0002C7E0
		// (set) Token: 0x060009F7 RID: 2551 RVA: 0x0002E608 File Offset: 0x0002C808
		public unsafe bool m_UseModernHangulLineBreakingRules
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_UseModernHangulLineBreakingRules);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.NativeFieldInfoPtr_m_UseModernHangulLineBreakingRules)) = value;
			}
		}

		// Token: 0x040007A2 RID: 1954
		private static readonly IntPtr NativeFieldInfoPtr_s_Instance;

		// Token: 0x040007A3 RID: 1955
		private static readonly IntPtr NativeFieldInfoPtr_m_enableWordWrapping;

		// Token: 0x040007A4 RID: 1956
		private static readonly IntPtr NativeFieldInfoPtr_m_enableKerning;

		// Token: 0x040007A5 RID: 1957
		private static readonly IntPtr NativeFieldInfoPtr_m_enableExtraPadding;

		// Token: 0x040007A6 RID: 1958
		private static readonly IntPtr NativeFieldInfoPtr_m_enableTintAllSprites;

		// Token: 0x040007A7 RID: 1959
		private static readonly IntPtr NativeFieldInfoPtr_m_enableParseEscapeCharacters;

		// Token: 0x040007A8 RID: 1960
		private static readonly IntPtr NativeFieldInfoPtr_m_EnableRaycastTarget;

		// Token: 0x040007A9 RID: 1961
		private static readonly IntPtr NativeFieldInfoPtr_m_GetFontFeaturesAtRuntime;

		// Token: 0x040007AA RID: 1962
		private static readonly IntPtr NativeFieldInfoPtr_m_missingGlyphCharacter;

		// Token: 0x040007AB RID: 1963
		private static readonly IntPtr NativeFieldInfoPtr_m_warningsDisabled;

		// Token: 0x040007AC RID: 1964
		private static readonly IntPtr NativeFieldInfoPtr_m_defaultFontAsset;

		// Token: 0x040007AD RID: 1965
		private static readonly IntPtr NativeFieldInfoPtr_m_defaultFontAssetPath;

		// Token: 0x040007AE RID: 1966
		private static readonly IntPtr NativeFieldInfoPtr_m_defaultFontSize;

		// Token: 0x040007AF RID: 1967
		private static readonly IntPtr NativeFieldInfoPtr_m_defaultAutoSizeMinRatio;

		// Token: 0x040007B0 RID: 1968
		private static readonly IntPtr NativeFieldInfoPtr_m_defaultAutoSizeMaxRatio;

		// Token: 0x040007B1 RID: 1969
		private static readonly IntPtr NativeFieldInfoPtr_m_defaultTextMeshProTextContainerSize;

		// Token: 0x040007B2 RID: 1970
		private static readonly IntPtr NativeFieldInfoPtr_m_defaultTextMeshProUITextContainerSize;

		// Token: 0x040007B3 RID: 1971
		private static readonly IntPtr NativeFieldInfoPtr_m_autoSizeTextContainer;

		// Token: 0x040007B4 RID: 1972
		private static readonly IntPtr NativeFieldInfoPtr_m_IsTextObjectScaleStatic;

		// Token: 0x040007B5 RID: 1973
		private static readonly IntPtr NativeFieldInfoPtr_m_fallbackFontAssets;

		// Token: 0x040007B6 RID: 1974
		private static readonly IntPtr NativeFieldInfoPtr_m_matchMaterialPreset;

		// Token: 0x040007B7 RID: 1975
		private static readonly IntPtr NativeFieldInfoPtr_m_defaultSpriteAsset;

		// Token: 0x040007B8 RID: 1976
		private static readonly IntPtr NativeFieldInfoPtr_m_defaultSpriteAssetPath;

		// Token: 0x040007B9 RID: 1977
		private static readonly IntPtr NativeFieldInfoPtr_m_enableEmojiSupport;

		// Token: 0x040007BA RID: 1978
		private static readonly IntPtr NativeFieldInfoPtr_m_MissingCharacterSpriteUnicode;

		// Token: 0x040007BB RID: 1979
		private static readonly IntPtr NativeFieldInfoPtr_m_defaultColorGradientPresetsPath;

		// Token: 0x040007BC RID: 1980
		private static readonly IntPtr NativeFieldInfoPtr_m_defaultStyleSheet;

		// Token: 0x040007BD RID: 1981
		private static readonly IntPtr NativeFieldInfoPtr_m_StyleSheetsResourcePath;

		// Token: 0x040007BE RID: 1982
		private static readonly IntPtr NativeFieldInfoPtr_m_leadingCharacters;

		// Token: 0x040007BF RID: 1983
		private static readonly IntPtr NativeFieldInfoPtr_m_followingCharacters;

		// Token: 0x040007C0 RID: 1984
		private static readonly IntPtr NativeFieldInfoPtr_m_linebreakingRules;

		// Token: 0x040007C1 RID: 1985
		private static readonly IntPtr NativeFieldInfoPtr_m_UseModernHangulLineBreakingRules;

		// Token: 0x040007C2 RID: 1986
		private static readonly IntPtr NativeMethodInfoPtr_get_version_Public_Static_get_String_0;

		// Token: 0x040007C3 RID: 1987
		private static readonly IntPtr NativeMethodInfoPtr_get_enableWordWrapping_Public_Static_get_Boolean_0;

		// Token: 0x040007C4 RID: 1988
		private static readonly IntPtr NativeMethodInfoPtr_get_enableKerning_Public_Static_get_Boolean_0;

		// Token: 0x040007C5 RID: 1989
		private static readonly IntPtr NativeMethodInfoPtr_get_enableExtraPadding_Public_Static_get_Boolean_0;

		// Token: 0x040007C6 RID: 1990
		private static readonly IntPtr NativeMethodInfoPtr_get_enableTintAllSprites_Public_Static_get_Boolean_0;

		// Token: 0x040007C7 RID: 1991
		private static readonly IntPtr NativeMethodInfoPtr_get_enableParseEscapeCharacters_Public_Static_get_Boolean_0;

		// Token: 0x040007C8 RID: 1992
		private static readonly IntPtr NativeMethodInfoPtr_get_enableRaycastTarget_Public_Static_get_Boolean_0;

		// Token: 0x040007C9 RID: 1993
		private static readonly IntPtr NativeMethodInfoPtr_get_getFontFeaturesAtRuntime_Public_Static_get_Boolean_0;

		// Token: 0x040007CA RID: 1994
		private static readonly IntPtr NativeMethodInfoPtr_get_missingGlyphCharacter_Public_Static_get_Int32_0;

		// Token: 0x040007CB RID: 1995
		private static readonly IntPtr NativeMethodInfoPtr_set_missingGlyphCharacter_Public_Static_set_Void_Int32_0;

		// Token: 0x040007CC RID: 1996
		private static readonly IntPtr NativeMethodInfoPtr_get_warningsDisabled_Public_Static_get_Boolean_0;

		// Token: 0x040007CD RID: 1997
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultFontAsset_Public_Static_get_TMP_FontAsset_0;

		// Token: 0x040007CE RID: 1998
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultFontAssetPath_Public_Static_get_String_0;

		// Token: 0x040007CF RID: 1999
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultFontSize_Public_Static_get_Single_0;

		// Token: 0x040007D0 RID: 2000
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultTextAutoSizingMinRatio_Public_Static_get_Single_0;

		// Token: 0x040007D1 RID: 2001
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultTextAutoSizingMaxRatio_Public_Static_get_Single_0;

		// Token: 0x040007D2 RID: 2002
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultTextMeshProTextContainerSize_Public_Static_get_Vector2_0;

		// Token: 0x040007D3 RID: 2003
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultTextMeshProUITextContainerSize_Public_Static_get_Vector2_0;

		// Token: 0x040007D4 RID: 2004
		private static readonly IntPtr NativeMethodInfoPtr_get_autoSizeTextContainer_Public_Static_get_Boolean_0;

		// Token: 0x040007D5 RID: 2005
		private static readonly IntPtr NativeMethodInfoPtr_get_isTextObjectScaleStatic_Public_Static_get_Boolean_0;

		// Token: 0x040007D6 RID: 2006
		private static readonly IntPtr NativeMethodInfoPtr_set_isTextObjectScaleStatic_Public_Static_set_Void_Boolean_0;

		// Token: 0x040007D7 RID: 2007
		private static readonly IntPtr NativeMethodInfoPtr_get_fallbackFontAssets_Public_Static_get_List_1_TMP_FontAsset_0;

		// Token: 0x040007D8 RID: 2008
		private static readonly IntPtr NativeMethodInfoPtr_get_matchMaterialPreset_Public_Static_get_Boolean_0;

		// Token: 0x040007D9 RID: 2009
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultSpriteAsset_Public_Static_get_TMP_SpriteAsset_0;

		// Token: 0x040007DA RID: 2010
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultSpriteAssetPath_Public_Static_get_String_0;

		// Token: 0x040007DB RID: 2011
		private static readonly IntPtr NativeMethodInfoPtr_get_enableEmojiSupport_Public_Static_get_Boolean_0;

		// Token: 0x040007DC RID: 2012
		private static readonly IntPtr NativeMethodInfoPtr_set_enableEmojiSupport_Public_Static_set_Void_Boolean_0;

		// Token: 0x040007DD RID: 2013
		private static readonly IntPtr NativeMethodInfoPtr_get_missingCharacterSpriteUnicode_Public_Static_get_UInt32_0;

		// Token: 0x040007DE RID: 2014
		private static readonly IntPtr NativeMethodInfoPtr_set_missingCharacterSpriteUnicode_Public_Static_set_Void_UInt32_0;

		// Token: 0x040007DF RID: 2015
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultColorGradientPresetsPath_Public_Static_get_String_0;

		// Token: 0x040007E0 RID: 2016
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultStyleSheet_Public_Static_get_TMP_StyleSheet_0;

		// Token: 0x040007E1 RID: 2017
		private static readonly IntPtr NativeMethodInfoPtr_get_styleSheetsResourcePath_Public_Static_get_String_0;

		// Token: 0x040007E2 RID: 2018
		private static readonly IntPtr NativeMethodInfoPtr_get_leadingCharacters_Public_Static_get_TextAsset_0;

		// Token: 0x040007E3 RID: 2019
		private static readonly IntPtr NativeMethodInfoPtr_get_followingCharacters_Public_Static_get_TextAsset_0;

		// Token: 0x040007E4 RID: 2020
		private static readonly IntPtr NativeMethodInfoPtr_get_linebreakingRules_Public_Static_get_LineBreakingTable_0;

		// Token: 0x040007E5 RID: 2021
		private static readonly IntPtr NativeMethodInfoPtr_get_useModernHangulLineBreakingRules_Public_Static_get_Boolean_0;

		// Token: 0x040007E6 RID: 2022
		private static readonly IntPtr NativeMethodInfoPtr_set_useModernHangulLineBreakingRules_Public_Static_set_Void_Boolean_0;

		// Token: 0x040007E7 RID: 2023
		private static readonly IntPtr NativeMethodInfoPtr_get_instance_Public_Static_get_TMP_Settings_0;

		// Token: 0x040007E8 RID: 2024
		private static readonly IntPtr NativeMethodInfoPtr_LoadDefaultSettings_Public_Static_TMP_Settings_0;

		// Token: 0x040007E9 RID: 2025
		private static readonly IntPtr NativeMethodInfoPtr_GetSettings_Public_Static_TMP_Settings_0;

		// Token: 0x040007EA RID: 2026
		private static readonly IntPtr NativeMethodInfoPtr_GetFontAsset_Public_Static_TMP_FontAsset_0;

		// Token: 0x040007EB RID: 2027
		private static readonly IntPtr NativeMethodInfoPtr_GetSpriteAsset_Public_Static_TMP_SpriteAsset_0;

		// Token: 0x040007EC RID: 2028
		private static readonly IntPtr NativeMethodInfoPtr_GetStyleSheet_Public_Static_TMP_StyleSheet_0;

		// Token: 0x040007ED RID: 2029
		private static readonly IntPtr NativeMethodInfoPtr_LoadLinebreakingRules_Public_Static_Void_0;

		// Token: 0x040007EE RID: 2030
		private static readonly IntPtr NativeMethodInfoPtr_GetCharacters_Private_Static_Dictionary_2_Int32_Char_TextAsset_0;

		// Token: 0x040007EF RID: 2031
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200007E RID: 126
		public class LineBreakingTable : global::Il2CppSystem.Object
		{
			// Token: 0x060009F8 RID: 2552 RVA: 0x0002E62C File Offset: 0x0002C82C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LineBreakingTable()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_Settings.LineBreakingTable>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_Settings.LineBreakingTable.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060009F9 RID: 2553 RVA: 0x0002E678 File Offset: 0x0002C878
			// Note: this type is marked as 'beforefieldinit'.
			static LineBreakingTable()
			{
				Il2CppClassPointerStore<TMP_Settings.LineBreakingTable>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TMP_Settings>.NativeClassPtr, "LineBreakingTable");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_Settings.LineBreakingTable>.NativeClassPtr);
				TMP_Settings.LineBreakingTable.NativeFieldInfoPtr_leadingCharacters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Settings.LineBreakingTable>.NativeClassPtr, "leadingCharacters");
				TMP_Settings.LineBreakingTable.NativeFieldInfoPtr_followingCharacters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_Settings.LineBreakingTable>.NativeClassPtr, "followingCharacters");
				TMP_Settings.LineBreakingTable.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_Settings.LineBreakingTable>.NativeClassPtr, 100664313);
			}

			// Token: 0x060009FA RID: 2554 RVA: 0x00002240 File Offset: 0x00000440
			public LineBreakingTable(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000379 RID: 889
			// (get) Token: 0x060009FB RID: 2555 RVA: 0x0002E6E0 File Offset: 0x0002C8E0
			// (set) Token: 0x060009FC RID: 2556 RVA: 0x0002E714 File Offset: 0x0002C914
			public unsafe Dictionary<int, char> leadingCharacters
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.LineBreakingTable.NativeFieldInfoPtr_leadingCharacters);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, char>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.LineBreakingTable.NativeFieldInfoPtr_leadingCharacters), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700037A RID: 890
			// (get) Token: 0x060009FD RID: 2557 RVA: 0x0002E73C File Offset: 0x0002C93C
			// (set) Token: 0x060009FE RID: 2558 RVA: 0x0002E770 File Offset: 0x0002C970
			public unsafe Dictionary<int, char> followingCharacters
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.LineBreakingTable.NativeFieldInfoPtr_followingCharacters);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, char>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TMP_Settings.LineBreakingTable.NativeFieldInfoPtr_followingCharacters), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040007F0 RID: 2032
			private static readonly IntPtr NativeFieldInfoPtr_leadingCharacters;

			// Token: 0x040007F1 RID: 2033
			private static readonly IntPtr NativeFieldInfoPtr_followingCharacters;

			// Token: 0x040007F2 RID: 2034
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
