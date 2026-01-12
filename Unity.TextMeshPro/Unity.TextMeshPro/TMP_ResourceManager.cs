using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace TMPro
{
	// Token: 0x02000076 RID: 118
	public class TMP_ResourceManager : Object
	{
		// Token: 0x06000942 RID: 2370 RVA: 0x0002BCB4 File Offset: 0x00029EB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 914331, XrefRangeEnd = 914352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TMP_Settings GetTextSettings()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_ResourceManager.NativeMethodInfoPtr_GetTextSettings_Internal_Static_TMP_Settings_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TMP_Settings>(intPtr3) : null;
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x0002BCFC File Offset: 0x00029EFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 914352, XrefRangeEnd = 914369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddFontAsset(TMP_FontAsset fontAsset)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fontAsset);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_ResourceManager.NativeMethodInfoPtr_AddFontAsset_Public_Static_Void_TMP_FontAsset_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x0002BD48 File Offset: 0x00029F48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 914369, XrefRangeEnd = 914404, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryGetFontAsset(int hashcode, out TMP_FontAsset fontAsset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hashcode;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TMP_ResourceManager.NativeMethodInfoPtr_TryGetFontAsset_Public_Static_Boolean_Int32_byref_TMP_FontAsset_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			fontAsset = ((intPtr4 == 0) ? null : new TMP_FontAsset(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x0002BDCC File Offset: 0x00029FCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 914404, XrefRangeEnd = 914419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RebuildFontAssetCache(int instanceID)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref instanceID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_ResourceManager.NativeMethodInfoPtr_RebuildFontAssetCache_Internal_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x0002BE14 File Offset: 0x0002A014
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TMP_ResourceManager()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TMP_ResourceManager>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMP_ResourceManager.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000947 RID: 2375 RVA: 0x0002BE60 File Offset: 0x0002A060
		// Note: this type is marked as 'beforefieldinit'.
		static TMP_ResourceManager()
		{
			Il2CppClassPointerStore<TMP_ResourceManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "TMP_ResourceManager");
			TMP_ResourceManager.NativeFieldInfoPtr_s_instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_ResourceManager>.NativeClassPtr, "s_instance");
			TMP_ResourceManager.NativeFieldInfoPtr_s_TextSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_ResourceManager>.NativeClassPtr, "s_TextSettings");
			TMP_ResourceManager.NativeFieldInfoPtr_s_FontAssetReferences = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_ResourceManager>.NativeClassPtr, "s_FontAssetReferences");
			TMP_ResourceManager.NativeFieldInfoPtr_s_FontAssetReferenceLookup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_ResourceManager>.NativeClassPtr, "s_FontAssetReferenceLookup");
			TMP_ResourceManager.NativeMethodInfoPtr_GetTextSettings_Internal_Static_TMP_Settings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_ResourceManager>.NativeClassPtr, 100664255);
			TMP_ResourceManager.NativeMethodInfoPtr_AddFontAsset_Public_Static_Void_TMP_FontAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_ResourceManager>.NativeClassPtr, 100664256);
			TMP_ResourceManager.NativeMethodInfoPtr_TryGetFontAsset_Public_Static_Boolean_Int32_byref_TMP_FontAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_ResourceManager>.NativeClassPtr, 100664257);
			TMP_ResourceManager.NativeMethodInfoPtr_RebuildFontAssetCache_Internal_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_ResourceManager>.NativeClassPtr, 100664258);
			TMP_ResourceManager.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_ResourceManager>.NativeClassPtr, 100664259);
		}

		// Token: 0x06000948 RID: 2376 RVA: 0x00002240 File Offset: 0x00000440
		public TMP_ResourceManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000949 RID: 2377 RVA: 0x0002BF3C File Offset: 0x0002A13C
		// (set) Token: 0x0600094A RID: 2378 RVA: 0x0002BF67 File Offset: 0x0002A167
		public unsafe static TMP_ResourceManager s_instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TMP_ResourceManager.NativeFieldInfoPtr_s_instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_ResourceManager>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_ResourceManager.NativeFieldInfoPtr_s_instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x0600094B RID: 2379 RVA: 0x0002BF7C File Offset: 0x0002A17C
		// (set) Token: 0x0600094C RID: 2380 RVA: 0x0002BFA7 File Offset: 0x0002A1A7
		public unsafe static TMP_Settings s_TextSettings
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TMP_ResourceManager.NativeFieldInfoPtr_s_TextSettings, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_Settings>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_ResourceManager.NativeFieldInfoPtr_s_TextSettings, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x0600094D RID: 2381 RVA: 0x0002BFBC File Offset: 0x0002A1BC
		// (set) Token: 0x0600094E RID: 2382 RVA: 0x0002BFE7 File Offset: 0x0002A1E7
		public unsafe static List<TMP_FontAsset> s_FontAssetReferences
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TMP_ResourceManager.NativeFieldInfoPtr_s_FontAssetReferences, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TMP_FontAsset>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_ResourceManager.NativeFieldInfoPtr_s_FontAssetReferences, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x0600094F RID: 2383 RVA: 0x0002BFFC File Offset: 0x0002A1FC
		// (set) Token: 0x06000950 RID: 2384 RVA: 0x0002C027 File Offset: 0x0002A227
		public unsafe static Dictionary<int, TMP_FontAsset> s_FontAssetReferenceLookup
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TMP_ResourceManager.NativeFieldInfoPtr_s_FontAssetReferenceLookup, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, TMP_FontAsset>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_ResourceManager.NativeFieldInfoPtr_s_FontAssetReferenceLookup, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040006F5 RID: 1781
		private static readonly IntPtr NativeFieldInfoPtr_s_instance;

		// Token: 0x040006F6 RID: 1782
		private static readonly IntPtr NativeFieldInfoPtr_s_TextSettings;

		// Token: 0x040006F7 RID: 1783
		private static readonly IntPtr NativeFieldInfoPtr_s_FontAssetReferences;

		// Token: 0x040006F8 RID: 1784
		private static readonly IntPtr NativeFieldInfoPtr_s_FontAssetReferenceLookup;

		// Token: 0x040006F9 RID: 1785
		private static readonly IntPtr NativeMethodInfoPtr_GetTextSettings_Internal_Static_TMP_Settings_0;

		// Token: 0x040006FA RID: 1786
		private static readonly IntPtr NativeMethodInfoPtr_AddFontAsset_Public_Static_Void_TMP_FontAsset_0;

		// Token: 0x040006FB RID: 1787
		private static readonly IntPtr NativeMethodInfoPtr_TryGetFontAsset_Public_Static_Boolean_Int32_byref_TMP_FontAsset_0;

		// Token: 0x040006FC RID: 1788
		private static readonly IntPtr NativeMethodInfoPtr_RebuildFontAssetCache_Internal_Static_Void_Int32_0;

		// Token: 0x040006FD RID: 1789
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
