using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000AC RID: 172
	public class IScrollHandler : Il2CppObjectBase
	{
		// Token: 0x06000B7C RID: 2940 RVA: 0x0003AED0 File Offset: 0x000390D0
		[CallerCount(0)]
		public unsafe virtual void OnScroll(PointerEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IScrollHandler.NativeMethodInfoPtr_OnScroll_Public_Abstract_Virtual_New_Void_PointerEventData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B7D RID: 2941 RVA: 0x0003AF34 File Offset: 0x00039134
		// Note: this type is marked as 'beforefieldinit'.
		static IScrollHandler()
		{
			Il2CppClassPointerStore<IScrollHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.EventSystems", "IScrollHandler");
			IScrollHandler.NativeMethodInfoPtr_OnScroll_Public_Abstract_Virtual_New_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IScrollHandler>.NativeClassPtr, 100664885);
		}

		// Token: 0x06000B7E RID: 2942 RVA: 0x00003366 File Offset: 0x00001566
		public IScrollHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000901 RID: 2305
		private static readonly IntPtr NativeMethodInfoPtr_OnScroll_Public_Abstract_Virtual_New_Void_PointerEventData_0;
	}
}
