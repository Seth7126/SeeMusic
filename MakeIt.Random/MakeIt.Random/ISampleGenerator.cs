using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace MakeIt.Random
{
	// Token: 0x020001D0 RID: 464
	public class ISampleGenerator<TNumber> : Il2CppObjectBase
	{
		// Token: 0x06000A71 RID: 2673 RVA: 0x00044B84 File Offset: 0x00042D84
		[CallerCount(0)]
		public unsafe virtual TNumber Next()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ISampleGenerator<TNumber>.NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_TNumber_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TNumber>(intPtr, false, true);
		}

		// Token: 0x06000A72 RID: 2674 RVA: 0x00044BDC File Offset: 0x00042DDC
		// Note: this type is marked as 'beforefieldinit'.
		static ISampleGenerator()
		{
			Il2CppClassPointerStore<ISampleGenerator<TNumber>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("MakeIt.Random.dll", "MakeIt.Random", "ISampleGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TNumber>.NativeClassPtr)) })).TypeHandle.value);
			ISampleGenerator<TNumber>.NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_TNumber_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ISampleGenerator<TNumber>>.NativeClassPtr, 100664879);
		}

		// Token: 0x06000A73 RID: 2675 RVA: 0x000021DE File Offset: 0x000003DE
		public ISampleGenerator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040007C4 RID: 1988
		private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_TNumber_0;
	}
}
