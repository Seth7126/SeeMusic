using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Specialized;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x0200011E RID: 286
	public static class EnvironmentBlock : Object
	{
		// Token: 0x060010AA RID: 4266 RVA: 0x000566C8 File Offset: 0x000548C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 582990, XrefRangeEnd = 583018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> ToByteArray(StringDictionary sd, bool unicode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref unicode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnvironmentBlock.NativeMethodInfoPtr_ToByteArray_Public_Static_Il2CppStructArray_1_Byte_StringDictionary_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x060010AB RID: 4267 RVA: 0x00056739 File Offset: 0x00054939
		// Note: this type is marked as 'beforefieldinit'.
		static EnvironmentBlock()
		{
			Il2CppClassPointerStore<EnvironmentBlock>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "EnvironmentBlock");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnvironmentBlock>.NativeClassPtr);
			EnvironmentBlock.NativeMethodInfoPtr_ToByteArray_Public_Static_Il2CppStructArray_1_Byte_StringDictionary_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnvironmentBlock>.NativeClassPtr, 100665406);
		}

		// Token: 0x060010AC RID: 4268 RVA: 0x0000257C File Offset: 0x0000077C
		public EnvironmentBlock(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000D18 RID: 3352
		private static readonly IntPtr NativeMethodInfoPtr_ToByteArray_Public_Static_Il2CppStructArray_1_Byte_StringDictionary_Boolean_0;
	}
}
