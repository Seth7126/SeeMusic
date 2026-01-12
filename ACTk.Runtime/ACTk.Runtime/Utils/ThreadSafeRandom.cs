using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace CodeStage.AntiCheat.Utils
{
	// Token: 0x02000005 RID: 5
	public class ThreadSafeRandom : Object
	{
		// Token: 0x0600001E RID: 30 RVA: 0x00002984 File Offset: 0x00000B84
		[CallerCount(65)]
		[CachedScanResults(RefRangeStart = 1092158, RefRangeEnd = 1092223, XrefRangeStart = 1092131, XrefRangeEnd = 1092158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Next(int minInclusive, int maxExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref minInclusive;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadSafeRandom.NativeMethodInfoPtr_Next_Public_Static_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000029EC File Offset: 0x00000BEC
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 1092252, RefRangeEnd = 1092269, XrefRangeStart = 1092223, XrefRangeEnd = 1092252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long NextLong(long minInclusive, long maxExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref minInclusive;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadSafeRandom.NativeMethodInfoPtr_NextLong_Public_Static_Int64_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002A54 File Offset: 0x00000C54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092269, XrefRangeEnd = 1092296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void NextBytes(Il2CppStructArray<byte> buffer)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadSafeRandom.NativeMethodInfoPtr_NextBytes_Public_Static_Void_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002AA0 File Offset: 0x00000CA0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1092326, RefRangeEnd = 1092329, XrefRangeStart = 1092296, XrefRangeEnd = 1092326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void NextChars(Il2CppStructArray<char> buffer)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadSafeRandom.NativeMethodInfoPtr_NextChars_Public_Static_Void_Il2CppStructArray_1_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002AEC File Offset: 0x00000CEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092329, XrefRangeEnd = 1092333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Next()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadSafeRandom.NativeMethodInfoPtr_Next_Public_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002B30 File Offset: 0x00000D30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092333, XrefRangeEnd = 1092337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Next(int maxExclusive)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref maxExclusive;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadSafeRandom.NativeMethodInfoPtr_Next_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002B84 File Offset: 0x00000D84
		[CallerCount(0)]
		public unsafe static long NextLong(Random random, long minInclusive, long maxExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minInclusive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadSafeRandom.NativeMethodInfoPtr_NextLong_Private_Static_Int64_Random_Int64_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002C04 File Offset: 0x00000E04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092337, XrefRangeEnd = 1092338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void NextChars(Random random, Il2CppStructArray<char> buffer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadSafeRandom.NativeMethodInfoPtr_NextChars_Private_Static_Void_Random_Il2CppStructArray_1_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002C68 File Offset: 0x00000E68
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ThreadSafeRandom()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ThreadSafeRandom>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadSafeRandom.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002CB4 File Offset: 0x00000EB4
		// Note: this type is marked as 'beforefieldinit'.
		static ThreadSafeRandom()
		{
			Il2CppClassPointerStore<ThreadSafeRandom>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Runtime.dll", "CodeStage.AntiCheat.Utils", "ThreadSafeRandom");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ThreadSafeRandom>.NativeClassPtr);
			ThreadSafeRandom.NativeFieldInfoPtr_Global = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadSafeRandom>.NativeClassPtr, "Global");
			ThreadSafeRandom.NativeFieldInfoPtr_local = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadSafeRandom>.NativeClassPtr, "local");
			ThreadSafeRandom.NativeMethodInfoPtr_Next_Public_Static_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadSafeRandom>.NativeClassPtr, 100663319);
			ThreadSafeRandom.NativeMethodInfoPtr_NextLong_Public_Static_Int64_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadSafeRandom>.NativeClassPtr, 100663320);
			ThreadSafeRandom.NativeMethodInfoPtr_NextBytes_Public_Static_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadSafeRandom>.NativeClassPtr, 100663321);
			ThreadSafeRandom.NativeMethodInfoPtr_NextChars_Public_Static_Void_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadSafeRandom>.NativeClassPtr, 100663322);
			ThreadSafeRandom.NativeMethodInfoPtr_Next_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadSafeRandom>.NativeClassPtr, 100663323);
			ThreadSafeRandom.NativeMethodInfoPtr_Next_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadSafeRandom>.NativeClassPtr, 100663324);
			ThreadSafeRandom.NativeMethodInfoPtr_NextLong_Private_Static_Int64_Random_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadSafeRandom>.NativeClassPtr, 100663325);
			ThreadSafeRandom.NativeMethodInfoPtr_NextChars_Private_Static_Void_Random_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadSafeRandom>.NativeClassPtr, 100663326);
			ThreadSafeRandom.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadSafeRandom>.NativeClassPtr, 100663327);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x0000222C File Offset: 0x0000042C
		public ThreadSafeRandom(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000029 RID: 41 RVA: 0x00002DC0 File Offset: 0x00000FC0
		// (set) Token: 0x0600002A RID: 42 RVA: 0x00002DEB File Offset: 0x00000FEB
		public unsafe static Random Global
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ThreadSafeRandom.NativeFieldInfoPtr_Global, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Random>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ThreadSafeRandom.NativeFieldInfoPtr_Global, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00002E00 File Offset: 0x00001000
		// (set) Token: 0x0600002C RID: 44 RVA: 0x00002E2B File Offset: 0x0000102B
		public unsafe static Random local
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ThreadSafeRandom.NativeFieldInfoPtr_local, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Random>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ThreadSafeRandom.NativeFieldInfoPtr_local, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeFieldInfoPtr_Global;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeFieldInfoPtr_local;

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Static_Int32_Int32_Int32_0;

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeMethodInfoPtr_NextLong_Public_Static_Int64_Int64_Int64_0;

		// Token: 0x0400001B RID: 27
		private static readonly IntPtr NativeMethodInfoPtr_NextBytes_Public_Static_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x0400001C RID: 28
		private static readonly IntPtr NativeMethodInfoPtr_NextChars_Public_Static_Void_Il2CppStructArray_1_Char_0;

		// Token: 0x0400001D RID: 29
		private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Static_Int32_0;

		// Token: 0x0400001E RID: 30
		private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Static_Int32_Int32_0;

		// Token: 0x0400001F RID: 31
		private static readonly IntPtr NativeMethodInfoPtr_NextLong_Private_Static_Int64_Random_Int64_Int64_0;

		// Token: 0x04000020 RID: 32
		private static readonly IntPtr NativeMethodInfoPtr_NextChars_Private_Static_Void_Random_Il2CppStructArray_1_Char_0;

		// Token: 0x04000021 RID: 33
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
