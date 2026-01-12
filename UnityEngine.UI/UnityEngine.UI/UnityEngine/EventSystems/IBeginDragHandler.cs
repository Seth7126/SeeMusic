using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000A7 RID: 167
	public class IBeginDragHandler : Il2CppObjectBase
	{
		// Token: 0x06000B6D RID: 2925 RVA: 0x0003ABEC File Offset: 0x00038DEC
		[CallerCount(0)]
		public unsafe virtual void OnBeginDrag(PointerEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IBeginDragHandler.NativeMethodInfoPtr_OnBeginDrag_Public_Abstract_Virtual_New_Void_PointerEventData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B6E RID: 2926 RVA: 0x0003AC50 File Offset: 0x00038E50
		// Note: this type is marked as 'beforefieldinit'.
		static IBeginDragHandler()
		{
			Il2CppClassPointerStore<IBeginDragHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.EventSystems", "IBeginDragHandler");
			IBeginDragHandler.NativeMethodInfoPtr_OnBeginDrag_Public_Abstract_Virtual_New_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IBeginDragHandler>.NativeClassPtr, 100664880);
		}

		// Token: 0x06000B6F RID: 2927 RVA: 0x00003366 File Offset: 0x00001566
		public IBeginDragHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040008FC RID: 2300
		private static readonly IntPtr NativeMethodInfoPtr_OnBeginDrag_Public_Abstract_Virtual_New_Void_PointerEventData_0;
	}
}
