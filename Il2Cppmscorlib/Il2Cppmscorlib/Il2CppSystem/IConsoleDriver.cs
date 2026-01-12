using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppSystem
{
	// Token: 0x0200020A RID: 522
	public class IConsoleDriver : Il2CppObjectBase
	{
		// Token: 0x060019D5 RID: 6613 RVA: 0x0009D02C File Offset: 0x0009B22C
		[CallerCount(0)]
		public unsafe virtual ConsoleKeyInfo ReadKey(bool intercept)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref intercept;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IConsoleDriver.NativeMethodInfoPtr_ReadKey_Public_Abstract_Virtual_New_ConsoleKeyInfo_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060019D6 RID: 6614 RVA: 0x0009D099 File Offset: 0x0009B299
		// Note: this type is marked as 'beforefieldinit'.
		static IConsoleDriver()
		{
			Il2CppClassPointerStore<IConsoleDriver>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "IConsoleDriver");
			IConsoleDriver.NativeMethodInfoPtr_ReadKey_Public_Abstract_Virtual_New_ConsoleKeyInfo_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IConsoleDriver>.NativeClassPtr, 100667327);
		}

		// Token: 0x060019D7 RID: 6615 RVA: 0x000068BA File Offset: 0x00004ABA
		public IConsoleDriver(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040017EF RID: 6127
		private static readonly IntPtr NativeMethodInfoPtr_ReadKey_Public_Abstract_Virtual_New_ConsoleKeyInfo_Boolean_0;
	}
}
