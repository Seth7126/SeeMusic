using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;

namespace ForieroEngine.Extensions.Zip
{
	// Token: 0x020000E5 RID: 229
	public static class ZipExtensions : Object
	{
		// Token: 0x0600070F RID: 1807 RVA: 0x000241B8 File Offset: 0x000223B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118840, XrefRangeEnd = 1118845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> GetAllBytes(this MemoryStream stream)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZipExtensions.NativeMethodInfoPtr_GetAllBytes_Public_Static_Il2CppStructArray_1_Byte_MemoryStream_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x00024218 File Offset: 0x00022418
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1118845, XrefRangeEnd = 1118850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> RemoveZeros(this Il2CppStructArray<byte> bytes)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZipExtensions.NativeMethodInfoPtr_RemoveZeros_Public_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x00024278 File Offset: 0x00022478
		// Note: this type is marked as 'beforefieldinit'.
		static ZipExtensions()
		{
			Il2CppClassPointerStore<ZipExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "ForieroEngine.Extensions.Zip", "ZipExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ZipExtensions>.NativeClassPtr);
			ZipExtensions.NativeMethodInfoPtr_GetAllBytes_Public_Static_Il2CppStructArray_1_Byte_MemoryStream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZipExtensions>.NativeClassPtr, 100664104);
			ZipExtensions.NativeMethodInfoPtr_RemoveZeros_Public_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZipExtensions>.NativeClassPtr, 100664105);
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x00004557 File Offset: 0x00002757
		public ZipExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400050B RID: 1291
		private static readonly IntPtr NativeMethodInfoPtr_GetAllBytes_Public_Static_Il2CppStructArray_1_Byte_MemoryStream_0;

		// Token: 0x0400050C RID: 1292
		private static readonly IntPtr NativeMethodInfoPtr_RemoveZeros_Public_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0;
	}
}
