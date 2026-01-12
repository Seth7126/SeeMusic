using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000AA RID: 170
	public class IEndDragHandler : Il2CppObjectBase
	{
		// Token: 0x06000B76 RID: 2934 RVA: 0x0003ADA8 File Offset: 0x00038FA8
		[CallerCount(0)]
		public unsafe virtual void OnEndDrag(PointerEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IEndDragHandler.NativeMethodInfoPtr_OnEndDrag_Public_Abstract_Virtual_New_Void_PointerEventData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B77 RID: 2935 RVA: 0x0003AE0C File Offset: 0x0003900C
		// Note: this type is marked as 'beforefieldinit'.
		static IEndDragHandler()
		{
			Il2CppClassPointerStore<IEndDragHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.EventSystems", "IEndDragHandler");
			IEndDragHandler.NativeMethodInfoPtr_OnEndDrag_Public_Abstract_Virtual_New_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IEndDragHandler>.NativeClassPtr, 100664883);
		}

		// Token: 0x06000B78 RID: 2936 RVA: 0x00003366 File Offset: 0x00001566
		public IEndDragHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040008FF RID: 2303
		private static readonly IntPtr NativeMethodInfoPtr_OnEndDrag_Public_Abstract_Virtual_New_Void_PointerEventData_0;
	}
}
