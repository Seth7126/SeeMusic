using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000A5 RID: 165
	public class IPointerUpHandler : Il2CppObjectBase
	{
		// Token: 0x06000B67 RID: 2919 RVA: 0x0003AAC4 File Offset: 0x00038CC4
		[CallerCount(0)]
		public unsafe virtual void OnPointerUp(PointerEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPointerUpHandler.NativeMethodInfoPtr_OnPointerUp_Public_Abstract_Virtual_New_Void_PointerEventData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x0003AB28 File Offset: 0x00038D28
		// Note: this type is marked as 'beforefieldinit'.
		static IPointerUpHandler()
		{
			Il2CppClassPointerStore<IPointerUpHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.EventSystems", "IPointerUpHandler");
			IPointerUpHandler.NativeMethodInfoPtr_OnPointerUp_Public_Abstract_Virtual_New_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPointerUpHandler>.NativeClassPtr, 100664878);
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x00003366 File Offset: 0x00001566
		public IPointerUpHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040008FA RID: 2298
		private static readonly IntPtr NativeMethodInfoPtr_OnPointerUp_Public_Abstract_Virtual_New_Void_PointerEventData_0;
	}
}
