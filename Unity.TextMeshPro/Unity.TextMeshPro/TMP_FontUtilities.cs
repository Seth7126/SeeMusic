using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace TMPro
{
	// Token: 0x0200004D RID: 77
	public static class TMP_FontUtilities : Object
	{
		// Token: 0x0600066F RID: 1647 RVA: 0x0001E1A8 File Offset: 0x0001C3A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 910549, XrefRangeEnd = 910564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TMP_FontAsset SearchForCharacter(TMP_FontAsset font, uint unicode, out TMP_Character character)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(font);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref unicode;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TMP_FontUtilities.NativeMethodInfoPtr_SearchForCharacter_Public_Static_TMP_FontAsset_TMP_FontAsset_UInt32_byref_TMP_Character_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			character = ((intPtr4 == 0) ? null : new TMP_Character(intPtr4));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<TMP_FontAsset>(intPtr5) : null;
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x0001E248 File Offset: 0x0001C448
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 910564, XrefRangeEnd = 910576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TMP_FontAsset SearchForCharacter(List<TMP_FontAsset> fonts, uint unicode, out TMP_Character character)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fonts);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref unicode;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TMP_FontUtilities.NativeMethodInfoPtr_SearchForCharacter_Public_Static_TMP_FontAsset_List_1_TMP_FontAsset_UInt32_byref_TMP_Character_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			character = ((intPtr4 == 0) ? null : new TMP_Character(intPtr4));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<TMP_FontAsset>(intPtr5) : null;
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x0001E2E8 File Offset: 0x0001C4E8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 910609, RefRangeEnd = 910613, XrefRangeStart = 910576, XrefRangeEnd = 910609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TMP_FontAsset SearchForCharacterInternal(TMP_FontAsset font, uint unicode, out TMP_Character character)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(font);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref unicode;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TMP_FontUtilities.NativeMethodInfoPtr_SearchForCharacterInternal_Private_Static_TMP_FontAsset_TMP_FontAsset_UInt32_byref_TMP_Character_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			character = ((intPtr4 == 0) ? null : new TMP_Character(intPtr4));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<TMP_FontAsset>(intPtr5) : null;
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x0001E388 File Offset: 0x0001C588
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 910613, XrefRangeEnd = 910625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TMP_FontAsset SearchForCharacterInternal(List<TMP_FontAsset> fonts, uint unicode, out TMP_Character character)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fonts);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref unicode;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TMP_FontUtilities.NativeMethodInfoPtr_SearchForCharacterInternal_Private_Static_TMP_FontAsset_List_1_TMP_FontAsset_UInt32_byref_TMP_Character_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			character = ((intPtr4 == 0) ? null : new TMP_Character(intPtr4));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<TMP_FontAsset>(intPtr5) : null;
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x0001E428 File Offset: 0x0001C628
		// Note: this type is marked as 'beforefieldinit'.
		static TMP_FontUtilities()
		{
			Il2CppClassPointerStore<TMP_FontUtilities>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "TMP_FontUtilities");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMP_FontUtilities>.NativeClassPtr);
			TMP_FontUtilities.NativeFieldInfoPtr_k_searchedFontAssets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMP_FontUtilities>.NativeClassPtr, "k_searchedFontAssets");
			TMP_FontUtilities.NativeMethodInfoPtr_SearchForCharacter_Public_Static_TMP_FontAsset_TMP_FontAsset_UInt32_byref_TMP_Character_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_FontUtilities>.NativeClassPtr, 100663898);
			TMP_FontUtilities.NativeMethodInfoPtr_SearchForCharacter_Public_Static_TMP_FontAsset_List_1_TMP_FontAsset_UInt32_byref_TMP_Character_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_FontUtilities>.NativeClassPtr, 100663899);
			TMP_FontUtilities.NativeMethodInfoPtr_SearchForCharacterInternal_Private_Static_TMP_FontAsset_TMP_FontAsset_UInt32_byref_TMP_Character_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_FontUtilities>.NativeClassPtr, 100663900);
			TMP_FontUtilities.NativeMethodInfoPtr_SearchForCharacterInternal_Private_Static_TMP_FontAsset_List_1_TMP_FontAsset_UInt32_byref_TMP_Character_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMP_FontUtilities>.NativeClassPtr, 100663901);
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x00002240 File Offset: 0x00000440
		public TMP_FontUtilities(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000675 RID: 1653 RVA: 0x0001E4BC File Offset: 0x0001C6BC
		// (set) Token: 0x06000676 RID: 1654 RVA: 0x0001E4E7 File Offset: 0x0001C6E7
		public unsafe static List<int> k_searchedFontAssets
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TMP_FontUtilities.NativeFieldInfoPtr_k_searchedFontAssets, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMP_FontUtilities.NativeFieldInfoPtr_k_searchedFontAssets, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400049C RID: 1180
		private static readonly IntPtr NativeFieldInfoPtr_k_searchedFontAssets;

		// Token: 0x0400049D RID: 1181
		private static readonly IntPtr NativeMethodInfoPtr_SearchForCharacter_Public_Static_TMP_FontAsset_TMP_FontAsset_UInt32_byref_TMP_Character_0;

		// Token: 0x0400049E RID: 1182
		private static readonly IntPtr NativeMethodInfoPtr_SearchForCharacter_Public_Static_TMP_FontAsset_List_1_TMP_FontAsset_UInt32_byref_TMP_Character_0;

		// Token: 0x0400049F RID: 1183
		private static readonly IntPtr NativeMethodInfoPtr_SearchForCharacterInternal_Private_Static_TMP_FontAsset_TMP_FontAsset_UInt32_byref_TMP_Character_0;

		// Token: 0x040004A0 RID: 1184
		private static readonly IntPtr NativeMethodInfoPtr_SearchForCharacterInternal_Private_Static_TMP_FontAsset_List_1_TMP_FontAsset_UInt32_byref_TMP_Character_0;
	}
}
