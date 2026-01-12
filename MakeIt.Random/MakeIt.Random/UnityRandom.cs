using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace MakeIt.Random
{
	// Token: 0x02000235 RID: 565
	public sealed class UnityRandom : RandomBase
	{
		// Token: 0x06000F3A RID: 3898 RVA: 0x0006041C File Offset: 0x0005E61C
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityRandom()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityRandom>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityRandom.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F3B RID: 3899 RVA: 0x00060468 File Offset: 0x0005E668
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986164, XrefRangeEnd = 986168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnityRandom CreateUninitialized()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityRandom.NativeMethodInfoPtr_CreateUninitialized_Private_Static_UnityRandom_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityRandom>(intPtr3) : null;
		}

		// Token: 0x06000F3C RID: 3900 RVA: 0x000604B0 File Offset: 0x0005E6B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986168, XrefRangeEnd = 986172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnityRandom Create()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityRandom.NativeMethodInfoPtr_Create_Public_Static_UnityRandom_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityRandom>(intPtr3) : null;
		}

		// Token: 0x06000F3D RID: 3901 RVA: 0x000604F8 File Offset: 0x0005E6F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986172, XrefRangeEnd = 986176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnityRandom Create(int seed)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref seed;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityRandom.NativeMethodInfoPtr_Create_Public_Static_UnityRandom_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityRandom>(intPtr3) : null;
			}
		}

		// Token: 0x06000F3E RID: 3902 RVA: 0x00060554 File Offset: 0x0005E754
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986176, XrefRangeEnd = 986180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnityRandom Create(Il2CppStructArray<int> seed = null)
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityRandom.NativeMethodInfoPtr_Create_Public_Static_UnityRandom_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityRandom>(intPtr3) : null;
			}
		}

		// Token: 0x06000F3F RID: 3903 RVA: 0x000605C8 File Offset: 0x0005E7C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986180, XrefRangeEnd = 986184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnityRandom Create(string seed)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(seed);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityRandom.NativeMethodInfoPtr_Create_Public_Static_UnityRandom_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityRandom>(intPtr3) : null;
			}
		}

		// Token: 0x06000F40 RID: 3904 RVA: 0x00060628 File Offset: 0x0005E828
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986184, XrefRangeEnd = 986188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnityRandom Create(IBitGenerator bitGenerator)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bitGenerator);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityRandom.NativeMethodInfoPtr_Create_Public_Static_UnityRandom_IBitGenerator_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityRandom>(intPtr3) : null;
			}
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x00060688 File Offset: 0x0005E888
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986188, XrefRangeEnd = 986192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnityRandom CreateWithState(Il2CppStructArray<byte> stateArray)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateArray);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityRandom.NativeMethodInfoPtr_CreateWithState_Public_Static_UnityRandom_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityRandom>(intPtr3) : null;
			}
		}

		// Token: 0x06000F42 RID: 3906 RVA: 0x000606E8 File Offset: 0x0005E8E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986192, XrefRangeEnd = 986197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnityRandom CreateWithState(global::UnityEngine.Random.State state)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityRandom.NativeMethodInfoPtr_CreateWithState_Public_Static_UnityRandom_State_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityRandom>(intPtr3) : null;
			}
		}

		// Token: 0x06000F43 RID: 3907 RVA: 0x00060744 File Offset: 0x0005E944
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityRandom Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityRandom.NativeMethodInfoPtr_Clone_Public_UnityRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityRandom>(intPtr3) : null;
		}

		// Token: 0x06000F44 RID: 3908 RVA: 0x0006079C File Offset: 0x0005E99C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyStateFrom(UnityRandom source)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityRandom.NativeMethodInfoPtr_CopyStateFrom_Public_Void_UnityRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F45 RID: 3909 RVA: 0x000607F8 File Offset: 0x0005E9F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986197, XrefRangeEnd = 986216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Il2CppStructArray<byte> SaveState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityRandom.NativeMethodInfoPtr_SaveState_Public_Virtual_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06000F46 RID: 3910 RVA: 0x00060850 File Offset: 0x0005EA50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986216, XrefRangeEnd = 986217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SaveState(out global::UnityEngine.Random.State state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityRandom.NativeMethodInfoPtr_SaveState_Public_Void_byref_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F47 RID: 3911 RVA: 0x000608A8 File Offset: 0x0005EAA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986217, XrefRangeEnd = 986236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void RestoreState(Il2CppStructArray<byte> stateArray)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateArray);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityRandom.NativeMethodInfoPtr_RestoreState_Public_Virtual_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F48 RID: 3912 RVA: 0x00060904 File Offset: 0x0005EB04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986236, XrefRangeEnd = 986237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RestoreState(global::UnityEngine.Random.State state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityRandom.NativeMethodInfoPtr_RestoreState_Public_Void_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F49 RID: 3913 RVA: 0x00060958 File Offset: 0x0005EB58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986237, XrefRangeEnd = 986238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Seed(int seed)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref seed;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityRandom.NativeMethodInfoPtr_Seed_Public_Virtual_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F4A RID: 3914 RVA: 0x000609AC File Offset: 0x0005EBAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986238, XrefRangeEnd = 986243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Seed(IBitGenerator bitGenerator)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bitGenerator);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityRandom.NativeMethodInfoPtr_Seed_Public_Virtual_Void_IBitGenerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F4B RID: 3915 RVA: 0x00060A08 File Offset: 0x0005EC08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986243, XrefRangeEnd = 986254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void MergeSeed(IBitGenerator bitGenerator)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bitGenerator);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityRandom.NativeMethodInfoPtr_MergeSeed_Public_Virtual_Void_IBitGenerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000F4C RID: 3916 RVA: 0x00060A64 File Offset: 0x0005EC64
		public unsafe override int stepBitCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityRandom.NativeMethodInfoPtr_get_stepBitCount_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F4D RID: 3917 RVA: 0x00060AB4 File Offset: 0x0005ECB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986254, XrefRangeEnd = 986255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Step()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityRandom.NativeMethodInfoPtr_Step_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F4E RID: 3918 RVA: 0x00060AF8 File Offset: 0x0005ECF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986255, XrefRangeEnd = 986257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override uint Next32()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityRandom.NativeMethodInfoPtr_Next32_Public_Virtual_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F4F RID: 3919 RVA: 0x00060B48 File Offset: 0x0005ED48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986257, XrefRangeEnd = 986260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override ulong Next64()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityRandom.NativeMethodInfoPtr_Next64_Public_Virtual_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F50 RID: 3920 RVA: 0x00060B98 File Offset: 0x0005ED98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986260, XrefRangeEnd = 986268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override global::Il2CppSystem.Random AsSystemRandom()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityRandom.NativeMethodInfoPtr_AsSystemRandom_Public_Virtual_Random_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Random>(intPtr3) : null;
		}

		// Token: 0x06000F51 RID: 3921 RVA: 0x00060BF0 File Offset: 0x0005EDF0
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 986270, RefRangeEnd = 986278, XrefRangeStart = 986268, XrefRangeEnd = 986270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(UnityRandom lhs, UnityRandom rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lhs);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rhs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityRandom.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_UnityRandom_UnityRandom_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F52 RID: 3922 RVA: 0x00060C60 File Offset: 0x0005EE60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986278, XrefRangeEnd = 986280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(UnityRandom lhs, UnityRandom rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lhs);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rhs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityRandom.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_UnityRandom_UnityRandom_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F53 RID: 3923 RVA: 0x00060CD0 File Offset: 0x0005EED0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986280, XrefRangeEnd = 986282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(UnityRandom other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityRandom.NativeMethodInfoPtr_Equals_Public_Boolean_UnityRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F54 RID: 3924 RVA: 0x00060D38 File Offset: 0x0005EF38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986282, XrefRangeEnd = 986286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(global::Il2CppSystem.Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityRandom.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F55 RID: 3925 RVA: 0x00060DA0 File Offset: 0x0005EFA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityRandom.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F56 RID: 3926 RVA: 0x00060DF0 File Offset: 0x0005EFF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986286, XrefRangeEnd = 986292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityRandom.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000F57 RID: 3927 RVA: 0x00060E3B File Offset: 0x0005F03B
		public static UnityRandom Create(params int[] seed)
		{
			return UnityRandom.Create(new Il2CppStructArray<int>(seed));
		}

		// Token: 0x06000F58 RID: 3928 RVA: 0x00060E4C File Offset: 0x0005F04C
		// Note: this type is marked as 'beforefieldinit'.
		static UnityRandom()
		{
			Il2CppClassPointerStore<UnityRandom>.NativeClassPtr = IL2CPP.GetIl2CppClass("MakeIt.Random.dll", "MakeIt.Random", "UnityRandom");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityRandom>.NativeClassPtr);
			UnityRandom.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityRandom>.NativeClassPtr, 100665470);
			UnityRandom.NativeMethodInfoPtr_CreateUninitialized_Private_Static_UnityRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityRandom>.NativeClassPtr, 100665471);
			UnityRandom.NativeMethodInfoPtr_Create_Public_Static_UnityRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityRandom>.NativeClassPtr, 100665472);
			UnityRandom.NativeMethodInfoPtr_Create_Public_Static_UnityRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityRandom>.NativeClassPtr, 100665473);
			UnityRandom.NativeMethodInfoPtr_Create_Public_Static_UnityRandom_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityRandom>.NativeClassPtr, 100665474);
			UnityRandom.NativeMethodInfoPtr_Create_Public_Static_UnityRandom_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityRandom>.NativeClassPtr, 100665475);
			UnityRandom.NativeMethodInfoPtr_Create_Public_Static_UnityRandom_IBitGenerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityRandom>.NativeClassPtr, 100665476);
			UnityRandom.NativeMethodInfoPtr_CreateWithState_Public_Static_UnityRandom_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityRandom>.NativeClassPtr, 100665477);
			UnityRandom.NativeMethodInfoPtr_CreateWithState_Public_Static_UnityRandom_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityRandom>.NativeClassPtr, 100665478);
			UnityRandom.NativeMethodInfoPtr_Clone_Public_UnityRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityRandom>.NativeClassPtr, 100665479);
			UnityRandom.NativeMethodInfoPtr_CopyStateFrom_Public_Void_UnityRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityRandom>.NativeClassPtr, 100665480);
			UnityRandom.NativeMethodInfoPtr_SaveState_Public_Virtual_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityRandom>.NativeClassPtr, 100665481);
			UnityRandom.NativeMethodInfoPtr_SaveState_Public_Void_byref_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityRandom>.NativeClassPtr, 100665482);
			UnityRandom.NativeMethodInfoPtr_RestoreState_Public_Virtual_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityRandom>.NativeClassPtr, 100665483);
			UnityRandom.NativeMethodInfoPtr_RestoreState_Public_Void_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityRandom>.NativeClassPtr, 100665484);
			UnityRandom.NativeMethodInfoPtr_Seed_Public_Virtual_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityRandom>.NativeClassPtr, 100665485);
			UnityRandom.NativeMethodInfoPtr_Seed_Public_Virtual_Void_IBitGenerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityRandom>.NativeClassPtr, 100665486);
			UnityRandom.NativeMethodInfoPtr_MergeSeed_Public_Virtual_Void_IBitGenerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityRandom>.NativeClassPtr, 100665487);
			UnityRandom.NativeMethodInfoPtr_get_stepBitCount_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityRandom>.NativeClassPtr, 100665488);
			UnityRandom.NativeMethodInfoPtr_Step_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityRandom>.NativeClassPtr, 100665489);
			UnityRandom.NativeMethodInfoPtr_Next32_Public_Virtual_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityRandom>.NativeClassPtr, 100665490);
			UnityRandom.NativeMethodInfoPtr_Next64_Public_Virtual_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityRandom>.NativeClassPtr, 100665491);
			UnityRandom.NativeMethodInfoPtr_AsSystemRandom_Public_Virtual_Random_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityRandom>.NativeClassPtr, 100665492);
			UnityRandom.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_UnityRandom_UnityRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityRandom>.NativeClassPtr, 100665493);
			UnityRandom.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_UnityRandom_UnityRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityRandom>.NativeClassPtr, 100665494);
			UnityRandom.NativeMethodInfoPtr_Equals_Public_Boolean_UnityRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityRandom>.NativeClassPtr, 100665495);
			UnityRandom.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityRandom>.NativeClassPtr, 100665496);
			UnityRandom.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityRandom>.NativeClassPtr, 100665497);
			UnityRandom.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityRandom>.NativeClassPtr, 100665498);
		}

		// Token: 0x06000F59 RID: 3929 RVA: 0x0005F2E0 File Offset: 0x0005D4E0
		public UnityRandom(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000B44 RID: 2884
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000B45 RID: 2885
		private static readonly IntPtr NativeMethodInfoPtr_CreateUninitialized_Private_Static_UnityRandom_0;

		// Token: 0x04000B46 RID: 2886
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_UnityRandom_0;

		// Token: 0x04000B47 RID: 2887
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_UnityRandom_Int32_0;

		// Token: 0x04000B48 RID: 2888
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_UnityRandom_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000B49 RID: 2889
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_UnityRandom_String_0;

		// Token: 0x04000B4A RID: 2890
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_UnityRandom_IBitGenerator_0;

		// Token: 0x04000B4B RID: 2891
		private static readonly IntPtr NativeMethodInfoPtr_CreateWithState_Public_Static_UnityRandom_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000B4C RID: 2892
		private static readonly IntPtr NativeMethodInfoPtr_CreateWithState_Public_Static_UnityRandom_State_0;

		// Token: 0x04000B4D RID: 2893
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_UnityRandom_0;

		// Token: 0x04000B4E RID: 2894
		private static readonly IntPtr NativeMethodInfoPtr_CopyStateFrom_Public_Void_UnityRandom_0;

		// Token: 0x04000B4F RID: 2895
		private static readonly IntPtr NativeMethodInfoPtr_SaveState_Public_Virtual_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000B50 RID: 2896
		private static readonly IntPtr NativeMethodInfoPtr_SaveState_Public_Void_byref_State_0;

		// Token: 0x04000B51 RID: 2897
		private static readonly IntPtr NativeMethodInfoPtr_RestoreState_Public_Virtual_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000B52 RID: 2898
		private static readonly IntPtr NativeMethodInfoPtr_RestoreState_Public_Void_State_0;

		// Token: 0x04000B53 RID: 2899
		private static readonly IntPtr NativeMethodInfoPtr_Seed_Public_Virtual_Void_Int32_0;

		// Token: 0x04000B54 RID: 2900
		private static readonly IntPtr NativeMethodInfoPtr_Seed_Public_Virtual_Void_IBitGenerator_0;

		// Token: 0x04000B55 RID: 2901
		private static readonly IntPtr NativeMethodInfoPtr_MergeSeed_Public_Virtual_Void_IBitGenerator_0;

		// Token: 0x04000B56 RID: 2902
		private static readonly IntPtr NativeMethodInfoPtr_get_stepBitCount_Public_Virtual_get_Int32_0;

		// Token: 0x04000B57 RID: 2903
		private static readonly IntPtr NativeMethodInfoPtr_Step_Public_Virtual_Void_0;

		// Token: 0x04000B58 RID: 2904
		private static readonly IntPtr NativeMethodInfoPtr_Next32_Public_Virtual_UInt32_0;

		// Token: 0x04000B59 RID: 2905
		private static readonly IntPtr NativeMethodInfoPtr_Next64_Public_Virtual_UInt64_0;

		// Token: 0x04000B5A RID: 2906
		private static readonly IntPtr NativeMethodInfoPtr_AsSystemRandom_Public_Virtual_Random_0;

		// Token: 0x04000B5B RID: 2907
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_UnityRandom_UnityRandom_0;

		// Token: 0x04000B5C RID: 2908
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_UnityRandom_UnityRandom_0;

		// Token: 0x04000B5D RID: 2909
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Boolean_UnityRandom_0;

		// Token: 0x04000B5E RID: 2910
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000B5F RID: 2911
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000B60 RID: 2912
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
