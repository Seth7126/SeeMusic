using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000A2 RID: 162
	public class IPointerEnterHandler : Il2CppObjectBase
	{
		// Token: 0x06000B5E RID: 2910 RVA: 0x0003A908 File Offset: 0x00038B08
		[CallerCount(0)]
		public unsafe virtual void OnPointerEnter(PointerEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPointerEnterHandler.NativeMethodInfoPtr_OnPointerEnter_Public_Abstract_Virtual_New_Void_PointerEventData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x0003A96C File Offset: 0x00038B6C
		// Note: this type is marked as 'beforefieldinit'.
		static IPointerEnterHandler()
		{
			Il2CppClassPointerStore<IPointerEnterHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.EventSystems", "IPointerEnterHandler");
			IPointerEnterHandler.NativeMethodInfoPtr_OnPointerEnter_Public_Abstract_Virtual_New_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPointerEnterHandler>.NativeClassPtr, 100664875);
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x00003366 File Offset: 0x00001566
		public IPointerEnterHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040008F7 RID: 2295
		private static readonly IntPtr NativeMethodInfoPtr_OnPointerEnter_Public_Abstract_Virtual_New_Void_PointerEventData_0;
	}
}
