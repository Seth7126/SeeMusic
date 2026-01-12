using System;
using System.Reflection;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x02000575 RID: 1397
	[DefaultMember("Item")]
	public class ITuple : Il2CppObjectBase
	{
		// Token: 0x17000FF9 RID: 4089
		// (get) Token: 0x06004345 RID: 17221 RVA: 0x0016BBB4 File Offset: 0x00169DB4
		public unsafe virtual int Length
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITuple.NativeMethodInfoPtr_get_Length_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004346 RID: 17222 RVA: 0x0016BC0F File Offset: 0x00169E0F
		// Note: this type is marked as 'beforefieldinit'.
		static ITuple()
		{
			Il2CppClassPointerStore<ITuple>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "ITuple");
			ITuple.NativeMethodInfoPtr_get_Length_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITuple>.NativeClassPtr, 100672234);
		}

		// Token: 0x06004347 RID: 17223 RVA: 0x000068BA File Offset: 0x00004ABA
		public ITuple(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400384E RID: 14414
		private static readonly IntPtr NativeMethodInfoPtr_get_Length_Public_Abstract_Virtual_New_get_Int32_0;
	}
}
