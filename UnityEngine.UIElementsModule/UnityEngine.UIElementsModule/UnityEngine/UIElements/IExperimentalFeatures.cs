using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine.UIElements.Experimental;

namespace UnityEngine.UIElements
{
	// Token: 0x020000ED RID: 237
	public class IExperimentalFeatures : Il2CppObjectBase
	{
		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06000B1F RID: 2847 RVA: 0x00038D68 File Offset: 0x00036F68
		public unsafe virtual UnityEngine.UIElements.Experimental.ITransitionAnimations animation
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IExperimentalFeatures.NativeMethodInfoPtr_get_animation_Public_Abstract_Virtual_New_get_ITransitionAnimations_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityEngine.UIElements.Experimental.ITransitionAnimations>(intPtr3) : null;
			}
		}

		// Token: 0x06000B20 RID: 2848 RVA: 0x00038DC9 File Offset: 0x00036FC9
		// Note: this type is marked as 'beforefieldinit'.
		static IExperimentalFeatures()
		{
			Il2CppClassPointerStore<IExperimentalFeatures>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "IExperimentalFeatures");
			IExperimentalFeatures.NativeMethodInfoPtr_get_animation_Public_Abstract_Virtual_New_get_ITransitionAnimations_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IExperimentalFeatures>.NativeClassPtr, 100664684);
		}

		// Token: 0x06000B21 RID: 2849 RVA: 0x000069D2 File Offset: 0x00004BD2
		public IExperimentalFeatures(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000823 RID: 2083
		private static readonly IntPtr NativeMethodInfoPtr_get_animation_Public_Abstract_Virtual_New_get_ITransitionAnimations_0;
	}
}
