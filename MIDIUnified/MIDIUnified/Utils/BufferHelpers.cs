using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace ForieroEngine.MIDIUnified.Utils
{
	// Token: 0x020000C4 RID: 196
	public static class BufferHelpers : Object
	{
		// Token: 0x06000F62 RID: 3938 RVA: 0x00045710 File Offset: 0x00043910
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953443, XrefRangeEnd = 953444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> Ensure(Il2CppStructArray<byte> buffer, int bytesRequired)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bytesRequired;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferHelpers.NativeMethodInfoPtr_Ensure_Public_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06000F63 RID: 3939 RVA: 0x00045784 File Offset: 0x00043984
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953444, XrefRangeEnd = 953445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<float> Ensure(Il2CppStructArray<float> buffer, int samplesRequired)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref samplesRequired;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BufferHelpers.NativeMethodInfoPtr_Ensure_Public_Static_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
		}

		// Token: 0x06000F64 RID: 3940 RVA: 0x000457F8 File Offset: 0x000439F8
		// Note: this type is marked as 'beforefieldinit'.
		static BufferHelpers()
		{
			Il2CppClassPointerStore<BufferHelpers>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Utils", "BufferHelpers");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BufferHelpers>.NativeClassPtr);
			BufferHelpers.NativeMethodInfoPtr_Ensure_Public_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferHelpers>.NativeClassPtr, 100664879);
			BufferHelpers.NativeMethodInfoPtr_Ensure_Public_Static_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BufferHelpers>.NativeClassPtr, 100664880);
		}

		// Token: 0x06000F65 RID: 3941 RVA: 0x000024BB File Offset: 0x000006BB
		public BufferHelpers(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000C23 RID: 3107
		private static readonly IntPtr NativeMethodInfoPtr_Ensure_Public_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x04000C24 RID: 3108
		private static readonly IntPtr NativeMethodInfoPtr_Ensure_Public_Static_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Int32_0;
	}
}
