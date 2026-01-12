using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.UIElements
{
	// Token: 0x020001C1 RID: 449
	public class IPointerCaptureEventInternal : Il2CppObjectBase
	{
		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x06001864 RID: 6244 RVA: 0x00073660 File Offset: 0x00071860
		public unsafe virtual int pointerId
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IPointerCaptureEventInternal.NativeMethodInfoPtr_get_pointerId_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001865 RID: 6245 RVA: 0x000736BB File Offset: 0x000718BB
		// Note: this type is marked as 'beforefieldinit'.
		static IPointerCaptureEventInternal()
		{
			Il2CppClassPointerStore<IPointerCaptureEventInternal>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "IPointerCaptureEventInternal");
			IPointerCaptureEventInternal.NativeMethodInfoPtr_get_pointerId_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IPointerCaptureEventInternal>.NativeClassPtr, 100666057);
		}

		// Token: 0x06001866 RID: 6246 RVA: 0x000069D2 File Offset: 0x00004BD2
		public IPointerCaptureEventInternal(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040010A8 RID: 4264
		private static readonly IntPtr NativeMethodInfoPtr_get_pointerId_Public_Abstract_Virtual_New_get_Int32_0;
	}
}
