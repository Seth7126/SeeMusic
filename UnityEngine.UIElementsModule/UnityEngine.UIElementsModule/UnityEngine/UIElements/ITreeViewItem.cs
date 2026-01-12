using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x020001A8 RID: 424
	public class ITreeViewItem : Il2CppObjectBase
	{
		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x06001745 RID: 5957 RVA: 0x0006DE84 File Offset: 0x0006C084
		public unsafe virtual int id
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITreeViewItem.NativeMethodInfoPtr_get_id_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x06001746 RID: 5958 RVA: 0x0006DEE0 File Offset: 0x0006C0E0
		public unsafe virtual IEnumerable<ITreeViewItem> children
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITreeViewItem.NativeMethodInfoPtr_get_children_Public_Abstract_Virtual_New_get_IEnumerable_1_ITreeViewItem_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<ITreeViewItem>>(intPtr3) : null;
			}
		}

		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x06001747 RID: 5959 RVA: 0x0006DF44 File Offset: 0x0006C144
		public unsafe virtual bool hasChildren
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITreeViewItem.NativeMethodInfoPtr_get_hasChildren_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001748 RID: 5960 RVA: 0x0006DFA0 File Offset: 0x0006C1A0
		// Note: this type is marked as 'beforefieldinit'.
		static ITreeViewItem()
		{
			Il2CppClassPointerStore<ITreeViewItem>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "ITreeViewItem");
			ITreeViewItem.NativeMethodInfoPtr_get_id_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITreeViewItem>.NativeClassPtr, 100665920);
			ITreeViewItem.NativeMethodInfoPtr_get_children_Public_Abstract_Virtual_New_get_IEnumerable_1_ITreeViewItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITreeViewItem>.NativeClassPtr, 100665921);
			ITreeViewItem.NativeMethodInfoPtr_get_hasChildren_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITreeViewItem>.NativeClassPtr, 100665922);
		}

		// Token: 0x06001749 RID: 5961 RVA: 0x000069D2 File Offset: 0x00004BD2
		public ITreeViewItem(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000FDE RID: 4062
		private static readonly IntPtr NativeMethodInfoPtr_get_id_Public_Abstract_Virtual_New_get_Int32_0;

		// Token: 0x04000FDF RID: 4063
		private static readonly IntPtr NativeMethodInfoPtr_get_children_Public_Abstract_Virtual_New_get_IEnumerable_1_ITreeViewItem_0;

		// Token: 0x04000FE0 RID: 4064
		private static readonly IntPtr NativeMethodInfoPtr_get_hasChildren_Public_Abstract_Virtual_New_get_Boolean_0;
	}
}
