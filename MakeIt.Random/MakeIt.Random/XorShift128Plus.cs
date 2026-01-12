using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace MakeIt.Random
{
	// Token: 0x02000238 RID: 568
	[Serializable]
	public sealed class XorShift128Plus : RandomBase
	{
		// Token: 0x06000FA4 RID: 4004 RVA: 0x00062C20 File Offset: 0x00060E20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XorShift128Plus()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift128Plus.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FA5 RID: 4005 RVA: 0x00062C6C File Offset: 0x00060E6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986604, XrefRangeEnd = 986608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XorShift128Plus CreateUninitialized()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift128Plus.NativeMethodInfoPtr_CreateUninitialized_Private_Static_XorShift128Plus_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XorShift128Plus>(intPtr3) : null;
		}

		// Token: 0x06000FA6 RID: 4006 RVA: 0x00062CB4 File Offset: 0x00060EB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986608, XrefRangeEnd = 986612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XorShift128Plus Create()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift128Plus.NativeMethodInfoPtr_Create_Public_Static_XorShift128Plus_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XorShift128Plus>(intPtr3) : null;
		}

		// Token: 0x06000FA7 RID: 4007 RVA: 0x00062CFC File Offset: 0x00060EFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986612, XrefRangeEnd = 986616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XorShift128Plus Create(int seed)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref seed;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift128Plus.NativeMethodInfoPtr_Create_Public_Static_XorShift128Plus_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XorShift128Plus>(intPtr3) : null;
			}
		}

		// Token: 0x06000FA8 RID: 4008 RVA: 0x00062D58 File Offset: 0x00060F58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986616, XrefRangeEnd = 986620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XorShift128Plus Create(Il2CppStructArray<int> seed = null)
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift128Plus.NativeMethodInfoPtr_Create_Public_Static_XorShift128Plus_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XorShift128Plus>(intPtr3) : null;
			}
		}

		// Token: 0x06000FA9 RID: 4009 RVA: 0x00062DCC File Offset: 0x00060FCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986620, XrefRangeEnd = 986624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XorShift128Plus Create(string seed)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(seed);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift128Plus.NativeMethodInfoPtr_Create_Public_Static_XorShift128Plus_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XorShift128Plus>(intPtr3) : null;
			}
		}

		// Token: 0x06000FAA RID: 4010 RVA: 0x00062E2C File Offset: 0x0006102C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986624, XrefRangeEnd = 986628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XorShift128Plus Create(IBitGenerator bitGenerator)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bitGenerator);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift128Plus.NativeMethodInfoPtr_Create_Public_Static_XorShift128Plus_IBitGenerator_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XorShift128Plus>(intPtr3) : null;
			}
		}

		// Token: 0x06000FAB RID: 4011 RVA: 0x00062E8C File Offset: 0x0006108C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986628, XrefRangeEnd = 986632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XorShift128Plus CreateWithState(Il2CppStructArray<byte> stateArray)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateArray);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift128Plus.NativeMethodInfoPtr_CreateWithState_Public_Static_XorShift128Plus_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XorShift128Plus>(intPtr3) : null;
			}
		}

		// Token: 0x06000FAC RID: 4012 RVA: 0x00062EEC File Offset: 0x000610EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986632, XrefRangeEnd = 986636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XorShift128Plus CreateWithState(uint state0, uint state1, uint state2, uint state3)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref state0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref state1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref state2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref state3;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift128Plus.NativeMethodInfoPtr_CreateWithState_Public_Static_XorShift128Plus_UInt32_UInt32_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XorShift128Plus>(intPtr3) : null;
		}

		// Token: 0x06000FAD RID: 4013 RVA: 0x00062F80 File Offset: 0x00061180
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986636, XrefRangeEnd = 986640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XorShift128Plus CreateWithState(ulong state0, ulong state1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref state0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref state1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift128Plus.NativeMethodInfoPtr_CreateWithState_Public_Static_XorShift128Plus_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XorShift128Plus>(intPtr3) : null;
		}

		// Token: 0x06000FAE RID: 4014 RVA: 0x00062FEC File Offset: 0x000611EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986640, XrefRangeEnd = 986644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XorShift128Plus Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift128Plus.NativeMethodInfoPtr_Clone_Public_XorShift128Plus_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XorShift128Plus>(intPtr3) : null;
		}

		// Token: 0x06000FAF RID: 4015 RVA: 0x00063044 File Offset: 0x00061244
		[CallerCount(0)]
		public unsafe void CopyStateFrom(XorShift128Plus source)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift128Plus.NativeMethodInfoPtr_CopyStateFrom_Public_Void_XorShift128Plus_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FB0 RID: 4016 RVA: 0x000630A0 File Offset: 0x000612A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986644, XrefRangeEnd = 986667, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Il2CppStructArray<byte> SaveState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift128Plus.NativeMethodInfoPtr_SaveState_Public_Virtual_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06000FB1 RID: 4017 RVA: 0x000630F8 File Offset: 0x000612F8
		[CallerCount(0)]
		public unsafe void SaveState(out uint state0, out uint state1, out uint state2, out uint state3)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &state0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &state1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &state2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &state3;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift128Plus.NativeMethodInfoPtr_SaveState_Public_Void_byref_UInt32_byref_UInt32_byref_UInt32_byref_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FB2 RID: 4018 RVA: 0x0006318C File Offset: 0x0006138C
		[CallerCount(0)]
		public unsafe void SaveState(out ulong state0, out ulong state1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &state0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &state1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift128Plus.NativeMethodInfoPtr_SaveState_Public_Void_byref_UInt64_byref_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FB3 RID: 4019 RVA: 0x000631F8 File Offset: 0x000613F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986667, XrefRangeEnd = 986687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void RestoreState(Il2CppStructArray<byte> stateArray)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateArray);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift128Plus.NativeMethodInfoPtr_RestoreState_Public_Virtual_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FB4 RID: 4020 RVA: 0x00063254 File Offset: 0x00061454
		[CallerCount(0)]
		public unsafe void RestoreState(uint state0, uint state1, uint state2, uint state3)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref state0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref state1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref state2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref state3;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift128Plus.NativeMethodInfoPtr_RestoreState_Public_Void_UInt32_UInt32_UInt32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FB5 RID: 4021 RVA: 0x000632E4 File Offset: 0x000614E4
		[CallerCount(0)]
		public unsafe void RestoreState(ulong state0, ulong state1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref state0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref state1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift128Plus.NativeMethodInfoPtr_RestoreState_Public_Void_UInt64_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FB6 RID: 4022 RVA: 0x0006334C File Offset: 0x0006154C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986687, XrefRangeEnd = 986695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Seed(IBitGenerator bitGenerator)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bitGenerator);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift128Plus.NativeMethodInfoPtr_Seed_Public_Virtual_Void_IBitGenerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FB7 RID: 4023 RVA: 0x000633A8 File Offset: 0x000615A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986695, XrefRangeEnd = 986703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void MergeSeed(IBitGenerator bitGenerator)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bitGenerator);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift128Plus.NativeMethodInfoPtr_MergeSeed_Public_Virtual_Void_IBitGenerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000FB8 RID: 4024 RVA: 0x00063404 File Offset: 0x00061604
		public unsafe override int stepBitCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift128Plus.NativeMethodInfoPtr_get_stepBitCount_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FB9 RID: 4025 RVA: 0x00063454 File Offset: 0x00061654
		[CallerCount(0)]
		public unsafe override void Step()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift128Plus.NativeMethodInfoPtr_Step_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FBA RID: 4026 RVA: 0x00063498 File Offset: 0x00061698
		[CallerCount(0)]
		public unsafe override uint Next32()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift128Plus.NativeMethodInfoPtr_Next32_Public_Virtual_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FBB RID: 4027 RVA: 0x000634E8 File Offset: 0x000616E8
		[CallerCount(0)]
		public unsafe override ulong Next64()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift128Plus.NativeMethodInfoPtr_Next64_Public_Virtual_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FBC RID: 4028 RVA: 0x00063538 File Offset: 0x00061738
		[CallerCount(0)]
		public unsafe override void Next64(out uint lower, out uint upper)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &lower;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &upper;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift128Plus.NativeMethodInfoPtr_Next64_Public_Virtual_Void_byref_UInt32_byref_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000FBD RID: 4029 RVA: 0x000635A4 File Offset: 0x000617A4
		public unsafe override int skipAheadMagnitude
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift128Plus.NativeMethodInfoPtr_get_skipAheadMagnitude_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FBE RID: 4030 RVA: 0x000635F4 File Offset: 0x000617F4
		[CallerCount(0)]
		public unsafe void SkipAhead(ulong b, ref ulong x, ref ulong y)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref b;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &x;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift128Plus.NativeMethodInfoPtr_SkipAhead_Private_Void_UInt64_byref_UInt64_byref_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FBF RID: 4031 RVA: 0x00063670 File Offset: 0x00061870
		[CallerCount(0)]
		public unsafe override void SkipAhead()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift128Plus.NativeMethodInfoPtr_SkipAhead_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FC0 RID: 4032 RVA: 0x000636B4 File Offset: 0x000618B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986703, XrefRangeEnd = 986711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Random AsSystemRandom()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift128Plus.NativeMethodInfoPtr_AsSystemRandom_Public_Virtual_Random_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Random>(intPtr3) : null;
		}

		// Token: 0x06000FC1 RID: 4033 RVA: 0x0006370C File Offset: 0x0006190C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 986713, RefRangeEnd = 986717, XrefRangeStart = 986711, XrefRangeEnd = 986713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(XorShift128Plus lhs, XorShift128Plus rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lhs);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rhs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift128Plus.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_XorShift128Plus_XorShift128Plus_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FC2 RID: 4034 RVA: 0x0006377C File Offset: 0x0006197C
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 986719, RefRangeEnd = 986727, XrefRangeStart = 986717, XrefRangeEnd = 986719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(XorShift128Plus lhs, XorShift128Plus rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lhs);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rhs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift128Plus.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_XorShift128Plus_XorShift128Plus_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FC3 RID: 4035 RVA: 0x000637EC File Offset: 0x000619EC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 986734, RefRangeEnd = 986740, XrefRangeStart = 986727, XrefRangeEnd = 986734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(XorShift128Plus other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift128Plus.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_XorShift128Plus_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FC4 RID: 4036 RVA: 0x00063854 File Offset: 0x00061A54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986740, XrefRangeEnd = 986749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift128Plus.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FC5 RID: 4037 RVA: 0x000638BC File Offset: 0x00061ABC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift128Plus.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FC6 RID: 4038 RVA: 0x0006390C File Offset: 0x00061B0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986749, XrefRangeEnd = 986757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift128Plus.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000FC7 RID: 4039 RVA: 0x00063957 File Offset: 0x00061B57
		public static XorShift128Plus Create(params int[] seed)
		{
			return XorShift128Plus.Create(new Il2CppStructArray<int>(seed));
		}

		// Token: 0x06000FC8 RID: 4040 RVA: 0x00063968 File Offset: 0x00061B68
		// Note: this type is marked as 'beforefieldinit'.
		static XorShift128Plus()
		{
			Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr = IL2CPP.GetIl2CppClass("MakeIt.Random.dll", "MakeIt.Random", "XorShift128Plus");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr);
			XorShift128Plus.NativeFieldInfoPtr__state0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr, "_state0");
			XorShift128Plus.NativeFieldInfoPtr__state1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr, "_state1");
			XorShift128Plus.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr, 100665558);
			XorShift128Plus.NativeMethodInfoPtr_CreateUninitialized_Private_Static_XorShift128Plus_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr, 100665559);
			XorShift128Plus.NativeMethodInfoPtr_Create_Public_Static_XorShift128Plus_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr, 100665560);
			XorShift128Plus.NativeMethodInfoPtr_Create_Public_Static_XorShift128Plus_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr, 100665561);
			XorShift128Plus.NativeMethodInfoPtr_Create_Public_Static_XorShift128Plus_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr, 100665562);
			XorShift128Plus.NativeMethodInfoPtr_Create_Public_Static_XorShift128Plus_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr, 100665563);
			XorShift128Plus.NativeMethodInfoPtr_Create_Public_Static_XorShift128Plus_IBitGenerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr, 100665564);
			XorShift128Plus.NativeMethodInfoPtr_CreateWithState_Public_Static_XorShift128Plus_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr, 100665565);
			XorShift128Plus.NativeMethodInfoPtr_CreateWithState_Public_Static_XorShift128Plus_UInt32_UInt32_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr, 100665566);
			XorShift128Plus.NativeMethodInfoPtr_CreateWithState_Public_Static_XorShift128Plus_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr, 100665567);
			XorShift128Plus.NativeMethodInfoPtr_Clone_Public_XorShift128Plus_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr, 100665568);
			XorShift128Plus.NativeMethodInfoPtr_CopyStateFrom_Public_Void_XorShift128Plus_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr, 100665569);
			XorShift128Plus.NativeMethodInfoPtr_SaveState_Public_Virtual_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr, 100665570);
			XorShift128Plus.NativeMethodInfoPtr_SaveState_Public_Void_byref_UInt32_byref_UInt32_byref_UInt32_byref_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr, 100665571);
			XorShift128Plus.NativeMethodInfoPtr_SaveState_Public_Void_byref_UInt64_byref_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr, 100665572);
			XorShift128Plus.NativeMethodInfoPtr_RestoreState_Public_Virtual_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr, 100665573);
			XorShift128Plus.NativeMethodInfoPtr_RestoreState_Public_Void_UInt32_UInt32_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr, 100665574);
			XorShift128Plus.NativeMethodInfoPtr_RestoreState_Public_Void_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr, 100665575);
			XorShift128Plus.NativeMethodInfoPtr_Seed_Public_Virtual_Void_IBitGenerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr, 100665576);
			XorShift128Plus.NativeMethodInfoPtr_MergeSeed_Public_Virtual_Void_IBitGenerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr, 100665577);
			XorShift128Plus.NativeMethodInfoPtr_get_stepBitCount_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr, 100665578);
			XorShift128Plus.NativeMethodInfoPtr_Step_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr, 100665579);
			XorShift128Plus.NativeMethodInfoPtr_Next32_Public_Virtual_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr, 100665580);
			XorShift128Plus.NativeMethodInfoPtr_Next64_Public_Virtual_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr, 100665581);
			XorShift128Plus.NativeMethodInfoPtr_Next64_Public_Virtual_Void_byref_UInt32_byref_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr, 100665582);
			XorShift128Plus.NativeMethodInfoPtr_get_skipAheadMagnitude_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr, 100665583);
			XorShift128Plus.NativeMethodInfoPtr_SkipAhead_Private_Void_UInt64_byref_UInt64_byref_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr, 100665584);
			XorShift128Plus.NativeMethodInfoPtr_SkipAhead_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr, 100665585);
			XorShift128Plus.NativeMethodInfoPtr_AsSystemRandom_Public_Virtual_Random_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr, 100665586);
			XorShift128Plus.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_XorShift128Plus_XorShift128Plus_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr, 100665587);
			XorShift128Plus.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_XorShift128Plus_XorShift128Plus_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr, 100665588);
			XorShift128Plus.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_XorShift128Plus_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr, 100665589);
			XorShift128Plus.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr, 100665590);
			XorShift128Plus.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr, 100665591);
			XorShift128Plus.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift128Plus>.NativeClassPtr, 100665592);
		}

		// Token: 0x06000FC9 RID: 4041 RVA: 0x0005F2E0 File Offset: 0x0005D4E0
		public XorShift128Plus(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000FCA RID: 4042 RVA: 0x00063C7C File Offset: 0x00061E7C
		// (set) Token: 0x06000FCB RID: 4043 RVA: 0x00063CA4 File Offset: 0x00061EA4
		public unsafe ulong _state0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XorShift128Plus.NativeFieldInfoPtr__state0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XorShift128Plus.NativeFieldInfoPtr__state0)) = value;
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000FCC RID: 4044 RVA: 0x00063CC8 File Offset: 0x00061EC8
		// (set) Token: 0x06000FCD RID: 4045 RVA: 0x00063CF0 File Offset: 0x00061EF0
		public unsafe ulong _state1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XorShift128Plus.NativeFieldInfoPtr__state1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XorShift128Plus.NativeFieldInfoPtr__state1)) = value;
			}
		}

		// Token: 0x04000BA0 RID: 2976
		private static readonly IntPtr NativeFieldInfoPtr__state0;

		// Token: 0x04000BA1 RID: 2977
		private static readonly IntPtr NativeFieldInfoPtr__state1;

		// Token: 0x04000BA2 RID: 2978
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000BA3 RID: 2979
		private static readonly IntPtr NativeMethodInfoPtr_CreateUninitialized_Private_Static_XorShift128Plus_0;

		// Token: 0x04000BA4 RID: 2980
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_XorShift128Plus_0;

		// Token: 0x04000BA5 RID: 2981
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_XorShift128Plus_Int32_0;

		// Token: 0x04000BA6 RID: 2982
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_XorShift128Plus_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000BA7 RID: 2983
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_XorShift128Plus_String_0;

		// Token: 0x04000BA8 RID: 2984
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_XorShift128Plus_IBitGenerator_0;

		// Token: 0x04000BA9 RID: 2985
		private static readonly IntPtr NativeMethodInfoPtr_CreateWithState_Public_Static_XorShift128Plus_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000BAA RID: 2986
		private static readonly IntPtr NativeMethodInfoPtr_CreateWithState_Public_Static_XorShift128Plus_UInt32_UInt32_UInt32_UInt32_0;

		// Token: 0x04000BAB RID: 2987
		private static readonly IntPtr NativeMethodInfoPtr_CreateWithState_Public_Static_XorShift128Plus_UInt64_UInt64_0;

		// Token: 0x04000BAC RID: 2988
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_XorShift128Plus_0;

		// Token: 0x04000BAD RID: 2989
		private static readonly IntPtr NativeMethodInfoPtr_CopyStateFrom_Public_Void_XorShift128Plus_0;

		// Token: 0x04000BAE RID: 2990
		private static readonly IntPtr NativeMethodInfoPtr_SaveState_Public_Virtual_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000BAF RID: 2991
		private static readonly IntPtr NativeMethodInfoPtr_SaveState_Public_Void_byref_UInt32_byref_UInt32_byref_UInt32_byref_UInt32_0;

		// Token: 0x04000BB0 RID: 2992
		private static readonly IntPtr NativeMethodInfoPtr_SaveState_Public_Void_byref_UInt64_byref_UInt64_0;

		// Token: 0x04000BB1 RID: 2993
		private static readonly IntPtr NativeMethodInfoPtr_RestoreState_Public_Virtual_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000BB2 RID: 2994
		private static readonly IntPtr NativeMethodInfoPtr_RestoreState_Public_Void_UInt32_UInt32_UInt32_UInt32_0;

		// Token: 0x04000BB3 RID: 2995
		private static readonly IntPtr NativeMethodInfoPtr_RestoreState_Public_Void_UInt64_UInt64_0;

		// Token: 0x04000BB4 RID: 2996
		private static readonly IntPtr NativeMethodInfoPtr_Seed_Public_Virtual_Void_IBitGenerator_0;

		// Token: 0x04000BB5 RID: 2997
		private static readonly IntPtr NativeMethodInfoPtr_MergeSeed_Public_Virtual_Void_IBitGenerator_0;

		// Token: 0x04000BB6 RID: 2998
		private static readonly IntPtr NativeMethodInfoPtr_get_stepBitCount_Public_Virtual_get_Int32_0;

		// Token: 0x04000BB7 RID: 2999
		private static readonly IntPtr NativeMethodInfoPtr_Step_Public_Virtual_Void_0;

		// Token: 0x04000BB8 RID: 3000
		private static readonly IntPtr NativeMethodInfoPtr_Next32_Public_Virtual_UInt32_0;

		// Token: 0x04000BB9 RID: 3001
		private static readonly IntPtr NativeMethodInfoPtr_Next64_Public_Virtual_UInt64_0;

		// Token: 0x04000BBA RID: 3002
		private static readonly IntPtr NativeMethodInfoPtr_Next64_Public_Virtual_Void_byref_UInt32_byref_UInt32_0;

		// Token: 0x04000BBB RID: 3003
		private static readonly IntPtr NativeMethodInfoPtr_get_skipAheadMagnitude_Public_Virtual_get_Int32_0;

		// Token: 0x04000BBC RID: 3004
		private static readonly IntPtr NativeMethodInfoPtr_SkipAhead_Private_Void_UInt64_byref_UInt64_byref_UInt64_0;

		// Token: 0x04000BBD RID: 3005
		private static readonly IntPtr NativeMethodInfoPtr_SkipAhead_Public_Virtual_Void_0;

		// Token: 0x04000BBE RID: 3006
		private static readonly IntPtr NativeMethodInfoPtr_AsSystemRandom_Public_Virtual_Random_0;

		// Token: 0x04000BBF RID: 3007
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_XorShift128Plus_XorShift128Plus_0;

		// Token: 0x04000BC0 RID: 3008
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_XorShift128Plus_XorShift128Plus_0;

		// Token: 0x04000BC1 RID: 3009
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_XorShift128Plus_0;

		// Token: 0x04000BC2 RID: 3010
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000BC3 RID: 3011
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000BC4 RID: 3012
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
