using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace MakeIt.Random
{
	// Token: 0x0200022E RID: 558
	public class RandomStateGenerator : Object
	{
		// Token: 0x06000E76 RID: 3702 RVA: 0x0005C080 File Offset: 0x0005A280
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 985144, RefRangeEnd = 985146, XrefRangeStart = 985122, XrefRangeEnd = 985144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RandomStateGenerator()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomStateGenerator.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E77 RID: 3703 RVA: 0x0005C0CC File Offset: 0x0005A2CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 985156, RefRangeEnd = 985158, XrefRangeStart = 985146, XrefRangeEnd = 985156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RandomStateGenerator(int seed)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref seed;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomStateGenerator.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E78 RID: 3704 RVA: 0x0005C12C File Offset: 0x0005A32C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985158, XrefRangeEnd = 985168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RandomStateGenerator(uint seed)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref seed;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomStateGenerator.NativeMethodInfoPtr__ctor_Public_Void_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E79 RID: 3705 RVA: 0x0005C18C File Offset: 0x0005A38C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985168, XrefRangeEnd = 985178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RandomStateGenerator(long seed)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref seed;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomStateGenerator.NativeMethodInfoPtr__ctor_Public_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E7A RID: 3706 RVA: 0x0005C1EC File Offset: 0x0005A3EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985178, XrefRangeEnd = 985188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RandomStateGenerator(ulong seed)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref seed;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomStateGenerator.NativeMethodInfoPtr__ctor_Public_Void_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E7B RID: 3707 RVA: 0x0005C24C File Offset: 0x0005A44C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985188, XrefRangeEnd = 985198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RandomStateGenerator(float seed)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref seed;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomStateGenerator.NativeMethodInfoPtr__ctor_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E7C RID: 3708 RVA: 0x0005C2AC File Offset: 0x0005A4AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985198, XrefRangeEnd = 985208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RandomStateGenerator(double seed)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref seed;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomStateGenerator.NativeMethodInfoPtr__ctor_Public_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E7D RID: 3709 RVA: 0x0005C30C File Offset: 0x0005A50C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 985218, RefRangeEnd = 985220, XrefRangeStart = 985208, XrefRangeEnd = 985218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RandomStateGenerator(Il2CppStructArray<int> seeds = null)
		{
			if (seeds == null)
			{
				seeds = new Il2CppStructArray<int>(0L);
			}
			this..ctor(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr));
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(seeds);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomStateGenerator.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E7E RID: 3710 RVA: 0x0005C384 File Offset: 0x0005A584
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985220, XrefRangeEnd = 985230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RandomStateGenerator(Il2CppStructArray<uint> seeds = null)
		{
			if (seeds == null)
			{
				seeds = new Il2CppStructArray<uint>(0L);
			}
			this..ctor(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr));
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(seeds);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomStateGenerator.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E7F RID: 3711 RVA: 0x0005C3FC File Offset: 0x0005A5FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985230, XrefRangeEnd = 985240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RandomStateGenerator(Il2CppStructArray<long> seeds = null)
		{
			if (seeds == null)
			{
				seeds = new Il2CppStructArray<long>(0L);
			}
			this..ctor(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr));
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(seeds);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomStateGenerator.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E80 RID: 3712 RVA: 0x0005C474 File Offset: 0x0005A674
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985240, XrefRangeEnd = 985250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RandomStateGenerator(Il2CppStructArray<ulong> seeds = null)
		{
			if (seeds == null)
			{
				seeds = new Il2CppStructArray<ulong>(0L);
			}
			this..ctor(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr));
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(seeds);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomStateGenerator.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E81 RID: 3713 RVA: 0x0005C4EC File Offset: 0x0005A6EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985250, XrefRangeEnd = 985260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RandomStateGenerator(Il2CppStructArray<float> seeds = null)
		{
			if (seeds == null)
			{
				seeds = new Il2CppStructArray<float>(0L);
			}
			this..ctor(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr));
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(seeds);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomStateGenerator.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E82 RID: 3714 RVA: 0x0005C564 File Offset: 0x0005A764
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985260, XrefRangeEnd = 985270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RandomStateGenerator(Il2CppStructArray<double> seeds = null)
		{
			if (seeds == null)
			{
				seeds = new Il2CppStructArray<double>(0L);
			}
			this..ctor(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr));
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(seeds);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomStateGenerator.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E83 RID: 3715 RVA: 0x0005C5DC File Offset: 0x0005A7DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 985276, RefRangeEnd = 985277, XrefRangeStart = 985270, XrefRangeEnd = 985276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RandomStateGenerator(Il2CppStructArray<byte> seedData)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(seedData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomStateGenerator.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E84 RID: 3716 RVA: 0x0005C640 File Offset: 0x0005A840
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 985287, RefRangeEnd = 985289, XrefRangeStart = 985277, XrefRangeEnd = 985287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RandomStateGenerator(string seed)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(seed);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomStateGenerator.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E85 RID: 3717 RVA: 0x0005C6A4 File Offset: 0x0005A8A4
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 985294, RefRangeEnd = 985309, XrefRangeStart = 985289, XrefRangeEnd = 985294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetSeedOffsetIncrement(int seedLength)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref seedLength;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomStateGenerator.NativeMethodInfoPtr_GetSeedOffsetIncrement_Private_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E86 RID: 3718 RVA: 0x0005C6F8 File Offset: 0x0005A8F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985309, XrefRangeEnd = 985310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual uint Next32()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomStateGenerator.NativeMethodInfoPtr_Next32_Public_Virtual_Final_New_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E87 RID: 3719 RVA: 0x0005C748 File Offset: 0x0005A948
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985310, XrefRangeEnd = 985311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual ulong Next64()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomStateGenerator.NativeMethodInfoPtr_Next64_Public_Virtual_Final_New_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E88 RID: 3720 RVA: 0x0005C798 File Offset: 0x0005A998
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985311, XrefRangeEnd = 985312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Next64(out uint lower, out uint upper)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomStateGenerator.NativeMethodInfoPtr_Next64_Public_Virtual_New_Void_byref_UInt32_byref_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E89 RID: 3721 RVA: 0x0005C80C File Offset: 0x0005AA0C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 985317, RefRangeEnd = 985318, XrefRangeStart = 985312, XrefRangeEnd = 985317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(RandomStateGenerator lhs, RandomStateGenerator rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lhs);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rhs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomStateGenerator.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_RandomStateGenerator_RandomStateGenerator_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E8A RID: 3722 RVA: 0x0005C87C File Offset: 0x0005AA7C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 985323, RefRangeEnd = 985325, XrefRangeStart = 985318, XrefRangeEnd = 985323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(RandomStateGenerator lhs, RandomStateGenerator rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lhs);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rhs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomStateGenerator.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_RandomStateGenerator_RandomStateGenerator_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E8B RID: 3723 RVA: 0x0005C8EC File Offset: 0x0005AAEC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 985330, RefRangeEnd = 985333, XrefRangeStart = 985325, XrefRangeEnd = 985330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool Equals(RandomStateGenerator other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomStateGenerator.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_RandomStateGenerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E8C RID: 3724 RVA: 0x0005C954 File Offset: 0x0005AB54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985333, XrefRangeEnd = 985338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomStateGenerator.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E8D RID: 3725 RVA: 0x0005C9C8 File Offset: 0x0005ABC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985338, XrefRangeEnd = 985343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomStateGenerator.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E8E RID: 3726 RVA: 0x0005CA24 File Offset: 0x0005AC24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 985343, XrefRangeEnd = 985360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomStateGenerator.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000E8F RID: 3727 RVA: 0x0005CA7A File Offset: 0x0005AC7A
		public RandomStateGenerator(params int[] seeds)
			: this(new Il2CppStructArray<int>(seeds))
		{
		}

		// Token: 0x06000E90 RID: 3728 RVA: 0x0005CA8B File Offset: 0x0005AC8B
		public RandomStateGenerator(params uint[] seeds)
			: this(new Il2CppStructArray<uint>(seeds))
		{
		}

		// Token: 0x06000E91 RID: 3729 RVA: 0x0005CA9C File Offset: 0x0005AC9C
		public RandomStateGenerator(params long[] seeds)
			: this(new Il2CppStructArray<long>(seeds))
		{
		}

		// Token: 0x06000E92 RID: 3730 RVA: 0x0005CAAD File Offset: 0x0005ACAD
		public RandomStateGenerator(params ulong[] seeds)
			: this(new Il2CppStructArray<ulong>(seeds))
		{
		}

		// Token: 0x06000E93 RID: 3731 RVA: 0x0005CABE File Offset: 0x0005ACBE
		public RandomStateGenerator(params float[] seeds)
			: this(new Il2CppStructArray<float>(seeds))
		{
		}

		// Token: 0x06000E94 RID: 3732 RVA: 0x0005CACF File Offset: 0x0005ACCF
		public RandomStateGenerator(params double[] seeds)
			: this(new Il2CppStructArray<double>(seeds))
		{
		}

		// Token: 0x06000E95 RID: 3733 RVA: 0x0005CAE0 File Offset: 0x0005ACE0
		// Note: this type is marked as 'beforefieldinit'.
		static RandomStateGenerator()
		{
			Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr = IL2CPP.GetIl2CppClass("MakeIt.Random.dll", "MakeIt.Random", "RandomStateGenerator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr);
			RandomStateGenerator.NativeFieldInfoPtr__seedData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr, "_seedData");
			RandomStateGenerator.NativeFieldInfoPtr__seedOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr, "_seedOffset");
			RandomStateGenerator.NativeFieldInfoPtr__seedOffsetIncrement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr, "_seedOffsetIncrement");
			RandomStateGenerator.NativeFieldInfoPtr__callSeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr, "_callSeed");
			RandomStateGenerator.NativeFieldInfoPtr__unstableSeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr, "_unstableSeed");
			RandomStateGenerator.NativeFieldInfoPtr__internalSeedIncrement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr, "_internalSeedIncrement");
			RandomStateGenerator.NativeFieldInfoPtr__primeNumbers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr, "_primeNumbers");
			RandomStateGenerator.NativeFieldInfoPtr__hashInitializer32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr, "_hashInitializer32");
			RandomStateGenerator.NativeFieldInfoPtr__hashMultiplier32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr, "_hashMultiplier32");
			RandomStateGenerator.NativeFieldInfoPtr__hashInitializer64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr, "_hashInitializer64");
			RandomStateGenerator.NativeFieldInfoPtr__hashMultiplier64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr, "_hashMultiplier64");
			RandomStateGenerator.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr, 100665350);
			RandomStateGenerator.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr, 100665351);
			RandomStateGenerator.NativeMethodInfoPtr__ctor_Public_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr, 100665352);
			RandomStateGenerator.NativeMethodInfoPtr__ctor_Public_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr, 100665353);
			RandomStateGenerator.NativeMethodInfoPtr__ctor_Public_Void_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr, 100665354);
			RandomStateGenerator.NativeMethodInfoPtr__ctor_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr, 100665355);
			RandomStateGenerator.NativeMethodInfoPtr__ctor_Public_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr, 100665356);
			RandomStateGenerator.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr, 100665357);
			RandomStateGenerator.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr, 100665358);
			RandomStateGenerator.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr, 100665359);
			RandomStateGenerator.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr, 100665360);
			RandomStateGenerator.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr, 100665361);
			RandomStateGenerator.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr, 100665362);
			RandomStateGenerator.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr, 100665363);
			RandomStateGenerator.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr, 100665364);
			RandomStateGenerator.NativeMethodInfoPtr_GetSeedOffsetIncrement_Private_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr, 100665365);
			RandomStateGenerator.NativeMethodInfoPtr_Next32_Public_Virtual_Final_New_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr, 100665366);
			RandomStateGenerator.NativeMethodInfoPtr_Next64_Public_Virtual_Final_New_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr, 100665367);
			RandomStateGenerator.NativeMethodInfoPtr_Next64_Public_Virtual_New_Void_byref_UInt32_byref_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr, 100665368);
			RandomStateGenerator.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_RandomStateGenerator_RandomStateGenerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr, 100665369);
			RandomStateGenerator.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_RandomStateGenerator_RandomStateGenerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr, 100665370);
			RandomStateGenerator.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_RandomStateGenerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr, 100665371);
			RandomStateGenerator.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr, 100665372);
			RandomStateGenerator.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr, 100665373);
			RandomStateGenerator.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomStateGenerator>.NativeClassPtr, 100665374);
		}

		// Token: 0x06000E96 RID: 3734 RVA: 0x00002F24 File Offset: 0x00001124
		public RandomStateGenerator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000E97 RID: 3735 RVA: 0x0005CDE0 File Offset: 0x0005AFE0
		// (set) Token: 0x06000E98 RID: 3736 RVA: 0x0005CE14 File Offset: 0x0005B014
		public unsafe Il2CppStructArray<byte> _seedData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomStateGenerator.NativeFieldInfoPtr__seedData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomStateGenerator.NativeFieldInfoPtr__seedData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000E99 RID: 3737 RVA: 0x0005CE3C File Offset: 0x0005B03C
		// (set) Token: 0x06000E9A RID: 3738 RVA: 0x0005CE64 File Offset: 0x0005B064
		public unsafe int _seedOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomStateGenerator.NativeFieldInfoPtr__seedOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomStateGenerator.NativeFieldInfoPtr__seedOffset)) = value;
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000E9B RID: 3739 RVA: 0x0005CE88 File Offset: 0x0005B088
		// (set) Token: 0x06000E9C RID: 3740 RVA: 0x0005CEB0 File Offset: 0x0005B0B0
		public unsafe int _seedOffsetIncrement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomStateGenerator.NativeFieldInfoPtr__seedOffsetIncrement);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomStateGenerator.NativeFieldInfoPtr__seedOffsetIncrement)) = value;
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000E9D RID: 3741 RVA: 0x0005CED4 File Offset: 0x0005B0D4
		// (set) Token: 0x06000E9E RID: 3742 RVA: 0x0005CEFC File Offset: 0x0005B0FC
		public unsafe int _callSeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomStateGenerator.NativeFieldInfoPtr__callSeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomStateGenerator.NativeFieldInfoPtr__callSeed)) = value;
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000E9F RID: 3743 RVA: 0x0005CF20 File Offset: 0x0005B120
		// (set) Token: 0x06000EA0 RID: 3744 RVA: 0x0005CF3E File Offset: 0x0005B13E
		public unsafe static int _unstableSeed
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RandomStateGenerator.NativeFieldInfoPtr__unstableSeed, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RandomStateGenerator.NativeFieldInfoPtr__unstableSeed, (void*)(&value));
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000EA1 RID: 3745 RVA: 0x0005CF50 File Offset: 0x0005B150
		// (set) Token: 0x06000EA2 RID: 3746 RVA: 0x0005CF6E File Offset: 0x0005B16E
		public unsafe static int _internalSeedIncrement
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RandomStateGenerator.NativeFieldInfoPtr__internalSeedIncrement, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RandomStateGenerator.NativeFieldInfoPtr__internalSeedIncrement, (void*)(&value));
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000EA3 RID: 3747 RVA: 0x0005CF80 File Offset: 0x0005B180
		// (set) Token: 0x06000EA4 RID: 3748 RVA: 0x0005CFAB File Offset: 0x0005B1AB
		public unsafe static Il2CppStructArray<int> _primeNumbers
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RandomStateGenerator.NativeFieldInfoPtr__primeNumbers, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RandomStateGenerator.NativeFieldInfoPtr__primeNumbers, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000EA5 RID: 3749 RVA: 0x0005CFC0 File Offset: 0x0005B1C0
		// (set) Token: 0x06000EA6 RID: 3750 RVA: 0x0005CFDE File Offset: 0x0005B1DE
		public unsafe static uint _hashInitializer32
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(RandomStateGenerator.NativeFieldInfoPtr__hashInitializer32, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RandomStateGenerator.NativeFieldInfoPtr__hashInitializer32, (void*)(&value));
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000EA7 RID: 3751 RVA: 0x0005CFF0 File Offset: 0x0005B1F0
		// (set) Token: 0x06000EA8 RID: 3752 RVA: 0x0005D00E File Offset: 0x0005B20E
		public unsafe static uint _hashMultiplier32
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(RandomStateGenerator.NativeFieldInfoPtr__hashMultiplier32, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RandomStateGenerator.NativeFieldInfoPtr__hashMultiplier32, (void*)(&value));
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000EA9 RID: 3753 RVA: 0x0005D020 File Offset: 0x0005B220
		// (set) Token: 0x06000EAA RID: 3754 RVA: 0x0005D03E File Offset: 0x0005B23E
		public unsafe static ulong _hashInitializer64
		{
			get
			{
				ulong num;
				IL2CPP.il2cpp_field_static_get_value(RandomStateGenerator.NativeFieldInfoPtr__hashInitializer64, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RandomStateGenerator.NativeFieldInfoPtr__hashInitializer64, (void*)(&value));
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000EAB RID: 3755 RVA: 0x0005D050 File Offset: 0x0005B250
		// (set) Token: 0x06000EAC RID: 3756 RVA: 0x0005D06E File Offset: 0x0005B26E
		public unsafe static ulong _hashMultiplier64
		{
			get
			{
				ulong num;
				IL2CPP.il2cpp_field_static_get_value(RandomStateGenerator.NativeFieldInfoPtr__hashMultiplier64, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RandomStateGenerator.NativeFieldInfoPtr__hashMultiplier64, (void*)(&value));
			}
		}

		// Token: 0x04000AA3 RID: 2723
		private static readonly IntPtr NativeFieldInfoPtr__seedData;

		// Token: 0x04000AA4 RID: 2724
		private static readonly IntPtr NativeFieldInfoPtr__seedOffset;

		// Token: 0x04000AA5 RID: 2725
		private static readonly IntPtr NativeFieldInfoPtr__seedOffsetIncrement;

		// Token: 0x04000AA6 RID: 2726
		private static readonly IntPtr NativeFieldInfoPtr__callSeed;

		// Token: 0x04000AA7 RID: 2727
		private static readonly IntPtr NativeFieldInfoPtr__unstableSeed;

		// Token: 0x04000AA8 RID: 2728
		private static readonly IntPtr NativeFieldInfoPtr__internalSeedIncrement;

		// Token: 0x04000AA9 RID: 2729
		private static readonly IntPtr NativeFieldInfoPtr__primeNumbers;

		// Token: 0x04000AAA RID: 2730
		private static readonly IntPtr NativeFieldInfoPtr__hashInitializer32;

		// Token: 0x04000AAB RID: 2731
		private static readonly IntPtr NativeFieldInfoPtr__hashMultiplier32;

		// Token: 0x04000AAC RID: 2732
		private static readonly IntPtr NativeFieldInfoPtr__hashInitializer64;

		// Token: 0x04000AAD RID: 2733
		private static readonly IntPtr NativeFieldInfoPtr__hashMultiplier64;

		// Token: 0x04000AAE RID: 2734
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000AAF RID: 2735
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04000AB0 RID: 2736
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_UInt32_0;

		// Token: 0x04000AB1 RID: 2737
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int64_0;

		// Token: 0x04000AB2 RID: 2738
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_UInt64_0;

		// Token: 0x04000AB3 RID: 2739
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_0;

		// Token: 0x04000AB4 RID: 2740
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Double_0;

		// Token: 0x04000AB5 RID: 2741
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000AB6 RID: 2742
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_UInt32_0;

		// Token: 0x04000AB7 RID: 2743
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Int64_0;

		// Token: 0x04000AB8 RID: 2744
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_UInt64_0;

		// Token: 0x04000AB9 RID: 2745
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Single_0;

		// Token: 0x04000ABA RID: 2746
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Double_0;

		// Token: 0x04000ABB RID: 2747
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000ABC RID: 2748
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000ABD RID: 2749
		private static readonly IntPtr NativeMethodInfoPtr_GetSeedOffsetIncrement_Private_Static_Int32_Int32_0;

		// Token: 0x04000ABE RID: 2750
		private static readonly IntPtr NativeMethodInfoPtr_Next32_Public_Virtual_Final_New_UInt32_0;

		// Token: 0x04000ABF RID: 2751
		private static readonly IntPtr NativeMethodInfoPtr_Next64_Public_Virtual_Final_New_UInt64_0;

		// Token: 0x04000AC0 RID: 2752
		private static readonly IntPtr NativeMethodInfoPtr_Next64_Public_Virtual_New_Void_byref_UInt32_byref_UInt32_0;

		// Token: 0x04000AC1 RID: 2753
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_RandomStateGenerator_RandomStateGenerator_0;

		// Token: 0x04000AC2 RID: 2754
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_RandomStateGenerator_RandomStateGenerator_0;

		// Token: 0x04000AC3 RID: 2755
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_RandomStateGenerator_0;

		// Token: 0x04000AC4 RID: 2756
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000AC5 RID: 2757
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000AC6 RID: 2758
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
