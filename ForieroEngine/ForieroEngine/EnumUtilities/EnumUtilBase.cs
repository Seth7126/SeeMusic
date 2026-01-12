using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace ForieroEngine.EnumUtilities
{
	// Token: 0x0200005C RID: 92
	public class EnumUtilBase<E> : EnumUtilUnsafe<E> where E : class
	{
		// Token: 0x060003D0 RID: 976 RVA: 0x00011430 File Offset: 0x0000F630
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 615500, RefRangeEnd = 615507, XrefRangeStart = 615500, XrefRangeEnd = 615507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EnumUtilBase()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnumUtilBase<E>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtilBase<E>.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x0001147C File Offset: 0x0000F67C
		// Note: this type is marked as 'beforefieldinit'.
		static EnumUtilBase()
		{
			Il2CppClassPointerStore<EnumUtilBase<E>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("ForieroEngine.dll", "ForieroEngine.EnumUtilities", "EnumUtilBase`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<E>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnumUtilBase<E>>.NativeClassPtr);
			EnumUtilBase<E>.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtilBase<E>>.NativeClassPtr, 100663641);
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x000114FB File Offset: 0x0000F6FB
		public EnumUtilBase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000275 RID: 629
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
