using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Net.Mail
{
	// Token: 0x0200026D RID: 621
	public static class DotAtomReader : Object
	{
		// Token: 0x060025B2 RID: 9650 RVA: 0x000BBA9C File Offset: 0x000B9C9C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 605329, RefRangeEnd = 605331, XrefRangeStart = 605313, XrefRangeEnd = 605329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ReadReverse(string data, int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DotAtomReader.NativeMethodInfoPtr_ReadReverse_Internal_Static_Int32_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060025B3 RID: 9651 RVA: 0x000BBB07 File Offset: 0x000B9D07
		// Note: this type is marked as 'beforefieldinit'.
		static DotAtomReader()
		{
			Il2CppClassPointerStore<DotAtomReader>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Mail", "DotAtomReader");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DotAtomReader>.NativeClassPtr);
			DotAtomReader.NativeMethodInfoPtr_ReadReverse_Internal_Static_Int32_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DotAtomReader>.NativeClassPtr, 100667753);
		}

		// Token: 0x060025B4 RID: 9652 RVA: 0x0000257C File Offset: 0x0000077C
		public DotAtomReader(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001E1F RID: 7711
		private static readonly IntPtr NativeMethodInfoPtr_ReadReverse_Internal_Static_Int32_String_Int32_0;
	}
}
