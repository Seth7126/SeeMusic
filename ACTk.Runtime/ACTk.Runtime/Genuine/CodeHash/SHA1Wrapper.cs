using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;
using Il2CppSystem.Security.Cryptography;

namespace CodeStage.AntiCheat.Genuine.CodeHash
{
	// Token: 0x02000033 RID: 51
	public class SHA1Wrapper : Object
	{
		// Token: 0x0600046A RID: 1130 RVA: 0x0001B630 File Offset: 0x00019830
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1098390, RefRangeEnd = 1098391, XrefRangeStart = 1098383, XrefRangeEnd = 1098390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SHA1Wrapper()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SHA1Wrapper>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SHA1Wrapper.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x0001B67C File Offset: 0x0001987C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098391, XrefRangeEnd = 1098393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> ComputeHash(Stream stream)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SHA1Wrapper.NativeMethodInfoPtr_ComputeHash_Public_Il2CppStructArray_1_Byte_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x0001B6EC File Offset: 0x000198EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1098395, RefRangeEnd = 1098396, XrefRangeStart = 1098393, XrefRangeEnd = 1098395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> ComputeHash(Il2CppStructArray<byte> bytes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SHA1Wrapper.NativeMethodInfoPtr_ComputeHash_Public_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x0001B75C File Offset: 0x0001995C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1098398, RefRangeEnd = 1098399, XrefRangeStart = 1098396, XrefRangeEnd = 1098398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SHA1Wrapper.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x0001B7A0 File Offset: 0x000199A0
		// Note: this type is marked as 'beforefieldinit'.
		static SHA1Wrapper()
		{
			Il2CppClassPointerStore<SHA1Wrapper>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Runtime.dll", "CodeStage.AntiCheat.Genuine.CodeHash", "SHA1Wrapper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SHA1Wrapper>.NativeClassPtr);
			SHA1Wrapper.NativeFieldInfoPtr_sha1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SHA1Wrapper>.NativeClassPtr, "sha1");
			SHA1Wrapper.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SHA1Wrapper>.NativeClassPtr, 100664172);
			SHA1Wrapper.NativeMethodInfoPtr_ComputeHash_Public_Il2CppStructArray_1_Byte_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SHA1Wrapper>.NativeClassPtr, 100664173);
			SHA1Wrapper.NativeMethodInfoPtr_ComputeHash_Public_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SHA1Wrapper>.NativeClassPtr, 100664174);
			SHA1Wrapper.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SHA1Wrapper>.NativeClassPtr, 100664175);
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x0000222C File Offset: 0x0000042C
		public SHA1Wrapper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000470 RID: 1136 RVA: 0x0001B834 File Offset: 0x00019A34
		// (set) Token: 0x06000471 RID: 1137 RVA: 0x0001B868 File Offset: 0x00019A68
		public unsafe SHA1Managed sha1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SHA1Wrapper.NativeFieldInfoPtr_sha1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SHA1Managed>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SHA1Wrapper.NativeFieldInfoPtr_sha1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040004B6 RID: 1206
		private static readonly IntPtr NativeFieldInfoPtr_sha1;

		// Token: 0x040004B7 RID: 1207
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040004B8 RID: 1208
		private static readonly IntPtr NativeMethodInfoPtr_ComputeHash_Public_Il2CppStructArray_1_Byte_Stream_0;

		// Token: 0x040004B9 RID: 1209
		private static readonly IntPtr NativeMethodInfoPtr_ComputeHash_Public_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0;

		// Token: 0x040004BA RID: 1210
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;
	}
}
