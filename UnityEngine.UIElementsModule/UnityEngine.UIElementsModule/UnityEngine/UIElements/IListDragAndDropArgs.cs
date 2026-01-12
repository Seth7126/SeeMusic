using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x020001B5 RID: 437
	public class IListDragAndDropArgs : Il2CppObjectBase
	{
		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x060017CB RID: 6091 RVA: 0x000707E8 File Offset: 0x0006E9E8
		public unsafe virtual int insertAtIndex
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IListDragAndDropArgs.NativeMethodInfoPtr_get_insertAtIndex_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x060017CC RID: 6092 RVA: 0x00070844 File Offset: 0x0006EA44
		public unsafe virtual int parentId
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IListDragAndDropArgs.NativeMethodInfoPtr_get_parentId_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x060017CD RID: 6093 RVA: 0x000708A0 File Offset: 0x0006EAA0
		public unsafe virtual int childIndex
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IListDragAndDropArgs.NativeMethodInfoPtr_get_childIndex_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x060017CE RID: 6094 RVA: 0x000708FC File Offset: 0x0006EAFC
		public unsafe virtual IDragAndDropData dragAndDropData
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IListDragAndDropArgs.NativeMethodInfoPtr_get_dragAndDropData_Public_Abstract_Virtual_New_get_IDragAndDropData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDragAndDropData>(intPtr3) : null;
			}
		}

		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x060017CF RID: 6095 RVA: 0x00070960 File Offset: 0x0006EB60
		public unsafe virtual DragAndDropPosition dragAndDropPosition
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IListDragAndDropArgs.NativeMethodInfoPtr_get_dragAndDropPosition_Public_Abstract_Virtual_New_get_DragAndDropPosition_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060017D0 RID: 6096 RVA: 0x000709BC File Offset: 0x0006EBBC
		// Note: this type is marked as 'beforefieldinit'.
		static IListDragAndDropArgs()
		{
			Il2CppClassPointerStore<IListDragAndDropArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "IListDragAndDropArgs");
			IListDragAndDropArgs.NativeMethodInfoPtr_get_insertAtIndex_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IListDragAndDropArgs>.NativeClassPtr, 100665989);
			IListDragAndDropArgs.NativeMethodInfoPtr_get_parentId_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IListDragAndDropArgs>.NativeClassPtr, 100665990);
			IListDragAndDropArgs.NativeMethodInfoPtr_get_childIndex_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IListDragAndDropArgs>.NativeClassPtr, 100665991);
			IListDragAndDropArgs.NativeMethodInfoPtr_get_dragAndDropData_Public_Abstract_Virtual_New_get_IDragAndDropData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IListDragAndDropArgs>.NativeClassPtr, 100665992);
			IListDragAndDropArgs.NativeMethodInfoPtr_get_dragAndDropPosition_Public_Abstract_Virtual_New_get_DragAndDropPosition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IListDragAndDropArgs>.NativeClassPtr, 100665993);
		}

		// Token: 0x060017D1 RID: 6097 RVA: 0x000069D2 File Offset: 0x00004BD2
		public IListDragAndDropArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400103E RID: 4158
		private static readonly IntPtr NativeMethodInfoPtr_get_insertAtIndex_Public_Abstract_Virtual_New_get_Int32_0;

		// Token: 0x0400103F RID: 4159
		private static readonly IntPtr NativeMethodInfoPtr_get_parentId_Public_Abstract_Virtual_New_get_Int32_0;

		// Token: 0x04001040 RID: 4160
		private static readonly IntPtr NativeMethodInfoPtr_get_childIndex_Public_Abstract_Virtual_New_get_Int32_0;

		// Token: 0x04001041 RID: 4161
		private static readonly IntPtr NativeMethodInfoPtr_get_dragAndDropData_Public_Abstract_Virtual_New_get_IDragAndDropData_0;

		// Token: 0x04001042 RID: 4162
		private static readonly IntPtr NativeMethodInfoPtr_get_dragAndDropPosition_Public_Abstract_Virtual_New_get_DragAndDropPosition_0;
	}
}
