using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000A4 RID: 164
	public class IPointerDownHandler : Il2CppObjectBase
	{
		// Token: 0x06000B64 RID: 2916 RVA: 0x0003AA30 File Offset: 0x00038C30
		[CallerCount(0)]
		public unsafe virtual void OnPointerDown(PointerEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPointerDownHandler.NativeMethodInfoPtr_OnPointerDown_Public_Abstract_Virtual_New_Void_PointerEventData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x0003AA94 File Offset: 0x00038C94
		// Note: this type is marked as 'beforefieldinit'.
		static IPointerDownHandler()
		{
			Il2CppClassPointerStore<IPointerDownHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.EventSystems", "IPointerDownHandler");
			IPointerDownHandler.NativeMethodInfoPtr_OnPointerDown_Public_Abstract_Virtual_New_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPointerDownHandler>.NativeClassPtr, 100664877);
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x00003366 File Offset: 0x00001566
		public IPointerDownHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040008F9 RID: 2297
		private static readonly IntPtr NativeMethodInfoPtr_OnPointerDown_Public_Abstract_Virtual_New_Void_PointerEventData_0;
	}
}
