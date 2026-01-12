using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x02000362 RID: 866
	public static class StyleSheetCache : Object
	{
		// Token: 0x06002F0B RID: 12043 RVA: 0x000DC744 File Offset: 0x000DA944
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 675807, RefRangeEnd = 675808, XrefRangeStart = 675784, XrefRangeEnd = 675807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<StylePropertyId> GetPropertyIds(StyleSheet sheet, int ruleIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sheet);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ruleIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheetCache.NativeMethodInfoPtr_GetPropertyIds_Internal_Static_Il2CppStructArray_1_StylePropertyId_StyleSheet_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<StylePropertyId>>(intPtr3) : null;
		}

		// Token: 0x06002F0C RID: 12044 RVA: 0x000DC7B8 File Offset: 0x000DA9B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 675817, RefRangeEnd = 675818, XrefRangeStart = 675808, XrefRangeEnd = 675817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<StylePropertyId> GetPropertyIds(StyleRule rule)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rule);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheetCache.NativeMethodInfoPtr_GetPropertyIds_Internal_Static_Il2CppStructArray_1_StylePropertyId_StyleRule_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<StylePropertyId>>(intPtr3) : null;
			}
		}

		// Token: 0x06002F0D RID: 12045 RVA: 0x000DC818 File Offset: 0x000DAA18
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 675827, RefRangeEnd = 675829, XrefRangeStart = 675818, XrefRangeEnd = 675827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static StylePropertyId GetPropertyId(StyleRule rule, int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rule);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheetCache.NativeMethodInfoPtr_GetPropertyId_Private_Static_StylePropertyId_StyleRule_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002F0E RID: 12046 RVA: 0x000DC884 File Offset: 0x000DAA84
		// Note: this type is marked as 'beforefieldinit'.
		static StyleSheetCache()
		{
			Il2CppClassPointerStore<StyleSheetCache>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.StyleSheets", "StyleSheetCache");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleSheetCache>.NativeClassPtr);
			StyleSheetCache.NativeFieldInfoPtr_s_Comparer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSheetCache>.NativeClassPtr, "s_Comparer");
			StyleSheetCache.NativeFieldInfoPtr_s_RulePropertyIdsCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSheetCache>.NativeClassPtr, "s_RulePropertyIdsCache");
			StyleSheetCache.NativeMethodInfoPtr_GetPropertyIds_Internal_Static_Il2CppStructArray_1_StylePropertyId_StyleSheet_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheetCache>.NativeClassPtr, 100668591);
			StyleSheetCache.NativeMethodInfoPtr_GetPropertyIds_Internal_Static_Il2CppStructArray_1_StylePropertyId_StyleRule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheetCache>.NativeClassPtr, 100668592);
			StyleSheetCache.NativeMethodInfoPtr_GetPropertyId_Private_Static_StylePropertyId_StyleRule_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheetCache>.NativeClassPtr, 100668593);
		}

		// Token: 0x06002F0F RID: 12047 RVA: 0x000022B4 File Offset: 0x000004B4
		public StyleSheetCache(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000EE3 RID: 3811
		// (get) Token: 0x06002F10 RID: 12048 RVA: 0x000DC918 File Offset: 0x000DAB18
		// (set) Token: 0x06002F11 RID: 12049 RVA: 0x000DC943 File Offset: 0x000DAB43
		public unsafe static StyleSheetCache.SheetHandleKeyComparer s_Comparer
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(StyleSheetCache.NativeFieldInfoPtr_s_Comparer, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StyleSheetCache.SheetHandleKeyComparer>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StyleSheetCache.NativeFieldInfoPtr_s_Comparer, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EE4 RID: 3812
		// (get) Token: 0x06002F12 RID: 12050 RVA: 0x000DC958 File Offset: 0x000DAB58
		// (set) Token: 0x06002F13 RID: 12051 RVA: 0x000DC983 File Offset: 0x000DAB83
		public unsafe static Dictionary<StyleSheetCache.SheetHandleKey, Il2CppStructArray<StylePropertyId>> s_RulePropertyIdsCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(StyleSheetCache.NativeFieldInfoPtr_s_RulePropertyIdsCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<StyleSheetCache.SheetHandleKey, Il2CppStructArray<StylePropertyId>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StyleSheetCache.NativeFieldInfoPtr_s_RulePropertyIdsCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06002F14 RID: 12052 RVA: 0x000DC998 File Offset: 0x000DAB98
		public static void ClearCaches()
		{
			StyleSheetCache.s_RulePropertyIdsCache.Clear();
		}

		// Token: 0x04002151 RID: 8529
		private static readonly IntPtr NativeFieldInfoPtr_s_Comparer;

		// Token: 0x04002152 RID: 8530
		private static readonly IntPtr NativeFieldInfoPtr_s_RulePropertyIdsCache;

		// Token: 0x04002153 RID: 8531
		private static readonly IntPtr NativeMethodInfoPtr_GetPropertyIds_Internal_Static_Il2CppStructArray_1_StylePropertyId_StyleSheet_Int32_0;

		// Token: 0x04002154 RID: 8532
		private static readonly IntPtr NativeMethodInfoPtr_GetPropertyIds_Internal_Static_Il2CppStructArray_1_StylePropertyId_StyleRule_0;

		// Token: 0x04002155 RID: 8533
		private static readonly IntPtr NativeMethodInfoPtr_GetPropertyId_Private_Static_StylePropertyId_StyleRule_Int32_0;

		// Token: 0x02000363 RID: 867
		[StructLayout(2)]
		public struct SheetHandleKey
		{
			// Token: 0x06002F15 RID: 12053 RVA: 0x000DC9A8 File Offset: 0x000DABA8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 675781, XrefRangeEnd = 675782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SheetHandleKey(StyleSheet sheet, int index)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(sheet);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheetCache.SheetHandleKey.NativeMethodInfoPtr__ctor_Public_Void_StyleSheet_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002F16 RID: 12054 RVA: 0x000DCA08 File Offset: 0x000DAC08
			// Note: this type is marked as 'beforefieldinit'.
			static SheetHandleKey()
			{
				Il2CppClassPointerStore<StyleSheetCache.SheetHandleKey>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StyleSheetCache>.NativeClassPtr, "SheetHandleKey");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleSheetCache.SheetHandleKey>.NativeClassPtr);
				StyleSheetCache.SheetHandleKey.NativeFieldInfoPtr_sheetInstanceID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSheetCache.SheetHandleKey>.NativeClassPtr, "sheetInstanceID");
				StyleSheetCache.SheetHandleKey.NativeFieldInfoPtr_index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSheetCache.SheetHandleKey>.NativeClassPtr, "index");
				StyleSheetCache.SheetHandleKey.NativeMethodInfoPtr__ctor_Public_Void_StyleSheet_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheetCache.SheetHandleKey>.NativeClassPtr, 100668595);
			}

			// Token: 0x06002F17 RID: 12055 RVA: 0x000DCA6F File Offset: 0x000DAC6F
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StyleSheetCache.SheetHandleKey>.NativeClassPtr, ref this));
			}

			// Token: 0x04002156 RID: 8534
			private static readonly IntPtr NativeFieldInfoPtr_sheetInstanceID;

			// Token: 0x04002157 RID: 8535
			private static readonly IntPtr NativeFieldInfoPtr_index;

			// Token: 0x04002158 RID: 8536
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_StyleSheet_Int32_0;

			// Token: 0x04002159 RID: 8537
			[FieldOffset(0)]
			public readonly int sheetInstanceID;

			// Token: 0x0400215A RID: 8538
			[FieldOffset(4)]
			public readonly int index;
		}

		// Token: 0x02000364 RID: 868
		public class SheetHandleKeyComparer : Object
		{
			// Token: 0x06002F18 RID: 12056 RVA: 0x000DCA84 File Offset: 0x000DAC84
			[CallerCount(0)]
			public unsafe virtual bool Equals(StyleSheetCache.SheetHandleKey x, StyleSheetCache.SheetHandleKey y)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref x;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheetCache.SheetHandleKeyComparer.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_SheetHandleKey_SheetHandleKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06002F19 RID: 12057 RVA: 0x000DCAFC File Offset: 0x000DACFC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 675782, XrefRangeEnd = 675784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int GetHashCode(StyleSheetCache.SheetHandleKey key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref key;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheetCache.SheetHandleKeyComparer.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_SheetHandleKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002F1A RID: 12058 RVA: 0x000DCB60 File Offset: 0x000DAD60
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SheetHandleKeyComparer()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StyleSheetCache.SheetHandleKeyComparer>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSheetCache.SheetHandleKeyComparer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002F1B RID: 12059 RVA: 0x000DCBAC File Offset: 0x000DADAC
			// Note: this type is marked as 'beforefieldinit'.
			static SheetHandleKeyComparer()
			{
				Il2CppClassPointerStore<StyleSheetCache.SheetHandleKeyComparer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StyleSheetCache>.NativeClassPtr, "SheetHandleKeyComparer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleSheetCache.SheetHandleKeyComparer>.NativeClassPtr);
				StyleSheetCache.SheetHandleKeyComparer.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_SheetHandleKey_SheetHandleKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheetCache.SheetHandleKeyComparer>.NativeClassPtr, 100668596);
				StyleSheetCache.SheetHandleKeyComparer.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_SheetHandleKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheetCache.SheetHandleKeyComparer>.NativeClassPtr, 100668597);
				StyleSheetCache.SheetHandleKeyComparer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSheetCache.SheetHandleKeyComparer>.NativeClassPtr, 100668598);
			}

			// Token: 0x06002F1C RID: 12060 RVA: 0x000022B4 File Offset: 0x000004B4
			public SheetHandleKeyComparer(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400215B RID: 8539
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_SheetHandleKey_SheetHandleKey_0;

			// Token: 0x0400215C RID: 8540
			private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_SheetHandleKey_0;

			// Token: 0x0400215D RID: 8541
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
