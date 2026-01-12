using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000A3 RID: 163
	public class IPointerExitHandler : Il2CppObjectBase
	{
		// Token: 0x06000B61 RID: 2913 RVA: 0x0003A99C File Offset: 0x00038B9C
		[CallerCount(0)]
		public unsafe virtual void OnPointerExit(PointerEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPointerExitHandler.NativeMethodInfoPtr_OnPointerExit_Public_Abstract_Virtual_New_Void_PointerEventData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B62 RID: 2914 RVA: 0x0003AA00 File Offset: 0x00038C00
		// Note: this type is marked as 'beforefieldinit'.
		static IPointerExitHandler()
		{
			Il2CppClassPointerStore<IPointerExitHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.EventSystems", "IPointerExitHandler");
			IPointerExitHandler.NativeMethodInfoPtr_OnPointerExit_Public_Abstract_Virtual_New_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPointerExitHandler>.NativeClassPtr, 100664876);
		}

		// Token: 0x06000B63 RID: 2915 RVA: 0x00003366 File Offset: 0x00001566
		public IPointerExitHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040008F8 RID: 2296
		private static readonly IntPtr NativeMethodInfoPtr_OnPointerExit_Public_Abstract_Virtual_New_Void_PointerEventData_0;
	}
}
