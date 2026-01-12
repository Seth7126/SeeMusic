using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Net.Mail
{
	// Token: 0x0200026C RID: 620
	public static class DomainLiteralReader : Object
	{
		// Token: 0x060025AF RID: 9647 RVA: 0x000BB9F8 File Offset: 0x000B9BF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 605312, RefRangeEnd = 605313, XrefRangeStart = 605296, XrefRangeEnd = 605312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DomainLiteralReader.NativeMethodInfoPtr_ReadReverse_Internal_Static_Int32_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060025B0 RID: 9648 RVA: 0x000BBA63 File Offset: 0x000B9C63
		// Note: this type is marked as 'beforefieldinit'.
		static DomainLiteralReader()
		{
			Il2CppClassPointerStore<DomainLiteralReader>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Mail", "DomainLiteralReader");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DomainLiteralReader>.NativeClassPtr);
			DomainLiteralReader.NativeMethodInfoPtr_ReadReverse_Internal_Static_Int32_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DomainLiteralReader>.NativeClassPtr, 100667752);
		}

		// Token: 0x060025B1 RID: 9649 RVA: 0x0000257C File Offset: 0x0000077C
		public DomainLiteralReader(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001E1E RID: 7710
		private static readonly IntPtr NativeMethodInfoPtr_ReadReverse_Internal_Static_Int32_String_Int32_0;
	}
}
