using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppSystem.Runtime.Remoting.Channels
{
	// Token: 0x0200046A RID: 1130
	public class IServerChannelSinkProvider : Il2CppObjectBase
	{
		// Token: 0x17000C24 RID: 3108
		// (set) Token: 0x060036D1 RID: 14033 RVA: 0x001315AC File Offset: 0x0012F7AC
		public unsafe virtual IServerChannelSinkProvider Next
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IServerChannelSinkProvider.NativeMethodInfoPtr_set_Next_Public_Abstract_Virtual_New_set_Void_IServerChannelSinkProvider_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060036D2 RID: 14034 RVA: 0x00131610 File Offset: 0x0012F810
		// Note: this type is marked as 'beforefieldinit'.
		static IServerChannelSinkProvider()
		{
			Il2CppClassPointerStore<IServerChannelSinkProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Channels", "IServerChannelSinkProvider");
			IServerChannelSinkProvider.NativeMethodInfoPtr_set_Next_Public_Abstract_Virtual_New_set_Void_IServerChannelSinkProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IServerChannelSinkProvider>.NativeClassPtr, 100670967);
		}

		// Token: 0x060036D3 RID: 14035 RVA: 0x000068BA File Offset: 0x00004ABA
		public IServerChannelSinkProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002F68 RID: 12136
		private static readonly IntPtr NativeMethodInfoPtr_set_Next_Public_Abstract_Virtual_New_set_Void_IServerChannelSinkProvider_0;
	}
}
