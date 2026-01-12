using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020001B0 RID: 432
	public class IDragAndDropData : Il2CppObjectBase
	{
		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x060017A6 RID: 6054 RVA: 0x0006FBDC File Offset: 0x0006DDDC
		public unsafe virtual Object userData
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDragAndDropData.NativeMethodInfoPtr_get_userData_Public_Abstract_Virtual_New_get_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060017A7 RID: 6055 RVA: 0x0006FC3D File Offset: 0x0006DE3D
		// Note: this type is marked as 'beforefieldinit'.
		static IDragAndDropData()
		{
			Il2CppClassPointerStore<IDragAndDropData>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "IDragAndDropData");
			IDragAndDropData.NativeMethodInfoPtr_get_userData_Public_Abstract_Virtual_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDragAndDropData>.NativeClassPtr, 100665970);
		}

		// Token: 0x060017A8 RID: 6056 RVA: 0x000069D2 File Offset: 0x00004BD2
		public IDragAndDropData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001022 RID: 4130
		private static readonly IntPtr NativeMethodInfoPtr_get_userData_Public_Abstract_Virtual_New_get_Object_0;
	}
}
