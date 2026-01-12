using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000A1 RID: 161
	public class IPointerMoveHandler : Il2CppObjectBase
	{
		// Token: 0x06000B5B RID: 2907 RVA: 0x0003A874 File Offset: 0x00038A74
		[CallerCount(0)]
		public unsafe virtual void OnPointerMove(PointerEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPointerMoveHandler.NativeMethodInfoPtr_OnPointerMove_Public_Abstract_Virtual_New_Void_PointerEventData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x0003A8D8 File Offset: 0x00038AD8
		// Note: this type is marked as 'beforefieldinit'.
		static IPointerMoveHandler()
		{
			Il2CppClassPointerStore<IPointerMoveHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.EventSystems", "IPointerMoveHandler");
			IPointerMoveHandler.NativeMethodInfoPtr_OnPointerMove_Public_Abstract_Virtual_New_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPointerMoveHandler>.NativeClassPtr, 100664874);
		}

		// Token: 0x06000B5D RID: 2909 RVA: 0x00003366 File Offset: 0x00001566
		public IPointerMoveHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040008F6 RID: 2294
		private static readonly IntPtr NativeMethodInfoPtr_OnPointerMove_Public_Abstract_Virtual_New_Void_PointerEventData_0;
	}
}
