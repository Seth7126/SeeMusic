using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Runtime.Remoting.Messaging;

namespace Il2CppSystem.Runtime.Remoting.Contexts
{
	// Token: 0x0200045B RID: 1115
	public class IDynamicMessageSink : Il2CppObjectBase
	{
		// Token: 0x06003664 RID: 13924 RVA: 0x0012F730 File Offset: 0x0012D930
		[CallerCount(0)]
		public unsafe virtual void ProcessMessageFinish(IMessage replyMsg, bool bCliSide, bool bAsync)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(replyMsg);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bCliSide;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bAsync;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDynamicMessageSink.NativeMethodInfoPtr_ProcessMessageFinish_Public_Abstract_Virtual_New_Void_IMessage_Boolean_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003665 RID: 13925 RVA: 0x0012F7BC File Offset: 0x0012D9BC
		[CallerCount(0)]
		public unsafe virtual void ProcessMessageStart(IMessage reqMsg, bool bCliSide, bool bAsync)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reqMsg);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bCliSide;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bAsync;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDynamicMessageSink.NativeMethodInfoPtr_ProcessMessageStart_Public_Abstract_Virtual_New_Void_IMessage_Boolean_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003666 RID: 13926 RVA: 0x0012F848 File Offset: 0x0012DA48
		// Note: this type is marked as 'beforefieldinit'.
		static IDynamicMessageSink()
		{
			Il2CppClassPointerStore<IDynamicMessageSink>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Contexts", "IDynamicMessageSink");
			IDynamicMessageSink.NativeMethodInfoPtr_ProcessMessageFinish_Public_Abstract_Virtual_New_Void_IMessage_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDynamicMessageSink>.NativeClassPtr, 100670918);
			IDynamicMessageSink.NativeMethodInfoPtr_ProcessMessageStart_Public_Abstract_Virtual_New_Void_IMessage_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDynamicMessageSink>.NativeClassPtr, 100670919);
		}

		// Token: 0x06003667 RID: 13927 RVA: 0x000068BA File Offset: 0x00004ABA
		public IDynamicMessageSink(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002F2A RID: 12074
		private static readonly IntPtr NativeMethodInfoPtr_ProcessMessageFinish_Public_Abstract_Virtual_New_Void_IMessage_Boolean_Boolean_0;

		// Token: 0x04002F2B RID: 12075
		private static readonly IntPtr NativeMethodInfoPtr_ProcessMessageStart_Public_Abstract_Virtual_New_Void_IMessage_Boolean_Boolean_0;
	}
}
