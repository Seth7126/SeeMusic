using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.IO
{
	// Token: 0x020007AD RID: 1965
	public static class MonoLinqHelper : Object
	{
		// Token: 0x0600629F RID: 25247 RVA: 0x00219528 File Offset: 0x00217728
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 894616, RefRangeEnd = 894627, XrefRangeStart = 894616, XrefRangeEnd = 894627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppArrayBase<T> ToArray<T>(this IEnumerable<T> source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoLinqHelper.MethodInfoStoreGeneric_ToArray_Public_Static_Il2CppArrayBase_1_T_IEnumerable_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
			}
		}

		// Token: 0x060062A0 RID: 25248 RVA: 0x0021957B File Offset: 0x0021777B
		// Note: this type is marked as 'beforefieldinit'.
		static MonoLinqHelper()
		{
			Il2CppClassPointerStore<MonoLinqHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.IO", "MonoLinqHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoLinqHelper>.NativeClassPtr);
			MonoLinqHelper.NativeMethodInfoPtr_ToArray_Public_Static_Il2CppArrayBase_1_T_IEnumerable_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoLinqHelper>.NativeClassPtr, 100676548);
		}

		// Token: 0x060062A1 RID: 25249 RVA: 0x0000215C File Offset: 0x0000035C
		public MonoLinqHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040051F9 RID: 20985
		private static readonly IntPtr NativeMethodInfoPtr_ToArray_Public_Static_Il2CppArrayBase_1_T_IEnumerable_1_T_0;

		// Token: 0x020007AE RID: 1966
		private sealed class MethodInfoStoreGeneric_ToArray_Public_Static_Il2CppArrayBase_1_T_IEnumerable_1_T_0<T>
		{
			// Token: 0x040051FA RID: 20986
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(MonoLinqHelper.NativeMethodInfoPtr_ToArray_Public_Static_Il2CppArrayBase_1_T_IEnumerable_1_T_0, Il2CppClassPointerStore<MonoLinqHelper>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
