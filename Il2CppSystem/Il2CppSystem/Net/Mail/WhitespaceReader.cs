using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Net.Mail
{
	// Token: 0x02000271 RID: 625
	public static class WhitespaceReader : Object
	{
		// Token: 0x060025C7 RID: 9671 RVA: 0x000BC244 File Offset: 0x000BA444
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 605608, RefRangeEnd = 605615, XrefRangeStart = 605584, XrefRangeEnd = 605608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ReadFwsReverse(string data, int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WhitespaceReader.NativeMethodInfoPtr_ReadFwsReverse_Internal_Static_Int32_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060025C8 RID: 9672 RVA: 0x000BC2B0 File Offset: 0x000BA4B0
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 605637, RefRangeEnd = 605645, XrefRangeStart = 605615, XrefRangeEnd = 605637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ReadCfwsReverse(string data, int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WhitespaceReader.NativeMethodInfoPtr_ReadCfwsReverse_Internal_Static_Int32_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060025C9 RID: 9673 RVA: 0x000BC31C File Offset: 0x000BA51C
		// Note: this type is marked as 'beforefieldinit'.
		static WhitespaceReader()
		{
			Il2CppClassPointerStore<WhitespaceReader>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Mail", "WhitespaceReader");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WhitespaceReader>.NativeClassPtr);
			WhitespaceReader.NativeMethodInfoPtr_ReadFwsReverse_Internal_Static_Int32_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WhitespaceReader>.NativeClassPtr, 100667766);
			WhitespaceReader.NativeMethodInfoPtr_ReadCfwsReverse_Internal_Static_Int32_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WhitespaceReader>.NativeClassPtr, 100667767);
		}

		// Token: 0x060025CA RID: 9674 RVA: 0x0000257C File Offset: 0x0000077C
		public WhitespaceReader(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001E2C RID: 7724
		private static readonly IntPtr NativeMethodInfoPtr_ReadFwsReverse_Internal_Static_Int32_String_Int32_0;

		// Token: 0x04001E2D RID: 7725
		private static readonly IntPtr NativeMethodInfoPtr_ReadCfwsReverse_Internal_Static_Int32_String_Int32_0;
	}
}
