using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace MakeIt.Random
{
	// Token: 0x0200014C RID: 332
	public class IRangeGenerator<TNumber> : Il2CppObjectBase
	{
		// Token: 0x060006F8 RID: 1784 RVA: 0x00032BC4 File Offset: 0x00030DC4
		[CallerCount(0)]
		public unsafe virtual TNumber Next()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRangeGenerator<TNumber>.NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_TNumber_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TNumber>(intPtr, false, true);
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x00032C1C File Offset: 0x00030E1C
		// Note: this type is marked as 'beforefieldinit'.
		static IRangeGenerator()
		{
			Il2CppClassPointerStore<IRangeGenerator<TNumber>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("MakeIt.Random.dll", "MakeIt.Random", "IRangeGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TNumber>.NativeClassPtr)) })).TypeHandle.value);
			IRangeGenerator<TNumber>.NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_TNumber_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRangeGenerator<TNumber>>.NativeClassPtr, 100664418);
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x000021DE File Offset: 0x000003DE
		public IRangeGenerator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040005A5 RID: 1445
		private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_TNumber_0;
	}
}
