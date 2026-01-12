using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x0200003C RID: 60
	[Serializable]
	public class TextSettings : ScriptableObject
	{
		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x060004F5 RID: 1269 RVA: 0x00016B38 File Offset: 0x00014D38
		// (set) Token: 0x060004F6 RID: 1270 RVA: 0x00016B84 File Offset: 0x00014D84
		public unsafe string version
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextSettings.NativeMethodInfoPtr_get_version_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextSettings.NativeMethodInfoPtr_set_version_Internal_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x060004F7 RID: 1271 RVA: 0x00016BE0 File Offset: 0x00014DE0
		// (set) Token: 0x060004F8 RID: 1272 RVA: 0x00016C38 File Offset: 0x00014E38
		public unsafe FontAsset defaultFontAsset
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextSettings.NativeMethodInfoPtr_get_defaultFontAsset_Public_get_FontAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FontAsset>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextSettings.NativeMethodInfoPtr_set_defaultFontAsset_Public_set_Void_FontAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x060004F9 RID: 1273 RVA: 0x00016C94 File Offset: 0x00014E94
		// (set) Token: 0x060004FA RID: 1274 RVA: 0x00016CE0 File Offset: 0x00014EE0
		public unsafe string defaultFontAssetPath
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextSettings.NativeMethodInfoPtr_get_defaultFontAssetPath_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextSettings.NativeMethodInfoPtr_set_defaultFontAssetPath_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x060004FB RID: 1275 RVA: 0x00016D3C File Offset: 0x00014F3C
		// (set) Token: 0x060004FC RID: 1276 RVA: 0x00016D94 File Offset: 0x00014F94
		public unsafe List<FontAsset> fallbackFontAssets
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextSettings.NativeMethodInfoPtr_get_fallbackFontAssets_Public_get_List_1_FontAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<FontAsset>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextSettings.NativeMethodInfoPtr_set_fallbackFontAssets_Public_set_Void_List_1_FontAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x060004FD RID: 1277 RVA: 0x00016DF0 File Offset: 0x00014FF0
		// (set) Token: 0x060004FE RID: 1278 RVA: 0x00016E40 File Offset: 0x00015040
		public unsafe bool matchMaterialPreset
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextSettings.NativeMethodInfoPtr_get_matchMaterialPreset_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextSettings.NativeMethodInfoPtr_set_matchMaterialPreset_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x060004FF RID: 1279 RVA: 0x00016E94 File Offset: 0x00015094
		// (set) Token: 0x06000500 RID: 1280 RVA: 0x00016EE4 File Offset: 0x000150E4
		public unsafe int missingCharacterUnicode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextSettings.NativeMethodInfoPtr_get_missingCharacterUnicode_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 173242, RefRangeEnd = 173254, XrefRangeStart = 173242, XrefRangeEnd = 173254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextSettings.NativeMethodInfoPtr_set_missingCharacterUnicode_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06000501 RID: 1281 RVA: 0x00016F38 File Offset: 0x00015138
		// (set) Token: 0x06000502 RID: 1282 RVA: 0x00016F88 File Offset: 0x00015188
		public unsafe bool clearDynamicDataOnBuild
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextSettings.NativeMethodInfoPtr_get_clearDynamicDataOnBuild_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextSettings.NativeMethodInfoPtr_set_clearDynamicDataOnBuild_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06000503 RID: 1283 RVA: 0x00016FDC File Offset: 0x000151DC
		// (set) Token: 0x06000504 RID: 1284 RVA: 0x00017034 File Offset: 0x00015234
		public unsafe SpriteAsset defaultSpriteAsset
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextSettings.NativeMethodInfoPtr_get_defaultSpriteAsset_Public_get_SpriteAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SpriteAsset>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextSettings.NativeMethodInfoPtr_set_defaultSpriteAsset_Public_set_Void_SpriteAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06000505 RID: 1285 RVA: 0x00017090 File Offset: 0x00015290
		// (set) Token: 0x06000506 RID: 1286 RVA: 0x000170DC File Offset: 0x000152DC
		public unsafe string defaultSpriteAssetPath
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextSettings.NativeMethodInfoPtr_get_defaultSpriteAssetPath_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextSettings.NativeMethodInfoPtr_set_defaultSpriteAssetPath_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000507 RID: 1287 RVA: 0x00017138 File Offset: 0x00015338
		// (set) Token: 0x06000508 RID: 1288 RVA: 0x00017190 File Offset: 0x00015390
		public unsafe List<SpriteAsset> fallbackSpriteAssets
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextSettings.NativeMethodInfoPtr_get_fallbackSpriteAssets_Public_get_List_1_SpriteAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<SpriteAsset>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextSettings.NativeMethodInfoPtr_set_fallbackSpriteAssets_Public_set_Void_List_1_SpriteAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000509 RID: 1289 RVA: 0x000171EC File Offset: 0x000153EC
		// (set) Token: 0x0600050A RID: 1290 RVA: 0x0001723C File Offset: 0x0001543C
		public unsafe uint missingSpriteCharacterUnicode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextSettings.NativeMethodInfoPtr_get_missingSpriteCharacterUnicode_Public_get_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 54229, RefRangeEnd = 54245, XrefRangeStart = 54229, XrefRangeEnd = 54245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextSettings.NativeMethodInfoPtr_set_missingSpriteCharacterUnicode_Public_set_Void_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x0600050B RID: 1291 RVA: 0x00017290 File Offset: 0x00015490
		// (set) Token: 0x0600050C RID: 1292 RVA: 0x000172E8 File Offset: 0x000154E8
		public unsafe TextStyleSheet defaultStyleSheet
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextSettings.NativeMethodInfoPtr_get_defaultStyleSheet_Public_get_TextStyleSheet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextStyleSheet>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextSettings.NativeMethodInfoPtr_set_defaultStyleSheet_Public_set_Void_TextStyleSheet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x0600050D RID: 1293 RVA: 0x00017344 File Offset: 0x00015544
		// (set) Token: 0x0600050E RID: 1294 RVA: 0x00017390 File Offset: 0x00015590
		public unsafe string styleSheetsResourcePath
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextSettings.NativeMethodInfoPtr_get_styleSheetsResourcePath_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextSettings.NativeMethodInfoPtr_set_styleSheetsResourcePath_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x0600050F RID: 1295 RVA: 0x000173EC File Offset: 0x000155EC
		// (set) Token: 0x06000510 RID: 1296 RVA: 0x00017438 File Offset: 0x00015638
		public unsafe string defaultColorGradientPresetsPath
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextSettings.NativeMethodInfoPtr_get_defaultColorGradientPresetsPath_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextSettings.NativeMethodInfoPtr_set_defaultColorGradientPresetsPath_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000511 RID: 1297 RVA: 0x00017494 File Offset: 0x00015694
		// (set) Token: 0x06000512 RID: 1298 RVA: 0x000174EC File Offset: 0x000156EC
		public unsafe UnicodeLineBreakingRules lineBreakingRules
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1046880, RefRangeEnd = 1046884, XrefRangeStart = 1046872, XrefRangeEnd = 1046880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextSettings.NativeMethodInfoPtr_get_lineBreakingRules_Public_get_UnicodeLineBreakingRules_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnicodeLineBreakingRules>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextSettings.NativeMethodInfoPtr_set_lineBreakingRules_Public_set_Void_UnicodeLineBreakingRules_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000513 RID: 1299 RVA: 0x00017548 File Offset: 0x00015748
		// (set) Token: 0x06000514 RID: 1300 RVA: 0x00017598 File Offset: 0x00015798
		public unsafe bool displayWarnings
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 365639, RefRangeEnd = 365640, XrefRangeStart = 365639, XrefRangeEnd = 365640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextSettings.NativeMethodInfoPtr_get_displayWarnings_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextSettings.NativeMethodInfoPtr_set_displayWarnings_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x000175EC File Offset: 0x000157EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1046920, RefRangeEnd = 1046921, XrefRangeStart = 1046884, XrefRangeEnd = 1046920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitializeFontReferenceLookup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextSettings.NativeMethodInfoPtr_InitializeFontReferenceLookup_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x00017630 File Offset: 0x00015830
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1046970, RefRangeEnd = 1046976, XrefRangeStart = 1046921, XrefRangeEnd = 1046970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FontAsset GetCachedFontAssetInternal(Font font)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(font);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextSettings.NativeMethodInfoPtr_GetCachedFontAssetInternal_Protected_FontAsset_Font_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FontAsset>(intPtr3) : null;
			}
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x000176A0 File Offset: 0x000158A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1047001, RefRangeEnd = 1047002, XrefRangeStart = 1046976, XrefRangeEnd = 1047001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextSettings()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextSettings>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextSettings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x000176EC File Offset: 0x000158EC
		// Note: this type is marked as 'beforefieldinit'.
		static TextSettings()
		{
			Il2CppClassPointerStore<TextSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TextCoreTextEngineModule.dll", "UnityEngine.TextCore.Text", "TextSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextSettings>.NativeClassPtr);
			TextSettings.NativeFieldInfoPtr_m_Version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, "m_Version");
			TextSettings.NativeFieldInfoPtr_m_DefaultFontAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, "m_DefaultFontAsset");
			TextSettings.NativeFieldInfoPtr_m_DefaultFontAssetPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, "m_DefaultFontAssetPath");
			TextSettings.NativeFieldInfoPtr_m_FallbackFontAssets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, "m_FallbackFontAssets");
			TextSettings.NativeFieldInfoPtr_m_MatchMaterialPreset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, "m_MatchMaterialPreset");
			TextSettings.NativeFieldInfoPtr_m_MissingCharacterUnicode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, "m_MissingCharacterUnicode");
			TextSettings.NativeFieldInfoPtr_m_ClearDynamicDataOnBuild = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, "m_ClearDynamicDataOnBuild");
			TextSettings.NativeFieldInfoPtr_m_DefaultSpriteAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, "m_DefaultSpriteAsset");
			TextSettings.NativeFieldInfoPtr_m_DefaultSpriteAssetPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, "m_DefaultSpriteAssetPath");
			TextSettings.NativeFieldInfoPtr_m_FallbackSpriteAssets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, "m_FallbackSpriteAssets");
			TextSettings.NativeFieldInfoPtr_m_MissingSpriteCharacterUnicode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, "m_MissingSpriteCharacterUnicode");
			TextSettings.NativeFieldInfoPtr_m_DefaultStyleSheet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, "m_DefaultStyleSheet");
			TextSettings.NativeFieldInfoPtr_m_StyleSheetsResourcePath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, "m_StyleSheetsResourcePath");
			TextSettings.NativeFieldInfoPtr_m_DefaultColorGradientPresetsPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, "m_DefaultColorGradientPresetsPath");
			TextSettings.NativeFieldInfoPtr_m_UnicodeLineBreakingRules = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, "m_UnicodeLineBreakingRules");
			TextSettings.NativeFieldInfoPtr_m_DisplayWarnings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, "m_DisplayWarnings");
			TextSettings.NativeFieldInfoPtr_m_FontLookup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, "m_FontLookup");
			TextSettings.NativeFieldInfoPtr_m_FontReferences = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, "m_FontReferences");
			TextSettings.NativeMethodInfoPtr_get_version_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, 100663604);
			TextSettings.NativeMethodInfoPtr_set_version_Internal_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, 100663605);
			TextSettings.NativeMethodInfoPtr_get_defaultFontAsset_Public_get_FontAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, 100663606);
			TextSettings.NativeMethodInfoPtr_set_defaultFontAsset_Public_set_Void_FontAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, 100663607);
			TextSettings.NativeMethodInfoPtr_get_defaultFontAssetPath_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, 100663608);
			TextSettings.NativeMethodInfoPtr_set_defaultFontAssetPath_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, 100663609);
			TextSettings.NativeMethodInfoPtr_get_fallbackFontAssets_Public_get_List_1_FontAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, 100663610);
			TextSettings.NativeMethodInfoPtr_set_fallbackFontAssets_Public_set_Void_List_1_FontAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, 100663611);
			TextSettings.NativeMethodInfoPtr_get_matchMaterialPreset_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, 100663612);
			TextSettings.NativeMethodInfoPtr_set_matchMaterialPreset_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, 100663613);
			TextSettings.NativeMethodInfoPtr_get_missingCharacterUnicode_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, 100663614);
			TextSettings.NativeMethodInfoPtr_set_missingCharacterUnicode_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, 100663615);
			TextSettings.NativeMethodInfoPtr_get_clearDynamicDataOnBuild_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, 100663616);
			TextSettings.NativeMethodInfoPtr_set_clearDynamicDataOnBuild_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, 100663617);
			TextSettings.NativeMethodInfoPtr_get_defaultSpriteAsset_Public_get_SpriteAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, 100663618);
			TextSettings.NativeMethodInfoPtr_set_defaultSpriteAsset_Public_set_Void_SpriteAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, 100663619);
			TextSettings.NativeMethodInfoPtr_get_defaultSpriteAssetPath_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, 100663620);
			TextSettings.NativeMethodInfoPtr_set_defaultSpriteAssetPath_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, 100663621);
			TextSettings.NativeMethodInfoPtr_get_fallbackSpriteAssets_Public_get_List_1_SpriteAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, 100663622);
			TextSettings.NativeMethodInfoPtr_set_fallbackSpriteAssets_Public_set_Void_List_1_SpriteAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, 100663623);
			TextSettings.NativeMethodInfoPtr_get_missingSpriteCharacterUnicode_Public_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, 100663624);
			TextSettings.NativeMethodInfoPtr_set_missingSpriteCharacterUnicode_Public_set_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, 100663625);
			TextSettings.NativeMethodInfoPtr_get_defaultStyleSheet_Public_get_TextStyleSheet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, 100663626);
			TextSettings.NativeMethodInfoPtr_set_defaultStyleSheet_Public_set_Void_TextStyleSheet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, 100663627);
			TextSettings.NativeMethodInfoPtr_get_styleSheetsResourcePath_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, 100663628);
			TextSettings.NativeMethodInfoPtr_set_styleSheetsResourcePath_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, 100663629);
			TextSettings.NativeMethodInfoPtr_get_defaultColorGradientPresetsPath_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, 100663630);
			TextSettings.NativeMethodInfoPtr_set_defaultColorGradientPresetsPath_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, 100663631);
			TextSettings.NativeMethodInfoPtr_get_lineBreakingRules_Public_get_UnicodeLineBreakingRules_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, 100663632);
			TextSettings.NativeMethodInfoPtr_set_lineBreakingRules_Public_set_Void_UnicodeLineBreakingRules_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, 100663633);
			TextSettings.NativeMethodInfoPtr_get_displayWarnings_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, 100663634);
			TextSettings.NativeMethodInfoPtr_set_displayWarnings_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, 100663635);
			TextSettings.NativeMethodInfoPtr_InitializeFontReferenceLookup_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, 100663636);
			TextSettings.NativeMethodInfoPtr_GetCachedFontAssetInternal_Protected_FontAsset_Font_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, 100663637);
			TextSettings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, 100663638);
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x0000BB7C File Offset: 0x00009D7C
		public TextSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x0600051A RID: 1306 RVA: 0x00017B40 File Offset: 0x00015D40
		// (set) Token: 0x0600051B RID: 1307 RVA: 0x00017B69 File Offset: 0x00015D69
		public unsafe string m_Version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.NativeFieldInfoPtr_m_Version);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.NativeFieldInfoPtr_m_Version), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x0600051C RID: 1308 RVA: 0x00017B90 File Offset: 0x00015D90
		// (set) Token: 0x0600051D RID: 1309 RVA: 0x00017BC4 File Offset: 0x00015DC4
		public unsafe FontAsset m_DefaultFontAsset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.NativeFieldInfoPtr_m_DefaultFontAsset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FontAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.NativeFieldInfoPtr_m_DefaultFontAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x0600051E RID: 1310 RVA: 0x00017BEC File Offset: 0x00015DEC
		// (set) Token: 0x0600051F RID: 1311 RVA: 0x00017C15 File Offset: 0x00015E15
		public unsafe string m_DefaultFontAssetPath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.NativeFieldInfoPtr_m_DefaultFontAssetPath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.NativeFieldInfoPtr_m_DefaultFontAssetPath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000520 RID: 1312 RVA: 0x00017C3C File Offset: 0x00015E3C
		// (set) Token: 0x06000521 RID: 1313 RVA: 0x00017C70 File Offset: 0x00015E70
		public unsafe List<FontAsset> m_FallbackFontAssets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.NativeFieldInfoPtr_m_FallbackFontAssets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<FontAsset>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.NativeFieldInfoPtr_m_FallbackFontAssets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000522 RID: 1314 RVA: 0x00017C98 File Offset: 0x00015E98
		// (set) Token: 0x06000523 RID: 1315 RVA: 0x00017CC0 File Offset: 0x00015EC0
		public unsafe bool m_MatchMaterialPreset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.NativeFieldInfoPtr_m_MatchMaterialPreset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.NativeFieldInfoPtr_m_MatchMaterialPreset)) = value;
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000524 RID: 1316 RVA: 0x00017CE4 File Offset: 0x00015EE4
		// (set) Token: 0x06000525 RID: 1317 RVA: 0x00017D0C File Offset: 0x00015F0C
		public unsafe int m_MissingCharacterUnicode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.NativeFieldInfoPtr_m_MissingCharacterUnicode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.NativeFieldInfoPtr_m_MissingCharacterUnicode)) = value;
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000526 RID: 1318 RVA: 0x00017D30 File Offset: 0x00015F30
		// (set) Token: 0x06000527 RID: 1319 RVA: 0x00017D58 File Offset: 0x00015F58
		public unsafe bool m_ClearDynamicDataOnBuild
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.NativeFieldInfoPtr_m_ClearDynamicDataOnBuild);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.NativeFieldInfoPtr_m_ClearDynamicDataOnBuild)) = value;
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000528 RID: 1320 RVA: 0x00017D7C File Offset: 0x00015F7C
		// (set) Token: 0x06000529 RID: 1321 RVA: 0x00017DB0 File Offset: 0x00015FB0
		public unsafe SpriteAsset m_DefaultSpriteAsset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.NativeFieldInfoPtr_m_DefaultSpriteAsset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SpriteAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.NativeFieldInfoPtr_m_DefaultSpriteAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x0600052A RID: 1322 RVA: 0x00017DD8 File Offset: 0x00015FD8
		// (set) Token: 0x0600052B RID: 1323 RVA: 0x00017E01 File Offset: 0x00016001
		public unsafe string m_DefaultSpriteAssetPath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.NativeFieldInfoPtr_m_DefaultSpriteAssetPath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.NativeFieldInfoPtr_m_DefaultSpriteAssetPath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x0600052C RID: 1324 RVA: 0x00017E28 File Offset: 0x00016028
		// (set) Token: 0x0600052D RID: 1325 RVA: 0x00017E5C File Offset: 0x0001605C
		public unsafe List<SpriteAsset> m_FallbackSpriteAssets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.NativeFieldInfoPtr_m_FallbackSpriteAssets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<SpriteAsset>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.NativeFieldInfoPtr_m_FallbackSpriteAssets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x0600052E RID: 1326 RVA: 0x00017E84 File Offset: 0x00016084
		// (set) Token: 0x0600052F RID: 1327 RVA: 0x00017EAC File Offset: 0x000160AC
		public unsafe uint m_MissingSpriteCharacterUnicode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.NativeFieldInfoPtr_m_MissingSpriteCharacterUnicode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.NativeFieldInfoPtr_m_MissingSpriteCharacterUnicode)) = value;
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000530 RID: 1328 RVA: 0x00017ED0 File Offset: 0x000160D0
		// (set) Token: 0x06000531 RID: 1329 RVA: 0x00017F04 File Offset: 0x00016104
		public unsafe TextStyleSheet m_DefaultStyleSheet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.NativeFieldInfoPtr_m_DefaultStyleSheet);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextStyleSheet>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.NativeFieldInfoPtr_m_DefaultStyleSheet), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000532 RID: 1330 RVA: 0x00017F2C File Offset: 0x0001612C
		// (set) Token: 0x06000533 RID: 1331 RVA: 0x00017F55 File Offset: 0x00016155
		public unsafe string m_StyleSheetsResourcePath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.NativeFieldInfoPtr_m_StyleSheetsResourcePath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.NativeFieldInfoPtr_m_StyleSheetsResourcePath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000534 RID: 1332 RVA: 0x00017F7C File Offset: 0x0001617C
		// (set) Token: 0x06000535 RID: 1333 RVA: 0x00017FA5 File Offset: 0x000161A5
		public unsafe string m_DefaultColorGradientPresetsPath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.NativeFieldInfoPtr_m_DefaultColorGradientPresetsPath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.NativeFieldInfoPtr_m_DefaultColorGradientPresetsPath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000536 RID: 1334 RVA: 0x00017FCC File Offset: 0x000161CC
		// (set) Token: 0x06000537 RID: 1335 RVA: 0x00018000 File Offset: 0x00016200
		public unsafe UnicodeLineBreakingRules m_UnicodeLineBreakingRules
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.NativeFieldInfoPtr_m_UnicodeLineBreakingRules);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnicodeLineBreakingRules>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.NativeFieldInfoPtr_m_UnicodeLineBreakingRules), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000538 RID: 1336 RVA: 0x00018028 File Offset: 0x00016228
		// (set) Token: 0x06000539 RID: 1337 RVA: 0x00018050 File Offset: 0x00016250
		public unsafe bool m_DisplayWarnings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.NativeFieldInfoPtr_m_DisplayWarnings);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.NativeFieldInfoPtr_m_DisplayWarnings)) = value;
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x0600053A RID: 1338 RVA: 0x00018074 File Offset: 0x00016274
		// (set) Token: 0x0600053B RID: 1339 RVA: 0x000180A8 File Offset: 0x000162A8
		public unsafe Dictionary<int, FontAsset> m_FontLookup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.NativeFieldInfoPtr_m_FontLookup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, FontAsset>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.NativeFieldInfoPtr_m_FontLookup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x0600053C RID: 1340 RVA: 0x000180D0 File Offset: 0x000162D0
		// (set) Token: 0x0600053D RID: 1341 RVA: 0x00018104 File Offset: 0x00016304
		public unsafe List<TextSettings.FontReferenceMap> m_FontReferences
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.NativeFieldInfoPtr_m_FontReferences);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TextSettings.FontReferenceMap>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.NativeFieldInfoPtr_m_FontReferences), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000427 RID: 1063
		private static readonly IntPtr NativeFieldInfoPtr_m_Version;

		// Token: 0x04000428 RID: 1064
		private static readonly IntPtr NativeFieldInfoPtr_m_DefaultFontAsset;

		// Token: 0x04000429 RID: 1065
		private static readonly IntPtr NativeFieldInfoPtr_m_DefaultFontAssetPath;

		// Token: 0x0400042A RID: 1066
		private static readonly IntPtr NativeFieldInfoPtr_m_FallbackFontAssets;

		// Token: 0x0400042B RID: 1067
		private static readonly IntPtr NativeFieldInfoPtr_m_MatchMaterialPreset;

		// Token: 0x0400042C RID: 1068
		private static readonly IntPtr NativeFieldInfoPtr_m_MissingCharacterUnicode;

		// Token: 0x0400042D RID: 1069
		private static readonly IntPtr NativeFieldInfoPtr_m_ClearDynamicDataOnBuild;

		// Token: 0x0400042E RID: 1070
		private static readonly IntPtr NativeFieldInfoPtr_m_DefaultSpriteAsset;

		// Token: 0x0400042F RID: 1071
		private static readonly IntPtr NativeFieldInfoPtr_m_DefaultSpriteAssetPath;

		// Token: 0x04000430 RID: 1072
		private static readonly IntPtr NativeFieldInfoPtr_m_FallbackSpriteAssets;

		// Token: 0x04000431 RID: 1073
		private static readonly IntPtr NativeFieldInfoPtr_m_MissingSpriteCharacterUnicode;

		// Token: 0x04000432 RID: 1074
		private static readonly IntPtr NativeFieldInfoPtr_m_DefaultStyleSheet;

		// Token: 0x04000433 RID: 1075
		private static readonly IntPtr NativeFieldInfoPtr_m_StyleSheetsResourcePath;

		// Token: 0x04000434 RID: 1076
		private static readonly IntPtr NativeFieldInfoPtr_m_DefaultColorGradientPresetsPath;

		// Token: 0x04000435 RID: 1077
		private static readonly IntPtr NativeFieldInfoPtr_m_UnicodeLineBreakingRules;

		// Token: 0x04000436 RID: 1078
		private static readonly IntPtr NativeFieldInfoPtr_m_DisplayWarnings;

		// Token: 0x04000437 RID: 1079
		private static readonly IntPtr NativeFieldInfoPtr_m_FontLookup;

		// Token: 0x04000438 RID: 1080
		private static readonly IntPtr NativeFieldInfoPtr_m_FontReferences;

		// Token: 0x04000439 RID: 1081
		private static readonly IntPtr NativeMethodInfoPtr_get_version_Public_get_String_0;

		// Token: 0x0400043A RID: 1082
		private static readonly IntPtr NativeMethodInfoPtr_set_version_Internal_set_Void_String_0;

		// Token: 0x0400043B RID: 1083
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultFontAsset_Public_get_FontAsset_0;

		// Token: 0x0400043C RID: 1084
		private static readonly IntPtr NativeMethodInfoPtr_set_defaultFontAsset_Public_set_Void_FontAsset_0;

		// Token: 0x0400043D RID: 1085
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultFontAssetPath_Public_get_String_0;

		// Token: 0x0400043E RID: 1086
		private static readonly IntPtr NativeMethodInfoPtr_set_defaultFontAssetPath_Public_set_Void_String_0;

		// Token: 0x0400043F RID: 1087
		private static readonly IntPtr NativeMethodInfoPtr_get_fallbackFontAssets_Public_get_List_1_FontAsset_0;

		// Token: 0x04000440 RID: 1088
		private static readonly IntPtr NativeMethodInfoPtr_set_fallbackFontAssets_Public_set_Void_List_1_FontAsset_0;

		// Token: 0x04000441 RID: 1089
		private static readonly IntPtr NativeMethodInfoPtr_get_matchMaterialPreset_Public_get_Boolean_0;

		// Token: 0x04000442 RID: 1090
		private static readonly IntPtr NativeMethodInfoPtr_set_matchMaterialPreset_Public_set_Void_Boolean_0;

		// Token: 0x04000443 RID: 1091
		private static readonly IntPtr NativeMethodInfoPtr_get_missingCharacterUnicode_Public_get_Int32_0;

		// Token: 0x04000444 RID: 1092
		private static readonly IntPtr NativeMethodInfoPtr_set_missingCharacterUnicode_Public_set_Void_Int32_0;

		// Token: 0x04000445 RID: 1093
		private static readonly IntPtr NativeMethodInfoPtr_get_clearDynamicDataOnBuild_Public_get_Boolean_0;

		// Token: 0x04000446 RID: 1094
		private static readonly IntPtr NativeMethodInfoPtr_set_clearDynamicDataOnBuild_Public_set_Void_Boolean_0;

		// Token: 0x04000447 RID: 1095
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultSpriteAsset_Public_get_SpriteAsset_0;

		// Token: 0x04000448 RID: 1096
		private static readonly IntPtr NativeMethodInfoPtr_set_defaultSpriteAsset_Public_set_Void_SpriteAsset_0;

		// Token: 0x04000449 RID: 1097
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultSpriteAssetPath_Public_get_String_0;

		// Token: 0x0400044A RID: 1098
		private static readonly IntPtr NativeMethodInfoPtr_set_defaultSpriteAssetPath_Public_set_Void_String_0;

		// Token: 0x0400044B RID: 1099
		private static readonly IntPtr NativeMethodInfoPtr_get_fallbackSpriteAssets_Public_get_List_1_SpriteAsset_0;

		// Token: 0x0400044C RID: 1100
		private static readonly IntPtr NativeMethodInfoPtr_set_fallbackSpriteAssets_Public_set_Void_List_1_SpriteAsset_0;

		// Token: 0x0400044D RID: 1101
		private static readonly IntPtr NativeMethodInfoPtr_get_missingSpriteCharacterUnicode_Public_get_UInt32_0;

		// Token: 0x0400044E RID: 1102
		private static readonly IntPtr NativeMethodInfoPtr_set_missingSpriteCharacterUnicode_Public_set_Void_UInt32_0;

		// Token: 0x0400044F RID: 1103
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultStyleSheet_Public_get_TextStyleSheet_0;

		// Token: 0x04000450 RID: 1104
		private static readonly IntPtr NativeMethodInfoPtr_set_defaultStyleSheet_Public_set_Void_TextStyleSheet_0;

		// Token: 0x04000451 RID: 1105
		private static readonly IntPtr NativeMethodInfoPtr_get_styleSheetsResourcePath_Public_get_String_0;

		// Token: 0x04000452 RID: 1106
		private static readonly IntPtr NativeMethodInfoPtr_set_styleSheetsResourcePath_Public_set_Void_String_0;

		// Token: 0x04000453 RID: 1107
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultColorGradientPresetsPath_Public_get_String_0;

		// Token: 0x04000454 RID: 1108
		private static readonly IntPtr NativeMethodInfoPtr_set_defaultColorGradientPresetsPath_Public_set_Void_String_0;

		// Token: 0x04000455 RID: 1109
		private static readonly IntPtr NativeMethodInfoPtr_get_lineBreakingRules_Public_get_UnicodeLineBreakingRules_0;

		// Token: 0x04000456 RID: 1110
		private static readonly IntPtr NativeMethodInfoPtr_set_lineBreakingRules_Public_set_Void_UnicodeLineBreakingRules_0;

		// Token: 0x04000457 RID: 1111
		private static readonly IntPtr NativeMethodInfoPtr_get_displayWarnings_Public_get_Boolean_0;

		// Token: 0x04000458 RID: 1112
		private static readonly IntPtr NativeMethodInfoPtr_set_displayWarnings_Public_set_Void_Boolean_0;

		// Token: 0x04000459 RID: 1113
		private static readonly IntPtr NativeMethodInfoPtr_InitializeFontReferenceLookup_Protected_Void_0;

		// Token: 0x0400045A RID: 1114
		private static readonly IntPtr NativeMethodInfoPtr_GetCachedFontAssetInternal_Protected_FontAsset_Font_0;

		// Token: 0x0400045B RID: 1115
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200003D RID: 61
		[Serializable]
		public sealed class FontReferenceMap : ValueType
		{
			// Token: 0x0600053E RID: 1342 RVA: 0x0001812C File Offset: 0x0001632C
			[CallerCount(141)]
			[CachedScanResults(RefRangeStart = 4319, RefRangeEnd = 4460, XrefRangeStart = 4319, XrefRangeEnd = 4460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FontReferenceMap(Font font, FontAsset fontAsset)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextSettings.FontReferenceMap>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(font);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fontAsset);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextSettings.FontReferenceMap.NativeMethodInfoPtr__ctor_Public_Void_Font_FontAsset_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600053F RID: 1343 RVA: 0x000181AC File Offset: 0x000163AC
			// Note: this type is marked as 'beforefieldinit'.
			static FontReferenceMap()
			{
				Il2CppClassPointerStore<TextSettings.FontReferenceMap>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TextSettings>.NativeClassPtr, "FontReferenceMap");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextSettings.FontReferenceMap>.NativeClassPtr);
				TextSettings.FontReferenceMap.NativeFieldInfoPtr_font = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextSettings.FontReferenceMap>.NativeClassPtr, "font");
				TextSettings.FontReferenceMap.NativeFieldInfoPtr_fontAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextSettings.FontReferenceMap>.NativeClassPtr, "fontAsset");
				TextSettings.FontReferenceMap.NativeMethodInfoPtr__ctor_Public_Void_Font_FontAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextSettings.FontReferenceMap>.NativeClassPtr, 100663639);
			}

			// Token: 0x06000540 RID: 1344 RVA: 0x0000248C File Offset: 0x0000068C
			public FontReferenceMap(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000541 RID: 1345 RVA: 0x00018213 File Offset: 0x00016413
			public FontReferenceMap()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextSettings.FontReferenceMap>.NativeClassPtr))
			{
			}

			// Token: 0x17000200 RID: 512
			// (get) Token: 0x06000542 RID: 1346 RVA: 0x00018228 File Offset: 0x00016428
			// (set) Token: 0x06000543 RID: 1347 RVA: 0x0001825C File Offset: 0x0001645C
			public unsafe Font font
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.FontReferenceMap.NativeFieldInfoPtr_font);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Font>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.FontReferenceMap.NativeFieldInfoPtr_font), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000201 RID: 513
			// (get) Token: 0x06000544 RID: 1348 RVA: 0x00018284 File Offset: 0x00016484
			// (set) Token: 0x06000545 RID: 1349 RVA: 0x000182B8 File Offset: 0x000164B8
			public unsafe FontAsset fontAsset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.FontReferenceMap.NativeFieldInfoPtr_fontAsset);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FontAsset>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextSettings.FontReferenceMap.NativeFieldInfoPtr_fontAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400045C RID: 1116
			private static readonly IntPtr NativeFieldInfoPtr_font;

			// Token: 0x0400045D RID: 1117
			private static readonly IntPtr NativeFieldInfoPtr_fontAsset;

			// Token: 0x0400045E RID: 1118
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Font_FontAsset_0;
		}
	}
}
