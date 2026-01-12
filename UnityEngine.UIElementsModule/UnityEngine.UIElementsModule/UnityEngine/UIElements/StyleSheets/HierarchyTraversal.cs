using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x02000351 RID: 849
	public class HierarchyTraversal : Object
	{
		// Token: 0x06002DF6 RID: 11766 RVA: 0x000D6DA8 File Offset: 0x000D4FA8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 672891, RefRangeEnd = 672892, XrefRangeStart = 672891, XrefRangeEnd = 672891, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Traverse(VisualElement element)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HierarchyTraversal.NativeMethodInfoPtr_Traverse_Public_Virtual_New_Void_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002DF7 RID: 11767 RVA: 0x000D6E0C File Offset: 0x000D500C
		[CallerCount(0)]
		public unsafe virtual void TraverseRecursive(VisualElement element, int depth)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HierarchyTraversal.NativeMethodInfoPtr_TraverseRecursive_Public_Abstract_Virtual_New_Void_VisualElement_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002DF8 RID: 11768 RVA: 0x000D6E84 File Offset: 0x000D5084
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 672896, RefRangeEnd = 672898, XrefRangeStart = 672892, XrefRangeEnd = 672896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Recurse(VisualElement element, int depth)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HierarchyTraversal.NativeMethodInfoPtr_Recurse_Protected_Void_VisualElement_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002DF9 RID: 11769 RVA: 0x000D6EF0 File Offset: 0x000D50F0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HierarchyTraversal()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HierarchyTraversal>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HierarchyTraversal.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002DFA RID: 11770 RVA: 0x000D6F3C File Offset: 0x000D513C
		// Note: this type is marked as 'beforefieldinit'.
		static HierarchyTraversal()
		{
			Il2CppClassPointerStore<HierarchyTraversal>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.StyleSheets", "HierarchyTraversal");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HierarchyTraversal>.NativeClassPtr);
			HierarchyTraversal.NativeMethodInfoPtr_Traverse_Public_Virtual_New_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HierarchyTraversal>.NativeClassPtr, 100668419);
			HierarchyTraversal.NativeMethodInfoPtr_TraverseRecursive_Public_Abstract_Virtual_New_Void_VisualElement_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HierarchyTraversal>.NativeClassPtr, 100668420);
			HierarchyTraversal.NativeMethodInfoPtr_Recurse_Protected_Void_VisualElement_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HierarchyTraversal>.NativeClassPtr, 100668421);
			HierarchyTraversal.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HierarchyTraversal>.NativeClassPtr, 100668422);
		}

		// Token: 0x06002DFB RID: 11771 RVA: 0x000022B4 File Offset: 0x000004B4
		public HierarchyTraversal(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002006 RID: 8198
		private static readonly IntPtr NativeMethodInfoPtr_Traverse_Public_Virtual_New_Void_VisualElement_0;

		// Token: 0x04002007 RID: 8199
		private static readonly IntPtr NativeMethodInfoPtr_TraverseRecursive_Public_Abstract_Virtual_New_Void_VisualElement_Int32_0;

		// Token: 0x04002008 RID: 8200
		private static readonly IntPtr NativeMethodInfoPtr_Recurse_Protected_Void_VisualElement_Int32_0;

		// Token: 0x04002009 RID: 8201
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
