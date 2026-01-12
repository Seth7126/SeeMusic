using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.Remoting.Messaging;

namespace Il2CppSystem.Runtime.Remoting
{
	// Token: 0x02000425 RID: 1061
	public class IEnvoyInfo : Il2CppObjectBase
	{
		// Token: 0x17000B3D RID: 2877
		// (get) Token: 0x06003388 RID: 13192 RVA: 0x00121678 File Offset: 0x0011F878
		public unsafe virtual IMessageSink EnvoySinks
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IEnvoyInfo.NativeMethodInfoPtr_get_EnvoySinks_Public_Abstract_Virtual_New_get_IMessageSink_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMessageSink>(intPtr3) : null;
			}
		}

		// Token: 0x06003389 RID: 13193 RVA: 0x001216D9 File Offset: 0x0011F8D9
		// Note: this type is marked as 'beforefieldinit'.
		static IEnvoyInfo()
		{
			Il2CppClassPointerStore<IEnvoyInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting", "IEnvoyInfo");
			IEnvoyInfo.NativeMethodInfoPtr_get_EnvoySinks_Public_Abstract_Virtual_New_get_IMessageSink_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IEnvoyInfo>.NativeClassPtr, 100670568);
		}

		// Token: 0x0600338A RID: 13194 RVA: 0x000068BA File Offset: 0x00004ABA
		public IEnvoyInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002D40 RID: 11584
		private static readonly IntPtr NativeMethodInfoPtr_get_EnvoySinks_Public_Abstract_Virtual_New_get_IMessageSink_0;
	}
}
