using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.IO;

namespace Better.StreamingAssets.ZipArchive
{
	// Token: 0x020000AF RID: 175
	public static class ZipHelper : Object
	{
		// Token: 0x06000BCF RID: 3023 RVA: 0x00036BDC File Offset: 0x00034DDC
		[CallerCount(0)]
		public unsafe static void ReadBytes(Stream stream, Il2CppStructArray<byte> buffer, int bytesToRead)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bytesToRead;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZipHelper.NativeMethodInfoPtr_ReadBytes_Internal_Static_Void_Stream_Il2CppStructArray_1_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BD0 RID: 3024 RVA: 0x00036C54 File Offset: 0x00034E54
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1041015, RefRangeEnd = 1041017, XrefRangeStart = 1041009, XrefRangeEnd = 1041015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SeekBackwardsToSignature(Stream stream, uint signatureToFind)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref signatureToFind;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZipHelper.NativeMethodInfoPtr_SeekBackwardsToSignature_Internal_Static_Boolean_Stream_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000BD1 RID: 3025 RVA: 0x00036CC0 File Offset: 0x00034EC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1041017, XrefRangeEnd = 1041021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AdvanceToPosition(this Stream stream, long position)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZipHelper.NativeMethodInfoPtr_AdvanceToPosition_Internal_Static_Void_Stream_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BD2 RID: 3026 RVA: 0x00036D20 File Offset: 0x00034F20
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1041021, RefRangeEnd = 1041022, XrefRangeStart = 1041021, XrefRangeEnd = 1041021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SeekBackwardsAndRead(Stream stream, Il2CppStructArray<byte> buffer, out int bufferPointer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &bufferPointer;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZipHelper.NativeMethodInfoPtr_SeekBackwardsAndRead_Private_Static_Boolean_Stream_Il2CppStructArray_1_Byte_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000BD3 RID: 3027 RVA: 0x00036DA4 File Offset: 0x00034FA4
		// Note: this type is marked as 'beforefieldinit'.
		static ZipHelper()
		{
			Il2CppClassPointerStore<ZipHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Better.StreamingAssets.ZipArchive", "ZipHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ZipHelper>.NativeClassPtr);
			ZipHelper.NativeFieldInfoPtr_Mask32Bit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipHelper>.NativeClassPtr, "Mask32Bit");
			ZipHelper.NativeFieldInfoPtr_Mask16Bit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipHelper>.NativeClassPtr, "Mask16Bit");
			ZipHelper.NativeFieldInfoPtr_BackwardsSeekingBufferSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZipHelper>.NativeClassPtr, "BackwardsSeekingBufferSize");
			ZipHelper.NativeMethodInfoPtr_ReadBytes_Internal_Static_Void_Stream_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZipHelper>.NativeClassPtr, 100664494);
			ZipHelper.NativeMethodInfoPtr_SeekBackwardsToSignature_Internal_Static_Boolean_Stream_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZipHelper>.NativeClassPtr, 100664495);
			ZipHelper.NativeMethodInfoPtr_AdvanceToPosition_Internal_Static_Void_Stream_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZipHelper>.NativeClassPtr, 100664496);
			ZipHelper.NativeMethodInfoPtr_SeekBackwardsAndRead_Private_Static_Boolean_Stream_Il2CppStructArray_1_Byte_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZipHelper>.NativeClassPtr, 100664497);
		}

		// Token: 0x06000BD4 RID: 3028 RVA: 0x000027A0 File Offset: 0x000009A0
		public ZipHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06000BD5 RID: 3029 RVA: 0x00036E60 File Offset: 0x00035060
		// (set) Token: 0x06000BD6 RID: 3030 RVA: 0x00036E7E File Offset: 0x0003507E
		public unsafe static uint Mask32Bit
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(ZipHelper.NativeFieldInfoPtr_Mask32Bit, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ZipHelper.NativeFieldInfoPtr_Mask32Bit, (void*)(&value));
			}
		}

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06000BD7 RID: 3031 RVA: 0x00036E90 File Offset: 0x00035090
		// (set) Token: 0x06000BD8 RID: 3032 RVA: 0x00036EAE File Offset: 0x000350AE
		public unsafe static ushort Mask16Bit
		{
			get
			{
				ushort num;
				IL2CPP.il2cpp_field_static_get_value(ZipHelper.NativeFieldInfoPtr_Mask16Bit, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ZipHelper.NativeFieldInfoPtr_Mask16Bit, (void*)(&value));
			}
		}

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06000BD9 RID: 3033 RVA: 0x00036EC0 File Offset: 0x000350C0
		// (set) Token: 0x06000BDA RID: 3034 RVA: 0x00036EDE File Offset: 0x000350DE
		public unsafe static int BackwardsSeekingBufferSize
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ZipHelper.NativeFieldInfoPtr_BackwardsSeekingBufferSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ZipHelper.NativeFieldInfoPtr_BackwardsSeekingBufferSize, (void*)(&value));
			}
		}

		// Token: 0x04000846 RID: 2118
		private static readonly IntPtr NativeFieldInfoPtr_Mask32Bit;

		// Token: 0x04000847 RID: 2119
		private static readonly IntPtr NativeFieldInfoPtr_Mask16Bit;

		// Token: 0x04000848 RID: 2120
		private static readonly IntPtr NativeFieldInfoPtr_BackwardsSeekingBufferSize;

		// Token: 0x04000849 RID: 2121
		private static readonly IntPtr NativeMethodInfoPtr_ReadBytes_Internal_Static_Void_Stream_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x0400084A RID: 2122
		private static readonly IntPtr NativeMethodInfoPtr_SeekBackwardsToSignature_Internal_Static_Boolean_Stream_UInt32_0;

		// Token: 0x0400084B RID: 2123
		private static readonly IntPtr NativeMethodInfoPtr_AdvanceToPosition_Internal_Static_Void_Stream_Int64_0;

		// Token: 0x0400084C RID: 2124
		private static readonly IntPtr NativeMethodInfoPtr_SeekBackwardsAndRead_Private_Static_Boolean_Stream_Il2CppStructArray_1_Byte_byref_Int32_0;
	}
}
