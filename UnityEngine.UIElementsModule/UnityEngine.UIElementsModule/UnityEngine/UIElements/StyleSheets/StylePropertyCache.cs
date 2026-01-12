using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x02000355 RID: 853
	public static class StylePropertyCache : Object
	{
		// Token: 0x06002E75 RID: 11893 RVA: 0x000D98B4 File Offset: 0x000D7AB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 674695, RefRangeEnd = 674696, XrefRangeStart = 674166, XrefRangeEnd = 674695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryGetSyntax(string name, out string syntax)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(StylePropertyCache.NativeMethodInfoPtr_TryGetSyntax_Public_Static_Boolean_String_byref_String_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			syntax = IL2CPP.Il2CppStringToManaged(intPtr);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06002E76 RID: 11894 RVA: 0x000D9934 File Offset: 0x000D7B34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 674696, XrefRangeEnd = 674704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryGetNonTerminalValue(string name, out string syntax)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(StylePropertyCache.NativeMethodInfoPtr_TryGetNonTerminalValue_Public_Static_Boolean_String_byref_String_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			syntax = IL2CPP.Il2CppStringToManaged(intPtr);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06002E77 RID: 11895 RVA: 0x000D99B4 File Offset: 0x000D7BB4
		// Note: this type is marked as 'beforefieldinit'.
		static StylePropertyCache()
		{
			Il2CppClassPointerStore<StylePropertyCache>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.StyleSheets", "StylePropertyCache");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StylePropertyCache>.NativeClassPtr);
			StylePropertyCache.NativeFieldInfoPtr_s_PropertySyntaxCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyCache>.NativeClassPtr, "s_PropertySyntaxCache");
			StylePropertyCache.NativeFieldInfoPtr_s_NonTerminalValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyCache>.NativeClassPtr, "s_NonTerminalValues");
			StylePropertyCache.NativeMethodInfoPtr_TryGetSyntax_Public_Static_Boolean_String_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyCache>.NativeClassPtr, 100668523);
			StylePropertyCache.NativeMethodInfoPtr_TryGetNonTerminalValue_Public_Static_Boolean_String_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyCache>.NativeClassPtr, 100668524);
		}

		// Token: 0x06002E78 RID: 11896 RVA: 0x000022B4 File Offset: 0x000004B4
		public StylePropertyCache(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000EC5 RID: 3781
		// (get) Token: 0x06002E79 RID: 11897 RVA: 0x000D9A34 File Offset: 0x000D7C34
		// (set) Token: 0x06002E7A RID: 11898 RVA: 0x000D9A5F File Offset: 0x000D7C5F
		public unsafe static Dictionary<string, string> s_PropertySyntaxCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(StylePropertyCache.NativeFieldInfoPtr_s_PropertySyntaxCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StylePropertyCache.NativeFieldInfoPtr_s_PropertySyntaxCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EC6 RID: 3782
		// (get) Token: 0x06002E7B RID: 11899 RVA: 0x000D9A74 File Offset: 0x000D7C74
		// (set) Token: 0x06002E7C RID: 11900 RVA: 0x000D9A9F File Offset: 0x000D7C9F
		public unsafe static Dictionary<string, string> s_NonTerminalValues
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(StylePropertyCache.NativeFieldInfoPtr_s_NonTerminalValues, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StylePropertyCache.NativeFieldInfoPtr_s_NonTerminalValues, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06002E7D RID: 11901 RVA: 0x00003789 File Offset: 0x00001989
		public static string FindClosestPropertyName(string name)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x04002074 RID: 8308
		private static readonly IntPtr NativeFieldInfoPtr_s_PropertySyntaxCache;

		// Token: 0x04002075 RID: 8309
		private static readonly IntPtr NativeFieldInfoPtr_s_NonTerminalValues;

		// Token: 0x04002076 RID: 8310
		private static readonly IntPtr NativeMethodInfoPtr_TryGetSyntax_Public_Static_Boolean_String_byref_String_0;

		// Token: 0x04002077 RID: 8311
		private static readonly IntPtr NativeMethodInfoPtr_TryGetNonTerminalValue_Public_Static_Boolean_String_byref_String_0;
	}
}
