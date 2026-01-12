using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000A9 RID: 169
	public class IDragHandler : Il2CppObjectBase
	{
		// Token: 0x06000B73 RID: 2931 RVA: 0x0003AD14 File Offset: 0x00038F14
		[CallerCount(0)]
		public unsafe virtual void OnDrag(PointerEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDragHandler.NativeMethodInfoPtr_OnDrag_Public_Abstract_Virtual_New_Void_PointerEventData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B74 RID: 2932 RVA: 0x0003AD78 File Offset: 0x00038F78
		// Note: this type is marked as 'beforefieldinit'.
		static IDragHandler()
		{
			Il2CppClassPointerStore<IDragHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.EventSystems", "IDragHandler");
			IDragHandler.NativeMethodInfoPtr_OnDrag_Public_Abstract_Virtual_New_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDragHandler>.NativeClassPtr, 100664882);
		}

		// Token: 0x06000B75 RID: 2933 RVA: 0x00003366 File Offset: 0x00001566
		public IDragHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040008FE RID: 2302
		private static readonly IntPtr NativeMethodInfoPtr_OnDrag_Public_Abstract_Virtual_New_Void_PointerEventData_0;
	}
}
