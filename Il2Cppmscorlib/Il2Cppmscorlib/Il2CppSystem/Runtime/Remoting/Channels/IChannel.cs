using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppSystem.Runtime.Remoting.Channels
{
	// Token: 0x02000464 RID: 1124
	public class IChannel : Il2CppObjectBase
	{
		// Token: 0x17000C1F RID: 3103
		// (get) Token: 0x060036BE RID: 14014 RVA: 0x00131168 File Offset: 0x0012F368
		public unsafe virtual string ChannelName
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IChannel.NativeMethodInfoPtr_get_ChannelName_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000C20 RID: 3104
		// (get) Token: 0x060036BF RID: 14015 RVA: 0x001311C0 File Offset: 0x0012F3C0
		public unsafe virtual int ChannelPriority
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IChannel.NativeMethodInfoPtr_get_ChannelPriority_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060036C0 RID: 14016 RVA: 0x0013121C File Offset: 0x0012F41C
		// Note: this type is marked as 'beforefieldinit'.
		static IChannel()
		{
			Il2CppClassPointerStore<IChannel>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Channels", "IChannel");
			IChannel.NativeMethodInfoPtr_get_ChannelName_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IChannel>.NativeClassPtr, 100670960);
			IChannel.NativeMethodInfoPtr_get_ChannelPriority_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IChannel>.NativeClassPtr, 100670961);
		}

		// Token: 0x060036C1 RID: 14017 RVA: 0x000068BA File Offset: 0x00004ABA
		public IChannel(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002F61 RID: 12129
		private static readonly IntPtr NativeMethodInfoPtr_get_ChannelName_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x04002F62 RID: 12130
		private static readonly IntPtr NativeMethodInfoPtr_get_ChannelPriority_Public_Abstract_Virtual_New_get_Int32_0;
	}
}
