using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x02000352 RID: 850
	public static class StylePropertyUtil : Object
	{
		// Token: 0x06002DFC RID: 11772 RVA: 0x000D6FBC File Offset: 0x000D51BC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 672906, RefRangeEnd = 672909, XrefRangeStart = 672898, XrefRangeEnd = 672906, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsAnimatable(StylePropertyId id)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyUtil.NativeMethodInfoPtr_IsAnimatable_Public_Static_Boolean_StylePropertyId_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002DFD RID: 11773 RVA: 0x000D7010 File Offset: 0x000D5210
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 673167, RefRangeEnd = 673172, XrefRangeStart = 672909, XrefRangeEnd = 673167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryGetEnumIntValue(StyleEnumType enumType, string value, out int intValue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref enumType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &intValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyUtil.NativeMethodInfoPtr_TryGetEnumIntValue_Public_Static_Boolean_StyleEnumType_String_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002DFE RID: 11774 RVA: 0x000D7090 File Offset: 0x000D5290
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 673172, RefRangeEnd = 673174, XrefRangeStart = 673172, XrefRangeEnd = 673172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsMatchingShorthand(StylePropertyId shorthand, StylePropertyId id)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref shorthand;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyUtil.NativeMethodInfoPtr_IsMatchingShorthand_Public_Static_Boolean_StylePropertyId_StylePropertyId_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002DFF RID: 11775 RVA: 0x000D70F8 File Offset: 0x000D52F8
		// Note: this type is marked as 'beforefieldinit'.
		static StylePropertyUtil()
		{
			Il2CppClassPointerStore<StylePropertyUtil>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.StyleSheets", "StylePropertyUtil");
			StylePropertyUtil.NativeFieldInfoPtr_s_AnimatablePropertiesHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyUtil>.NativeClassPtr, "s_AnimatablePropertiesHash");
			StylePropertyUtil.NativeFieldInfoPtr_s_NameToId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyUtil>.NativeClassPtr, "s_NameToId");
			StylePropertyUtil.NativeFieldInfoPtr_s_IdToName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyUtil>.NativeClassPtr, "s_IdToName");
			StylePropertyUtil.NativeFieldInfoPtr_s_AnimatableProperties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyUtil>.NativeClassPtr, "s_AnimatableProperties");
			StylePropertyUtil.NativeMethodInfoPtr_IsAnimatable_Public_Static_Boolean_StylePropertyId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyUtil>.NativeClassPtr, 100668424);
			StylePropertyUtil.NativeMethodInfoPtr_TryGetEnumIntValue_Public_Static_Boolean_StyleEnumType_String_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyUtil>.NativeClassPtr, 100668425);
			StylePropertyUtil.NativeMethodInfoPtr_IsMatchingShorthand_Public_Static_Boolean_StylePropertyId_StylePropertyId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyUtil>.NativeClassPtr, 100668426);
		}

		// Token: 0x06002E00 RID: 11776 RVA: 0x000022B4 File Offset: 0x000004B4
		public StylePropertyUtil(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E6F RID: 3695
		// (get) Token: 0x06002E01 RID: 11777 RVA: 0x000D71AC File Offset: 0x000D53AC
		// (set) Token: 0x06002E02 RID: 11778 RVA: 0x000D71D7 File Offset: 0x000D53D7
		public unsafe static HashSet<StylePropertyId> s_AnimatablePropertiesHash
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(StylePropertyUtil.NativeFieldInfoPtr_s_AnimatablePropertiesHash, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<StylePropertyId>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StylePropertyUtil.NativeFieldInfoPtr_s_AnimatablePropertiesHash, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E70 RID: 3696
		// (get) Token: 0x06002E03 RID: 11779 RVA: 0x000D71EC File Offset: 0x000D53EC
		// (set) Token: 0x06002E04 RID: 11780 RVA: 0x000D7217 File Offset: 0x000D5417
		public unsafe static Dictionary<string, StylePropertyId> s_NameToId
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(StylePropertyUtil.NativeFieldInfoPtr_s_NameToId, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, StylePropertyId>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StylePropertyUtil.NativeFieldInfoPtr_s_NameToId, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E71 RID: 3697
		// (get) Token: 0x06002E05 RID: 11781 RVA: 0x000D722C File Offset: 0x000D542C
		// (set) Token: 0x06002E06 RID: 11782 RVA: 0x000D7257 File Offset: 0x000D5457
		public unsafe static Dictionary<StylePropertyId, string> s_IdToName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(StylePropertyUtil.NativeFieldInfoPtr_s_IdToName, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<StylePropertyId, string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StylePropertyUtil.NativeFieldInfoPtr_s_IdToName, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E72 RID: 3698
		// (get) Token: 0x06002E07 RID: 11783 RVA: 0x000D726C File Offset: 0x000D546C
		// (set) Token: 0x06002E08 RID: 11784 RVA: 0x000D7297 File Offset: 0x000D5497
		public unsafe static Il2CppStructArray<StylePropertyId> s_AnimatableProperties
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(StylePropertyUtil.NativeFieldInfoPtr_s_AnimatableProperties, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<StylePropertyId>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StylePropertyUtil.NativeFieldInfoPtr_s_AnimatableProperties, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400200A RID: 8202
		private static readonly IntPtr NativeFieldInfoPtr_s_AnimatablePropertiesHash;

		// Token: 0x0400200B RID: 8203
		private static readonly IntPtr NativeFieldInfoPtr_s_NameToId;

		// Token: 0x0400200C RID: 8204
		private static readonly IntPtr NativeFieldInfoPtr_s_IdToName;

		// Token: 0x0400200D RID: 8205
		private static readonly IntPtr NativeFieldInfoPtr_s_AnimatableProperties;

		// Token: 0x0400200E RID: 8206
		private static readonly IntPtr NativeMethodInfoPtr_IsAnimatable_Public_Static_Boolean_StylePropertyId_0;

		// Token: 0x0400200F RID: 8207
		private static readonly IntPtr NativeMethodInfoPtr_TryGetEnumIntValue_Public_Static_Boolean_StyleEnumType_String_byref_Int32_0;

		// Token: 0x04002010 RID: 8208
		private static readonly IntPtr NativeMethodInfoPtr_IsMatchingShorthand_Public_Static_Boolean_StylePropertyId_StylePropertyId_0;
	}
}
