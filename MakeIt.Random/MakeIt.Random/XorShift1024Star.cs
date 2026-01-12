using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace MakeIt.Random
{
	// Token: 0x02000237 RID: 567
	[Serializable]
	public sealed class XorShift1024Star : RandomBase
	{
		// Token: 0x06000F7D RID: 3965 RVA: 0x00061DA8 File Offset: 0x0005FFA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986408, XrefRangeEnd = 986415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XorShift1024Star()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XorShift1024Star>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift1024Star.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F7E RID: 3966 RVA: 0x00061DF4 File Offset: 0x0005FFF4
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 986423, RefRangeEnd = 986431, XrefRangeStart = 986415, XrefRangeEnd = 986423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XorShift1024Star CreateUninitialized()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift1024Star.NativeMethodInfoPtr_CreateUninitialized_Private_Static_XorShift1024Star_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XorShift1024Star>(intPtr3) : null;
		}

		// Token: 0x06000F7F RID: 3967 RVA: 0x00061E3C File Offset: 0x0006003C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986431, XrefRangeEnd = 986435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XorShift1024Star Create()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift1024Star.NativeMethodInfoPtr_Create_Public_Static_XorShift1024Star_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XorShift1024Star>(intPtr3) : null;
		}

		// Token: 0x06000F80 RID: 3968 RVA: 0x00061E84 File Offset: 0x00060084
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986435, XrefRangeEnd = 986439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XorShift1024Star Create(int seed)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref seed;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift1024Star.NativeMethodInfoPtr_Create_Public_Static_XorShift1024Star_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XorShift1024Star>(intPtr3) : null;
			}
		}

		// Token: 0x06000F81 RID: 3969 RVA: 0x00061EE0 File Offset: 0x000600E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986439, XrefRangeEnd = 986443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XorShift1024Star Create(Il2CppStructArray<int> seed = null)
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift1024Star.NativeMethodInfoPtr_Create_Public_Static_XorShift1024Star_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XorShift1024Star>(intPtr3) : null;
			}
		}

		// Token: 0x06000F82 RID: 3970 RVA: 0x00061F54 File Offset: 0x00060154
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986443, XrefRangeEnd = 986447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XorShift1024Star Create(string seed)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(seed);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift1024Star.NativeMethodInfoPtr_Create_Public_Static_XorShift1024Star_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XorShift1024Star>(intPtr3) : null;
			}
		}

		// Token: 0x06000F83 RID: 3971 RVA: 0x00061FB4 File Offset: 0x000601B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986447, XrefRangeEnd = 986451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XorShift1024Star Create(IBitGenerator bitGenerator)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bitGenerator);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift1024Star.NativeMethodInfoPtr_Create_Public_Static_XorShift1024Star_IBitGenerator_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XorShift1024Star>(intPtr3) : null;
			}
		}

		// Token: 0x06000F84 RID: 3972 RVA: 0x00062014 File Offset: 0x00060214
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986451, XrefRangeEnd = 986455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XorShift1024Star CreateWithState(Il2CppStructArray<byte> stateArray)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateArray);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift1024Star.NativeMethodInfoPtr_CreateWithState_Public_Static_XorShift1024Star_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XorShift1024Star>(intPtr3) : null;
			}
		}

		// Token: 0x06000F85 RID: 3973 RVA: 0x00062074 File Offset: 0x00060274
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986455, XrefRangeEnd = 986460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XorShift1024Star CreateWithState(Il2CppStructArray<ulong> state, int offset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift1024Star.NativeMethodInfoPtr_CreateWithState_Public_Static_XorShift1024Star_Il2CppStructArray_1_UInt64_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XorShift1024Star>(intPtr3) : null;
		}

		// Token: 0x06000F86 RID: 3974 RVA: 0x000620E8 File Offset: 0x000602E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986460, XrefRangeEnd = 986464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XorShift1024Star Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift1024Star.NativeMethodInfoPtr_Clone_Public_XorShift1024Star_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XorShift1024Star>(intPtr3) : null;
		}

		// Token: 0x06000F87 RID: 3975 RVA: 0x00062140 File Offset: 0x00060340
		[CallerCount(0)]
		public unsafe void CopyStateFrom(XorShift1024Star source)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift1024Star.NativeMethodInfoPtr_CopyStateFrom_Public_Void_XorShift1024Star_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F88 RID: 3976 RVA: 0x0006219C File Offset: 0x0006039C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986464, XrefRangeEnd = 986488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Il2CppStructArray<byte> SaveState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift1024Star.NativeMethodInfoPtr_SaveState_Public_Virtual_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06000F89 RID: 3977 RVA: 0x000621F4 File Offset: 0x000603F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986488, XrefRangeEnd = 986495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SaveState(out Il2CppStructArray<ulong> state, out int offset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = 0;
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &offset;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(XorShift1024Star.NativeMethodInfoPtr_SaveState_Public_Void_byref_Il2CppStructArray_1_UInt64_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			state = ((intPtr4 == 0) ? null : new Il2CppStructArray(intPtr4));
		}

		// Token: 0x06000F8A RID: 3978 RVA: 0x00062278 File Offset: 0x00060478
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986495, XrefRangeEnd = 986520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void RestoreState(Il2CppStructArray<byte> stateArray)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateArray);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift1024Star.NativeMethodInfoPtr_RestoreState_Public_Virtual_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F8B RID: 3979 RVA: 0x000622D4 File Offset: 0x000604D4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 986521, RefRangeEnd = 986523, XrefRangeStart = 986520, XrefRangeEnd = 986521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RestoreState(Il2CppStructArray<ulong> state, int offset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift1024Star.NativeMethodInfoPtr_RestoreState_Public_Void_Il2CppStructArray_1_UInt64_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F8C RID: 3980 RVA: 0x00062340 File Offset: 0x00060540
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986523, XrefRangeEnd = 986533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Seed(IBitGenerator bitGenerator)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bitGenerator);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift1024Star.NativeMethodInfoPtr_Seed_Public_Virtual_Void_IBitGenerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F8D RID: 3981 RVA: 0x0006239C File Offset: 0x0006059C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986533, XrefRangeEnd = 986552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void MergeSeed(IBitGenerator bitGenerator)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bitGenerator);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift1024Star.NativeMethodInfoPtr_MergeSeed_Public_Virtual_Void_IBitGenerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000F8E RID: 3982 RVA: 0x000623F8 File Offset: 0x000605F8
		public unsafe override int stepBitCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift1024Star.NativeMethodInfoPtr_get_stepBitCount_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F8F RID: 3983 RVA: 0x00062448 File Offset: 0x00060648
		[CallerCount(0)]
		public unsafe override void Step()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift1024Star.NativeMethodInfoPtr_Step_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F90 RID: 3984 RVA: 0x0006248C File Offset: 0x0006068C
		[CallerCount(0)]
		public unsafe override uint Next32()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift1024Star.NativeMethodInfoPtr_Next32_Public_Virtual_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F91 RID: 3985 RVA: 0x000624DC File Offset: 0x000606DC
		[CallerCount(0)]
		public unsafe override ulong Next64()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift1024Star.NativeMethodInfoPtr_Next64_Public_Virtual_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000F92 RID: 3986 RVA: 0x0006252C File Offset: 0x0006072C
		public unsafe override int skipAheadMagnitude
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift1024Star.NativeMethodInfoPtr_get_skipAheadMagnitude_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F93 RID: 3987 RVA: 0x0006257C File Offset: 0x0006077C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986552, XrefRangeEnd = 986559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SkipAhead()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift1024Star.NativeMethodInfoPtr_SkipAhead_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F94 RID: 3988 RVA: 0x000625C0 File Offset: 0x000607C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986559, XrefRangeEnd = 986567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Random AsSystemRandom()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift1024Star.NativeMethodInfoPtr_AsSystemRandom_Public_Virtual_Random_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Random>(intPtr3) : null;
		}

		// Token: 0x06000F95 RID: 3989 RVA: 0x00062618 File Offset: 0x00060818
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 986572, RefRangeEnd = 986574, XrefRangeStart = 986567, XrefRangeEnd = 986572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(XorShift1024Star lhs, XorShift1024Star rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lhs);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rhs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift1024Star.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_XorShift1024Star_XorShift1024Star_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F96 RID: 3990 RVA: 0x00062688 File Offset: 0x00060888
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 986579, RefRangeEnd = 986581, XrefRangeStart = 986574, XrefRangeEnd = 986579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(XorShift1024Star lhs, XorShift1024Star rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lhs);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rhs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift1024Star.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_XorShift1024Star_XorShift1024Star_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F97 RID: 3991 RVA: 0x000626F8 File Offset: 0x000608F8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 986585, RefRangeEnd = 986587, XrefRangeStart = 986581, XrefRangeEnd = 986585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(XorShift1024Star other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift1024Star.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_XorShift1024Star_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F98 RID: 3992 RVA: 0x00062760 File Offset: 0x00060960
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986587, XrefRangeEnd = 986593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift1024Star.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F99 RID: 3993 RVA: 0x000627C8 File Offset: 0x000609C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986593, XrefRangeEnd = 986595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift1024Star.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F9A RID: 3994 RVA: 0x00062818 File Offset: 0x00060A18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986595, XrefRangeEnd = 986604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XorShift1024Star.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000F9B RID: 3995 RVA: 0x00062863 File Offset: 0x00060A63
		public static XorShift1024Star Create(params int[] seed)
		{
			return XorShift1024Star.Create(new Il2CppStructArray<int>(seed));
		}

		// Token: 0x06000F9C RID: 3996 RVA: 0x00062874 File Offset: 0x00060A74
		// Note: this type is marked as 'beforefieldinit'.
		static XorShift1024Star()
		{
			Il2CppClassPointerStore<XorShift1024Star>.NativeClassPtr = IL2CPP.GetIl2CppClass("MakeIt.Random.dll", "MakeIt.Random", "XorShift1024Star");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XorShift1024Star>.NativeClassPtr);
			XorShift1024Star.NativeFieldInfoPtr__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XorShift1024Star>.NativeClassPtr, "_state");
			XorShift1024Star.NativeFieldInfoPtr__offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XorShift1024Star>.NativeClassPtr, "_offset");
			XorShift1024Star.NativeFieldInfoPtr__jumpTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XorShift1024Star>.NativeClassPtr, "_jumpTable");
			XorShift1024Star.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift1024Star>.NativeClassPtr, 100665527);
			XorShift1024Star.NativeMethodInfoPtr_CreateUninitialized_Private_Static_XorShift1024Star_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift1024Star>.NativeClassPtr, 100665528);
			XorShift1024Star.NativeMethodInfoPtr_Create_Public_Static_XorShift1024Star_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift1024Star>.NativeClassPtr, 100665529);
			XorShift1024Star.NativeMethodInfoPtr_Create_Public_Static_XorShift1024Star_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift1024Star>.NativeClassPtr, 100665530);
			XorShift1024Star.NativeMethodInfoPtr_Create_Public_Static_XorShift1024Star_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift1024Star>.NativeClassPtr, 100665531);
			XorShift1024Star.NativeMethodInfoPtr_Create_Public_Static_XorShift1024Star_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift1024Star>.NativeClassPtr, 100665532);
			XorShift1024Star.NativeMethodInfoPtr_Create_Public_Static_XorShift1024Star_IBitGenerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift1024Star>.NativeClassPtr, 100665533);
			XorShift1024Star.NativeMethodInfoPtr_CreateWithState_Public_Static_XorShift1024Star_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift1024Star>.NativeClassPtr, 100665534);
			XorShift1024Star.NativeMethodInfoPtr_CreateWithState_Public_Static_XorShift1024Star_Il2CppStructArray_1_UInt64_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift1024Star>.NativeClassPtr, 100665535);
			XorShift1024Star.NativeMethodInfoPtr_Clone_Public_XorShift1024Star_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift1024Star>.NativeClassPtr, 100665536);
			XorShift1024Star.NativeMethodInfoPtr_CopyStateFrom_Public_Void_XorShift1024Star_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift1024Star>.NativeClassPtr, 100665537);
			XorShift1024Star.NativeMethodInfoPtr_SaveState_Public_Virtual_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift1024Star>.NativeClassPtr, 100665538);
			XorShift1024Star.NativeMethodInfoPtr_SaveState_Public_Void_byref_Il2CppStructArray_1_UInt64_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift1024Star>.NativeClassPtr, 100665539);
			XorShift1024Star.NativeMethodInfoPtr_RestoreState_Public_Virtual_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift1024Star>.NativeClassPtr, 100665540);
			XorShift1024Star.NativeMethodInfoPtr_RestoreState_Public_Void_Il2CppStructArray_1_UInt64_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift1024Star>.NativeClassPtr, 100665541);
			XorShift1024Star.NativeMethodInfoPtr_Seed_Public_Virtual_Void_IBitGenerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift1024Star>.NativeClassPtr, 100665542);
			XorShift1024Star.NativeMethodInfoPtr_MergeSeed_Public_Virtual_Void_IBitGenerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift1024Star>.NativeClassPtr, 100665543);
			XorShift1024Star.NativeMethodInfoPtr_get_stepBitCount_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift1024Star>.NativeClassPtr, 100665544);
			XorShift1024Star.NativeMethodInfoPtr_Step_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift1024Star>.NativeClassPtr, 100665545);
			XorShift1024Star.NativeMethodInfoPtr_Next32_Public_Virtual_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift1024Star>.NativeClassPtr, 100665546);
			XorShift1024Star.NativeMethodInfoPtr_Next64_Public_Virtual_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift1024Star>.NativeClassPtr, 100665547);
			XorShift1024Star.NativeMethodInfoPtr_get_skipAheadMagnitude_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift1024Star>.NativeClassPtr, 100665548);
			XorShift1024Star.NativeMethodInfoPtr_SkipAhead_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift1024Star>.NativeClassPtr, 100665549);
			XorShift1024Star.NativeMethodInfoPtr_AsSystemRandom_Public_Virtual_Random_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift1024Star>.NativeClassPtr, 100665550);
			XorShift1024Star.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_XorShift1024Star_XorShift1024Star_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift1024Star>.NativeClassPtr, 100665551);
			XorShift1024Star.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_XorShift1024Star_XorShift1024Star_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift1024Star>.NativeClassPtr, 100665552);
			XorShift1024Star.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_XorShift1024Star_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift1024Star>.NativeClassPtr, 100665553);
			XorShift1024Star.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift1024Star>.NativeClassPtr, 100665554);
			XorShift1024Star.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift1024Star>.NativeClassPtr, 100665555);
			XorShift1024Star.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XorShift1024Star>.NativeClassPtr, 100665556);
		}

		// Token: 0x06000F9D RID: 3997 RVA: 0x0005F2E0 File Offset: 0x0005D4E0
		public XorShift1024Star(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000F9E RID: 3998 RVA: 0x00062B38 File Offset: 0x00060D38
		// (set) Token: 0x06000F9F RID: 3999 RVA: 0x00062B6C File Offset: 0x00060D6C
		public unsafe Il2CppStructArray<ulong> _state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XorShift1024Star.NativeFieldInfoPtr__state);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<ulong>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XorShift1024Star.NativeFieldInfoPtr__state), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000FA0 RID: 4000 RVA: 0x00062B94 File Offset: 0x00060D94
		// (set) Token: 0x06000FA1 RID: 4001 RVA: 0x00062BBC File Offset: 0x00060DBC
		public unsafe int _offset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XorShift1024Star.NativeFieldInfoPtr__offset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XorShift1024Star.NativeFieldInfoPtr__offset)) = value;
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000FA2 RID: 4002 RVA: 0x00062BE0 File Offset: 0x00060DE0
		// (set) Token: 0x06000FA3 RID: 4003 RVA: 0x00062C0B File Offset: 0x00060E0B
		public unsafe static Il2CppStructArray<ulong> _jumpTable
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XorShift1024Star.NativeFieldInfoPtr__jumpTable, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<ulong>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XorShift1024Star.NativeFieldInfoPtr__jumpTable, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000B7F RID: 2943
		private static readonly IntPtr NativeFieldInfoPtr__state;

		// Token: 0x04000B80 RID: 2944
		private static readonly IntPtr NativeFieldInfoPtr__offset;

		// Token: 0x04000B81 RID: 2945
		private static readonly IntPtr NativeFieldInfoPtr__jumpTable;

		// Token: 0x04000B82 RID: 2946
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000B83 RID: 2947
		private static readonly IntPtr NativeMethodInfoPtr_CreateUninitialized_Private_Static_XorShift1024Star_0;

		// Token: 0x04000B84 RID: 2948
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_XorShift1024Star_0;

		// Token: 0x04000B85 RID: 2949
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_XorShift1024Star_Int32_0;

		// Token: 0x04000B86 RID: 2950
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_XorShift1024Star_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000B87 RID: 2951
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_XorShift1024Star_String_0;

		// Token: 0x04000B88 RID: 2952
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_XorShift1024Star_IBitGenerator_0;

		// Token: 0x04000B89 RID: 2953
		private static readonly IntPtr NativeMethodInfoPtr_CreateWithState_Public_Static_XorShift1024Star_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000B8A RID: 2954
		private static readonly IntPtr NativeMethodInfoPtr_CreateWithState_Public_Static_XorShift1024Star_Il2CppStructArray_1_UInt64_Int32_0;

		// Token: 0x04000B8B RID: 2955
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_XorShift1024Star_0;

		// Token: 0x04000B8C RID: 2956
		private static readonly IntPtr NativeMethodInfoPtr_CopyStateFrom_Public_Void_XorShift1024Star_0;

		// Token: 0x04000B8D RID: 2957
		private static readonly IntPtr NativeMethodInfoPtr_SaveState_Public_Virtual_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000B8E RID: 2958
		private static readonly IntPtr NativeMethodInfoPtr_SaveState_Public_Void_byref_Il2CppStructArray_1_UInt64_byref_Int32_0;

		// Token: 0x04000B8F RID: 2959
		private static readonly IntPtr NativeMethodInfoPtr_RestoreState_Public_Virtual_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000B90 RID: 2960
		private static readonly IntPtr NativeMethodInfoPtr_RestoreState_Public_Void_Il2CppStructArray_1_UInt64_Int32_0;

		// Token: 0x04000B91 RID: 2961
		private static readonly IntPtr NativeMethodInfoPtr_Seed_Public_Virtual_Void_IBitGenerator_0;

		// Token: 0x04000B92 RID: 2962
		private static readonly IntPtr NativeMethodInfoPtr_MergeSeed_Public_Virtual_Void_IBitGenerator_0;

		// Token: 0x04000B93 RID: 2963
		private static readonly IntPtr NativeMethodInfoPtr_get_stepBitCount_Public_Virtual_get_Int32_0;

		// Token: 0x04000B94 RID: 2964
		private static readonly IntPtr NativeMethodInfoPtr_Step_Public_Virtual_Void_0;

		// Token: 0x04000B95 RID: 2965
		private static readonly IntPtr NativeMethodInfoPtr_Next32_Public_Virtual_UInt32_0;

		// Token: 0x04000B96 RID: 2966
		private static readonly IntPtr NativeMethodInfoPtr_Next64_Public_Virtual_UInt64_0;

		// Token: 0x04000B97 RID: 2967
		private static readonly IntPtr NativeMethodInfoPtr_get_skipAheadMagnitude_Public_Virtual_get_Int32_0;

		// Token: 0x04000B98 RID: 2968
		private static readonly IntPtr NativeMethodInfoPtr_SkipAhead_Public_Virtual_Void_0;

		// Token: 0x04000B99 RID: 2969
		private static readonly IntPtr NativeMethodInfoPtr_AsSystemRandom_Public_Virtual_Random_0;

		// Token: 0x04000B9A RID: 2970
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_XorShift1024Star_XorShift1024Star_0;

		// Token: 0x04000B9B RID: 2971
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_XorShift1024Star_XorShift1024Star_0;

		// Token: 0x04000B9C RID: 2972
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_XorShift1024Star_0;

		// Token: 0x04000B9D RID: 2973
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000B9E RID: 2974
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000B9F RID: 2975
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
