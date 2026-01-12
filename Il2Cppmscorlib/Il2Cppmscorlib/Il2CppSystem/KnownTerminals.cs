using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem
{
	// Token: 0x0200020C RID: 524
	public static class KnownTerminals : Object
	{
		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x060019F5 RID: 6645 RVA: 0x0009DBA4 File Offset: 0x0009BDA4
		public unsafe static Il2CppStructArray<byte> linux
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1283913, XrefRangeEnd = 1283919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KnownTerminals.NativeMethodInfoPtr_get_linux_Public_Static_get_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x060019F6 RID: 6646 RVA: 0x0009DBEC File Offset: 0x0009BDEC
		public unsafe static Il2CppStructArray<byte> xterm
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1283919, XrefRangeEnd = 1283925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KnownTerminals.NativeMethodInfoPtr_get_xterm_Public_Static_get_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x060019F7 RID: 6647 RVA: 0x0009DC34 File Offset: 0x0009BE34
		public unsafe static Il2CppStructArray<byte> ansi
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1283925, XrefRangeEnd = 1283931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KnownTerminals.NativeMethodInfoPtr_get_ansi_Public_Static_get_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x060019F8 RID: 6648 RVA: 0x0009DC7C File Offset: 0x0009BE7C
		// Note: this type is marked as 'beforefieldinit'.
		static KnownTerminals()
		{
			Il2CppClassPointerStore<KnownTerminals>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "KnownTerminals");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KnownTerminals>.NativeClassPtr);
			KnownTerminals.NativeMethodInfoPtr_get_linux_Public_Static_get_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KnownTerminals>.NativeClassPtr, 100667353);
			KnownTerminals.NativeMethodInfoPtr_get_xterm_Public_Static_get_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KnownTerminals>.NativeClassPtr, 100667354);
			KnownTerminals.NativeMethodInfoPtr_get_ansi_Public_Static_get_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KnownTerminals>.NativeClassPtr, 100667355);
		}

		// Token: 0x060019F9 RID: 6649 RVA: 0x0000215C File Offset: 0x0000035C
		public KnownTerminals(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400180C RID: 6156
		private static readonly IntPtr NativeMethodInfoPtr_get_linux_Public_Static_get_Il2CppStructArray_1_Byte_0;

		// Token: 0x0400180D RID: 6157
		private static readonly IntPtr NativeMethodInfoPtr_get_xterm_Public_Static_get_Il2CppStructArray_1_Byte_0;

		// Token: 0x0400180E RID: 6158
		private static readonly IntPtr NativeMethodInfoPtr_get_ansi_Public_Static_get_Il2CppStructArray_1_Byte_0;
	}
}
