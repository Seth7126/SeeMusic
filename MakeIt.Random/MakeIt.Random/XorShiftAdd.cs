using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace MakeIt.Random
{
	// Token: 0x02000239 RID: 569
	[Serializable]
	public sealed class XorShiftAdd : RandomBase
	{
		// Token: 0x06000FCE RID: 4046 RVA: 0x00063D14 File Offset: 0x00061F14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986757, XrefRangeEnd = 986758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XorShiftAdd()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShiftAdd.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FCF RID: 4047 RVA: 0x00063D60 File Offset: 0x00061F60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986758, XrefRangeEnd = 986762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XorShiftAdd CreateUninitialized()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShiftAdd.NativeMethodInfoPtr_CreateUninitialized_Private_Static_XorShiftAdd_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XorShiftAdd>(intPtr3) : null;
		}

		// Token: 0x06000FD0 RID: 4048 RVA: 0x00063DA8 File Offset: 0x00061FA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986762, XrefRangeEnd = 986766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XorShiftAdd Create()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShiftAdd.NativeMethodInfoPtr_Create_Public_Static_XorShiftAdd_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XorShiftAdd>(intPtr3) : null;
		}

		// Token: 0x06000FD1 RID: 4049 RVA: 0x00063DF0 File Offset: 0x00061FF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986766, XrefRangeEnd = 986770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XorShiftAdd Create(int seed)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref seed;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShiftAdd.NativeMethodInfoPtr_Create_Public_Static_XorShiftAdd_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XorShiftAdd>(intPtr3) : null;
			}
		}

		// Token: 0x06000FD2 RID: 4050 RVA: 0x00063E4C File Offset: 0x0006204C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986770, XrefRangeEnd = 986774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XorShiftAdd Create(Il2CppStructArray<int> seed = null)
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShiftAdd.NativeMethodInfoPtr_Create_Public_Static_XorShiftAdd_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XorShiftAdd>(intPtr3) : null;
			}
		}

		// Token: 0x06000FD3 RID: 4051 RVA: 0x00063EC0 File Offset: 0x000620C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986774, XrefRangeEnd = 986778, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XorShiftAdd Create(string seed)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(seed);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShiftAdd.NativeMethodInfoPtr_Create_Public_Static_XorShiftAdd_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XorShiftAdd>(intPtr3) : null;
			}
		}

		// Token: 0x06000FD4 RID: 4052 RVA: 0x00063F20 File Offset: 0x00062120
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986778, XrefRangeEnd = 986782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XorShiftAdd Create(IBitGenerator bitGenerator)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bitGenerator);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShiftAdd.NativeMethodInfoPtr_Create_Public_Static_XorShiftAdd_IBitGenerator_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XorShiftAdd>(intPtr3) : null;
			}
		}

		// Token: 0x06000FD5 RID: 4053 RVA: 0x00063F80 File Offset: 0x00062180
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986782, XrefRangeEnd = 986786, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XorShiftAdd CreateWithState(Il2CppStructArray<byte> stateArray)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateArray);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShiftAdd.NativeMethodInfoPtr_CreateWithState_Public_Static_XorShiftAdd_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XorShiftAdd>(intPtr3) : null;
			}
		}

		// Token: 0x06000FD6 RID: 4054 RVA: 0x00063FE0 File Offset: 0x000621E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986786, XrefRangeEnd = 986791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XorShiftAdd CreateWithState(uint state0, uint state1, uint state2, uint state3)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShiftAdd.NativeMethodInfoPtr_CreateWithState_Public_Static_XorShiftAdd_UInt32_UInt32_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XorShiftAdd>(intPtr3) : null;
		}

		// Token: 0x06000FD7 RID: 4055 RVA: 0x00064074 File Offset: 0x00062274
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986791, XrefRangeEnd = 986795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XorShiftAdd Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShiftAdd.NativeMethodInfoPtr_Clone_Public_XorShiftAdd_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XorShiftAdd>(intPtr3) : null;
		}

		// Token: 0x06000FD8 RID: 4056 RVA: 0x000640CC File Offset: 0x000622CC
		[CallerCount(0)]
		public unsafe void CopyStateFrom(XorShiftAdd source)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShiftAdd.NativeMethodInfoPtr_CopyStateFrom_Public_Void_XorShiftAdd_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FD9 RID: 4057 RVA: 0x00064128 File Offset: 0x00062328
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986795, XrefRangeEnd = 986820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Il2CppStructArray<byte> SaveState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShiftAdd.NativeMethodInfoPtr_SaveState_Public_Virtual_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06000FDA RID: 4058 RVA: 0x00064180 File Offset: 0x00062380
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShiftAdd.NativeMethodInfoPtr_SaveState_Public_Void_byref_UInt32_byref_UInt32_byref_UInt32_byref_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FDB RID: 4059 RVA: 0x00064214 File Offset: 0x00062414
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986820, XrefRangeEnd = 986842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void RestoreState(Il2CppStructArray<byte> stateArray)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateArray);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShiftAdd.NativeMethodInfoPtr_RestoreState_Public_Virtual_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FDC RID: 4060 RVA: 0x00064270 File Offset: 0x00062470
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 986842, RefRangeEnd = 986843, XrefRangeStart = 986842, XrefRangeEnd = 986842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShiftAdd.NativeMethodInfoPtr_RestoreState_Public_Void_UInt32_UInt32_UInt32_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FDD RID: 4061 RVA: 0x00064300 File Offset: 0x00062500
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986843, XrefRangeEnd = 986857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Seed(IBitGenerator bitGenerator)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bitGenerator);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShiftAdd.NativeMethodInfoPtr_Seed_Public_Virtual_Void_IBitGenerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000FDE RID: 4062 RVA: 0x0006435C File Offset: 0x0006255C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986857, XrefRangeEnd = 986871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void MergeSeed(IBitGenerator bitGenerator)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bitGenerator);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShiftAdd.NativeMethodInfoPtr_MergeSeed_Public_Virtual_Void_IBitGenerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000FDF RID: 4063 RVA: 0x000643B8 File Offset: 0x000625B8
		public unsafe override int stepBitCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShiftAdd.NativeMethodInfoPtr_get_stepBitCount_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FE0 RID: 4064 RVA: 0x00064408 File Offset: 0x00062608
		[CallerCount(0)]
		public unsafe override void Step()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShiftAdd.NativeMethodInfoPtr_Step_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FE1 RID: 4065 RVA: 0x0006444C File Offset: 0x0006264C
		[CallerCount(0)]
		public unsafe override uint Next32()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShiftAdd.NativeMethodInfoPtr_Next32_Public_Virtual_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FE2 RID: 4066 RVA: 0x0006449C File Offset: 0x0006269C
		[CallerCount(0)]
		public unsafe override ulong Next64()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShiftAdd.NativeMethodInfoPtr_Next64_Public_Virtual_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FE3 RID: 4067 RVA: 0x000644EC File Offset: 0x000626EC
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShiftAdd.NativeMethodInfoPtr_Next64_Public_Virtual_Void_byref_UInt32_byref_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000FE4 RID: 4068 RVA: 0x00064558 File Offset: 0x00062758
		public unsafe override int skipAheadMagnitude
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShiftAdd.NativeMethodInfoPtr_get_skipAheadMagnitude_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FE5 RID: 4069 RVA: 0x000645A8 File Offset: 0x000627A8
		[CallerCount(0)]
		public unsafe void SkipAhead(uint b, ref uint x0, ref uint x1, ref uint x2, ref uint x3)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref b;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &x0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &x1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &x2;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &x3;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShiftAdd.NativeMethodInfoPtr_SkipAhead_Private_Void_UInt32_byref_UInt32_byref_UInt32_byref_UInt32_byref_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FE6 RID: 4070 RVA: 0x0006464C File Offset: 0x0006284C
		[CallerCount(0)]
		public unsafe override void SkipAhead()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShiftAdd.NativeMethodInfoPtr_SkipAhead_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FE7 RID: 4071 RVA: 0x00064690 File Offset: 0x00062890
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986871, XrefRangeEnd = 986879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Random AsSystemRandom()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShiftAdd.NativeMethodInfoPtr_AsSystemRandom_Public_Virtual_Random_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Random>(intPtr3) : null;
		}

		// Token: 0x06000FE8 RID: 4072 RVA: 0x000646E8 File Offset: 0x000628E8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 986881, RefRangeEnd = 986885, XrefRangeStart = 986879, XrefRangeEnd = 986881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(XorShiftAdd lhs, XorShiftAdd rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lhs);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rhs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShiftAdd.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_XorShiftAdd_XorShiftAdd_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FE9 RID: 4073 RVA: 0x00064758 File Offset: 0x00062958
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 986887, RefRangeEnd = 986895, XrefRangeStart = 986885, XrefRangeEnd = 986887, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(XorShiftAdd lhs, XorShiftAdd rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lhs);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rhs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShiftAdd.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_XorShiftAdd_XorShiftAdd_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FEA RID: 4074 RVA: 0x000647C8 File Offset: 0x000629C8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 986902, RefRangeEnd = 986908, XrefRangeStart = 986895, XrefRangeEnd = 986902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(XorShiftAdd other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShiftAdd.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_XorShiftAdd_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FEB RID: 4075 RVA: 0x00064830 File Offset: 0x00062A30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986908, XrefRangeEnd = 986917, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShiftAdd.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000FEC RID: 4076 RVA: 0x00064898 File Offset: 0x00062A98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986917, XrefRangeEnd = 986919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShiftAdd.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000FED RID: 4077 RVA: 0x000648E8 File Offset: 0x00062AE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986919, XrefRangeEnd = 986942, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShiftAdd.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000FEE RID: 4078 RVA: 0x00064933 File Offset: 0x00062B33
		public static XorShiftAdd Create(params int[] seed)
		{
			return XorShiftAdd.Create(new Il2CppStructArray<int>(seed));
		}

		// Token: 0x06000FEF RID: 4079 RVA: 0x00064944 File Offset: 0x00062B44
		// Note: this type is marked as 'beforefieldinit'.
		static XorShiftAdd()
		{
			Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr = IL2CPP.GetIl2CppClass("MakeIt.Random.dll", "MakeIt.Random", "XorShiftAdd");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr);
			XorShiftAdd.NativeFieldInfoPtr__state0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr, "_state0");
			XorShiftAdd.NativeFieldInfoPtr__state1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr, "_state1");
			XorShiftAdd.NativeFieldInfoPtr__state2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr, "_state2");
			XorShiftAdd.NativeFieldInfoPtr__state3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr, "_state3");
			XorShiftAdd.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr, 100665593);
			XorShiftAdd.NativeMethodInfoPtr_CreateUninitialized_Private_Static_XorShiftAdd_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr, 100665594);
			XorShiftAdd.NativeMethodInfoPtr_Create_Public_Static_XorShiftAdd_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr, 100665595);
			XorShiftAdd.NativeMethodInfoPtr_Create_Public_Static_XorShiftAdd_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr, 100665596);
			XorShiftAdd.NativeMethodInfoPtr_Create_Public_Static_XorShiftAdd_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr, 100665597);
			XorShiftAdd.NativeMethodInfoPtr_Create_Public_Static_XorShiftAdd_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr, 100665598);
			XorShiftAdd.NativeMethodInfoPtr_Create_Public_Static_XorShiftAdd_IBitGenerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr, 100665599);
			XorShiftAdd.NativeMethodInfoPtr_CreateWithState_Public_Static_XorShiftAdd_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr, 100665600);
			XorShiftAdd.NativeMethodInfoPtr_CreateWithState_Public_Static_XorShiftAdd_UInt32_UInt32_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr, 100665601);
			XorShiftAdd.NativeMethodInfoPtr_Clone_Public_XorShiftAdd_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr, 100665602);
			XorShiftAdd.NativeMethodInfoPtr_CopyStateFrom_Public_Void_XorShiftAdd_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr, 100665603);
			XorShiftAdd.NativeMethodInfoPtr_SaveState_Public_Virtual_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr, 100665604);
			XorShiftAdd.NativeMethodInfoPtr_SaveState_Public_Void_byref_UInt32_byref_UInt32_byref_UInt32_byref_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr, 100665605);
			XorShiftAdd.NativeMethodInfoPtr_RestoreState_Public_Virtual_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr, 100665606);
			XorShiftAdd.NativeMethodInfoPtr_RestoreState_Public_Void_UInt32_UInt32_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr, 100665607);
			XorShiftAdd.NativeMethodInfoPtr_Seed_Public_Virtual_Void_IBitGenerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr, 100665608);
			XorShiftAdd.NativeMethodInfoPtr_MergeSeed_Public_Virtual_Void_IBitGenerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr, 100665609);
			XorShiftAdd.NativeMethodInfoPtr_get_stepBitCount_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr, 100665610);
			XorShiftAdd.NativeMethodInfoPtr_Step_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr, 100665611);
			XorShiftAdd.NativeMethodInfoPtr_Next32_Public_Virtual_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr, 100665612);
			XorShiftAdd.NativeMethodInfoPtr_Next64_Public_Virtual_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr, 100665613);
			XorShiftAdd.NativeMethodInfoPtr_Next64_Public_Virtual_Void_byref_UInt32_byref_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr, 100665614);
			XorShiftAdd.NativeMethodInfoPtr_get_skipAheadMagnitude_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr, 100665615);
			XorShiftAdd.NativeMethodInfoPtr_SkipAhead_Private_Void_UInt32_byref_UInt32_byref_UInt32_byref_UInt32_byref_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr, 100665616);
			XorShiftAdd.NativeMethodInfoPtr_SkipAhead_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr, 100665617);
			XorShiftAdd.NativeMethodInfoPtr_AsSystemRandom_Public_Virtual_Random_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr, 100665618);
			XorShiftAdd.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_XorShiftAdd_XorShiftAdd_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr, 100665619);
			XorShiftAdd.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_XorShiftAdd_XorShiftAdd_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr, 100665620);
			XorShiftAdd.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_XorShiftAdd_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr, 100665621);
			XorShiftAdd.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr, 100665622);
			XorShiftAdd.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr, 100665623);
			XorShiftAdd.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShiftAdd>.NativeClassPtr, 100665624);
		}

		// Token: 0x06000FF0 RID: 4080 RVA: 0x0005F2E0 File Offset: 0x0005D4E0
		public XorShiftAdd(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000FF1 RID: 4081 RVA: 0x00064C44 File Offset: 0x00062E44
		// (set) Token: 0x06000FF2 RID: 4082 RVA: 0x00064C6C File Offset: 0x00062E6C
		public unsafe uint _state0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XorShiftAdd.NativeFieldInfoPtr__state0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XorShiftAdd.NativeFieldInfoPtr__state0)) = value;
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000FF3 RID: 4083 RVA: 0x00064C90 File Offset: 0x00062E90
		// (set) Token: 0x06000FF4 RID: 4084 RVA: 0x00064CB8 File Offset: 0x00062EB8
		public unsafe uint _state1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XorShiftAdd.NativeFieldInfoPtr__state1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XorShiftAdd.NativeFieldInfoPtr__state1)) = value;
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000FF5 RID: 4085 RVA: 0x00064CDC File Offset: 0x00062EDC
		// (set) Token: 0x06000FF6 RID: 4086 RVA: 0x00064D04 File Offset: 0x00062F04
		public unsafe uint _state2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XorShiftAdd.NativeFieldInfoPtr__state2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XorShiftAdd.NativeFieldInfoPtr__state2)) = value;
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000FF7 RID: 4087 RVA: 0x00064D28 File Offset: 0x00062F28
		// (set) Token: 0x06000FF8 RID: 4088 RVA: 0x00064D50 File Offset: 0x00062F50
		public unsafe uint _state3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XorShiftAdd.NativeFieldInfoPtr__state3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XorShiftAdd.NativeFieldInfoPtr__state3)) = value;
			}
		}

		// Token: 0x04000BC5 RID: 3013
		private static readonly IntPtr NativeFieldInfoPtr__state0;

		// Token: 0x04000BC6 RID: 3014
		private static readonly IntPtr NativeFieldInfoPtr__state1;

		// Token: 0x04000BC7 RID: 3015
		private static readonly IntPtr NativeFieldInfoPtr__state2;

		// Token: 0x04000BC8 RID: 3016
		private static readonly IntPtr NativeFieldInfoPtr__state3;

		// Token: 0x04000BC9 RID: 3017
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000BCA RID: 3018
		private static readonly IntPtr NativeMethodInfoPtr_CreateUninitialized_Private_Static_XorShiftAdd_0;

		// Token: 0x04000BCB RID: 3019
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_XorShiftAdd_0;

		// Token: 0x04000BCC RID: 3020
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_XorShiftAdd_Int32_0;

		// Token: 0x04000BCD RID: 3021
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_XorShiftAdd_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000BCE RID: 3022
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_XorShiftAdd_String_0;

		// Token: 0x04000BCF RID: 3023
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_XorShiftAdd_IBitGenerator_0;

		// Token: 0x04000BD0 RID: 3024
		private static readonly IntPtr NativeMethodInfoPtr_CreateWithState_Public_Static_XorShiftAdd_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000BD1 RID: 3025
		private static readonly IntPtr NativeMethodInfoPtr_CreateWithState_Public_Static_XorShiftAdd_UInt32_UInt32_UInt32_UInt32_0;

		// Token: 0x04000BD2 RID: 3026
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_XorShiftAdd_0;

		// Token: 0x04000BD3 RID: 3027
		private static readonly IntPtr NativeMethodInfoPtr_CopyStateFrom_Public_Void_XorShiftAdd_0;

		// Token: 0x04000BD4 RID: 3028
		private static readonly IntPtr NativeMethodInfoPtr_SaveState_Public_Virtual_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000BD5 RID: 3029
		private static readonly IntPtr NativeMethodInfoPtr_SaveState_Public_Void_byref_UInt32_byref_UInt32_byref_UInt32_byref_UInt32_0;

		// Token: 0x04000BD6 RID: 3030
		private static readonly IntPtr NativeMethodInfoPtr_RestoreState_Public_Virtual_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000BD7 RID: 3031
		private static readonly IntPtr NativeMethodInfoPtr_RestoreState_Public_Void_UInt32_UInt32_UInt32_UInt32_0;

		// Token: 0x04000BD8 RID: 3032
		private static readonly IntPtr NativeMethodInfoPtr_Seed_Public_Virtual_Void_IBitGenerator_0;

		// Token: 0x04000BD9 RID: 3033
		private static readonly IntPtr NativeMethodInfoPtr_MergeSeed_Public_Virtual_Void_IBitGenerator_0;

		// Token: 0x04000BDA RID: 3034
		private static readonly IntPtr NativeMethodInfoPtr_get_stepBitCount_Public_Virtual_get_Int32_0;

		// Token: 0x04000BDB RID: 3035
		private static readonly IntPtr NativeMethodInfoPtr_Step_Public_Virtual_Void_0;

		// Token: 0x04000BDC RID: 3036
		private static readonly IntPtr NativeMethodInfoPtr_Next32_Public_Virtual_UInt32_0;

		// Token: 0x04000BDD RID: 3037
		private static readonly IntPtr NativeMethodInfoPtr_Next64_Public_Virtual_UInt64_0;

		// Token: 0x04000BDE RID: 3038
		private static readonly IntPtr NativeMethodInfoPtr_Next64_Public_Virtual_Void_byref_UInt32_byref_UInt32_0;

		// Token: 0x04000BDF RID: 3039
		private static readonly IntPtr NativeMethodInfoPtr_get_skipAheadMagnitude_Public_Virtual_get_Int32_0;

		// Token: 0x04000BE0 RID: 3040
		private static readonly IntPtr NativeMethodInfoPtr_SkipAhead_Private_Void_UInt32_byref_UInt32_byref_UInt32_byref_UInt32_byref_UInt32_0;

		// Token: 0x04000BE1 RID: 3041
		private static readonly IntPtr NativeMethodInfoPtr_SkipAhead_Public_Virtual_Void_0;

		// Token: 0x04000BE2 RID: 3042
		private static readonly IntPtr NativeMethodInfoPtr_AsSystemRandom_Public_Virtual_Random_0;

		// Token: 0x04000BE3 RID: 3043
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_XorShiftAdd_XorShiftAdd_0;

		// Token: 0x04000BE4 RID: 3044
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_XorShiftAdd_XorShiftAdd_0;

		// Token: 0x04000BE5 RID: 3045
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_XorShiftAdd_0;

		// Token: 0x04000BE6 RID: 3046
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000BE7 RID: 3047
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000BE8 RID: 3048
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
