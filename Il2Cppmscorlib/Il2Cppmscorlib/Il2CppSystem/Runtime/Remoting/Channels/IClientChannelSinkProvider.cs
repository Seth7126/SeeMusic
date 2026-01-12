using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppSystem.Runtime.Remoting.Channels
{
	// Token: 0x02000468 RID: 1128
	public class IClientChannelSinkProvider : Il2CppObjectBase
	{
		// Token: 0x17000C22 RID: 3106
		// (set) Token: 0x060036CB RID: 14027 RVA: 0x00131488 File Offset: 0x0012F688
		public unsafe virtual IClientChannelSinkProvider Next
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IClientChannelSinkProvider.NativeMethodInfoPtr_set_Next_Public_Abstract_Virtual_New_set_Void_IClientChannelSinkProvider_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060036CC RID: 14028 RVA: 0x001314EC File Offset: 0x0012F6EC
		// Note: this type is marked as 'beforefieldinit'.
		static IClientChannelSinkProvider()
		{
			Il2CppClassPointerStore<IClientChannelSinkProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Channels", "IClientChannelSinkProvider");
			IClientChannelSinkProvider.NativeMethodInfoPtr_set_Next_Public_Abstract_Virtual_New_set_Void_IClientChannelSinkProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IClientChannelSinkProvider>.NativeClassPtr, 100670965);
		}

		// Token: 0x060036CD RID: 14029 RVA: 0x000068BA File Offset: 0x00004ABA
		public IClientChannelSinkProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002F66 RID: 12134
		private static readonly IntPtr NativeMethodInfoPtr_set_Next_Public_Abstract_Virtual_New_set_Void_IClientChannelSinkProvider_0;
	}
}
