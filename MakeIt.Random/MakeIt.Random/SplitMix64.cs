using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace MakeIt.Random
{
	// Token: 0x02000232 RID: 562
	[Serializable]
	public sealed class SplitMix64 : RandomBase
	{
		// Token: 0x06000EEC RID: 3820 RVA: 0x0005E690 File Offset: 0x0005C890
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SplitMix64()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SplitMix64>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SplitMix64.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EED RID: 3821 RVA: 0x0005E6DC File Offset: 0x0005C8DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985824, XrefRangeEnd = 985828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SplitMix64 CreateUninitialized()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SplitMix64.NativeMethodInfoPtr_CreateUninitialized_Private_Static_SplitMix64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SplitMix64>(intPtr3) : null;
		}

		// Token: 0x06000EEE RID: 3822 RVA: 0x0005E724 File Offset: 0x0005C924
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985828, XrefRangeEnd = 985832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SplitMix64 Create()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SplitMix64.NativeMethodInfoPtr_Create_Public_Static_SplitMix64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SplitMix64>(intPtr3) : null;
		}

		// Token: 0x06000EEF RID: 3823 RVA: 0x0005E76C File Offset: 0x0005C96C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985832, XrefRangeEnd = 985836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SplitMix64 Create(int seed)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref seed;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SplitMix64.NativeMethodInfoPtr_Create_Public_Static_SplitMix64_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SplitMix64>(intPtr3) : null;
			}
		}

		// Token: 0x06000EF0 RID: 3824 RVA: 0x0005E7C8 File Offset: 0x0005C9C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985836, XrefRangeEnd = 985840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SplitMix64 Create(Il2CppStructArray<int> seed = null)
		{
			if (seed == null)
			{
				seed = new Il2CppStructArray<int>(0L);
			}
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(seed);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SplitMix64.NativeMethodInfoPtr_Create_Public_Static_SplitMix64_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SplitMix64>(intPtr3) : null;
			}
		}

		// Token: 0x06000EF1 RID: 3825 RVA: 0x0005E83C File Offset: 0x0005CA3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985840, XrefRangeEnd = 985844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SplitMix64 Create(string seed)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(seed);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SplitMix64.NativeMethodInfoPtr_Create_Public_Static_SplitMix64_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SplitMix64>(intPtr3) : null;
			}
		}

		// Token: 0x06000EF2 RID: 3826 RVA: 0x0005E89C File Offset: 0x0005CA9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985844, XrefRangeEnd = 985848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SplitMix64 Create(IBitGenerator bitGenerator)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bitGenerator);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SplitMix64.NativeMethodInfoPtr_Create_Public_Static_SplitMix64_IBitGenerator_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SplitMix64>(intPtr3) : null;
			}
		}

		// Token: 0x06000EF3 RID: 3827 RVA: 0x0005E8FC File Offset: 0x0005CAFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985848, XrefRangeEnd = 985852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SplitMix64 CreateWithState(Il2CppStructArray<byte> stateArray)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateArray);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SplitMix64.NativeMethodInfoPtr_CreateWithState_Public_Static_SplitMix64_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SplitMix64>(intPtr3) : null;
			}
		}

		// Token: 0x06000EF4 RID: 3828 RVA: 0x0005E95C File Offset: 0x0005CB5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985852, XrefRangeEnd = 985856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SplitMix64 CreateWithState(ulong state)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SplitMix64.NativeMethodInfoPtr_CreateWithState_Public_Static_SplitMix64_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SplitMix64>(intPtr3) : null;
			}
		}

		// Token: 0x06000EF5 RID: 3829 RVA: 0x0005E9B8 File Offset: 0x0005CBB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985856, XrefRangeEnd = 985860, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SplitMix64 Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SplitMix64.NativeMethodInfoPtr_Clone_Public_SplitMix64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SplitMix64>(intPtr3) : null;
		}

		// Token: 0x06000EF6 RID: 3830 RVA: 0x0005EA10 File Offset: 0x0005CC10
		[CallerCount(0)]
		public unsafe void CopyStateFrom(SplitMix64 source)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SplitMix64.NativeMethodInfoPtr_CopyStateFrom_Public_Void_SplitMix64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000EF7 RID: 3831 RVA: 0x0005EA6C File Offset: 0x0005CC6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985860, XrefRangeEnd = 985882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Il2CppStructArray<byte> SaveState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SplitMix64.NativeMethodInfoPtr_SaveState_Public_Virtual_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06000EF8 RID: 3832 RVA: 0x0005EAC4 File Offset: 0x0005CCC4
		[CallerCount(0)]
		public unsafe void SaveState(out ulong state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SplitMix64.NativeMethodInfoPtr_SaveState_Public_Void_byref_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000EF9 RID: 3833 RVA: 0x0005EB1C File Offset: 0x0005CD1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985882, XrefRangeEnd = 985901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void RestoreState(Il2CppStructArray<byte> stateArray)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateArray);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SplitMix64.NativeMethodInfoPtr_RestoreState_Public_Virtual_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000EFA RID: 3834 RVA: 0x0005EB78 File Offset: 0x0005CD78
		[CallerCount(0)]
		public unsafe void RestoreState(ulong state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SplitMix64.NativeMethodInfoPtr_RestoreState_Public_Void_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000EFB RID: 3835 RVA: 0x0005EBCC File Offset: 0x0005CDCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985901, XrefRangeEnd = 985904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Seed(IBitGenerator bitGenerator)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bitGenerator);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SplitMix64.NativeMethodInfoPtr_Seed_Public_Virtual_Void_IBitGenerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000EFC RID: 3836 RVA: 0x0005EC28 File Offset: 0x0005CE28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985904, XrefRangeEnd = 985907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void MergeSeed(IBitGenerator bitGenerator)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bitGenerator);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SplitMix64.NativeMethodInfoPtr_MergeSeed_Public_Virtual_Void_IBitGenerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000EFD RID: 3837 RVA: 0x0005EC84 File Offset: 0x0005CE84
		public unsafe override int stepBitCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SplitMix64.NativeMethodInfoPtr_get_stepBitCount_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000EFE RID: 3838 RVA: 0x0005ECD4 File Offset: 0x0005CED4
		[CallerCount(0)]
		public unsafe override void Step()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SplitMix64.NativeMethodInfoPtr_Step_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EFF RID: 3839 RVA: 0x0005ED18 File Offset: 0x0005CF18
		[CallerCount(0)]
		public unsafe override uint Next32()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SplitMix64.NativeMethodInfoPtr_Next32_Public_Virtual_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F00 RID: 3840 RVA: 0x0005ED68 File Offset: 0x0005CF68
		[CallerCount(0)]
		public unsafe override ulong Next64()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SplitMix64.NativeMethodInfoPtr_Next64_Public_Virtual_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F01 RID: 3841 RVA: 0x0005EDB8 File Offset: 0x0005CFB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985907, XrefRangeEnd = 985915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Random AsSystemRandom()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SplitMix64.NativeMethodInfoPtr_AsSystemRandom_Public_Virtual_Random_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Random>(intPtr3) : null;
		}

		// Token: 0x06000F02 RID: 3842 RVA: 0x0005EE10 File Offset: 0x0005D010
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 985917, RefRangeEnd = 985921, XrefRangeStart = 985915, XrefRangeEnd = 985917, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(SplitMix64 lhs, SplitMix64 rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lhs);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rhs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SplitMix64.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_SplitMix64_SplitMix64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F03 RID: 3843 RVA: 0x0005EE80 File Offset: 0x0005D080
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 985923, RefRangeEnd = 985931, XrefRangeStart = 985921, XrefRangeEnd = 985923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(SplitMix64 lhs, SplitMix64 rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lhs);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rhs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SplitMix64.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_SplitMix64_SplitMix64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F04 RID: 3844 RVA: 0x0005EEF0 File Offset: 0x0005D0F0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 985938, RefRangeEnd = 985944, XrefRangeStart = 985931, XrefRangeEnd = 985938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(SplitMix64 other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SplitMix64.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_SplitMix64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F05 RID: 3845 RVA: 0x0005EF58 File Offset: 0x0005D158
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985944, XrefRangeEnd = 985953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SplitMix64.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F06 RID: 3846 RVA: 0x0005EFC0 File Offset: 0x0005D1C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985953, XrefRangeEnd = 985954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SplitMix64.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F07 RID: 3847 RVA: 0x0005F010 File Offset: 0x0005D210
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985954, XrefRangeEnd = 985960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SplitMix64.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000F08 RID: 3848 RVA: 0x0005F05B File Offset: 0x0005D25B
		public static SplitMix64 Create(params int[] seed)
		{
			return SplitMix64.Create(new Il2CppStructArray<int>(seed));
		}

		// Token: 0x06000F09 RID: 3849 RVA: 0x0005F06C File Offset: 0x0005D26C
		// Note: this type is marked as 'beforefieldinit'.
		static SplitMix64()
		{
			Il2CppClassPointerStore<SplitMix64>.NativeClassPtr = IL2CPP.GetIl2CppClass("MakeIt.Random.dll", "MakeIt.Random", "SplitMix64");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SplitMix64>.NativeClassPtr);
			SplitMix64.NativeFieldInfoPtr__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SplitMix64>.NativeClassPtr, "_state");
			SplitMix64.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SplitMix64>.NativeClassPtr, 100665406);
			SplitMix64.NativeMethodInfoPtr_CreateUninitialized_Private_Static_SplitMix64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SplitMix64>.NativeClassPtr, 100665407);
			SplitMix64.NativeMethodInfoPtr_Create_Public_Static_SplitMix64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SplitMix64>.NativeClassPtr, 100665408);
			SplitMix64.NativeMethodInfoPtr_Create_Public_Static_SplitMix64_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SplitMix64>.NativeClassPtr, 100665409);
			SplitMix64.NativeMethodInfoPtr_Create_Public_Static_SplitMix64_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SplitMix64>.NativeClassPtr, 100665410);
			SplitMix64.NativeMethodInfoPtr_Create_Public_Static_SplitMix64_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SplitMix64>.NativeClassPtr, 100665411);
			SplitMix64.NativeMethodInfoPtr_Create_Public_Static_SplitMix64_IBitGenerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SplitMix64>.NativeClassPtr, 100665412);
			SplitMix64.NativeMethodInfoPtr_CreateWithState_Public_Static_SplitMix64_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SplitMix64>.NativeClassPtr, 100665413);
			SplitMix64.NativeMethodInfoPtr_CreateWithState_Public_Static_SplitMix64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SplitMix64>.NativeClassPtr, 100665414);
			SplitMix64.NativeMethodInfoPtr_Clone_Public_SplitMix64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SplitMix64>.NativeClassPtr, 100665415);
			SplitMix64.NativeMethodInfoPtr_CopyStateFrom_Public_Void_SplitMix64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SplitMix64>.NativeClassPtr, 100665416);
			SplitMix64.NativeMethodInfoPtr_SaveState_Public_Virtual_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SplitMix64>.NativeClassPtr, 100665417);
			SplitMix64.NativeMethodInfoPtr_SaveState_Public_Void_byref_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SplitMix64>.NativeClassPtr, 100665418);
			SplitMix64.NativeMethodInfoPtr_RestoreState_Public_Virtual_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SplitMix64>.NativeClassPtr, 100665419);
			SplitMix64.NativeMethodInfoPtr_RestoreState_Public_Void_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SplitMix64>.NativeClassPtr, 100665420);
			SplitMix64.NativeMethodInfoPtr_Seed_Public_Virtual_Void_IBitGenerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SplitMix64>.NativeClassPtr, 100665421);
			SplitMix64.NativeMethodInfoPtr_MergeSeed_Public_Virtual_Void_IBitGenerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SplitMix64>.NativeClassPtr, 100665422);
			SplitMix64.NativeMethodInfoPtr_get_stepBitCount_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SplitMix64>.NativeClassPtr, 100665423);
			SplitMix64.NativeMethodInfoPtr_Step_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SplitMix64>.NativeClassPtr, 100665424);
			SplitMix64.NativeMethodInfoPtr_Next32_Public_Virtual_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SplitMix64>.NativeClassPtr, 100665425);
			SplitMix64.NativeMethodInfoPtr_Next64_Public_Virtual_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SplitMix64>.NativeClassPtr, 100665426);
			SplitMix64.NativeMethodInfoPtr_AsSystemRandom_Public_Virtual_Random_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SplitMix64>.NativeClassPtr, 100665427);
			SplitMix64.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_SplitMix64_SplitMix64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SplitMix64>.NativeClassPtr, 100665428);
			SplitMix64.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_SplitMix64_SplitMix64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SplitMix64>.NativeClassPtr, 100665429);
			SplitMix64.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_SplitMix64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SplitMix64>.NativeClassPtr, 100665430);
			SplitMix64.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SplitMix64>.NativeClassPtr, 100665431);
			SplitMix64.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SplitMix64>.NativeClassPtr, 100665432);
			SplitMix64.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SplitMix64>.NativeClassPtr, 100665433);
		}

		// Token: 0x06000F0A RID: 3850 RVA: 0x0005F2E0 File Offset: 0x0005D4E0
		public SplitMix64(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000F0B RID: 3851 RVA: 0x0005F2EC File Offset: 0x0005D4EC
		// (set) Token: 0x06000F0C RID: 3852 RVA: 0x0005F314 File Offset: 0x0005D514
		public unsafe ulong _state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SplitMix64.NativeFieldInfoPtr__state);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SplitMix64.NativeFieldInfoPtr__state)) = value;
			}
		}

		// Token: 0x04000B01 RID: 2817
		private static readonly IntPtr NativeFieldInfoPtr__state;

		// Token: 0x04000B02 RID: 2818
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000B03 RID: 2819
		private static readonly IntPtr NativeMethodInfoPtr_CreateUninitialized_Private_Static_SplitMix64_0;

		// Token: 0x04000B04 RID: 2820
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_SplitMix64_0;

		// Token: 0x04000B05 RID: 2821
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_SplitMix64_Int32_0;

		// Token: 0x04000B06 RID: 2822
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_SplitMix64_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000B07 RID: 2823
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_SplitMix64_String_0;

		// Token: 0x04000B08 RID: 2824
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_SplitMix64_IBitGenerator_0;

		// Token: 0x04000B09 RID: 2825
		private static readonly IntPtr NativeMethodInfoPtr_CreateWithState_Public_Static_SplitMix64_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000B0A RID: 2826
		private static readonly IntPtr NativeMethodInfoPtr_CreateWithState_Public_Static_SplitMix64_UInt64_0;

		// Token: 0x04000B0B RID: 2827
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_SplitMix64_0;

		// Token: 0x04000B0C RID: 2828
		private static readonly IntPtr NativeMethodInfoPtr_CopyStateFrom_Public_Void_SplitMix64_0;

		// Token: 0x04000B0D RID: 2829
		private static readonly IntPtr NativeMethodInfoPtr_SaveState_Public_Virtual_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000B0E RID: 2830
		private static readonly IntPtr NativeMethodInfoPtr_SaveState_Public_Void_byref_UInt64_0;

		// Token: 0x04000B0F RID: 2831
		private static readonly IntPtr NativeMethodInfoPtr_RestoreState_Public_Virtual_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000B10 RID: 2832
		private static readonly IntPtr NativeMethodInfoPtr_RestoreState_Public_Void_UInt64_0;

		// Token: 0x04000B11 RID: 2833
		private static readonly IntPtr NativeMethodInfoPtr_Seed_Public_Virtual_Void_IBitGenerator_0;

		// Token: 0x04000B12 RID: 2834
		private static readonly IntPtr NativeMethodInfoPtr_MergeSeed_Public_Virtual_Void_IBitGenerator_0;

		// Token: 0x04000B13 RID: 2835
		private static readonly IntPtr NativeMethodInfoPtr_get_stepBitCount_Public_Virtual_get_Int32_0;

		// Token: 0x04000B14 RID: 2836
		private static readonly IntPtr NativeMethodInfoPtr_Step_Public_Virtual_Void_0;

		// Token: 0x04000B15 RID: 2837
		private static readonly IntPtr NativeMethodInfoPtr_Next32_Public_Virtual_UInt32_0;

		// Token: 0x04000B16 RID: 2838
		private static readonly IntPtr NativeMethodInfoPtr_Next64_Public_Virtual_UInt64_0;

		// Token: 0x04000B17 RID: 2839
		private static readonly IntPtr NativeMethodInfoPtr_AsSystemRandom_Public_Virtual_Random_0;

		// Token: 0x04000B18 RID: 2840
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_SplitMix64_SplitMix64_0;

		// Token: 0x04000B19 RID: 2841
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_SplitMix64_SplitMix64_0;

		// Token: 0x04000B1A RID: 2842
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_SplitMix64_0;

		// Token: 0x04000B1B RID: 2843
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000B1C RID: 2844
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000B1D RID: 2845
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
