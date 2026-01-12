using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000A6 RID: 166
	public class IPointerClickHandler : Il2CppObjectBase
	{
		// Token: 0x06000B6A RID: 2922 RVA: 0x0003AB58 File Offset: 0x00038D58
		[CallerCount(0)]
		public unsafe virtual void OnPointerClick(PointerEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPointerClickHandler.NativeMethodInfoPtr_OnPointerClick_Public_Abstract_Virtual_New_Void_PointerEventData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B6B RID: 2923 RVA: 0x0003ABBC File Offset: 0x00038DBC
		// Note: this type is marked as 'beforefieldinit'.
		static IPointerClickHandler()
		{
			Il2CppClassPointerStore<IPointerClickHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.EventSystems", "IPointerClickHandler");
			IPointerClickHandler.NativeMethodInfoPtr_OnPointerClick_Public_Abstract_Virtual_New_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPointerClickHandler>.NativeClassPtr, 100664879);
		}

		// Token: 0x06000B6C RID: 2924 RVA: 0x00003366 File Offset: 0x00001566
		public IPointerClickHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040008FB RID: 2299
		private static readonly IntPtr NativeMethodInfoPtr_OnPointerClick_Public_Abstract_Virtual_New_Void_PointerEventData_0;
	}
}
