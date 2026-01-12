using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace MakeIt.Random
{
	// Token: 0x02000010 RID: 16
	public class IBooleanGenerator : Il2CppObjectBase
	{
		// Token: 0x060000C3 RID: 195 RVA: 0x000064FC File Offset: 0x000046FC
		[CallerCount(0)]
		public unsafe virtual bool Next()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IBooleanGenerator.NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00006557 File Offset: 0x00004757
		// Note: this type is marked as 'beforefieldinit'.
		static IBooleanGenerator()
		{
			Il2CppClassPointerStore<IBooleanGenerator>.NativeClassPtr = IL2CPP.GetIl2CppClass("MakeIt.Random.dll", "MakeIt.Random", "IBooleanGenerator");
			IBooleanGenerator.NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IBooleanGenerator>.NativeClassPtr, 100663432);
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x000021DE File Offset: 0x000003DE
		public IBooleanGenerator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000095 RID: 149
		private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_Boolean_0;
	}
}
