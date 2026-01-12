using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Runtime.Remoting.Messaging
{
	// Token: 0x02000493 RID: 1171
	public class IMessage : Il2CppObjectBase
	{
		// Token: 0x17000CC6 RID: 3270
		// (get) Token: 0x060038A2 RID: 14498 RVA: 0x00139C78 File Offset: 0x00137E78
		public unsafe virtual IDictionary Properties
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMessage.NativeMethodInfoPtr_get_Properties_Public_Abstract_Virtual_New_get_IDictionary_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary>(intPtr3) : null;
			}
		}

		// Token: 0x060038A3 RID: 14499 RVA: 0x00139CD9 File Offset: 0x00137ED9
		// Note: this type is marked as 'beforefieldinit'.
		static IMessage()
		{
			Il2CppClassPointerStore<IMessage>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Messaging", "IMessage");
			IMessage.NativeMethodInfoPtr_get_Properties_Public_Abstract_Virtual_New_get_IDictionary_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMessage>.NativeClassPtr, 100671163);
		}

		// Token: 0x060038A4 RID: 14500 RVA: 0x000068BA File Offset: 0x00004ABA
		public IMessage(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400308A RID: 12426
		private static readonly IntPtr NativeMethodInfoPtr_get_Properties_Public_Abstract_Virtual_New_get_IDictionary_0;
	}
}
