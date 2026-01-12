using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppSystem.Runtime.Remoting.Channels
{
	// Token: 0x02000469 RID: 1129
	public class ISecurableChannel : Il2CppObjectBase
	{
		// Token: 0x17000C23 RID: 3107
		// (set) Token: 0x060036CE RID: 14030 RVA: 0x0013151C File Offset: 0x0012F71C
		public unsafe virtual bool IsSecured
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ISecurableChannel.NativeMethodInfoPtr_set_IsSecured_Public_Abstract_Virtual_New_set_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060036CF RID: 14031 RVA: 0x0013157B File Offset: 0x0012F77B
		// Note: this type is marked as 'beforefieldinit'.
		static ISecurableChannel()
		{
			Il2CppClassPointerStore<ISecurableChannel>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Channels", "ISecurableChannel");
			ISecurableChannel.NativeMethodInfoPtr_set_IsSecured_Public_Abstract_Virtual_New_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ISecurableChannel>.NativeClassPtr, 100670966);
		}

		// Token: 0x060036D0 RID: 14032 RVA: 0x000068BA File Offset: 0x00004ABA
		public ISecurableChannel(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002F67 RID: 12135
		private static readonly IntPtr NativeMethodInfoPtr_set_IsSecured_Public_Abstract_Virtual_New_set_Void_Boolean_0;
	}
}
