using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Net.Http.Headers
{
	// Token: 0x02000029 RID: 41
	public static class HashCodeCalculator : Object
	{
		// Token: 0x0600026E RID: 622 RVA: 0x0000D738 File Offset: 0x0000B938
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1129620, RefRangeEnd = 1129628, XrefRangeStart = 1129604, XrefRangeEnd = 1129620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Calculate<T>(ICollection<T> list)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HashCodeCalculator.MethodInfoStoreGeneric_Calculate_Public_Static_Int32_ICollection_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0000D790 File Offset: 0x0000B990
		// Note: this type is marked as 'beforefieldinit'.
		static HashCodeCalculator()
		{
			Il2CppClassPointerStore<HashCodeCalculator>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Net.Http.dll", "System.Net.Http.Headers", "HashCodeCalculator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HashCodeCalculator>.NativeClassPtr);
			HashCodeCalculator.NativeMethodInfoPtr_Calculate_Public_Static_Int32_ICollection_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HashCodeCalculator>.NativeClassPtr, 100663544);
		}

		// Token: 0x06000270 RID: 624 RVA: 0x00002823 File Offset: 0x00000A23
		public HashCodeCalculator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000194 RID: 404
		private static readonly IntPtr NativeMethodInfoPtr_Calculate_Public_Static_Int32_ICollection_1_T_0;

		// Token: 0x0200002A RID: 42
		private sealed class MethodInfoStoreGeneric_Calculate_Public_Static_Int32_ICollection_1_T_0<T>
		{
			// Token: 0x04000195 RID: 405
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(HashCodeCalculator.NativeMethodInfoPtr_Calculate_Public_Static_Int32_ICollection_1_T_0, Il2CppClassPointerStore<HashCodeCalculator>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
