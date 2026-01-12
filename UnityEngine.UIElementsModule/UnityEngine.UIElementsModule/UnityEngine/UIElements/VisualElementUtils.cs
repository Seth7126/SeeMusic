using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x020000F8 RID: 248
	public static class VisualElementUtils : Object
	{
		// Token: 0x06000B8F RID: 2959 RVA: 0x0003ADF0 File Offset: 0x00038FF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 634153, RefRangeEnd = 634154, XrefRangeStart = 634137, XrefRangeEnd = 634153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetUniqueName(string nameBase)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(nameBase);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementUtils.NativeMethodInfoPtr_GetUniqueName_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000B90 RID: 2960 RVA: 0x0003AE44 File Offset: 0x00039044
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 634162, RefRangeEnd = 634165, XrefRangeStart = 634154, XrefRangeEnd = 634162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetFoldoutDepth(this VisualElement element)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementUtils.NativeMethodInfoPtr_GetFoldoutDepth_Internal_Static_Int32_VisualElement_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x0003AE9C File Offset: 0x0003909C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 634165, XrefRangeEnd = 634174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetListAndFoldoutDepth(this VisualElement element)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementUtils.NativeMethodInfoPtr_GetListAndFoldoutDepth_Internal_Static_Int32_VisualElement_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x0003AEF4 File Offset: 0x000390F4
		// Note: this type is marked as 'beforefieldinit'.
		static VisualElementUtils()
		{
			Il2CppClassPointerStore<VisualElementUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "VisualElementUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualElementUtils>.NativeClassPtr);
			VisualElementUtils.NativeFieldInfoPtr_s_usedNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementUtils>.NativeClassPtr, "s_usedNames");
			VisualElementUtils.NativeFieldInfoPtr_s_FoldoutType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementUtils>.NativeClassPtr, "s_FoldoutType");
			VisualElementUtils.NativeMethodInfoPtr_GetUniqueName_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementUtils>.NativeClassPtr, 100664739);
			VisualElementUtils.NativeMethodInfoPtr_GetFoldoutDepth_Internal_Static_Int32_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementUtils>.NativeClassPtr, 100664740);
			VisualElementUtils.NativeMethodInfoPtr_GetListAndFoldoutDepth_Internal_Static_Int32_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementUtils>.NativeClassPtr, 100664741);
		}

		// Token: 0x06000B93 RID: 2963 RVA: 0x000022B4 File Offset: 0x000004B4
		public VisualElementUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06000B94 RID: 2964 RVA: 0x0003AF88 File Offset: 0x00039188
		// (set) Token: 0x06000B95 RID: 2965 RVA: 0x0003AFB3 File Offset: 0x000391B3
		public unsafe static HashSet<string> s_usedNames
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VisualElementUtils.NativeFieldInfoPtr_s_usedNames, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualElementUtils.NativeFieldInfoPtr_s_usedNames, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06000B96 RID: 2966 RVA: 0x0003AFC8 File Offset: 0x000391C8
		// (set) Token: 0x06000B97 RID: 2967 RVA: 0x0003AFF3 File Offset: 0x000391F3
		public unsafe static Type s_FoldoutType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VisualElementUtils.NativeFieldInfoPtr_s_FoldoutType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualElementUtils.NativeFieldInfoPtr_s_FoldoutType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400086B RID: 2155
		private static readonly IntPtr NativeFieldInfoPtr_s_usedNames;

		// Token: 0x0400086C RID: 2156
		private static readonly IntPtr NativeFieldInfoPtr_s_FoldoutType;

		// Token: 0x0400086D RID: 2157
		private static readonly IntPtr NativeMethodInfoPtr_GetUniqueName_Public_Static_String_String_0;

		// Token: 0x0400086E RID: 2158
		private static readonly IntPtr NativeMethodInfoPtr_GetFoldoutDepth_Internal_Static_Int32_VisualElement_0;

		// Token: 0x0400086F RID: 2159
		private static readonly IntPtr NativeMethodInfoPtr_GetListAndFoldoutDepth_Internal_Static_Int32_VisualElement_0;
	}
}
