using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppSystem.Net
{
	// Token: 0x020001B8 RID: 440
	public class ICloseEx : Il2CppObjectBase
	{
		// Token: 0x06001932 RID: 6450 RVA: 0x00081B58 File Offset: 0x0007FD58
		[CallerCount(0)]
		public unsafe virtual void CloseEx(CloseExState closeState)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref closeState;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICloseEx.NativeMethodInfoPtr_CloseEx_Public_Abstract_Virtual_New_Void_CloseExState_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001933 RID: 6451 RVA: 0x00081BB7 File Offset: 0x0007FDB7
		// Note: this type is marked as 'beforefieldinit'.
		static ICloseEx()
		{
			Il2CppClassPointerStore<ICloseEx>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "ICloseEx");
			ICloseEx.NativeMethodInfoPtr_CloseEx_Public_Abstract_Virtual_New_Void_CloseExState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICloseEx>.NativeClassPtr, 100666546);
		}

		// Token: 0x06001934 RID: 6452 RVA: 0x00014B1A File Offset: 0x00012D1A
		public ICloseEx(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040014E9 RID: 5353
		private static readonly IntPtr NativeMethodInfoPtr_CloseEx_Public_Abstract_Virtual_New_Void_CloseExState_0;
	}
}
