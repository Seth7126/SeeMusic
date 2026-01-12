using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.Timeline
{
	// Token: 0x02000026 RID: 38
	public class IInterval : Il2CppObjectBase
	{
		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060002DF RID: 735 RVA: 0x000109D0 File Offset: 0x0000EBD0
		public unsafe virtual long intervalStart
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IInterval.NativeMethodInfoPtr_get_intervalStart_Public_Abstract_Virtual_New_get_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060002E0 RID: 736 RVA: 0x00010A2C File Offset: 0x0000EC2C
		public unsafe virtual long intervalEnd
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IInterval.NativeMethodInfoPtr_get_intervalEnd_Public_Abstract_Virtual_New_get_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x00010A88 File Offset: 0x0000EC88
		// Note: this type is marked as 'beforefieldinit'.
		static IInterval()
		{
			Il2CppClassPointerStore<IInterval>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Timeline.dll", "UnityEngine.Timeline", "IInterval");
			IInterval.NativeMethodInfoPtr_get_intervalStart_Public_Abstract_Virtual_New_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IInterval>.NativeClassPtr, 100663714);
			IInterval.NativeMethodInfoPtr_get_intervalEnd_Public_Abstract_Virtual_New_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IInterval>.NativeClassPtr, 100663715);
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x000072E6 File Offset: 0x000054E6
		public IInterval(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400025B RID: 603
		private static readonly IntPtr NativeMethodInfoPtr_get_intervalStart_Public_Abstract_Virtual_New_get_Int64_0;

		// Token: 0x0400025C RID: 604
		private static readonly IntPtr NativeMethodInfoPtr_get_intervalEnd_Public_Abstract_Virtual_New_get_Int64_0;
	}
}
