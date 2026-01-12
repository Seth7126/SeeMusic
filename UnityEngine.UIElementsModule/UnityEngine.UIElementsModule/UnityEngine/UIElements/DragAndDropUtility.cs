using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020001AA RID: 426
	public static class DragAndDropUtility : Object
	{
		// Token: 0x0600175C RID: 5980 RVA: 0x0006E650 File Offset: 0x0006C850
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 647527, XrefRangeEnd = 647540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IDragAndDrop GetDragAndDrop(IPanel panel)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(panel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DragAndDropUtility.NativeMethodInfoPtr_GetDragAndDrop_Internal_Static_IDragAndDrop_IPanel_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDragAndDrop>(intPtr3) : null;
			}
		}

		// Token: 0x0600175D RID: 5981 RVA: 0x0006E6B0 File Offset: 0x0006C8B0
		// Note: this type is marked as 'beforefieldinit'.
		static DragAndDropUtility()
		{
			Il2CppClassPointerStore<DragAndDropUtility>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "DragAndDropUtility");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DragAndDropUtility>.NativeClassPtr);
			DragAndDropUtility.NativeFieldInfoPtr_s_MakeDragAndDropClientFunc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DragAndDropUtility>.NativeClassPtr, "s_MakeDragAndDropClientFunc");
			DragAndDropUtility.NativeFieldInfoPtr_s_DragAndDropEditor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DragAndDropUtility>.NativeClassPtr, "s_DragAndDropEditor");
			DragAndDropUtility.NativeFieldInfoPtr_s_DragAndDropPlayMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DragAndDropUtility>.NativeClassPtr, "s_DragAndDropPlayMode");
			DragAndDropUtility.NativeMethodInfoPtr_GetDragAndDrop_Internal_Static_IDragAndDrop_IPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DragAndDropUtility>.NativeClassPtr, 100665933);
		}

		// Token: 0x0600175E RID: 5982 RVA: 0x000022B4 File Offset: 0x000004B4
		public DragAndDropUtility(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000721 RID: 1825
		// (get) Token: 0x0600175F RID: 5983 RVA: 0x0006E730 File Offset: 0x0006C930
		// (set) Token: 0x06001760 RID: 5984 RVA: 0x0006E75B File Offset: 0x0006C95B
		public unsafe static Func<IDragAndDrop> s_MakeDragAndDropClientFunc
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DragAndDropUtility.NativeFieldInfoPtr_s_MakeDragAndDropClientFunc, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IDragAndDrop>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DragAndDropUtility.NativeFieldInfoPtr_s_MakeDragAndDropClientFunc, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x06001761 RID: 5985 RVA: 0x0006E770 File Offset: 0x0006C970
		// (set) Token: 0x06001762 RID: 5986 RVA: 0x0006E79B File Offset: 0x0006C99B
		public unsafe static IDragAndDrop s_DragAndDropEditor
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DragAndDropUtility.NativeFieldInfoPtr_s_DragAndDropEditor, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDragAndDrop>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DragAndDropUtility.NativeFieldInfoPtr_s_DragAndDropEditor, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x06001763 RID: 5987 RVA: 0x0006E7B0 File Offset: 0x0006C9B0
		// (set) Token: 0x06001764 RID: 5988 RVA: 0x0006E7DB File Offset: 0x0006C9DB
		public unsafe static IDragAndDrop s_DragAndDropPlayMode
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DragAndDropUtility.NativeFieldInfoPtr_s_DragAndDropPlayMode, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDragAndDrop>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DragAndDropUtility.NativeFieldInfoPtr_s_DragAndDropPlayMode, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000FEE RID: 4078
		private static readonly IntPtr NativeFieldInfoPtr_s_MakeDragAndDropClientFunc;

		// Token: 0x04000FEF RID: 4079
		private static readonly IntPtr NativeFieldInfoPtr_s_DragAndDropEditor;

		// Token: 0x04000FF0 RID: 4080
		private static readonly IntPtr NativeFieldInfoPtr_s_DragAndDropPlayMode;

		// Token: 0x04000FF1 RID: 4081
		private static readonly IntPtr NativeMethodInfoPtr_GetDragAndDrop_Internal_Static_IDragAndDrop_IPanel_0;
	}
}
