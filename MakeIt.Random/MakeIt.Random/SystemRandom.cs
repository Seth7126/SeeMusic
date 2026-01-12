using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace MakeIt.Random
{
	// Token: 0x02000233 RID: 563
	[Serializable]
	public sealed class SystemRandom : RandomBase
	{
		// Token: 0x06000F0D RID: 3853 RVA: 0x0005F338 File Offset: 0x0005D538
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SystemRandom()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SystemRandom>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemRandom.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F0E RID: 3854 RVA: 0x0005F384 File Offset: 0x0005D584
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985960, XrefRangeEnd = 985964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SystemRandom CreateUninitialized()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemRandom.NativeMethodInfoPtr_CreateUninitialized_Private_Static_SystemRandom_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SystemRandom>(intPtr3) : null;
		}

		// Token: 0x06000F0F RID: 3855 RVA: 0x0005F3CC File Offset: 0x0005D5CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985964, XrefRangeEnd = 985968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SystemRandom Create()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemRandom.NativeMethodInfoPtr_Create_Public_Static_SystemRandom_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SystemRandom>(intPtr3) : null;
		}

		// Token: 0x06000F10 RID: 3856 RVA: 0x0005F414 File Offset: 0x0005D614
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985968, XrefRangeEnd = 985972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SystemRandom Create(int seed)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref seed;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemRandom.NativeMethodInfoPtr_Create_Public_Static_SystemRandom_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SystemRandom>(intPtr3) : null;
			}
		}

		// Token: 0x06000F11 RID: 3857 RVA: 0x0005F470 File Offset: 0x0005D670
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985972, XrefRangeEnd = 985976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SystemRandom Create(Il2CppStructArray<int> seed = null)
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemRandom.NativeMethodInfoPtr_Create_Public_Static_SystemRandom_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SystemRandom>(intPtr3) : null;
			}
		}

		// Token: 0x06000F12 RID: 3858 RVA: 0x0005F4E4 File Offset: 0x0005D6E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985976, XrefRangeEnd = 985980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SystemRandom Create(string seed)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(seed);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemRandom.NativeMethodInfoPtr_Create_Public_Static_SystemRandom_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SystemRandom>(intPtr3) : null;
			}
		}

		// Token: 0x06000F13 RID: 3859 RVA: 0x0005F544 File Offset: 0x0005D744
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985980, XrefRangeEnd = 985984, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SystemRandom Create(IBitGenerator bitGenerator)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bitGenerator);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemRandom.NativeMethodInfoPtr_Create_Public_Static_SystemRandom_IBitGenerator_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SystemRandom>(intPtr3) : null;
			}
		}

		// Token: 0x06000F14 RID: 3860 RVA: 0x0005F5A4 File Offset: 0x0005D7A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985984, XrefRangeEnd = 985988, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SystemRandom CreateWithState(Il2CppStructArray<byte> stateArray)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateArray);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemRandom.NativeMethodInfoPtr_CreateWithState_Public_Static_SystemRandom_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SystemRandom>(intPtr3) : null;
			}
		}

		// Token: 0x06000F15 RID: 3861 RVA: 0x0005F604 File Offset: 0x0005D804
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985988, XrefRangeEnd = 985993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SystemRandom Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemRandom.NativeMethodInfoPtr_Clone_Public_SystemRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SystemRandom>(intPtr3) : null;
		}

		// Token: 0x06000F16 RID: 3862 RVA: 0x0005F65C File Offset: 0x0005D85C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 986014, RefRangeEnd = 986015, XrefRangeStart = 985993, XrefRangeEnd = 986014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyStateFrom(SystemRandom source)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemRandom.NativeMethodInfoPtr_CopyStateFrom_Public_Void_SystemRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F17 RID: 3863 RVA: 0x0005F6B8 File Offset: 0x0005D8B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986015, XrefRangeEnd = 986030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Il2CppStructArray<byte> SaveState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemRandom.NativeMethodInfoPtr_SaveState_Public_Virtual_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06000F18 RID: 3864 RVA: 0x0005F710 File Offset: 0x0005D910
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986030, XrefRangeEnd = 986050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void RestoreState(Il2CppStructArray<byte> stateArray)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateArray);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemRandom.NativeMethodInfoPtr_RestoreState_Public_Virtual_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F19 RID: 3865 RVA: 0x0005F76C File Offset: 0x0005D96C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986050, XrefRangeEnd = 986056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Seed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemRandom.NativeMethodInfoPtr_Seed_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F1A RID: 3866 RVA: 0x0005F7B0 File Offset: 0x0005D9B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986056, XrefRangeEnd = 986062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Seed(int seed)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref seed;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemRandom.NativeMethodInfoPtr_Seed_Public_Virtual_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F1B RID: 3867 RVA: 0x0005F804 File Offset: 0x0005DA04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986062, XrefRangeEnd = 986071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Seed(IBitGenerator bitGenerator)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bitGenerator);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemRandom.NativeMethodInfoPtr_Seed_Public_Virtual_Void_IBitGenerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F1C RID: 3868 RVA: 0x0005F860 File Offset: 0x0005DA60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986071, XrefRangeEnd = 986076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void MergeSeed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemRandom.NativeMethodInfoPtr_MergeSeed_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F1D RID: 3869 RVA: 0x0005F8A4 File Offset: 0x0005DAA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986076, XrefRangeEnd = 986081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void MergeSeed(int seed)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref seed;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemRandom.NativeMethodInfoPtr_MergeSeed_Public_Virtual_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F1E RID: 3870 RVA: 0x0005F8F8 File Offset: 0x0005DAF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986081, XrefRangeEnd = 986090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void MergeSeed(IBitGenerator bitGenerator)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bitGenerator);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemRandom.NativeMethodInfoPtr_MergeSeed_Public_Virtual_Void_IBitGenerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000F1F RID: 3871 RVA: 0x0005F954 File Offset: 0x0005DB54
		public unsafe override int stepBitCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemRandom.NativeMethodInfoPtr_get_stepBitCount_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F20 RID: 3872 RVA: 0x0005F9A4 File Offset: 0x0005DBA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986090, XrefRangeEnd = 986091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Step()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemRandom.NativeMethodInfoPtr_Step_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F21 RID: 3873 RVA: 0x0005F9E8 File Offset: 0x0005DBE8
		[CallerCount(0)]
		public unsafe override uint Next32()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemRandom.NativeMethodInfoPtr_Next32_Public_Virtual_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F22 RID: 3874 RVA: 0x0005FA38 File Offset: 0x0005DC38
		[CallerCount(0)]
		public unsafe override ulong Next64()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemRandom.NativeMethodInfoPtr_Next64_Public_Virtual_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F23 RID: 3875 RVA: 0x0005FA88 File Offset: 0x0005DC88
		[CallerCount(55)]
		[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Random AsSystemRandom()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemRandom.NativeMethodInfoPtr_AsSystemRandom_Public_Virtual_Random_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Random>(intPtr3) : null;
		}

		// Token: 0x06000F24 RID: 3876 RVA: 0x0005FAE0 File Offset: 0x0005DCE0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 986096, RefRangeEnd = 986100, XrefRangeStart = 986091, XrefRangeEnd = 986096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(SystemRandom lhs, SystemRandom rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lhs);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rhs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemRandom.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_SystemRandom_SystemRandom_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F25 RID: 3877 RVA: 0x0005FB50 File Offset: 0x0005DD50
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 986102, RefRangeEnd = 986107, XrefRangeStart = 986100, XrefRangeEnd = 986102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(SystemRandom lhs, SystemRandom rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lhs);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rhs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemRandom.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_SystemRandom_SystemRandom_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F26 RID: 3878 RVA: 0x0005FBC0 File Offset: 0x0005DDC0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 986115, RefRangeEnd = 986121, XrefRangeStart = 986107, XrefRangeEnd = 986115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(SystemRandom other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemRandom.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_SystemRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F27 RID: 3879 RVA: 0x0005FC28 File Offset: 0x0005DE28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986121, XrefRangeEnd = 986138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(Random other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemRandom.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Random_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F28 RID: 3880 RVA: 0x0005FC90 File Offset: 0x0005DE90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986138, XrefRangeEnd = 986141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemRandom.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F29 RID: 3881 RVA: 0x0005FCF8 File Offset: 0x0005DEF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986141, XrefRangeEnd = 986143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemRandom.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F2A RID: 3882 RVA: 0x0005FD48 File Offset: 0x0005DF48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 986143, XrefRangeEnd = 986149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemRandom.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000F2B RID: 3883 RVA: 0x0005FD93 File Offset: 0x0005DF93
		public static SystemRandom Create(params int[] seed)
		{
			return SystemRandom.Create(new Il2CppStructArray<int>(seed));
		}

		// Token: 0x06000F2C RID: 3884 RVA: 0x0005FDA4 File Offset: 0x0005DFA4
		// Note: this type is marked as 'beforefieldinit'.
		static SystemRandom()
		{
			Il2CppClassPointerStore<SystemRandom>.NativeClassPtr = IL2CPP.GetIl2CppClass("MakeIt.Random.dll", "MakeIt.Random", "SystemRandom");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SystemRandom>.NativeClassPtr);
			SystemRandom.NativeFieldInfoPtr__random = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SystemRandom>.NativeClassPtr, "_random");
			SystemRandom.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemRandom>.NativeClassPtr, 100665434);
			SystemRandom.NativeMethodInfoPtr_CreateUninitialized_Private_Static_SystemRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemRandom>.NativeClassPtr, 100665435);
			SystemRandom.NativeMethodInfoPtr_Create_Public_Static_SystemRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemRandom>.NativeClassPtr, 100665436);
			SystemRandom.NativeMethodInfoPtr_Create_Public_Static_SystemRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemRandom>.NativeClassPtr, 100665437);
			SystemRandom.NativeMethodInfoPtr_Create_Public_Static_SystemRandom_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemRandom>.NativeClassPtr, 100665438);
			SystemRandom.NativeMethodInfoPtr_Create_Public_Static_SystemRandom_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemRandom>.NativeClassPtr, 100665439);
			SystemRandom.NativeMethodInfoPtr_Create_Public_Static_SystemRandom_IBitGenerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemRandom>.NativeClassPtr, 100665440);
			SystemRandom.NativeMethodInfoPtr_CreateWithState_Public_Static_SystemRandom_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemRandom>.NativeClassPtr, 100665441);
			SystemRandom.NativeMethodInfoPtr_Clone_Public_SystemRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemRandom>.NativeClassPtr, 100665442);
			SystemRandom.NativeMethodInfoPtr_CopyStateFrom_Public_Void_SystemRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemRandom>.NativeClassPtr, 100665443);
			SystemRandom.NativeMethodInfoPtr_SaveState_Public_Virtual_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemRandom>.NativeClassPtr, 100665444);
			SystemRandom.NativeMethodInfoPtr_RestoreState_Public_Virtual_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemRandom>.NativeClassPtr, 100665445);
			SystemRandom.NativeMethodInfoPtr_Seed_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemRandom>.NativeClassPtr, 100665446);
			SystemRandom.NativeMethodInfoPtr_Seed_Public_Virtual_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemRandom>.NativeClassPtr, 100665447);
			SystemRandom.NativeMethodInfoPtr_Seed_Public_Virtual_Void_IBitGenerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemRandom>.NativeClassPtr, 100665448);
			SystemRandom.NativeMethodInfoPtr_MergeSeed_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemRandom>.NativeClassPtr, 100665449);
			SystemRandom.NativeMethodInfoPtr_MergeSeed_Public_Virtual_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemRandom>.NativeClassPtr, 100665450);
			SystemRandom.NativeMethodInfoPtr_MergeSeed_Public_Virtual_Void_IBitGenerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemRandom>.NativeClassPtr, 100665451);
			SystemRandom.NativeMethodInfoPtr_get_stepBitCount_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemRandom>.NativeClassPtr, 100665452);
			SystemRandom.NativeMethodInfoPtr_Step_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemRandom>.NativeClassPtr, 100665453);
			SystemRandom.NativeMethodInfoPtr_Next32_Public_Virtual_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemRandom>.NativeClassPtr, 100665454);
			SystemRandom.NativeMethodInfoPtr_Next64_Public_Virtual_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemRandom>.NativeClassPtr, 100665455);
			SystemRandom.NativeMethodInfoPtr_AsSystemRandom_Public_Virtual_Random_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemRandom>.NativeClassPtr, 100665456);
			SystemRandom.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_SystemRandom_SystemRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemRandom>.NativeClassPtr, 100665457);
			SystemRandom.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_SystemRandom_SystemRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemRandom>.NativeClassPtr, 100665458);
			SystemRandom.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_SystemRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemRandom>.NativeClassPtr, 100665459);
			SystemRandom.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Random_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemRandom>.NativeClassPtr, 100665460);
			SystemRandom.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemRandom>.NativeClassPtr, 100665461);
			SystemRandom.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemRandom>.NativeClassPtr, 100665462);
			SystemRandom.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemRandom>.NativeClassPtr, 100665463);
		}

		// Token: 0x06000F2D RID: 3885 RVA: 0x0005F2E0 File Offset: 0x0005D4E0
		public SystemRandom(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000F2E RID: 3886 RVA: 0x00060040 File Offset: 0x0005E240
		// (set) Token: 0x06000F2F RID: 3887 RVA: 0x00060074 File Offset: 0x0005E274
		public unsafe Random _random
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SystemRandom.NativeFieldInfoPtr__random);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Random>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SystemRandom.NativeFieldInfoPtr__random), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000B1E RID: 2846
		private static readonly IntPtr NativeFieldInfoPtr__random;

		// Token: 0x04000B1F RID: 2847
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000B20 RID: 2848
		private static readonly IntPtr NativeMethodInfoPtr_CreateUninitialized_Private_Static_SystemRandom_0;

		// Token: 0x04000B21 RID: 2849
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_SystemRandom_0;

		// Token: 0x04000B22 RID: 2850
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_SystemRandom_Int32_0;

		// Token: 0x04000B23 RID: 2851
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_SystemRandom_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000B24 RID: 2852
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_SystemRandom_String_0;

		// Token: 0x04000B25 RID: 2853
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_SystemRandom_IBitGenerator_0;

		// Token: 0x04000B26 RID: 2854
		private static readonly IntPtr NativeMethodInfoPtr_CreateWithState_Public_Static_SystemRandom_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000B27 RID: 2855
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_SystemRandom_0;

		// Token: 0x04000B28 RID: 2856
		private static readonly IntPtr NativeMethodInfoPtr_CopyStateFrom_Public_Void_SystemRandom_0;

		// Token: 0x04000B29 RID: 2857
		private static readonly IntPtr NativeMethodInfoPtr_SaveState_Public_Virtual_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000B2A RID: 2858
		private static readonly IntPtr NativeMethodInfoPtr_RestoreState_Public_Virtual_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000B2B RID: 2859
		private static readonly IntPtr NativeMethodInfoPtr_Seed_Public_Virtual_Void_0;

		// Token: 0x04000B2C RID: 2860
		private static readonly IntPtr NativeMethodInfoPtr_Seed_Public_Virtual_Void_Int32_0;

		// Token: 0x04000B2D RID: 2861
		private static readonly IntPtr NativeMethodInfoPtr_Seed_Public_Virtual_Void_IBitGenerator_0;

		// Token: 0x04000B2E RID: 2862
		private static readonly IntPtr NativeMethodInfoPtr_MergeSeed_Public_Virtual_Void_0;

		// Token: 0x04000B2F RID: 2863
		private static readonly IntPtr NativeMethodInfoPtr_MergeSeed_Public_Virtual_Void_Int32_0;

		// Token: 0x04000B30 RID: 2864
		private static readonly IntPtr NativeMethodInfoPtr_MergeSeed_Public_Virtual_Void_IBitGenerator_0;

		// Token: 0x04000B31 RID: 2865
		private static readonly IntPtr NativeMethodInfoPtr_get_stepBitCount_Public_Virtual_get_Int32_0;

		// Token: 0x04000B32 RID: 2866
		private static readonly IntPtr NativeMethodInfoPtr_Step_Public_Virtual_Void_0;

		// Token: 0x04000B33 RID: 2867
		private static readonly IntPtr NativeMethodInfoPtr_Next32_Public_Virtual_UInt32_0;

		// Token: 0x04000B34 RID: 2868
		private static readonly IntPtr NativeMethodInfoPtr_Next64_Public_Virtual_UInt64_0;

		// Token: 0x04000B35 RID: 2869
		private static readonly IntPtr NativeMethodInfoPtr_AsSystemRandom_Public_Virtual_Random_0;

		// Token: 0x04000B36 RID: 2870
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_SystemRandom_SystemRandom_0;

		// Token: 0x04000B37 RID: 2871
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_SystemRandom_SystemRandom_0;

		// Token: 0x04000B38 RID: 2872
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_SystemRandom_0;

		// Token: 0x04000B39 RID: 2873
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Random_0;

		// Token: 0x04000B3A RID: 2874
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000B3B RID: 2875
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000B3C RID: 2876
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
