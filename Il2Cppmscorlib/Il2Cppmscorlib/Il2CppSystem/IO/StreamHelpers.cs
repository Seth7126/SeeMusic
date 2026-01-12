using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.IO
{
	// Token: 0x02000768 RID: 1896
	public static class StreamHelpers : Object
	{
		// Token: 0x06005CBB RID: 23739 RVA: 0x001F9A50 File Offset: 0x001F7C50
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1367229, RefRangeEnd = 1367237, XrefRangeStart = 1367229, XrefRangeEnd = 1367229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateCopyToArgs(Stream source, Stream destination, int bufferSize)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destination);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StreamHelpers.NativeMethodInfoPtr_ValidateCopyToArgs_Public_Static_Void_Stream_Stream_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005CBC RID: 23740 RVA: 0x001F9AC5 File Offset: 0x001F7CC5
		// Note: this type is marked as 'beforefieldinit'.
		static StreamHelpers()
		{
			Il2CppClassPointerStore<StreamHelpers>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.IO", "StreamHelpers");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StreamHelpers>.NativeClassPtr);
			StreamHelpers.NativeMethodInfoPtr_ValidateCopyToArgs_Public_Static_Void_Stream_Stream_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StreamHelpers>.NativeClassPtr, 100675777);
		}

		// Token: 0x06005CBD RID: 23741 RVA: 0x0000215C File Offset: 0x0000035C
		public StreamHelpers(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04004D8E RID: 19854
		private static readonly IntPtr NativeMethodInfoPtr_ValidateCopyToArgs_Public_Static_Void_Stream_Stream_Int32_0;
	}
}
