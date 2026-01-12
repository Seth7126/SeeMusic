using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x0200024B RID: 587
	public class UIDocumentList : Object
	{
		// Token: 0x06001D96 RID: 7574 RVA: 0x0008BA2C File Offset: 0x00089C2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652863, XrefRangeEnd = 652867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveFromListAndFromVisualTree(UIDocument uiDocument)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(uiDocument);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIDocumentList.NativeMethodInfoPtr_RemoveFromListAndFromVisualTree_Internal_Void_UIDocument_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001D97 RID: 7575 RVA: 0x0008BA88 File Offset: 0x00089C88
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 652898, RefRangeEnd = 652900, XrefRangeStart = 652867, XrefRangeEnd = 652898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddToListAndToVisualTree(UIDocument uiDocument, VisualElement visualTree, int firstInsertIndex = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(uiDocument);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(visualTree);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref firstInsertIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIDocumentList.NativeMethodInfoPtr_AddToListAndToVisualTree_Internal_Void_UIDocument_VisualElement_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D98 RID: 7576 RVA: 0x0008BB0C File Offset: 0x00089D0C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 652909, RefRangeEnd = 652911, XrefRangeStart = 652900, XrefRangeEnd = 652909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UIDocumentList()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UIDocumentList>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIDocumentList.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001D99 RID: 7577 RVA: 0x0008BB58 File Offset: 0x00089D58
		// Note: this type is marked as 'beforefieldinit'.
		static UIDocumentList()
		{
			Il2CppClassPointerStore<UIDocumentList>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "UIDocumentList");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UIDocumentList>.NativeClassPtr);
			UIDocumentList.NativeFieldInfoPtr_m_AttachedUIDocuments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIDocumentList>.NativeClassPtr, "m_AttachedUIDocuments");
			UIDocumentList.NativeMethodInfoPtr_RemoveFromListAndFromVisualTree_Internal_Void_UIDocument_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIDocumentList>.NativeClassPtr, 100666746);
			UIDocumentList.NativeMethodInfoPtr_AddToListAndToVisualTree_Internal_Void_UIDocument_VisualElement_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIDocumentList>.NativeClassPtr, 100666747);
			UIDocumentList.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIDocumentList>.NativeClassPtr, 100666748);
		}

		// Token: 0x06001D9A RID: 7578 RVA: 0x000022B4 File Offset: 0x000004B4
		public UIDocumentList(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x06001D9B RID: 7579 RVA: 0x0008BBD8 File Offset: 0x00089DD8
		// (set) Token: 0x06001D9C RID: 7580 RVA: 0x0008BC0C File Offset: 0x00089E0C
		public unsafe List<UIDocument> m_AttachedUIDocuments
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIDocumentList.NativeFieldInfoPtr_m_AttachedUIDocuments);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<UIDocument>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIDocumentList.NativeFieldInfoPtr_m_AttachedUIDocuments), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001450 RID: 5200
		private static readonly IntPtr NativeFieldInfoPtr_m_AttachedUIDocuments;

		// Token: 0x04001451 RID: 5201
		private static readonly IntPtr NativeMethodInfoPtr_RemoveFromListAndFromVisualTree_Internal_Void_UIDocument_0;

		// Token: 0x04001452 RID: 5202
		private static readonly IntPtr NativeMethodInfoPtr_AddToListAndToVisualTree_Internal_Void_UIDocument_VisualElement_Int32_0;

		// Token: 0x04001453 RID: 5203
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
