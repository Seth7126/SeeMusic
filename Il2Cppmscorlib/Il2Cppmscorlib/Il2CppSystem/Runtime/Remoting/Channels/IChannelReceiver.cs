using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.Remoting.Channels
{
	// Token: 0x02000466 RID: 1126
	public class IChannelReceiver : Il2CppObjectBase
	{
		// Token: 0x17000C21 RID: 3105
		// (get) Token: 0x060036C4 RID: 14020 RVA: 0x00131288 File Offset: 0x0012F488
		public unsafe virtual Object ChannelData
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IChannelReceiver.NativeMethodInfoPtr_get_ChannelData_Public_Abstract_Virtual_New_get_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060036C5 RID: 14021 RVA: 0x001312EC File Offset: 0x0012F4EC
		[CallerCount(0)]
		public unsafe virtual void StartListening(Object data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IChannelReceiver.NativeMethodInfoPtr_StartListening_Public_Abstract_Virtual_New_Void_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060036C6 RID: 14022 RVA: 0x00131350 File Offset: 0x0012F550
		// Note: this type is marked as 'beforefieldinit'.
		static IChannelReceiver()
		{
			Il2CppClassPointerStore<IChannelReceiver>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Channels", "IChannelReceiver");
			IChannelReceiver.NativeMethodInfoPtr_get_ChannelData_Public_Abstract_Virtual_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IChannelReceiver>.NativeClassPtr, 100670962);
			IChannelReceiver.NativeMethodInfoPtr_StartListening_Public_Abstract_Virtual_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IChannelReceiver>.NativeClassPtr, 100670963);
		}

		// Token: 0x060036C7 RID: 14023 RVA: 0x000068BA File Offset: 0x00004ABA
		public IChannelReceiver(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002F63 RID: 12131
		private static readonly IntPtr NativeMethodInfoPtr_get_ChannelData_Public_Abstract_Virtual_New_get_Object_0;

		// Token: 0x04002F64 RID: 12132
		private static readonly IntPtr NativeMethodInfoPtr_StartListening_Public_Abstract_Virtual_New_Void_Object_0;
	}
}
