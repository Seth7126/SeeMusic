using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x020000FD RID: 253
	public static class StyleCache : Object
	{
		// Token: 0x06000BC5 RID: 3013 RVA: 0x0003BBF0 File Offset: 0x00039DF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 634368, RefRangeEnd = 634369, XrefRangeStart = 634331, XrefRangeEnd = 634368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryGetValue(long hash, out ComputedStyle data)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hash;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(StyleCache.NativeMethodInfoPtr_TryGetValue_Public_Static_Boolean_Int64_byref_ComputedStyle_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			data = ((intPtr4 == 0) ? null : new ComputedStyle(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000BC6 RID: 3014 RVA: 0x0003BC74 File Offset: 0x00039E74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 634369, XrefRangeEnd = 634376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetValue(long hash, ref ComputedStyle data)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hash;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleCache.NativeMethodInfoPtr_SetValue_Public_Static_Void_Int64_byref_ComputedStyle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x0003BCD4 File Offset: 0x00039ED4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 634376, XrefRangeEnd = 634384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryGetValue(int hash, out StyleVariableContext data)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hash;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(StyleCache.NativeMethodInfoPtr_TryGetValue_Public_Static_Boolean_Int32_byref_StyleVariableContext_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			data = ((intPtr4 == 0) ? null : new StyleVariableContext(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000BC8 RID: 3016 RVA: 0x0003BD58 File Offset: 0x00039F58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 634384, XrefRangeEnd = 634392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetValue(int hash, StyleVariableContext data)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hash;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleCache.NativeMethodInfoPtr_SetValue_Public_Static_Void_Int32_StyleVariableContext_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x0003BDB8 File Offset: 0x00039FB8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 634400, RefRangeEnd = 634402, XrefRangeStart = 634392, XrefRangeEnd = 634400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryGetValue(int hash, out Il2CppReferenceArray<ComputedTransitionProperty> data)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hash;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(StyleCache.NativeMethodInfoPtr_TryGetValue_Public_Static_Boolean_Int32_byref_Il2CppReferenceArray_1_ComputedTransitionProperty_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			data = ((intPtr4 == 0) ? null : new Il2CppReferenceArray(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000BCA RID: 3018 RVA: 0x0003BE3C File Offset: 0x0003A03C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 634410, RefRangeEnd = 634412, XrefRangeStart = 634402, XrefRangeEnd = 634410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetValue(int hash, Il2CppReferenceArray<ComputedTransitionProperty> data)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hash;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleCache.NativeMethodInfoPtr_SetValue_Public_Static_Void_Int32_Il2CppReferenceArray_1_ComputedTransitionProperty_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BCB RID: 3019 RVA: 0x0003BE9C File Offset: 0x0003A09C
		// Note: this type is marked as 'beforefieldinit'.
		static StyleCache()
		{
			Il2CppClassPointerStore<StyleCache>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "StyleCache");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleCache>.NativeClassPtr);
			StyleCache.NativeFieldInfoPtr_s_ComputedStyleCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleCache>.NativeClassPtr, "s_ComputedStyleCache");
			StyleCache.NativeFieldInfoPtr_s_StyleVariableContextCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleCache>.NativeClassPtr, "s_StyleVariableContextCache");
			StyleCache.NativeFieldInfoPtr_s_ComputedTransitionsCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleCache>.NativeClassPtr, "s_ComputedTransitionsCache");
			StyleCache.NativeMethodInfoPtr_TryGetValue_Public_Static_Boolean_Int64_byref_ComputedStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleCache>.NativeClassPtr, 100664760);
			StyleCache.NativeMethodInfoPtr_SetValue_Public_Static_Void_Int64_byref_ComputedStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleCache>.NativeClassPtr, 100664761);
			StyleCache.NativeMethodInfoPtr_TryGetValue_Public_Static_Boolean_Int32_byref_StyleVariableContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleCache>.NativeClassPtr, 100664762);
			StyleCache.NativeMethodInfoPtr_SetValue_Public_Static_Void_Int32_StyleVariableContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleCache>.NativeClassPtr, 100664763);
			StyleCache.NativeMethodInfoPtr_TryGetValue_Public_Static_Boolean_Int32_byref_Il2CppReferenceArray_1_ComputedTransitionProperty_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleCache>.NativeClassPtr, 100664764);
			StyleCache.NativeMethodInfoPtr_SetValue_Public_Static_Void_Int32_Il2CppReferenceArray_1_ComputedTransitionProperty_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleCache>.NativeClassPtr, 100664765);
		}

		// Token: 0x06000BCC RID: 3020 RVA: 0x000022B4 File Offset: 0x000004B4
		public StyleCache(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06000BCD RID: 3021 RVA: 0x0003BF80 File Offset: 0x0003A180
		// (set) Token: 0x06000BCE RID: 3022 RVA: 0x0003BFAB File Offset: 0x0003A1AB
		public unsafe static Dictionary<long, ComputedStyle> s_ComputedStyleCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(StyleCache.NativeFieldInfoPtr_s_ComputedStyleCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<long, ComputedStyle>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StyleCache.NativeFieldInfoPtr_s_ComputedStyleCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06000BCF RID: 3023 RVA: 0x0003BFC0 File Offset: 0x0003A1C0
		// (set) Token: 0x06000BD0 RID: 3024 RVA: 0x0003BFEB File Offset: 0x0003A1EB
		public unsafe static Dictionary<int, StyleVariableContext> s_StyleVariableContextCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(StyleCache.NativeFieldInfoPtr_s_StyleVariableContextCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, StyleVariableContext>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StyleCache.NativeFieldInfoPtr_s_StyleVariableContextCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06000BD1 RID: 3025 RVA: 0x0003C000 File Offset: 0x0003A200
		// (set) Token: 0x06000BD2 RID: 3026 RVA: 0x0003C02B File Offset: 0x0003A22B
		public unsafe static Dictionary<int, Il2CppReferenceArray<ComputedTransitionProperty>> s_ComputedTransitionsCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(StyleCache.NativeFieldInfoPtr_s_ComputedTransitionsCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, Il2CppReferenceArray<ComputedTransitionProperty>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StyleCache.NativeFieldInfoPtr_s_ComputedTransitionsCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06000BD3 RID: 3027 RVA: 0x00003789 File Offset: 0x00001989
		public static void ClearStyleCache()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x04000894 RID: 2196
		private static readonly IntPtr NativeFieldInfoPtr_s_ComputedStyleCache;

		// Token: 0x04000895 RID: 2197
		private static readonly IntPtr NativeFieldInfoPtr_s_StyleVariableContextCache;

		// Token: 0x04000896 RID: 2198
		private static readonly IntPtr NativeFieldInfoPtr_s_ComputedTransitionsCache;

		// Token: 0x04000897 RID: 2199
		private static readonly IntPtr NativeMethodInfoPtr_TryGetValue_Public_Static_Boolean_Int64_byref_ComputedStyle_0;

		// Token: 0x04000898 RID: 2200
		private static readonly IntPtr NativeMethodInfoPtr_SetValue_Public_Static_Void_Int64_byref_ComputedStyle_0;

		// Token: 0x04000899 RID: 2201
		private static readonly IntPtr NativeMethodInfoPtr_TryGetValue_Public_Static_Boolean_Int32_byref_StyleVariableContext_0;

		// Token: 0x0400089A RID: 2202
		private static readonly IntPtr NativeMethodInfoPtr_SetValue_Public_Static_Void_Int32_StyleVariableContext_0;

		// Token: 0x0400089B RID: 2203
		private static readonly IntPtr NativeMethodInfoPtr_TryGetValue_Public_Static_Boolean_Int32_byref_Il2CppReferenceArray_1_ComputedTransitionProperty_0;

		// Token: 0x0400089C RID: 2204
		private static readonly IntPtr NativeMethodInfoPtr_SetValue_Public_Static_Void_Int32_Il2CppReferenceArray_1_ComputedTransitionProperty_0;
	}
}
