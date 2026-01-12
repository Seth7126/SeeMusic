using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x020001BD RID: 445
	public class ListViewReorderableDragAndDropController : BaseReorderableDragAndDropController
	{
		// Token: 0x06001849 RID: 6217 RVA: 0x00072E58 File Offset: 0x00071058
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 648645, RefRangeEnd = 648646, XrefRangeStart = 648643, XrefRangeEnd = 648645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ListViewReorderableDragAndDropController(ListView view)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ListViewReorderableDragAndDropController>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(view);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewReorderableDragAndDropController.NativeMethodInfoPtr__ctor_Public_Void_ListView_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600184A RID: 6218 RVA: 0x00072EBC File Offset: 0x000710BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 648646, XrefRangeEnd = 648654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override DragVisualMode HandleDragAndDrop(IListDragAndDropArgs args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(args);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ListViewReorderableDragAndDropController.NativeMethodInfoPtr_HandleDragAndDrop_Public_Virtual_DragVisualMode_IListDragAndDropArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600184B RID: 6219 RVA: 0x00072F30 File Offset: 0x00071130
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 648654, XrefRangeEnd = 648667, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnDrop(IListDragAndDropArgs args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(args);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ListViewReorderableDragAndDropController.NativeMethodInfoPtr_OnDrop_Public_Virtual_Void_IListDragAndDropArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600184C RID: 6220 RVA: 0x00072F94 File Offset: 0x00071194
		// Note: this type is marked as 'beforefieldinit'.
		static ListViewReorderableDragAndDropController()
		{
			Il2CppClassPointerStore<ListViewReorderableDragAndDropController>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "ListViewReorderableDragAndDropController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ListViewReorderableDragAndDropController>.NativeClassPtr);
			ListViewReorderableDragAndDropController.NativeFieldInfoPtr_m_ListView = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListViewReorderableDragAndDropController>.NativeClassPtr, "m_ListView");
			ListViewReorderableDragAndDropController.NativeMethodInfoPtr__ctor_Public_Void_ListView_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewReorderableDragAndDropController>.NativeClassPtr, 100666046);
			ListViewReorderableDragAndDropController.NativeMethodInfoPtr_HandleDragAndDrop_Public_Virtual_DragVisualMode_IListDragAndDropArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewReorderableDragAndDropController>.NativeClassPtr, 100666047);
			ListViewReorderableDragAndDropController.NativeMethodInfoPtr_OnDrop_Public_Virtual_Void_IListDragAndDropArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewReorderableDragAndDropController>.NativeClassPtr, 100666048);
		}

		// Token: 0x0600184D RID: 6221 RVA: 0x00073014 File Offset: 0x00071214
		public ListViewReorderableDragAndDropController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x0600184E RID: 6222 RVA: 0x00073020 File Offset: 0x00071220
		// (set) Token: 0x0600184F RID: 6223 RVA: 0x00073054 File Offset: 0x00071254
		public unsafe ListView m_ListView
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewReorderableDragAndDropController.NativeFieldInfoPtr_m_ListView);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ListView>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewReorderableDragAndDropController.NativeFieldInfoPtr_m_ListView), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001095 RID: 4245
		private static readonly IntPtr NativeFieldInfoPtr_m_ListView;

		// Token: 0x04001096 RID: 4246
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ListView_0;

		// Token: 0x04001097 RID: 4247
		private static readonly IntPtr NativeMethodInfoPtr_HandleDragAndDrop_Public_Virtual_DragVisualMode_IListDragAndDropArgs_0;

		// Token: 0x04001098 RID: 4248
		private static readonly IntPtr NativeMethodInfoPtr_OnDrop_Public_Virtual_Void_IListDragAndDropArgs_0;
	}
}
