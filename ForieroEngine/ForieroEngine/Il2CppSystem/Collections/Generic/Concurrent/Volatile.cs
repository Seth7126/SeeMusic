using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Collections.Generic.Concurrent
{
	// Token: 0x02000044 RID: 68
	public static class Volatile : Object
	{
		// Token: 0x0600030C RID: 780 RVA: 0x0000E699 File Offset: 0x0000C899
		// Note: this type is marked as 'beforefieldinit'.
		static Volatile()
		{
			Il2CppClassPointerStore<Volatile>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "System.Collections.Generic.Concurrent", "Volatile");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Volatile>.NativeClassPtr);
			Volatile.NativeFieldInfoPtr_CacheLineSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Volatile>.NativeClassPtr, "CacheLineSize");
		}

		// Token: 0x0600030D RID: 781 RVA: 0x00004557 File Offset: 0x00002757
		public Volatile(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x0600030E RID: 782 RVA: 0x0000E6D4 File Offset: 0x0000C8D4
		// (set) Token: 0x0600030F RID: 783 RVA: 0x0000E6F2 File Offset: 0x0000C8F2
		public unsafe static int CacheLineSize
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Volatile.NativeFieldInfoPtr_CacheLineSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Volatile.NativeFieldInfoPtr_CacheLineSize, (void*)(&value));
			}
		}

		// Token: 0x04000201 RID: 513
		private static readonly IntPtr NativeFieldInfoPtr_CacheLineSize;

		// Token: 0x02000045 RID: 69
		[StructLayout(2)]
		public struct PaddedLong
		{
			// Token: 0x06000310 RID: 784 RVA: 0x0000E704 File Offset: 0x0000C904
			[CallerCount(0)]
			public unsafe PaddedLong(long value)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Volatile.PaddedLong.NativeMethodInfoPtr__ctor_Public_Void_Int64_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000311 RID: 785 RVA: 0x0000E74C File Offset: 0x0000C94C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe long ReadUnfenced()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Volatile.PaddedLong.NativeMethodInfoPtr_ReadUnfenced_Public_Int64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000312 RID: 786 RVA: 0x0000E790 File Offset: 0x0000C990
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115901, XrefRangeEnd = 1115902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe long ReadAcquireFence()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Volatile.PaddedLong.NativeMethodInfoPtr_ReadAcquireFence_Public_Int64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000313 RID: 787 RVA: 0x0000E7D4 File Offset: 0x0000C9D4
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 1115903, RefRangeEnd = 1115913, XrefRangeStart = 1115902, XrefRangeEnd = 1115903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe long ReadFullFence()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Volatile.PaddedLong.NativeMethodInfoPtr_ReadFullFence_Public_Int64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000314 RID: 788 RVA: 0x0000E818 File Offset: 0x0000CA18
			[CallerCount(0)]
			public unsafe long ReadCompilerOnlyFence()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Volatile.PaddedLong.NativeMethodInfoPtr_ReadCompilerOnlyFence_Public_Int64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000315 RID: 789 RVA: 0x0000E85C File Offset: 0x0000CA5C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1115914, RefRangeEnd = 1115915, XrefRangeStart = 1115913, XrefRangeEnd = 1115914, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void WriteReleaseFence(long newValue)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref newValue;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Volatile.PaddedLong.NativeMethodInfoPtr_WriteReleaseFence_Public_Void_Int64_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000316 RID: 790 RVA: 0x0000E8A4 File Offset: 0x0000CAA4
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1115914, RefRangeEnd = 1115915, XrefRangeStart = 1115914, XrefRangeEnd = 1115915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void WriteFullFence(long newValue)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref newValue;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Volatile.PaddedLong.NativeMethodInfoPtr_WriteFullFence_Public_Void_Int64_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000317 RID: 791 RVA: 0x0000E8EC File Offset: 0x0000CAEC
			[CallerCount(0)]
			public unsafe void WriteCompilerOnlyFence(long newValue)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref newValue;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Volatile.PaddedLong.NativeMethodInfoPtr_WriteCompilerOnlyFence_Public_Void_Int64_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000318 RID: 792 RVA: 0x0000E934 File Offset: 0x0000CB34
			[CallerCount(0)]
			public unsafe void WriteUnfenced(long newValue)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref newValue;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Volatile.PaddedLong.NativeMethodInfoPtr_WriteUnfenced_Public_Void_Int64_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000319 RID: 793 RVA: 0x0000E97C File Offset: 0x0000CB7C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115915, XrefRangeEnd = 1115916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool AtomicCompareExchange(long newValue, long comparand)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref newValue;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref comparand;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Volatile.PaddedLong.NativeMethodInfoPtr_AtomicCompareExchange_Public_Boolean_Int64_Int64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600031A RID: 794 RVA: 0x0000E9E4 File Offset: 0x0000CBE4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115916, XrefRangeEnd = 1115917, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe long AtomicExchange(long newValue)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref newValue;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Volatile.PaddedLong.NativeMethodInfoPtr_AtomicExchange_Public_Int64_Int64_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600031B RID: 795 RVA: 0x0000EA38 File Offset: 0x0000CC38
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115917, XrefRangeEnd = 1115918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe long AtomicAddAndGet(long delta)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref delta;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Volatile.PaddedLong.NativeMethodInfoPtr_AtomicAddAndGet_Public_Int64_Int64_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600031C RID: 796 RVA: 0x0000EA8C File Offset: 0x0000CC8C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115918, XrefRangeEnd = 1115919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe long AtomicIncrementAndGet()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Volatile.PaddedLong.NativeMethodInfoPtr_AtomicIncrementAndGet_Public_Int64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600031D RID: 797 RVA: 0x0000EAD0 File Offset: 0x0000CCD0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115919, XrefRangeEnd = 1115920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe long AtomicDecrementAndGet()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Volatile.PaddedLong.NativeMethodInfoPtr_AtomicDecrementAndGet_Public_Int64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600031E RID: 798 RVA: 0x0000EB14 File Offset: 0x0000CD14
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115920, XrefRangeEnd = 1115922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override string ToString()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Volatile.PaddedLong.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0600031F RID: 799 RVA: 0x0000EB50 File Offset: 0x0000CD50
			// Note: this type is marked as 'beforefieldinit'.
			static PaddedLong()
			{
				Il2CppClassPointerStore<Volatile.PaddedLong>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Volatile>.NativeClassPtr, "PaddedLong");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Volatile.PaddedLong>.NativeClassPtr);
				Volatile.PaddedLong.NativeFieldInfoPtr__value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Volatile.PaddedLong>.NativeClassPtr, "_value");
				Volatile.PaddedLong.NativeMethodInfoPtr__ctor_Public_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Volatile.PaddedLong>.NativeClassPtr, 100663582);
				Volatile.PaddedLong.NativeMethodInfoPtr_ReadUnfenced_Public_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Volatile.PaddedLong>.NativeClassPtr, 100663583);
				Volatile.PaddedLong.NativeMethodInfoPtr_ReadAcquireFence_Public_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Volatile.PaddedLong>.NativeClassPtr, 100663584);
				Volatile.PaddedLong.NativeMethodInfoPtr_ReadFullFence_Public_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Volatile.PaddedLong>.NativeClassPtr, 100663585);
				Volatile.PaddedLong.NativeMethodInfoPtr_ReadCompilerOnlyFence_Public_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Volatile.PaddedLong>.NativeClassPtr, 100663586);
				Volatile.PaddedLong.NativeMethodInfoPtr_WriteReleaseFence_Public_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Volatile.PaddedLong>.NativeClassPtr, 100663587);
				Volatile.PaddedLong.NativeMethodInfoPtr_WriteFullFence_Public_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Volatile.PaddedLong>.NativeClassPtr, 100663588);
				Volatile.PaddedLong.NativeMethodInfoPtr_WriteCompilerOnlyFence_Public_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Volatile.PaddedLong>.NativeClassPtr, 100663589);
				Volatile.PaddedLong.NativeMethodInfoPtr_WriteUnfenced_Public_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Volatile.PaddedLong>.NativeClassPtr, 100663590);
				Volatile.PaddedLong.NativeMethodInfoPtr_AtomicCompareExchange_Public_Boolean_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Volatile.PaddedLong>.NativeClassPtr, 100663591);
				Volatile.PaddedLong.NativeMethodInfoPtr_AtomicExchange_Public_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Volatile.PaddedLong>.NativeClassPtr, 100663592);
				Volatile.PaddedLong.NativeMethodInfoPtr_AtomicAddAndGet_Public_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Volatile.PaddedLong>.NativeClassPtr, 100663593);
				Volatile.PaddedLong.NativeMethodInfoPtr_AtomicIncrementAndGet_Public_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Volatile.PaddedLong>.NativeClassPtr, 100663594);
				Volatile.PaddedLong.NativeMethodInfoPtr_AtomicDecrementAndGet_Public_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Volatile.PaddedLong>.NativeClassPtr, 100663595);
				Volatile.PaddedLong.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Volatile.PaddedLong>.NativeClassPtr, 100663596);
			}

			// Token: 0x06000320 RID: 800 RVA: 0x0000ECBB File Offset: 0x0000CEBB
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Volatile.PaddedLong>.NativeClassPtr, ref this));
			}

			// Token: 0x04000202 RID: 514
			private static readonly IntPtr NativeFieldInfoPtr__value;

			// Token: 0x04000203 RID: 515
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int64_0;

			// Token: 0x04000204 RID: 516
			private static readonly IntPtr NativeMethodInfoPtr_ReadUnfenced_Public_Int64_0;

			// Token: 0x04000205 RID: 517
			private static readonly IntPtr NativeMethodInfoPtr_ReadAcquireFence_Public_Int64_0;

			// Token: 0x04000206 RID: 518
			private static readonly IntPtr NativeMethodInfoPtr_ReadFullFence_Public_Int64_0;

			// Token: 0x04000207 RID: 519
			private static readonly IntPtr NativeMethodInfoPtr_ReadCompilerOnlyFence_Public_Int64_0;

			// Token: 0x04000208 RID: 520
			private static readonly IntPtr NativeMethodInfoPtr_WriteReleaseFence_Public_Void_Int64_0;

			// Token: 0x04000209 RID: 521
			private static readonly IntPtr NativeMethodInfoPtr_WriteFullFence_Public_Void_Int64_0;

			// Token: 0x0400020A RID: 522
			private static readonly IntPtr NativeMethodInfoPtr_WriteCompilerOnlyFence_Public_Void_Int64_0;

			// Token: 0x0400020B RID: 523
			private static readonly IntPtr NativeMethodInfoPtr_WriteUnfenced_Public_Void_Int64_0;

			// Token: 0x0400020C RID: 524
			private static readonly IntPtr NativeMethodInfoPtr_AtomicCompareExchange_Public_Boolean_Int64_Int64_0;

			// Token: 0x0400020D RID: 525
			private static readonly IntPtr NativeMethodInfoPtr_AtomicExchange_Public_Int64_Int64_0;

			// Token: 0x0400020E RID: 526
			private static readonly IntPtr NativeMethodInfoPtr_AtomicAddAndGet_Public_Int64_Int64_0;

			// Token: 0x0400020F RID: 527
			private static readonly IntPtr NativeMethodInfoPtr_AtomicIncrementAndGet_Public_Int64_0;

			// Token: 0x04000210 RID: 528
			private static readonly IntPtr NativeMethodInfoPtr_AtomicDecrementAndGet_Public_Int64_0;

			// Token: 0x04000211 RID: 529
			private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

			// Token: 0x04000212 RID: 530
			[FieldOffset(64)]
			public long _value;
		}
	}
}
