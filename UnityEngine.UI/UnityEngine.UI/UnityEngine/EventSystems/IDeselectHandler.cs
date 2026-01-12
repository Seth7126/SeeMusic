using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000AF RID: 175
	public class IDeselectHandler : Il2CppObjectBase
	{
		// Token: 0x06000B85 RID: 2949 RVA: 0x0003B08C File Offset: 0x0003928C
		[CallerCount(0)]
		public unsafe virtual void OnDeselect(BaseEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDeselectHandler.NativeMethodInfoPtr_OnDeselect_Public_Abstract_Virtual_New_Void_BaseEventData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B86 RID: 2950 RVA: 0x0003B0F0 File Offset: 0x000392F0
		// Note: this type is marked as 'beforefieldinit'.
		static IDeselectHandler()
		{
			Il2CppClassPointerStore<IDeselectHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.EventSystems", "IDeselectHandler");
			IDeselectHandler.NativeMethodInfoPtr_OnDeselect_Public_Abstract_Virtual_New_Void_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDeselectHandler>.NativeClassPtr, 100664888);
		}

		// Token: 0x06000B87 RID: 2951 RVA: 0x00003366 File Offset: 0x00001566
		public IDeselectHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000904 RID: 2308
		private static readonly IntPtr NativeMethodInfoPtr_OnDeselect_Public_Abstract_Virtual_New_Void_BaseEventData_0;
	}
}
