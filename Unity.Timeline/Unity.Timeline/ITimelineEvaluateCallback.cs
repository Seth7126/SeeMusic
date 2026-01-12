using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.Timeline
{
	// Token: 0x02000041 RID: 65
	public class ITimelineEvaluateCallback : Il2CppObjectBase
	{
		// Token: 0x060003AA RID: 938 RVA: 0x00014548 File Offset: 0x00012748
		[CallerCount(0)]
		public unsafe virtual void Evaluate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITimelineEvaluateCallback.NativeMethodInfoPtr_Evaluate_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003AB RID: 939 RVA: 0x00014595 File Offset: 0x00012795
		// Note: this type is marked as 'beforefieldinit'.
		static ITimelineEvaluateCallback()
		{
			Il2CppClassPointerStore<ITimelineEvaluateCallback>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Timeline.dll", "UnityEngine.Timeline", "ITimelineEvaluateCallback");
			ITimelineEvaluateCallback.NativeMethodInfoPtr_Evaluate_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITimelineEvaluateCallback>.NativeClassPtr, 100663805);
		}

		// Token: 0x060003AC RID: 940 RVA: 0x000072E6 File Offset: 0x000054E6
		public ITimelineEvaluateCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040002E5 RID: 741
		private static readonly IntPtr NativeMethodInfoPtr_Evaluate_Public_Abstract_Virtual_New_Void_0;
	}
}
