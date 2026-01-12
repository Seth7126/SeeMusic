using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace MakeIt.Random
{
	// Token: 0x02000236 RID: 566
	[Serializable]
	public sealed class XoroShiro128Plus : RandomBase
	{
		// Token: 0x06000F5A RID: 3930 RVA: 0x000610C0 File Offset: 0x0005F2C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986292, XrefRangeEnd = 986293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XoroShiro128Plus()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XoroShiro128Plus>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XoroShiro128Plus.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F5B RID: 3931 RVA: 0x0006110C File Offset: 0x0005F30C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986293, XrefRangeEnd = 986297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XoroShiro128Plus CreateUninitialized()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XoroShiro128Plus.NativeMethodInfoPtr_CreateUninitialized_Private_Static_XoroShiro128Plus_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XoroShiro128Plus>(intPtr3) : null;
		}

		// Token: 0x06000F5C RID: 3932 RVA: 0x00061154 File Offset: 0x0005F354
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986297, XrefRangeEnd = 986301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XoroShiro128Plus Create()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XoroShiro128Plus.NativeMethodInfoPtr_Create_Public_Static_XoroShiro128Plus_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XoroShiro128Plus>(intPtr3) : null;
		}

		// Token: 0x06000F5D RID: 3933 RVA: 0x0006119C File Offset: 0x0005F39C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986301, XrefRangeEnd = 986305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XoroShiro128Plus Create(int seed)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref seed;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XoroShiro128Plus.NativeMethodInfoPtr_Create_Public_Static_XoroShiro128Plus_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XoroShiro128Plus>(intPtr3) : null;
			}
		}

		// Token: 0x06000F5E RID: 3934 RVA: 0x000611F8 File Offset: 0x0005F3F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986305, XrefRangeEnd = 986309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XoroShiro128Plus Create(Il2CppStructArray<int> seed = null)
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XoroShiro128Plus.NativeMethodInfoPtr_Create_Public_Static_XoroShiro128Plus_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XoroShiro128Plus>(intPtr3) : null;
			}
		}

		// Token: 0x06000F5F RID: 3935 RVA: 0x0006126C File Offset: 0x0005F46C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986309, XrefRangeEnd = 986313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XoroShiro128Plus Create(string seed)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(seed);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XoroShiro128Plus.NativeMethodInfoPtr_Create_Public_Static_XoroShiro128Plus_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XoroShiro128Plus>(intPtr3) : null;
			}
		}

		// Token: 0x06000F60 RID: 3936 RVA: 0x000612CC File Offset: 0x0005F4CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986313, XrefRangeEnd = 986317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XoroShiro128Plus Create(IBitGenerator bitGenerator)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bitGenerator);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XoroShiro128Plus.NativeMethodInfoPtr_Create_Public_Static_XoroShiro128Plus_IBitGenerator_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XoroShiro128Plus>(intPtr3) : null;
			}
		}

		// Token: 0x06000F61 RID: 3937 RVA: 0x0006132C File Offset: 0x0005F52C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986317, XrefRangeEnd = 986321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XoroShiro128Plus CreateWithState(Il2CppStructArray<byte> stateArray)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateArray);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XoroShiro128Plus.NativeMethodInfoPtr_CreateWithState_Public_Static_XoroShiro128Plus_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XoroShiro128Plus>(intPtr3) : null;
			}
		}

		// Token: 0x06000F62 RID: 3938 RVA: 0x0006138C File Offset: 0x0005F58C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986321, XrefRangeEnd = 986325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static XoroShiro128Plus CreateWithState(ulong state0, ulong state1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref state0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref state1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XoroShiro128Plus.NativeMethodInfoPtr_CreateWithState_Public_Static_XoroShiro128Plus_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XoroShiro128Plus>(intPtr3) : null;
		}

		// Token: 0x06000F63 RID: 3939 RVA: 0x000613F8 File Offset: 0x0005F5F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986325, XrefRangeEnd = 986329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XoroShiro128Plus Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XoroShiro128Plus.NativeMethodInfoPtr_Clone_Public_XoroShiro128Plus_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XoroShiro128Plus>(intPtr3) : null;
		}

		// Token: 0x06000F64 RID: 3940 RVA: 0x00061450 File Offset: 0x0005F650
		[CallerCount(0)]
		public unsafe void CopyStateFrom(XoroShiro128Plus source)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XoroShiro128Plus.NativeMethodInfoPtr_CopyStateFrom_Public_Void_XoroShiro128Plus_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F65 RID: 3941 RVA: 0x000614AC File Offset: 0x0005F6AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986329, XrefRangeEnd = 986352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Il2CppStructArray<byte> SaveState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XoroShiro128Plus.NativeMethodInfoPtr_SaveState_Public_Virtual_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06000F66 RID: 3942 RVA: 0x00061504 File Offset: 0x0005F704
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XoroShiro128Plus.NativeMethodInfoPtr_SaveState_Public_Void_byref_UInt64_byref_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F67 RID: 3943 RVA: 0x00061570 File Offset: 0x0005F770
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986352, XrefRangeEnd = 986372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void RestoreState(Il2CppStructArray<byte> stateArray)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateArray);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XoroShiro128Plus.NativeMethodInfoPtr_RestoreState_Public_Virtual_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F68 RID: 3944 RVA: 0x000615CC File Offset: 0x0005F7CC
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XoroShiro128Plus.NativeMethodInfoPtr_RestoreState_Public_Void_UInt64_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F69 RID: 3945 RVA: 0x00061634 File Offset: 0x0005F834
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986372, XrefRangeEnd = 986380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Seed(IBitGenerator bitGenerator)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bitGenerator);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XoroShiro128Plus.NativeMethodInfoPtr_Seed_Public_Virtual_Void_IBitGenerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F6A RID: 3946 RVA: 0x00061690 File Offset: 0x0005F890
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986380, XrefRangeEnd = 986388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void MergeSeed(IBitGenerator bitGenerator)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bitGenerator);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XoroShiro128Plus.NativeMethodInfoPtr_MergeSeed_Public_Virtual_Void_IBitGenerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000F6B RID: 3947 RVA: 0x000616EC File Offset: 0x0005F8EC
		public unsafe override int stepBitCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XoroShiro128Plus.NativeMethodInfoPtr_get_stepBitCount_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F6C RID: 3948 RVA: 0x0006173C File Offset: 0x0005F93C
		[CallerCount(0)]
		public unsafe override void Step()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XoroShiro128Plus.NativeMethodInfoPtr_Step_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F6D RID: 3949 RVA: 0x00061780 File Offset: 0x0005F980
		[CallerCount(0)]
		public unsafe override uint Next32()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XoroShiro128Plus.NativeMethodInfoPtr_Next32_Public_Virtual_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F6E RID: 3950 RVA: 0x000617D0 File Offset: 0x0005F9D0
		[CallerCount(0)]
		public unsafe override ulong Next64()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XoroShiro128Plus.NativeMethodInfoPtr_Next64_Public_Virtual_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000F6F RID: 3951 RVA: 0x00061820 File Offset: 0x0005FA20
		public unsafe override int skipAheadMagnitude
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XoroShiro128Plus.NativeMethodInfoPtr_get_skipAheadMagnitude_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F70 RID: 3952 RVA: 0x00061870 File Offset: 0x0005FA70
		[CallerCount(0)]
		public unsafe override void SkipAhead()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XoroShiro128Plus.NativeMethodInfoPtr_SkipAhead_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F71 RID: 3953 RVA: 0x000618B4 File Offset: 0x0005FAB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986388, XrefRangeEnd = 986396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Random AsSystemRandom()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XoroShiro128Plus.NativeMethodInfoPtr_AsSystemRandom_Public_Virtual_Random_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Random>(intPtr3) : null;
		}

		// Token: 0x06000F72 RID: 3954 RVA: 0x0006190C File Offset: 0x0005FB0C
		[CallerCount(0)]
		public unsafe bool Equals(XoroShiro128Plus other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XoroShiro128Plus.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_XoroShiro128Plus_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F73 RID: 3955 RVA: 0x00061974 File Offset: 0x0005FB74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986396, XrefRangeEnd = 986398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XoroShiro128Plus.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F74 RID: 3956 RVA: 0x000619DC File Offset: 0x0005FBDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986398, XrefRangeEnd = 986400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XoroShiro128Plus.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F75 RID: 3957 RVA: 0x00061A2C File Offset: 0x0005FC2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986400, XrefRangeEnd = 986408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XoroShiro128Plus.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000F76 RID: 3958 RVA: 0x00061A77 File Offset: 0x0005FC77
		public static XoroShiro128Plus Create(params int[] seed)
		{
			return XoroShiro128Plus.Create(new Il2CppStructArray<int>(seed));
		}

		// Token: 0x06000F77 RID: 3959 RVA: 0x00061A88 File Offset: 0x0005FC88
		// Note: this type is marked as 'beforefieldinit'.
		static XoroShiro128Plus()
		{
			Il2CppClassPointerStore<XoroShiro128Plus>.NativeClassPtr = IL2CPP.GetIl2CppClass("MakeIt.Random.dll", "MakeIt.Random", "XoroShiro128Plus");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XoroShiro128Plus>.NativeClassPtr);
			XoroShiro128Plus.NativeFieldInfoPtr__state0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XoroShiro128Plus>.NativeClassPtr, "_state0");
			XoroShiro128Plus.NativeFieldInfoPtr__state1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XoroShiro128Plus>.NativeClassPtr, "_state1");
			XoroShiro128Plus.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XoroShiro128Plus>.NativeClassPtr, 100665499);
			XoroShiro128Plus.NativeMethodInfoPtr_CreateUninitialized_Private_Static_XoroShiro128Plus_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XoroShiro128Plus>.NativeClassPtr, 100665500);
			XoroShiro128Plus.NativeMethodInfoPtr_Create_Public_Static_XoroShiro128Plus_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XoroShiro128Plus>.NativeClassPtr, 100665501);
			XoroShiro128Plus.NativeMethodInfoPtr_Create_Public_Static_XoroShiro128Plus_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XoroShiro128Plus>.NativeClassPtr, 100665502);
			XoroShiro128Plus.NativeMethodInfoPtr_Create_Public_Static_XoroShiro128Plus_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XoroShiro128Plus>.NativeClassPtr, 100665503);
			XoroShiro128Plus.NativeMethodInfoPtr_Create_Public_Static_XoroShiro128Plus_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XoroShiro128Plus>.NativeClassPtr, 100665504);
			XoroShiro128Plus.NativeMethodInfoPtr_Create_Public_Static_XoroShiro128Plus_IBitGenerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XoroShiro128Plus>.NativeClassPtr, 100665505);
			XoroShiro128Plus.NativeMethodInfoPtr_CreateWithState_Public_Static_XoroShiro128Plus_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XoroShiro128Plus>.NativeClassPtr, 100665506);
			XoroShiro128Plus.NativeMethodInfoPtr_CreateWithState_Public_Static_XoroShiro128Plus_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XoroShiro128Plus>.NativeClassPtr, 100665507);
			XoroShiro128Plus.NativeMethodInfoPtr_Clone_Public_XoroShiro128Plus_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XoroShiro128Plus>.NativeClassPtr, 100665508);
			XoroShiro128Plus.NativeMethodInfoPtr_CopyStateFrom_Public_Void_XoroShiro128Plus_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XoroShiro128Plus>.NativeClassPtr, 100665509);
			XoroShiro128Plus.NativeMethodInfoPtr_SaveState_Public_Virtual_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XoroShiro128Plus>.NativeClassPtr, 100665510);
			XoroShiro128Plus.NativeMethodInfoPtr_SaveState_Public_Void_byref_UInt64_byref_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XoroShiro128Plus>.NativeClassPtr, 100665511);
			XoroShiro128Plus.NativeMethodInfoPtr_RestoreState_Public_Virtual_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XoroShiro128Plus>.NativeClassPtr, 100665512);
			XoroShiro128Plus.NativeMethodInfoPtr_RestoreState_Public_Void_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XoroShiro128Plus>.NativeClassPtr, 100665513);
			XoroShiro128Plus.NativeMethodInfoPtr_Seed_Public_Virtual_Void_IBitGenerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XoroShiro128Plus>.NativeClassPtr, 100665514);
			XoroShiro128Plus.NativeMethodInfoPtr_MergeSeed_Public_Virtual_Void_IBitGenerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XoroShiro128Plus>.NativeClassPtr, 100665515);
			XoroShiro128Plus.NativeMethodInfoPtr_get_stepBitCount_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XoroShiro128Plus>.NativeClassPtr, 100665516);
			XoroShiro128Plus.NativeMethodInfoPtr_Step_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XoroShiro128Plus>.NativeClassPtr, 100665517);
			XoroShiro128Plus.NativeMethodInfoPtr_Next32_Public_Virtual_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XoroShiro128Plus>.NativeClassPtr, 100665518);
			XoroShiro128Plus.NativeMethodInfoPtr_Next64_Public_Virtual_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XoroShiro128Plus>.NativeClassPtr, 100665519);
			XoroShiro128Plus.NativeMethodInfoPtr_get_skipAheadMagnitude_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XoroShiro128Plus>.NativeClassPtr, 100665520);
			XoroShiro128Plus.NativeMethodInfoPtr_SkipAhead_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XoroShiro128Plus>.NativeClassPtr, 100665521);
			XoroShiro128Plus.NativeMethodInfoPtr_AsSystemRandom_Public_Virtual_Random_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XoroShiro128Plus>.NativeClassPtr, 100665522);
			XoroShiro128Plus.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_XoroShiro128Plus_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XoroShiro128Plus>.NativeClassPtr, 100665523);
			XoroShiro128Plus.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XoroShiro128Plus>.NativeClassPtr, 100665524);
			XoroShiro128Plus.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XoroShiro128Plus>.NativeClassPtr, 100665525);
			XoroShiro128Plus.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XoroShiro128Plus>.NativeClassPtr, 100665526);
		}

		// Token: 0x06000F78 RID: 3960 RVA: 0x0005F2E0 File Offset: 0x0005D4E0
		public XoroShiro128Plus(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000F79 RID: 3961 RVA: 0x00061D10 File Offset: 0x0005FF10
		// (set) Token: 0x06000F7A RID: 3962 RVA: 0x00061D38 File Offset: 0x0005FF38
		public unsafe ulong _state0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XoroShiro128Plus.NativeFieldInfoPtr__state0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XoroShiro128Plus.NativeFieldInfoPtr__state0)) = value;
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000F7B RID: 3963 RVA: 0x00061D5C File Offset: 0x0005FF5C
		// (set) Token: 0x06000F7C RID: 3964 RVA: 0x00061D84 File Offset: 0x0005FF84
		public unsafe ulong _state1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XoroShiro128Plus.NativeFieldInfoPtr__state1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XoroShiro128Plus.NativeFieldInfoPtr__state1)) = value;
			}
		}

		// Token: 0x04000B61 RID: 2913
		private static readonly IntPtr NativeFieldInfoPtr__state0;

		// Token: 0x04000B62 RID: 2914
		private static readonly IntPtr NativeFieldInfoPtr__state1;

		// Token: 0x04000B63 RID: 2915
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000B64 RID: 2916
		private static readonly IntPtr NativeMethodInfoPtr_CreateUninitialized_Private_Static_XoroShiro128Plus_0;

		// Token: 0x04000B65 RID: 2917
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_XoroShiro128Plus_0;

		// Token: 0x04000B66 RID: 2918
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_XoroShiro128Plus_Int32_0;

		// Token: 0x04000B67 RID: 2919
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_XoroShiro128Plus_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000B68 RID: 2920
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_XoroShiro128Plus_String_0;

		// Token: 0x04000B69 RID: 2921
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_XoroShiro128Plus_IBitGenerator_0;

		// Token: 0x04000B6A RID: 2922
		private static readonly IntPtr NativeMethodInfoPtr_CreateWithState_Public_Static_XoroShiro128Plus_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000B6B RID: 2923
		private static readonly IntPtr NativeMethodInfoPtr_CreateWithState_Public_Static_XoroShiro128Plus_UInt64_UInt64_0;

		// Token: 0x04000B6C RID: 2924
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_XoroShiro128Plus_0;

		// Token: 0x04000B6D RID: 2925
		private static readonly IntPtr NativeMethodInfoPtr_CopyStateFrom_Public_Void_XoroShiro128Plus_0;

		// Token: 0x04000B6E RID: 2926
		private static readonly IntPtr NativeMethodInfoPtr_SaveState_Public_Virtual_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000B6F RID: 2927
		private static readonly IntPtr NativeMethodInfoPtr_SaveState_Public_Void_byref_UInt64_byref_UInt64_0;

		// Token: 0x04000B70 RID: 2928
		private static readonly IntPtr NativeMethodInfoPtr_RestoreState_Public_Virtual_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000B71 RID: 2929
		private static readonly IntPtr NativeMethodInfoPtr_RestoreState_Public_Void_UInt64_UInt64_0;

		// Token: 0x04000B72 RID: 2930
		private static readonly IntPtr NativeMethodInfoPtr_Seed_Public_Virtual_Void_IBitGenerator_0;

		// Token: 0x04000B73 RID: 2931
		private static readonly IntPtr NativeMethodInfoPtr_MergeSeed_Public_Virtual_Void_IBitGenerator_0;

		// Token: 0x04000B74 RID: 2932
		private static readonly IntPtr NativeMethodInfoPtr_get_stepBitCount_Public_Virtual_get_Int32_0;

		// Token: 0x04000B75 RID: 2933
		private static readonly IntPtr NativeMethodInfoPtr_Step_Public_Virtual_Void_0;

		// Token: 0x04000B76 RID: 2934
		private static readonly IntPtr NativeMethodInfoPtr_Next32_Public_Virtual_UInt32_0;

		// Token: 0x04000B77 RID: 2935
		private static readonly IntPtr NativeMethodInfoPtr_Next64_Public_Virtual_UInt64_0;

		// Token: 0x04000B78 RID: 2936
		private static readonly IntPtr NativeMethodInfoPtr_get_skipAheadMagnitude_Public_Virtual_get_Int32_0;

		// Token: 0x04000B79 RID: 2937
		private static readonly IntPtr NativeMethodInfoPtr_SkipAhead_Public_Virtual_Void_0;

		// Token: 0x04000B7A RID: 2938
		private static readonly IntPtr NativeMethodInfoPtr_AsSystemRandom_Public_Virtual_Random_0;

		// Token: 0x04000B7B RID: 2939
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_XoroShiro128Plus_0;

		// Token: 0x04000B7C RID: 2940
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000B7D RID: 2941
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000B7E RID: 2942
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
