using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace MakeIt.Random
{
	// Token: 0x02000020 RID: 32
	public static class RandomEnum : Object
	{
		// Token: 0x060001DA RID: 474 RVA: 0x0000F604 File Offset: 0x0000D804
		[CallerCount(0)]
		public unsafe static IEnumGenerator<TEnum> MakeEnumGenerator<TEnum>(this IRandom random, bool byName = false) where TEnum : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref byName;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.MethodInfoStoreGeneric_MakeEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Boolean_0<TEnum>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumGenerator<TEnum>>(intPtr3) : null;
		}

		// Token: 0x060001DB RID: 475 RVA: 0x0000F678 File Offset: 0x0000D878
		[CallerCount(0)]
		public unsafe static IEnumGenerator<TEnum> MakeWeightedEnumGenerator<TEnum>(this IRandom random, Func<TEnum, sbyte> weightsAccessor) where TEnum : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_SByte_0<TEnum>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumGenerator<TEnum>>(intPtr3) : null;
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0000F6F0 File Offset: 0x0000D8F0
		[CallerCount(0)]
		public unsafe static IEnumGenerator<TEnum> MakeWeightedEnumGenerator<TEnum>(this IRandom random, Func<string, sbyte> weightsAccessor) where TEnum : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_SByte_0<TEnum>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumGenerator<TEnum>>(intPtr3) : null;
		}

		// Token: 0x060001DD RID: 477 RVA: 0x0000F768 File Offset: 0x0000D968
		[CallerCount(0)]
		public unsafe static IEnumGenerator<TEnum> MakeWeightedEnumGenerator<TEnum>(this IRandom random, Func<TEnum, byte> weightsAccessor) where TEnum : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_Byte_0<TEnum>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumGenerator<TEnum>>(intPtr3) : null;
		}

		// Token: 0x060001DE RID: 478 RVA: 0x0000F7E0 File Offset: 0x0000D9E0
		[CallerCount(0)]
		public unsafe static IEnumGenerator<TEnum> MakeWeightedEnumGenerator<TEnum>(this IRandom random, Func<string, byte> weightsAccessor) where TEnum : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_Byte_0<TEnum>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumGenerator<TEnum>>(intPtr3) : null;
		}

		// Token: 0x060001DF RID: 479 RVA: 0x0000F858 File Offset: 0x0000DA58
		[CallerCount(0)]
		public unsafe static IEnumGenerator<TEnum> MakeWeightedEnumGenerator<TEnum>(this IRandom random, Func<TEnum, short> weightsAccessor) where TEnum : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_Int16_0<TEnum>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumGenerator<TEnum>>(intPtr3) : null;
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x0000F8D0 File Offset: 0x0000DAD0
		[CallerCount(0)]
		public unsafe static IEnumGenerator<TEnum> MakeWeightedEnumGenerator<TEnum>(this IRandom random, Func<string, short> weightsAccessor) where TEnum : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_Int16_0<TEnum>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumGenerator<TEnum>>(intPtr3) : null;
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x0000F948 File Offset: 0x0000DB48
		[CallerCount(0)]
		public unsafe static IEnumGenerator<TEnum> MakeWeightedEnumGenerator<TEnum>(this IRandom random, Func<TEnum, ushort> weightsAccessor) where TEnum : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_UInt16_0<TEnum>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumGenerator<TEnum>>(intPtr3) : null;
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x0000F9C0 File Offset: 0x0000DBC0
		[CallerCount(0)]
		public unsafe static IEnumGenerator<TEnum> MakeWeightedEnumGenerator<TEnum>(this IRandom random, Func<string, ushort> weightsAccessor) where TEnum : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_UInt16_0<TEnum>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumGenerator<TEnum>>(intPtr3) : null;
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x0000FA38 File Offset: 0x0000DC38
		[CallerCount(0)]
		public unsafe static IEnumGenerator<TEnum> MakeWeightedEnumGenerator<TEnum>(this IRandom random, Func<TEnum, int> weightsAccessor) where TEnum : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_Int32_0<TEnum>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumGenerator<TEnum>>(intPtr3) : null;
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x0000FAB0 File Offset: 0x0000DCB0
		[CallerCount(0)]
		public unsafe static IEnumGenerator<TEnum> MakeWeightedEnumGenerator<TEnum>(this IRandom random, Func<string, int> weightsAccessor) where TEnum : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_Int32_0<TEnum>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumGenerator<TEnum>>(intPtr3) : null;
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x0000FB28 File Offset: 0x0000DD28
		[CallerCount(0)]
		public unsafe static IEnumGenerator<TEnum> MakeWeightedEnumGenerator<TEnum>(this IRandom random, Func<TEnum, uint> weightsAccessor) where TEnum : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_UInt32_0<TEnum>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumGenerator<TEnum>>(intPtr3) : null;
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x0000FBA0 File Offset: 0x0000DDA0
		[CallerCount(0)]
		public unsafe static IEnumGenerator<TEnum> MakeWeightedEnumGenerator<TEnum>(this IRandom random, Func<string, uint> weightsAccessor) where TEnum : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_UInt32_0<TEnum>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumGenerator<TEnum>>(intPtr3) : null;
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0000FC18 File Offset: 0x0000DE18
		[CallerCount(0)]
		public unsafe static IEnumGenerator<TEnum> MakeWeightedEnumGenerator<TEnum>(this IRandom random, Func<TEnum, long> weightsAccessor) where TEnum : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_Int64_0<TEnum>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumGenerator<TEnum>>(intPtr3) : null;
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0000FC90 File Offset: 0x0000DE90
		[CallerCount(0)]
		public unsafe static IEnumGenerator<TEnum> MakeWeightedEnumGenerator<TEnum>(this IRandom random, Func<string, long> weightsAccessor) where TEnum : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_Int64_0<TEnum>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumGenerator<TEnum>>(intPtr3) : null;
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0000FD08 File Offset: 0x0000DF08
		[CallerCount(0)]
		public unsafe static IEnumGenerator<TEnum> MakeWeightedEnumGenerator<TEnum>(this IRandom random, Func<TEnum, ulong> weightsAccessor) where TEnum : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_UInt64_0<TEnum>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumGenerator<TEnum>>(intPtr3) : null;
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0000FD80 File Offset: 0x0000DF80
		[CallerCount(0)]
		public unsafe static IEnumGenerator<TEnum> MakeWeightedEnumGenerator<TEnum>(this IRandom random, Func<string, ulong> weightsAccessor) where TEnum : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_UInt64_0<TEnum>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumGenerator<TEnum>>(intPtr3) : null;
		}

		// Token: 0x060001EB RID: 491 RVA: 0x0000FDF8 File Offset: 0x0000DFF8
		[CallerCount(0)]
		public unsafe static IEnumGenerator<TEnum> MakeWeightedEnumGenerator<TEnum>(this IRandom random, Func<TEnum, float> weightsAccessor) where TEnum : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_Single_0<TEnum>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumGenerator<TEnum>>(intPtr3) : null;
		}

		// Token: 0x060001EC RID: 492 RVA: 0x0000FE70 File Offset: 0x0000E070
		[CallerCount(0)]
		public unsafe static IEnumGenerator<TEnum> MakeWeightedEnumGenerator<TEnum>(this IRandom random, Func<string, float> weightsAccessor) where TEnum : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_Single_0<TEnum>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumGenerator<TEnum>>(intPtr3) : null;
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0000FEE8 File Offset: 0x0000E0E8
		[CallerCount(0)]
		public unsafe static IEnumGenerator<TEnum> MakeWeightedEnumGenerator<TEnum>(this IRandom random, Func<TEnum, double> weightsAccessor) where TEnum : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_Double_0<TEnum>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumGenerator<TEnum>>(intPtr3) : null;
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0000FF60 File Offset: 0x0000E160
		[CallerCount(0)]
		public unsafe static IEnumGenerator<TEnum> MakeWeightedEnumGenerator<TEnum>(this IRandom random, Func<string, double> weightsAccessor) where TEnum : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_Double_0<TEnum>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumGenerator<TEnum>>(intPtr3) : null;
		}

		// Token: 0x060001EF RID: 495 RVA: 0x0000FFD8 File Offset: 0x0000E1D8
		// Note: this type is marked as 'beforefieldinit'.
		static RandomEnum()
		{
			Il2CppClassPointerStore<RandomEnum>.NativeClassPtr = IL2CPP.GetIl2CppClass("MakeIt.Random.dll", "MakeIt.Random", "RandomEnum");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr);
			RandomEnum.NativeMethodInfoPtr_MakeEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, 100663648);
			RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, 100663649);
			RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, 100663650);
			RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, 100663651);
			RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, 100663652);
			RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, 100663653);
			RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, 100663654);
			RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, 100663655);
			RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, 100663656);
			RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, 100663657);
			RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, 100663658);
			RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, 100663659);
			RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, 100663660);
			RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, 100663661);
			RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, 100663662);
			RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, 100663663);
			RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, 100663664);
			RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, 100663665);
			RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, 100663666);
			RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, 100663667);
			RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, 100663668);
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00002F24 File Offset: 0x00001124
		public RandomEnum(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400017C RID: 380
		private static readonly IntPtr NativeMethodInfoPtr_MakeEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Boolean_0;

		// Token: 0x0400017D RID: 381
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_SByte_0;

		// Token: 0x0400017E RID: 382
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_SByte_0;

		// Token: 0x0400017F RID: 383
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_Byte_0;

		// Token: 0x04000180 RID: 384
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_Byte_0;

		// Token: 0x04000181 RID: 385
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_Int16_0;

		// Token: 0x04000182 RID: 386
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_Int16_0;

		// Token: 0x04000183 RID: 387
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_UInt16_0;

		// Token: 0x04000184 RID: 388
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_UInt16_0;

		// Token: 0x04000185 RID: 389
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_Int32_0;

		// Token: 0x04000186 RID: 390
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_Int32_0;

		// Token: 0x04000187 RID: 391
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_UInt32_0;

		// Token: 0x04000188 RID: 392
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_UInt32_0;

		// Token: 0x04000189 RID: 393
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_Int64_0;

		// Token: 0x0400018A RID: 394
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_Int64_0;

		// Token: 0x0400018B RID: 395
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_UInt64_0;

		// Token: 0x0400018C RID: 396
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_UInt64_0;

		// Token: 0x0400018D RID: 397
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_Single_0;

		// Token: 0x0400018E RID: 398
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_Single_0;

		// Token: 0x0400018F RID: 399
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_Double_0;

		// Token: 0x04000190 RID: 400
		private static readonly IntPtr NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_Double_0;

		// Token: 0x02000021 RID: 33
		public class ByValueEnumGeneratorBase<TEnum> : Object where TEnum : new()
		{
			// Token: 0x060001F1 RID: 497 RVA: 0x000101AC File Offset: 0x0000E3AC
			[CallerCount(0)]
			public unsafe ByValueEnumGeneratorBase()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByValueEnumGeneratorBase<TEnum>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByValueEnumGeneratorBase<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001F2 RID: 498 RVA: 0x000101F8 File Offset: 0x0000E3F8
			[CallerCount(0)]
			public unsafe virtual TEnum Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomEnum.ByValueEnumGeneratorBase<TEnum>.NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_TEnum_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TEnum>(intPtr, false, true);
			}

			// Token: 0x060001F3 RID: 499 RVA: 0x00010250 File Offset: 0x0000E450
			[CallerCount(0)]
			public unsafe virtual string NextName()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomEnum.ByValueEnumGeneratorBase<TEnum>.NativeMethodInfoPtr_NextName_Public_Abstract_Virtual_New_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x060001F4 RID: 500 RVA: 0x000102A8 File Offset: 0x0000E4A8
			[CallerCount(0)]
			public unsafe virtual TEnum Next(out string name)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr = 0;
					ptr2 = &intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomEnum.ByValueEnumGeneratorBase<TEnum>.NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_TEnum_byref_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					name = IL2CPP.Il2CppStringToManaged(intPtr);
					return IL2CPP.PointerToValueGeneric<TEnum>(intPtr2, false, true);
				}
			}

			// Token: 0x060001F5 RID: 501 RVA: 0x00010328 File Offset: 0x0000E528
			// Note: this type is marked as 'beforefieldinit'.
			static ByValueEnumGeneratorBase()
			{
				Il2CppClassPointerStore<RandomEnum.ByValueEnumGeneratorBase<TEnum>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, "ByValueEnumGeneratorBase`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByValueEnumGeneratorBase<TEnum>>.NativeClassPtr);
				RandomEnum.ByValueEnumGeneratorBase<TEnum>.NativeFieldInfoPtr__values = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByValueEnumGeneratorBase<TEnum>>.NativeClassPtr, "_values");
				RandomEnum.ByValueEnumGeneratorBase<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueEnumGeneratorBase<TEnum>>.NativeClassPtr, 100663669);
				RandomEnum.ByValueEnumGeneratorBase<TEnum>.NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_TEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueEnumGeneratorBase<TEnum>>.NativeClassPtr, 100663670);
				RandomEnum.ByValueEnumGeneratorBase<TEnum>.NativeMethodInfoPtr_NextName_Public_Abstract_Virtual_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueEnumGeneratorBase<TEnum>>.NativeClassPtr, 100663671);
				RandomEnum.ByValueEnumGeneratorBase<TEnum>.NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_TEnum_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueEnumGeneratorBase<TEnum>>.NativeClassPtr, 100663672);
			}

			// Token: 0x060001F6 RID: 502 RVA: 0x00002F24 File Offset: 0x00001124
			public ByValueEnumGeneratorBase(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000029 RID: 41
			// (get) Token: 0x060001F7 RID: 503 RVA: 0x000103F4 File Offset: 0x0000E5F4
			// (set) Token: 0x060001F8 RID: 504 RVA: 0x0001041D File Offset: 0x0000E61D
			public unsafe Il2CppArrayBase<TEnum> _values
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueEnumGeneratorBase<TEnum>.NativeFieldInfoPtr__values);
					return Il2CppArrayBase<TEnum>.WrapNativeGenericArrayPointer(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueEnumGeneratorBase<TEnum>.NativeFieldInfoPtr__values), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000191 RID: 401
			private static readonly IntPtr NativeFieldInfoPtr__values;

			// Token: 0x04000192 RID: 402
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000193 RID: 403
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_TEnum_0;

			// Token: 0x04000194 RID: 404
			private static readonly IntPtr NativeMethodInfoPtr_NextName_Public_Abstract_Virtual_New_String_0;

			// Token: 0x04000195 RID: 405
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_TEnum_byref_String_0;
		}

		// Token: 0x02000022 RID: 34
		public class ByValueEnumGenerator<TEnum> : RandomEnum.ByValueEnumGeneratorBase<TEnum> where TEnum : new()
		{
			// Token: 0x060001F9 RID: 505 RVA: 0x00010444 File Offset: 0x0000E644
			[CallerCount(0)]
			public unsafe ByValueEnumGenerator(IRandom random)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByValueEnumGenerator<TEnum>>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByValueEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060001FA RID: 506 RVA: 0x000104A8 File Offset: 0x0000E6A8
			[CallerCount(0)]
			public unsafe override TEnum Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomEnum.ByValueEnumGenerator<TEnum>.NativeMethodInfoPtr_Next_Public_Virtual_TEnum_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TEnum>(intPtr, false, true);
			}

			// Token: 0x060001FB RID: 507 RVA: 0x00010500 File Offset: 0x0000E700
			[CallerCount(0)]
			public unsafe override string NextName()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomEnum.ByValueEnumGenerator<TEnum>.NativeMethodInfoPtr_NextName_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x060001FC RID: 508 RVA: 0x00010558 File Offset: 0x0000E758
			[CallerCount(0)]
			public unsafe override TEnum Next(out string name)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr = 0;
					ptr2 = &intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomEnum.ByValueEnumGenerator<TEnum>.NativeMethodInfoPtr_Next_Public_Virtual_TEnum_byref_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					name = IL2CPP.Il2CppStringToManaged(intPtr);
					return IL2CPP.PointerToValueGeneric<TEnum>(intPtr2, false, true);
				}
			}

			// Token: 0x060001FD RID: 509 RVA: 0x000105D8 File Offset: 0x0000E7D8
			// Note: this type is marked as 'beforefieldinit'.
			static ByValueEnumGenerator()
			{
				Il2CppClassPointerStore<RandomEnum.ByValueEnumGenerator<TEnum>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, "ByValueEnumGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByValueEnumGenerator<TEnum>>.NativeClassPtr);
				RandomEnum.ByValueEnumGenerator<TEnum>.NativeFieldInfoPtr__indexGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByValueEnumGenerator<TEnum>>.NativeClassPtr, "_indexGenerator");
				RandomEnum.ByValueEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueEnumGenerator<TEnum>>.NativeClassPtr, 100663673);
				RandomEnum.ByValueEnumGenerator<TEnum>.NativeMethodInfoPtr_Next_Public_Virtual_TEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueEnumGenerator<TEnum>>.NativeClassPtr, 100663674);
				RandomEnum.ByValueEnumGenerator<TEnum>.NativeMethodInfoPtr_NextName_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueEnumGenerator<TEnum>>.NativeClassPtr, 100663675);
				RandomEnum.ByValueEnumGenerator<TEnum>.NativeMethodInfoPtr_Next_Public_Virtual_TEnum_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueEnumGenerator<TEnum>>.NativeClassPtr, 100663676);
			}

			// Token: 0x060001FE RID: 510 RVA: 0x000106A2 File Offset: 0x0000E8A2
			public ByValueEnumGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700002A RID: 42
			// (get) Token: 0x060001FF RID: 511 RVA: 0x000106AC File Offset: 0x0000E8AC
			// (set) Token: 0x06000200 RID: 512 RVA: 0x000106E0 File Offset: 0x0000E8E0
			public unsafe IRangeGenerator<int> _indexGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueEnumGenerator<TEnum>.NativeFieldInfoPtr__indexGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueEnumGenerator<TEnum>.NativeFieldInfoPtr__indexGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000196 RID: 406
			private static readonly IntPtr NativeFieldInfoPtr__indexGenerator;

			// Token: 0x04000197 RID: 407
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

			// Token: 0x04000198 RID: 408
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_TEnum_0;

			// Token: 0x04000199 RID: 409
			private static readonly IntPtr NativeMethodInfoPtr_NextName_Public_Virtual_String_0;

			// Token: 0x0400019A RID: 410
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_TEnum_byref_String_0;
		}

		// Token: 0x02000023 RID: 35
		public class ByValueWeightedEnumGenerator<TEnum, TWeight, TWeightSum> : RandomEnum.ByValueEnumGeneratorBase<TEnum> where TEnum : new()
		{
			// Token: 0x06000201 RID: 513 RVA: 0x00010708 File Offset: 0x0000E908
			[CallerCount(0)]
			public unsafe override TEnum Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomEnum.ByValueWeightedEnumGenerator<TEnum, TWeight, TWeightSum>.NativeMethodInfoPtr_Next_Public_Virtual_TEnum_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TEnum>(intPtr, false, true);
			}

			// Token: 0x06000202 RID: 514 RVA: 0x00010760 File Offset: 0x0000E960
			[CallerCount(0)]
			public unsafe override string NextName()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomEnum.ByValueWeightedEnumGenerator<TEnum, TWeight, TWeightSum>.NativeMethodInfoPtr_NextName_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06000203 RID: 515 RVA: 0x000107B8 File Offset: 0x0000E9B8
			[CallerCount(0)]
			public unsafe override TEnum Next(out string name)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr = 0;
					ptr2 = &intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomEnum.ByValueWeightedEnumGenerator<TEnum, TWeight, TWeightSum>.NativeMethodInfoPtr_Next_Public_Virtual_TEnum_byref_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					name = IL2CPP.Il2CppStringToManaged(intPtr);
					return IL2CPP.PointerToValueGeneric<TEnum>(intPtr2, false, true);
				}
			}

			// Token: 0x06000204 RID: 516 RVA: 0x00010838 File Offset: 0x0000EA38
			[CallerCount(0)]
			public unsafe ByValueWeightedEnumGenerator()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByValueWeightedEnumGenerator<TEnum, TWeight, TWeightSum>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByValueWeightedEnumGenerator<TEnum, TWeight, TWeightSum>.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000205 RID: 517 RVA: 0x00010884 File Offset: 0x0000EA84
			// Note: this type is marked as 'beforefieldinit'.
			static ByValueWeightedEnumGenerator()
			{
				Il2CppClassPointerStore<RandomEnum.ByValueWeightedEnumGenerator<TEnum, TWeight, TWeightSum>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, "ByValueWeightedEnumGenerator`3"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TWeight>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TWeightSum>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByValueWeightedEnumGenerator<TEnum, TWeight, TWeightSum>>.NativeClassPtr);
				RandomEnum.ByValueWeightedEnumGenerator<TEnum, TWeight, TWeightSum>.NativeFieldInfoPtr__indexGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByValueWeightedEnumGenerator<TEnum, TWeight, TWeightSum>>.NativeClassPtr, "_indexGenerator");
				RandomEnum.ByValueWeightedEnumGenerator<TEnum, TWeight, TWeightSum>.NativeMethodInfoPtr_Next_Public_Virtual_TEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueWeightedEnumGenerator<TEnum, TWeight, TWeightSum>>.NativeClassPtr, 100663677);
				RandomEnum.ByValueWeightedEnumGenerator<TEnum, TWeight, TWeightSum>.NativeMethodInfoPtr_NextName_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueWeightedEnumGenerator<TEnum, TWeight, TWeightSum>>.NativeClassPtr, 100663678);
				RandomEnum.ByValueWeightedEnumGenerator<TEnum, TWeight, TWeightSum>.NativeMethodInfoPtr_Next_Public_Virtual_TEnum_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueWeightedEnumGenerator<TEnum, TWeight, TWeightSum>>.NativeClassPtr, 100663679);
				RandomEnum.ByValueWeightedEnumGenerator<TEnum, TWeight, TWeightSum>.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueWeightedEnumGenerator<TEnum, TWeight, TWeightSum>>.NativeClassPtr, 100663680);
			}

			// Token: 0x06000206 RID: 518 RVA: 0x000106A2 File Offset: 0x0000E8A2
			public ByValueWeightedEnumGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700002B RID: 43
			// (get) Token: 0x06000207 RID: 519 RVA: 0x00010974 File Offset: 0x0000EB74
			// (set) Token: 0x06000208 RID: 520 RVA: 0x000109A8 File Offset: 0x0000EBA8
			public unsafe IWeightedIndexGenerator<TWeight, TWeightSum> _indexGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueWeightedEnumGenerator<TEnum, TWeight, TWeightSum>.NativeFieldInfoPtr__indexGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IWeightedIndexGenerator<TWeight, TWeightSum>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueWeightedEnumGenerator<TEnum, TWeight, TWeightSum>.NativeFieldInfoPtr__indexGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400019B RID: 411
			private static readonly IntPtr NativeFieldInfoPtr__indexGenerator;

			// Token: 0x0400019C RID: 412
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_TEnum_0;

			// Token: 0x0400019D RID: 413
			private static readonly IntPtr NativeMethodInfoPtr_NextName_Public_Virtual_String_0;

			// Token: 0x0400019E RID: 414
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_TEnum_byref_String_0;

			// Token: 0x0400019F RID: 415
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
		}

		// Token: 0x02000024 RID: 36
		public class ByValueSByteWeightedEnumGenerator<TEnum> : RandomEnum.ByValueWeightedEnumGenerator<TEnum, sbyte, int> where TEnum : new()
		{
			// Token: 0x06000209 RID: 521 RVA: 0x000109D0 File Offset: 0x0000EBD0
			[CallerCount(0)]
			public unsafe ByValueSByteWeightedEnumGenerator(IRandom random, Func<TEnum, sbyte> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByValueSByteWeightedEnumGenerator<TEnum>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByValueSByteWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_TEnum_SByte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600020A RID: 522 RVA: 0x00010A4C File Offset: 0x0000EC4C
			// Note: this type is marked as 'beforefieldinit'.
			static ByValueSByteWeightedEnumGenerator()
			{
				Il2CppClassPointerStore<RandomEnum.ByValueSByteWeightedEnumGenerator<TEnum>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, "ByValueSByteWeightedEnumGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByValueSByteWeightedEnumGenerator<TEnum>>.NativeClassPtr);
				RandomEnum.ByValueSByteWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_TEnum_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueSByteWeightedEnumGenerator<TEnum>>.NativeClassPtr, 100663681);
			}

			// Token: 0x0600020B RID: 523 RVA: 0x00010AC6 File Offset: 0x0000ECC6
			public ByValueSByteWeightedEnumGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040001A0 RID: 416
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_TEnum_SByte_0;

			// Token: 0x02000025 RID: 37
			[ObfuscatedName("MakeIt.Random.RandomEnum/ByValueSByteWeightedEnumGenerator`1/<>c__DisplayClass0_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedFu2TESBweBy1TEUnique : Object
			{
				// Token: 0x0600020C RID: 524 RVA: 0x00010AD0 File Offset: 0x0000ECD0
				[CallerCount(0)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedFu2TESBweBy1TEUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByValueSByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TESBweBy1TEUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByValueSByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TESBweBy1TEUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600020D RID: 525 RVA: 0x00010B1C File Offset: 0x0000ED1C
				[CallerCount(0)]
				public unsafe sbyte __ctor_b__0(int index)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByValueSByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TESBweBy1TEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_SByte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x0600020E RID: 526 RVA: 0x00010B80 File Offset: 0x0000ED80
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedFu2TESBweBy1TEUnique()
				{
					Il2CppClassPointerStore<RandomEnum.ByValueSByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TESBweBy1TEUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum.ByValueSByteWeightedEnumGenerator<TEnum>>.NativeClassPtr, "<>c__DisplayClass0_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByValueSByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TESBweBy1TEUnique>.NativeClassPtr);
					RandomEnum.ByValueSByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TESBweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByValueSByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TESBweBy1TEUnique>.NativeClassPtr, "weightsAccessor");
					RandomEnum.ByValueSByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TESBweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByValueSByteWeightedEnumGenerator_1_TEnum_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByValueSByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TESBweBy1TEUnique>.NativeClassPtr, "<>4__this");
					RandomEnum.ByValueSByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TESBweBy1TEUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueSByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TESBweBy1TEUnique>.NativeClassPtr, 100663682);
					RandomEnum.ByValueSByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TESBweBy1TEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_SByte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueSByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TESBweBy1TEUnique>.NativeClassPtr, 100663683);
				}

				// Token: 0x0600020F RID: 527 RVA: 0x00002F24 File Offset: 0x00001124
				public ObjectCompilerGeneratedNPrivateSealedFu2TESBweBy1TEUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x1700002C RID: 44
				// (get) Token: 0x06000210 RID: 528 RVA: 0x00010C38 File Offset: 0x0000EE38
				// (set) Token: 0x06000211 RID: 529 RVA: 0x00010C6C File Offset: 0x0000EE6C
				public unsafe Func<TEnum, sbyte> weightsAccessor
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueSByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TESBweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TEnum, sbyte>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueSByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TESBweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x1700002D RID: 45
				// (get) Token: 0x06000212 RID: 530 RVA: 0x00010C94 File Offset: 0x0000EE94
				// (set) Token: 0x06000213 RID: 531 RVA: 0x00010CC8 File Offset: 0x0000EEC8
				public unsafe RandomEnum.ByValueSByteWeightedEnumGenerator<TEnum> field_Public_ByValueSByteWeightedEnumGenerator_1_TEnum_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueSByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TESBweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByValueSByteWeightedEnumGenerator_1_TEnum_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<RandomEnum.ByValueSByteWeightedEnumGenerator<TEnum>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueSByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TESBweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByValueSByteWeightedEnumGenerator_1_TEnum_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040001A1 RID: 417
				private static readonly IntPtr NativeFieldInfoPtr_weightsAccessor;

				// Token: 0x040001A2 RID: 418
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_ByValueSByteWeightedEnumGenerator_1_TEnum_0;

				// Token: 0x040001A3 RID: 419
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040001A4 RID: 420
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_SByte_Int32_0;
			}
		}

		// Token: 0x02000026 RID: 38
		public class ByValueByteWeightedEnumGenerator<TEnum> : RandomEnum.ByValueWeightedEnumGenerator<TEnum, byte, uint> where TEnum : new()
		{
			// Token: 0x06000214 RID: 532 RVA: 0x00010CF0 File Offset: 0x0000EEF0
			[CallerCount(0)]
			public unsafe ByValueByteWeightedEnumGenerator(IRandom random, Func<TEnum, byte> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByValueByteWeightedEnumGenerator<TEnum>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByValueByteWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_TEnum_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000215 RID: 533 RVA: 0x00010D6C File Offset: 0x0000EF6C
			// Note: this type is marked as 'beforefieldinit'.
			static ByValueByteWeightedEnumGenerator()
			{
				Il2CppClassPointerStore<RandomEnum.ByValueByteWeightedEnumGenerator<TEnum>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, "ByValueByteWeightedEnumGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByValueByteWeightedEnumGenerator<TEnum>>.NativeClassPtr);
				RandomEnum.ByValueByteWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_TEnum_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueByteWeightedEnumGenerator<TEnum>>.NativeClassPtr, 100663684);
			}

			// Token: 0x06000216 RID: 534 RVA: 0x00010DE6 File Offset: 0x0000EFE6
			public ByValueByteWeightedEnumGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040001A5 RID: 421
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_TEnum_Byte_0;

			// Token: 0x02000027 RID: 39
			[ObfuscatedName("MakeIt.Random.RandomEnum/ByValueByteWeightedEnumGenerator`1/<>c__DisplayClass0_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedFu2TEBywe1ByTEUnique : Object
			{
				// Token: 0x06000217 RID: 535 RVA: 0x00010DF0 File Offset: 0x0000EFF0
				[CallerCount(0)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedFu2TEBywe1ByTEUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByValueByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEBywe1ByTEUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByValueByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEBywe1ByTEUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000218 RID: 536 RVA: 0x00010E3C File Offset: 0x0000F03C
				[CallerCount(0)]
				public unsafe byte __ctor_b__0(int index)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByValueByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEBywe1ByTEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x06000219 RID: 537 RVA: 0x00010EA0 File Offset: 0x0000F0A0
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedFu2TEBywe1ByTEUnique()
				{
					Il2CppClassPointerStore<RandomEnum.ByValueByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEBywe1ByTEUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum.ByValueByteWeightedEnumGenerator<TEnum>>.NativeClassPtr, "<>c__DisplayClass0_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByValueByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEBywe1ByTEUnique>.NativeClassPtr);
					RandomEnum.ByValueByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEBywe1ByTEUnique.NativeFieldInfoPtr_weightsAccessor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByValueByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEBywe1ByTEUnique>.NativeClassPtr, "weightsAccessor");
					RandomEnum.ByValueByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEBywe1ByTEUnique.NativeFieldInfoPtr_field_Public_ByValueByteWeightedEnumGenerator_1_TEnum_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByValueByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEBywe1ByTEUnique>.NativeClassPtr, "<>4__this");
					RandomEnum.ByValueByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEBywe1ByTEUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEBywe1ByTEUnique>.NativeClassPtr, 100663685);
					RandomEnum.ByValueByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEBywe1ByTEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEBywe1ByTEUnique>.NativeClassPtr, 100663686);
				}

				// Token: 0x0600021A RID: 538 RVA: 0x00002F24 File Offset: 0x00001124
				public ObjectCompilerGeneratedNPrivateSealedFu2TEBywe1ByTEUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x1700002E RID: 46
				// (get) Token: 0x0600021B RID: 539 RVA: 0x00010F58 File Offset: 0x0000F158
				// (set) Token: 0x0600021C RID: 540 RVA: 0x00010F8C File Offset: 0x0000F18C
				public unsafe Func<TEnum, byte> weightsAccessor
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEBywe1ByTEUnique.NativeFieldInfoPtr_weightsAccessor);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TEnum, byte>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEBywe1ByTEUnique.NativeFieldInfoPtr_weightsAccessor), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x1700002F RID: 47
				// (get) Token: 0x0600021D RID: 541 RVA: 0x00010FB4 File Offset: 0x0000F1B4
				// (set) Token: 0x0600021E RID: 542 RVA: 0x00010FE8 File Offset: 0x0000F1E8
				public unsafe RandomEnum.ByValueByteWeightedEnumGenerator<TEnum> field_Public_ByValueByteWeightedEnumGenerator_1_TEnum_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEBywe1ByTEUnique.NativeFieldInfoPtr_field_Public_ByValueByteWeightedEnumGenerator_1_TEnum_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<RandomEnum.ByValueByteWeightedEnumGenerator<TEnum>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEBywe1ByTEUnique.NativeFieldInfoPtr_field_Public_ByValueByteWeightedEnumGenerator_1_TEnum_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040001A6 RID: 422
				private static readonly IntPtr NativeFieldInfoPtr_weightsAccessor;

				// Token: 0x040001A7 RID: 423
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_ByValueByteWeightedEnumGenerator_1_TEnum_0;

				// Token: 0x040001A8 RID: 424
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040001A9 RID: 425
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_Byte_Int32_0;
			}
		}

		// Token: 0x02000028 RID: 40
		public class ByValueShortWeightedEnumGenerator<TEnum> : RandomEnum.ByValueWeightedEnumGenerator<TEnum, short, int> where TEnum : new()
		{
			// Token: 0x0600021F RID: 543 RVA: 0x00011010 File Offset: 0x0000F210
			[CallerCount(0)]
			public unsafe ByValueShortWeightedEnumGenerator(IRandom random, Func<TEnum, short> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByValueShortWeightedEnumGenerator<TEnum>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByValueShortWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_TEnum_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000220 RID: 544 RVA: 0x0001108C File Offset: 0x0000F28C
			// Note: this type is marked as 'beforefieldinit'.
			static ByValueShortWeightedEnumGenerator()
			{
				Il2CppClassPointerStore<RandomEnum.ByValueShortWeightedEnumGenerator<TEnum>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, "ByValueShortWeightedEnumGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByValueShortWeightedEnumGenerator<TEnum>>.NativeClassPtr);
				RandomEnum.ByValueShortWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_TEnum_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueShortWeightedEnumGenerator<TEnum>>.NativeClassPtr, 100663687);
			}

			// Token: 0x06000221 RID: 545 RVA: 0x00011106 File Offset: 0x0000F306
			public ByValueShortWeightedEnumGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040001AA RID: 426
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_TEnum_Int16_0;

			// Token: 0x02000029 RID: 41
			[ObfuscatedName("MakeIt.Random.RandomEnum/ByValueShortWeightedEnumGenerator`1/<>c__DisplayClass0_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique : Object
			{
				// Token: 0x06000222 RID: 546 RVA: 0x00011110 File Offset: 0x0000F310
				[CallerCount(0)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByValueShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByValueShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000223 RID: 547 RVA: 0x0001115C File Offset: 0x0000F35C
				[CallerCount(0)]
				public unsafe short __ctor_b__0(int index)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByValueShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Int16_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x06000224 RID: 548 RVA: 0x000111C0 File Offset: 0x0000F3C0
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique()
				{
					Il2CppClassPointerStore<RandomEnum.ByValueShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum.ByValueShortWeightedEnumGenerator<TEnum>>.NativeClassPtr, "<>c__DisplayClass0_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByValueShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique>.NativeClassPtr);
					RandomEnum.ByValueShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByValueShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique>.NativeClassPtr, "weightsAccessor");
					RandomEnum.ByValueShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByValueShortWeightedEnumGenerator_1_TEnum_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByValueShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique>.NativeClassPtr, "<>4__this");
					RandomEnum.ByValueShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique>.NativeClassPtr, 100663688);
					RandomEnum.ByValueShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Int16_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique>.NativeClassPtr, 100663689);
				}

				// Token: 0x06000225 RID: 549 RVA: 0x00002F24 File Offset: 0x00001124
				public ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000030 RID: 48
				// (get) Token: 0x06000226 RID: 550 RVA: 0x00011278 File Offset: 0x0000F478
				// (set) Token: 0x06000227 RID: 551 RVA: 0x000112AC File Offset: 0x0000F4AC
				public unsafe Func<TEnum, short> weightsAccessor
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TEnum, short>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000031 RID: 49
				// (get) Token: 0x06000228 RID: 552 RVA: 0x000112D4 File Offset: 0x0000F4D4
				// (set) Token: 0x06000229 RID: 553 RVA: 0x00011308 File Offset: 0x0000F508
				public unsafe RandomEnum.ByValueShortWeightedEnumGenerator<TEnum> field_Public_ByValueShortWeightedEnumGenerator_1_TEnum_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByValueShortWeightedEnumGenerator_1_TEnum_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<RandomEnum.ByValueShortWeightedEnumGenerator<TEnum>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByValueShortWeightedEnumGenerator_1_TEnum_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040001AB RID: 427
				private static readonly IntPtr NativeFieldInfoPtr_weightsAccessor;

				// Token: 0x040001AC RID: 428
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_ByValueShortWeightedEnumGenerator_1_TEnum_0;

				// Token: 0x040001AD RID: 429
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040001AE RID: 430
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_Int16_Int32_0;
			}
		}

		// Token: 0x0200002A RID: 42
		public class ByValueUShortWeightedEnumGenerator<TEnum> : RandomEnum.ByValueWeightedEnumGenerator<TEnum, ushort, uint> where TEnum : new()
		{
			// Token: 0x0600022A RID: 554 RVA: 0x00011330 File Offset: 0x0000F530
			[CallerCount(0)]
			public unsafe ByValueUShortWeightedEnumGenerator(IRandom random, Func<TEnum, ushort> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByValueUShortWeightedEnumGenerator<TEnum>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByValueUShortWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_TEnum_UInt16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600022B RID: 555 RVA: 0x000113AC File Offset: 0x0000F5AC
			// Note: this type is marked as 'beforefieldinit'.
			static ByValueUShortWeightedEnumGenerator()
			{
				Il2CppClassPointerStore<RandomEnum.ByValueUShortWeightedEnumGenerator<TEnum>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, "ByValueUShortWeightedEnumGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByValueUShortWeightedEnumGenerator<TEnum>>.NativeClassPtr);
				RandomEnum.ByValueUShortWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_TEnum_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueUShortWeightedEnumGenerator<TEnum>>.NativeClassPtr, 100663690);
			}

			// Token: 0x0600022C RID: 556 RVA: 0x00011426 File Offset: 0x0000F626
			public ByValueUShortWeightedEnumGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040001AF RID: 431
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_TEnum_UInt16_0;

			// Token: 0x0200002B RID: 43
			[ObfuscatedName("MakeIt.Random.RandomEnum/ByValueUShortWeightedEnumGenerator`1/<>c__DisplayClass0_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique : Object
			{
				// Token: 0x0600022D RID: 557 RVA: 0x00011430 File Offset: 0x0000F630
				[CallerCount(0)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByValueUShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByValueUShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600022E RID: 558 RVA: 0x0001147C File Offset: 0x0000F67C
				[CallerCount(0)]
				public unsafe ushort __ctor_b__0(int index)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByValueUShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_UInt16_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x0600022F RID: 559 RVA: 0x000114E0 File Offset: 0x0000F6E0
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique()
				{
					Il2CppClassPointerStore<RandomEnum.ByValueUShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum.ByValueUShortWeightedEnumGenerator<TEnum>>.NativeClassPtr, "<>c__DisplayClass0_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByValueUShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique>.NativeClassPtr);
					RandomEnum.ByValueUShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByValueUShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique>.NativeClassPtr, "weightsAccessor");
					RandomEnum.ByValueUShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByValueUShortWeightedEnumGenerator_1_TEnum_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByValueUShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique>.NativeClassPtr, "<>4__this");
					RandomEnum.ByValueUShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueUShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique>.NativeClassPtr, 100663691);
					RandomEnum.ByValueUShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_UInt16_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueUShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique>.NativeClassPtr, 100663692);
				}

				// Token: 0x06000230 RID: 560 RVA: 0x00002F24 File Offset: 0x00001124
				public ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000032 RID: 50
				// (get) Token: 0x06000231 RID: 561 RVA: 0x00011598 File Offset: 0x0000F798
				// (set) Token: 0x06000232 RID: 562 RVA: 0x000115CC File Offset: 0x0000F7CC
				public unsafe Func<TEnum, ushort> weightsAccessor
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueUShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TEnum, ushort>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueUShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000033 RID: 51
				// (get) Token: 0x06000233 RID: 563 RVA: 0x000115F4 File Offset: 0x0000F7F4
				// (set) Token: 0x06000234 RID: 564 RVA: 0x00011628 File Offset: 0x0000F828
				public unsafe RandomEnum.ByValueUShortWeightedEnumGenerator<TEnum> field_Public_ByValueUShortWeightedEnumGenerator_1_TEnum_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueUShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByValueUShortWeightedEnumGenerator_1_TEnum_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<RandomEnum.ByValueUShortWeightedEnumGenerator<TEnum>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueUShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByValueUShortWeightedEnumGenerator_1_TEnum_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040001B0 RID: 432
				private static readonly IntPtr NativeFieldInfoPtr_weightsAccessor;

				// Token: 0x040001B1 RID: 433
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_ByValueUShortWeightedEnumGenerator_1_TEnum_0;

				// Token: 0x040001B2 RID: 434
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040001B3 RID: 435
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_UInt16_Int32_0;
			}
		}

		// Token: 0x0200002C RID: 44
		public class ByValueIntWeightedEnumGenerator<TEnum> : RandomEnum.ByValueWeightedEnumGenerator<TEnum, int, int> where TEnum : new()
		{
			// Token: 0x06000235 RID: 565 RVA: 0x00011650 File Offset: 0x0000F850
			[CallerCount(0)]
			public unsafe ByValueIntWeightedEnumGenerator(IRandom random, Func<TEnum, int> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByValueIntWeightedEnumGenerator<TEnum>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByValueIntWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_TEnum_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000236 RID: 566 RVA: 0x000116CC File Offset: 0x0000F8CC
			// Note: this type is marked as 'beforefieldinit'.
			static ByValueIntWeightedEnumGenerator()
			{
				Il2CppClassPointerStore<RandomEnum.ByValueIntWeightedEnumGenerator<TEnum>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, "ByValueIntWeightedEnumGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByValueIntWeightedEnumGenerator<TEnum>>.NativeClassPtr);
				RandomEnum.ByValueIntWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_TEnum_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueIntWeightedEnumGenerator<TEnum>>.NativeClassPtr, 100663693);
			}

			// Token: 0x06000237 RID: 567 RVA: 0x00011746 File Offset: 0x0000F946
			public ByValueIntWeightedEnumGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040001B4 RID: 436
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_TEnum_Int32_0;

			// Token: 0x0200002D RID: 45
			[ObfuscatedName("MakeIt.Random.RandomEnum/ByValueIntWeightedEnumGenerator`1/<>c__DisplayClass0_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique : Object
			{
				// Token: 0x06000238 RID: 568 RVA: 0x00011750 File Offset: 0x0000F950
				[CallerCount(0)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByValueIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByValueIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000239 RID: 569 RVA: 0x0001179C File Offset: 0x0000F99C
				[CallerCount(0)]
				public unsafe int __ctor_b__0(int index)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByValueIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x0600023A RID: 570 RVA: 0x00011800 File Offset: 0x0000FA00
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique()
				{
					Il2CppClassPointerStore<RandomEnum.ByValueIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum.ByValueIntWeightedEnumGenerator<TEnum>>.NativeClassPtr, "<>c__DisplayClass0_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByValueIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique>.NativeClassPtr);
					RandomEnum.ByValueIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByValueIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique>.NativeClassPtr, "weightsAccessor");
					RandomEnum.ByValueIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByValueIntWeightedEnumGenerator_1_TEnum_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByValueIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique>.NativeClassPtr, "<>4__this");
					RandomEnum.ByValueIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique>.NativeClassPtr, 100663694);
					RandomEnum.ByValueIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique>.NativeClassPtr, 100663695);
				}

				// Token: 0x0600023B RID: 571 RVA: 0x00002F24 File Offset: 0x00001124
				public ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000034 RID: 52
				// (get) Token: 0x0600023C RID: 572 RVA: 0x000118B8 File Offset: 0x0000FAB8
				// (set) Token: 0x0600023D RID: 573 RVA: 0x000118EC File Offset: 0x0000FAEC
				public unsafe Func<TEnum, int> weightsAccessor
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TEnum, int>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000035 RID: 53
				// (get) Token: 0x0600023E RID: 574 RVA: 0x00011914 File Offset: 0x0000FB14
				// (set) Token: 0x0600023F RID: 575 RVA: 0x00011948 File Offset: 0x0000FB48
				public unsafe RandomEnum.ByValueIntWeightedEnumGenerator<TEnum> field_Public_ByValueIntWeightedEnumGenerator_1_TEnum_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByValueIntWeightedEnumGenerator_1_TEnum_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<RandomEnum.ByValueIntWeightedEnumGenerator<TEnum>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByValueIntWeightedEnumGenerator_1_TEnum_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040001B5 RID: 437
				private static readonly IntPtr NativeFieldInfoPtr_weightsAccessor;

				// Token: 0x040001B6 RID: 438
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_ByValueIntWeightedEnumGenerator_1_TEnum_0;

				// Token: 0x040001B7 RID: 439
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040001B8 RID: 440
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_Int32_Int32_0;
			}
		}

		// Token: 0x0200002E RID: 46
		public class ByValueUIntWeightedEnumGenerator<TEnum> : RandomEnum.ByValueWeightedEnumGenerator<TEnum, uint, uint> where TEnum : new()
		{
			// Token: 0x06000240 RID: 576 RVA: 0x00011970 File Offset: 0x0000FB70
			[CallerCount(0)]
			public unsafe ByValueUIntWeightedEnumGenerator(IRandom random, Func<TEnum, uint> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByValueUIntWeightedEnumGenerator<TEnum>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByValueUIntWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_TEnum_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000241 RID: 577 RVA: 0x000119EC File Offset: 0x0000FBEC
			// Note: this type is marked as 'beforefieldinit'.
			static ByValueUIntWeightedEnumGenerator()
			{
				Il2CppClassPointerStore<RandomEnum.ByValueUIntWeightedEnumGenerator<TEnum>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, "ByValueUIntWeightedEnumGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByValueUIntWeightedEnumGenerator<TEnum>>.NativeClassPtr);
				RandomEnum.ByValueUIntWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_TEnum_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueUIntWeightedEnumGenerator<TEnum>>.NativeClassPtr, 100663696);
			}

			// Token: 0x06000242 RID: 578 RVA: 0x00011A66 File Offset: 0x0000FC66
			public ByValueUIntWeightedEnumGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040001B9 RID: 441
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_TEnum_UInt32_0;

			// Token: 0x0200002F RID: 47
			[ObfuscatedName("MakeIt.Random.RandomEnum/ByValueUIntWeightedEnumGenerator`1/<>c__DisplayClass0_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique : Object
			{
				// Token: 0x06000243 RID: 579 RVA: 0x00011A70 File Offset: 0x0000FC70
				[CallerCount(0)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByValueUIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByValueUIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000244 RID: 580 RVA: 0x00011ABC File Offset: 0x0000FCBC
				[CallerCount(0)]
				public unsafe uint __ctor_b__0(int index)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByValueUIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_UInt32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x06000245 RID: 581 RVA: 0x00011B20 File Offset: 0x0000FD20
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique()
				{
					Il2CppClassPointerStore<RandomEnum.ByValueUIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum.ByValueUIntWeightedEnumGenerator<TEnum>>.NativeClassPtr, "<>c__DisplayClass0_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByValueUIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique>.NativeClassPtr);
					RandomEnum.ByValueUIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByValueUIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique>.NativeClassPtr, "weightsAccessor");
					RandomEnum.ByValueUIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByValueUIntWeightedEnumGenerator_1_TEnum_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByValueUIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique>.NativeClassPtr, "<>4__this");
					RandomEnum.ByValueUIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueUIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique>.NativeClassPtr, 100663697);
					RandomEnum.ByValueUIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueUIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique>.NativeClassPtr, 100663698);
				}

				// Token: 0x06000246 RID: 582 RVA: 0x00002F24 File Offset: 0x00001124
				public ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000036 RID: 54
				// (get) Token: 0x06000247 RID: 583 RVA: 0x00011BD8 File Offset: 0x0000FDD8
				// (set) Token: 0x06000248 RID: 584 RVA: 0x00011C0C File Offset: 0x0000FE0C
				public unsafe Func<TEnum, uint> weightsAccessor
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueUIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TEnum, uint>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueUIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000037 RID: 55
				// (get) Token: 0x06000249 RID: 585 RVA: 0x00011C34 File Offset: 0x0000FE34
				// (set) Token: 0x0600024A RID: 586 RVA: 0x00011C68 File Offset: 0x0000FE68
				public unsafe RandomEnum.ByValueUIntWeightedEnumGenerator<TEnum> field_Public_ByValueUIntWeightedEnumGenerator_1_TEnum_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueUIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByValueUIntWeightedEnumGenerator_1_TEnum_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<RandomEnum.ByValueUIntWeightedEnumGenerator<TEnum>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueUIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByValueUIntWeightedEnumGenerator_1_TEnum_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040001BA RID: 442
				private static readonly IntPtr NativeFieldInfoPtr_weightsAccessor;

				// Token: 0x040001BB RID: 443
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_ByValueUIntWeightedEnumGenerator_1_TEnum_0;

				// Token: 0x040001BC RID: 444
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040001BD RID: 445
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_UInt32_Int32_0;
			}
		}

		// Token: 0x02000030 RID: 48
		public class ByValueLongWeightedEnumGenerator<TEnum> : RandomEnum.ByValueWeightedEnumGenerator<TEnum, long, long> where TEnum : new()
		{
			// Token: 0x0600024B RID: 587 RVA: 0x00011C90 File Offset: 0x0000FE90
			[CallerCount(0)]
			public unsafe ByValueLongWeightedEnumGenerator(IRandom random, Func<TEnum, long> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByValueLongWeightedEnumGenerator<TEnum>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByValueLongWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_TEnum_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600024C RID: 588 RVA: 0x00011D0C File Offset: 0x0000FF0C
			// Note: this type is marked as 'beforefieldinit'.
			static ByValueLongWeightedEnumGenerator()
			{
				Il2CppClassPointerStore<RandomEnum.ByValueLongWeightedEnumGenerator<TEnum>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, "ByValueLongWeightedEnumGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByValueLongWeightedEnumGenerator<TEnum>>.NativeClassPtr);
				RandomEnum.ByValueLongWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_TEnum_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueLongWeightedEnumGenerator<TEnum>>.NativeClassPtr, 100663699);
			}

			// Token: 0x0600024D RID: 589 RVA: 0x00011D86 File Offset: 0x0000FF86
			public ByValueLongWeightedEnumGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040001BE RID: 446
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_TEnum_Int64_0;

			// Token: 0x02000031 RID: 49
			[ObfuscatedName("MakeIt.Random.RandomEnum/ByValueLongWeightedEnumGenerator`1/<>c__DisplayClass0_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique : Object
			{
				// Token: 0x0600024E RID: 590 RVA: 0x00011D90 File Offset: 0x0000FF90
				[CallerCount(0)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByValueLongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByValueLongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600024F RID: 591 RVA: 0x00011DDC File Offset: 0x0000FFDC
				[CallerCount(0)]
				public unsafe long __ctor_b__0(int index)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByValueLongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Int64_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x06000250 RID: 592 RVA: 0x00011E40 File Offset: 0x00010040
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique()
				{
					Il2CppClassPointerStore<RandomEnum.ByValueLongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum.ByValueLongWeightedEnumGenerator<TEnum>>.NativeClassPtr, "<>c__DisplayClass0_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByValueLongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique>.NativeClassPtr);
					RandomEnum.ByValueLongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByValueLongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique>.NativeClassPtr, "weightsAccessor");
					RandomEnum.ByValueLongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByValueLongWeightedEnumGenerator_1_TEnum_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByValueLongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique>.NativeClassPtr, "<>4__this");
					RandomEnum.ByValueLongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueLongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique>.NativeClassPtr, 100663700);
					RandomEnum.ByValueLongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Int64_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueLongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique>.NativeClassPtr, 100663701);
				}

				// Token: 0x06000251 RID: 593 RVA: 0x00002F24 File Offset: 0x00001124
				public ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000038 RID: 56
				// (get) Token: 0x06000252 RID: 594 RVA: 0x00011EF8 File Offset: 0x000100F8
				// (set) Token: 0x06000253 RID: 595 RVA: 0x00011F2C File Offset: 0x0001012C
				public unsafe Func<TEnum, long> weightsAccessor
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueLongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TEnum, long>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueLongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000039 RID: 57
				// (get) Token: 0x06000254 RID: 596 RVA: 0x00011F54 File Offset: 0x00010154
				// (set) Token: 0x06000255 RID: 597 RVA: 0x00011F88 File Offset: 0x00010188
				public unsafe RandomEnum.ByValueLongWeightedEnumGenerator<TEnum> field_Public_ByValueLongWeightedEnumGenerator_1_TEnum_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueLongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByValueLongWeightedEnumGenerator_1_TEnum_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<RandomEnum.ByValueLongWeightedEnumGenerator<TEnum>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueLongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEInweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByValueLongWeightedEnumGenerator_1_TEnum_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040001BF RID: 447
				private static readonly IntPtr NativeFieldInfoPtr_weightsAccessor;

				// Token: 0x040001C0 RID: 448
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_ByValueLongWeightedEnumGenerator_1_TEnum_0;

				// Token: 0x040001C1 RID: 449
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040001C2 RID: 450
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_Int64_Int32_0;
			}
		}

		// Token: 0x02000032 RID: 50
		public class ByValueULongWeightedEnumGenerator<TEnum> : RandomEnum.ByValueWeightedEnumGenerator<TEnum, ulong, ulong> where TEnum : new()
		{
			// Token: 0x06000256 RID: 598 RVA: 0x00011FB0 File Offset: 0x000101B0
			[CallerCount(0)]
			public unsafe ByValueULongWeightedEnumGenerator(IRandom random, Func<TEnum, ulong> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByValueULongWeightedEnumGenerator<TEnum>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByValueULongWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_TEnum_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000257 RID: 599 RVA: 0x0001202C File Offset: 0x0001022C
			// Note: this type is marked as 'beforefieldinit'.
			static ByValueULongWeightedEnumGenerator()
			{
				Il2CppClassPointerStore<RandomEnum.ByValueULongWeightedEnumGenerator<TEnum>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, "ByValueULongWeightedEnumGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByValueULongWeightedEnumGenerator<TEnum>>.NativeClassPtr);
				RandomEnum.ByValueULongWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_TEnum_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueULongWeightedEnumGenerator<TEnum>>.NativeClassPtr, 100663702);
			}

			// Token: 0x06000258 RID: 600 RVA: 0x000120A6 File Offset: 0x000102A6
			public ByValueULongWeightedEnumGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040001C3 RID: 451
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_TEnum_UInt64_0;

			// Token: 0x02000033 RID: 51
			[ObfuscatedName("MakeIt.Random.RandomEnum/ByValueULongWeightedEnumGenerator`1/<>c__DisplayClass0_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique : Object
			{
				// Token: 0x06000259 RID: 601 RVA: 0x000120B0 File Offset: 0x000102B0
				[CallerCount(0)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByValueULongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByValueULongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0600025A RID: 602 RVA: 0x000120FC File Offset: 0x000102FC
				[CallerCount(0)]
				public unsafe ulong __ctor_b__0(int index)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByValueULongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_UInt64_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x0600025B RID: 603 RVA: 0x00012160 File Offset: 0x00010360
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique()
				{
					Il2CppClassPointerStore<RandomEnum.ByValueULongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum.ByValueULongWeightedEnumGenerator<TEnum>>.NativeClassPtr, "<>c__DisplayClass0_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByValueULongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique>.NativeClassPtr);
					RandomEnum.ByValueULongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByValueULongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique>.NativeClassPtr, "weightsAccessor");
					RandomEnum.ByValueULongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByValueULongWeightedEnumGenerator_1_TEnum_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByValueULongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique>.NativeClassPtr, "<>4__this");
					RandomEnum.ByValueULongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueULongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique>.NativeClassPtr, 100663703);
					RandomEnum.ByValueULongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_UInt64_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueULongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique>.NativeClassPtr, 100663704);
				}

				// Token: 0x0600025C RID: 604 RVA: 0x00002F24 File Offset: 0x00001124
				public ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x1700003A RID: 58
				// (get) Token: 0x0600025D RID: 605 RVA: 0x00012218 File Offset: 0x00010418
				// (set) Token: 0x0600025E RID: 606 RVA: 0x0001224C File Offset: 0x0001044C
				public unsafe Func<TEnum, ulong> weightsAccessor
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueULongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TEnum, ulong>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueULongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x1700003B RID: 59
				// (get) Token: 0x0600025F RID: 607 RVA: 0x00012274 File Offset: 0x00010474
				// (set) Token: 0x06000260 RID: 608 RVA: 0x000122A8 File Offset: 0x000104A8
				public unsafe RandomEnum.ByValueULongWeightedEnumGenerator<TEnum> field_Public_ByValueULongWeightedEnumGenerator_1_TEnum_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueULongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByValueULongWeightedEnumGenerator_1_TEnum_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<RandomEnum.ByValueULongWeightedEnumGenerator<TEnum>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueULongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEUIweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByValueULongWeightedEnumGenerator_1_TEnum_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040001C4 RID: 452
				private static readonly IntPtr NativeFieldInfoPtr_weightsAccessor;

				// Token: 0x040001C5 RID: 453
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_ByValueULongWeightedEnumGenerator_1_TEnum_0;

				// Token: 0x040001C6 RID: 454
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040001C7 RID: 455
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_UInt64_Int32_0;
			}
		}

		// Token: 0x02000034 RID: 52
		public class ByValueFloatWeightedEnumGenerator<TEnum> : RandomEnum.ByValueWeightedEnumGenerator<TEnum, float, float> where TEnum : new()
		{
			// Token: 0x06000261 RID: 609 RVA: 0x000122D0 File Offset: 0x000104D0
			[CallerCount(0)]
			public unsafe ByValueFloatWeightedEnumGenerator(IRandom random, Func<TEnum, float> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByValueFloatWeightedEnumGenerator<TEnum>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByValueFloatWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_TEnum_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000262 RID: 610 RVA: 0x0001234C File Offset: 0x0001054C
			// Note: this type is marked as 'beforefieldinit'.
			static ByValueFloatWeightedEnumGenerator()
			{
				Il2CppClassPointerStore<RandomEnum.ByValueFloatWeightedEnumGenerator<TEnum>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, "ByValueFloatWeightedEnumGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByValueFloatWeightedEnumGenerator<TEnum>>.NativeClassPtr);
				RandomEnum.ByValueFloatWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_TEnum_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueFloatWeightedEnumGenerator<TEnum>>.NativeClassPtr, 100663705);
			}

			// Token: 0x06000263 RID: 611 RVA: 0x000123C6 File Offset: 0x000105C6
			public ByValueFloatWeightedEnumGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040001C8 RID: 456
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_TEnum_Single_0;

			// Token: 0x02000035 RID: 53
			[ObfuscatedName("MakeIt.Random.RandomEnum/ByValueFloatWeightedEnumGenerator`1/<>c__DisplayClass0_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedFu2TESiweBy1TEUnique : Object
			{
				// Token: 0x06000264 RID: 612 RVA: 0x000123D0 File Offset: 0x000105D0
				[CallerCount(0)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedFu2TESiweBy1TEUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByValueFloatWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TESiweBy1TEUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByValueFloatWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TESiweBy1TEUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000265 RID: 613 RVA: 0x0001241C File Offset: 0x0001061C
				[CallerCount(0)]
				public unsafe float __ctor_b__0(int index)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByValueFloatWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TESiweBy1TEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x06000266 RID: 614 RVA: 0x00012480 File Offset: 0x00010680
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedFu2TESiweBy1TEUnique()
				{
					Il2CppClassPointerStore<RandomEnum.ByValueFloatWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TESiweBy1TEUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum.ByValueFloatWeightedEnumGenerator<TEnum>>.NativeClassPtr, "<>c__DisplayClass0_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByValueFloatWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TESiweBy1TEUnique>.NativeClassPtr);
					RandomEnum.ByValueFloatWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TESiweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByValueFloatWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TESiweBy1TEUnique>.NativeClassPtr, "weightsAccessor");
					RandomEnum.ByValueFloatWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TESiweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByValueFloatWeightedEnumGenerator_1_TEnum_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByValueFloatWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TESiweBy1TEUnique>.NativeClassPtr, "<>4__this");
					RandomEnum.ByValueFloatWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TESiweBy1TEUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueFloatWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TESiweBy1TEUnique>.NativeClassPtr, 100663706);
					RandomEnum.ByValueFloatWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TESiweBy1TEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueFloatWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TESiweBy1TEUnique>.NativeClassPtr, 100663707);
				}

				// Token: 0x06000267 RID: 615 RVA: 0x00002F24 File Offset: 0x00001124
				public ObjectCompilerGeneratedNPrivateSealedFu2TESiweBy1TEUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x1700003C RID: 60
				// (get) Token: 0x06000268 RID: 616 RVA: 0x00012538 File Offset: 0x00010738
				// (set) Token: 0x06000269 RID: 617 RVA: 0x0001256C File Offset: 0x0001076C
				public unsafe Func<TEnum, float> weightsAccessor
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueFloatWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TESiweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TEnum, float>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueFloatWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TESiweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x1700003D RID: 61
				// (get) Token: 0x0600026A RID: 618 RVA: 0x00012594 File Offset: 0x00010794
				// (set) Token: 0x0600026B RID: 619 RVA: 0x000125C8 File Offset: 0x000107C8
				public unsafe RandomEnum.ByValueFloatWeightedEnumGenerator<TEnum> field_Public_ByValueFloatWeightedEnumGenerator_1_TEnum_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueFloatWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TESiweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByValueFloatWeightedEnumGenerator_1_TEnum_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<RandomEnum.ByValueFloatWeightedEnumGenerator<TEnum>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueFloatWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TESiweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByValueFloatWeightedEnumGenerator_1_TEnum_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040001C9 RID: 457
				private static readonly IntPtr NativeFieldInfoPtr_weightsAccessor;

				// Token: 0x040001CA RID: 458
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_ByValueFloatWeightedEnumGenerator_1_TEnum_0;

				// Token: 0x040001CB RID: 459
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040001CC RID: 460
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_Single_Int32_0;
			}
		}

		// Token: 0x02000036 RID: 54
		public class ByValueDoubleWeightedEnumGenerator<TEnum> : RandomEnum.ByValueWeightedEnumGenerator<TEnum, double, double> where TEnum : new()
		{
			// Token: 0x0600026C RID: 620 RVA: 0x000125F0 File Offset: 0x000107F0
			[CallerCount(0)]
			public unsafe ByValueDoubleWeightedEnumGenerator(IRandom random, Func<TEnum, double> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByValueDoubleWeightedEnumGenerator<TEnum>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByValueDoubleWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_TEnum_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600026D RID: 621 RVA: 0x0001266C File Offset: 0x0001086C
			// Note: this type is marked as 'beforefieldinit'.
			static ByValueDoubleWeightedEnumGenerator()
			{
				Il2CppClassPointerStore<RandomEnum.ByValueDoubleWeightedEnumGenerator<TEnum>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, "ByValueDoubleWeightedEnumGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByValueDoubleWeightedEnumGenerator<TEnum>>.NativeClassPtr);
				RandomEnum.ByValueDoubleWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_TEnum_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueDoubleWeightedEnumGenerator<TEnum>>.NativeClassPtr, 100663708);
			}

			// Token: 0x0600026E RID: 622 RVA: 0x000126E6 File Offset: 0x000108E6
			public ByValueDoubleWeightedEnumGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040001CD RID: 461
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_TEnum_Double_0;

			// Token: 0x02000037 RID: 55
			[ObfuscatedName("MakeIt.Random.RandomEnum/ByValueDoubleWeightedEnumGenerator`1/<>c__DisplayClass0_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedFu2TEDoweBy1TEUnique : Object
			{
				// Token: 0x0600026F RID: 623 RVA: 0x000126F0 File Offset: 0x000108F0
				[CallerCount(0)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedFu2TEDoweBy1TEUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByValueDoubleWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEDoweBy1TEUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByValueDoubleWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEDoweBy1TEUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000270 RID: 624 RVA: 0x0001273C File Offset: 0x0001093C
				[CallerCount(0)]
				public unsafe double __ctor_b__0(int index)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByValueDoubleWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEDoweBy1TEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Double_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x06000271 RID: 625 RVA: 0x000127A0 File Offset: 0x000109A0
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedFu2TEDoweBy1TEUnique()
				{
					Il2CppClassPointerStore<RandomEnum.ByValueDoubleWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEDoweBy1TEUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum.ByValueDoubleWeightedEnumGenerator<TEnum>>.NativeClassPtr, "<>c__DisplayClass0_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByValueDoubleWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEDoweBy1TEUnique>.NativeClassPtr);
					RandomEnum.ByValueDoubleWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEDoweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByValueDoubleWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEDoweBy1TEUnique>.NativeClassPtr, "weightsAccessor");
					RandomEnum.ByValueDoubleWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEDoweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByValueDoubleWeightedEnumGenerator_1_TEnum_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByValueDoubleWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEDoweBy1TEUnique>.NativeClassPtr, "<>4__this");
					RandomEnum.ByValueDoubleWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEDoweBy1TEUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueDoubleWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEDoweBy1TEUnique>.NativeClassPtr, 100663709);
					RandomEnum.ByValueDoubleWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEDoweBy1TEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Double_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByValueDoubleWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEDoweBy1TEUnique>.NativeClassPtr, 100663710);
				}

				// Token: 0x06000272 RID: 626 RVA: 0x00002F24 File Offset: 0x00001124
				public ObjectCompilerGeneratedNPrivateSealedFu2TEDoweBy1TEUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x1700003E RID: 62
				// (get) Token: 0x06000273 RID: 627 RVA: 0x00012858 File Offset: 0x00010A58
				// (set) Token: 0x06000274 RID: 628 RVA: 0x0001288C File Offset: 0x00010A8C
				public unsafe Func<TEnum, double> weightsAccessor
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueDoubleWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEDoweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TEnum, double>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueDoubleWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEDoweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x1700003F RID: 63
				// (get) Token: 0x06000275 RID: 629 RVA: 0x000128B4 File Offset: 0x00010AB4
				// (set) Token: 0x06000276 RID: 630 RVA: 0x000128E8 File Offset: 0x00010AE8
				public unsafe RandomEnum.ByValueDoubleWeightedEnumGenerator<TEnum> field_Public_ByValueDoubleWeightedEnumGenerator_1_TEnum_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueDoubleWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEDoweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByValueDoubleWeightedEnumGenerator_1_TEnum_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<RandomEnum.ByValueDoubleWeightedEnumGenerator<TEnum>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByValueDoubleWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2TEDoweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByValueDoubleWeightedEnumGenerator_1_TEnum_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040001CE RID: 462
				private static readonly IntPtr NativeFieldInfoPtr_weightsAccessor;

				// Token: 0x040001CF RID: 463
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_ByValueDoubleWeightedEnumGenerator_1_TEnum_0;

				// Token: 0x040001D0 RID: 464
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040001D1 RID: 465
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_Double_Int32_0;
			}
		}

		// Token: 0x02000038 RID: 56
		public class ByNameEnumGeneratorBase<TEnum> : Object where TEnum : new()
		{
			// Token: 0x06000277 RID: 631 RVA: 0x00012910 File Offset: 0x00010B10
			[CallerCount(0)]
			public unsafe ByNameEnumGeneratorBase()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByNameEnumGeneratorBase<TEnum>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByNameEnumGeneratorBase<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000278 RID: 632 RVA: 0x0001295C File Offset: 0x00010B5C
			[CallerCount(0)]
			public unsafe virtual TEnum Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomEnum.ByNameEnumGeneratorBase<TEnum>.NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_TEnum_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TEnum>(intPtr, false, true);
			}

			// Token: 0x06000279 RID: 633 RVA: 0x000129B4 File Offset: 0x00010BB4
			[CallerCount(0)]
			public unsafe virtual string NextName()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomEnum.ByNameEnumGeneratorBase<TEnum>.NativeMethodInfoPtr_NextName_Public_Abstract_Virtual_New_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0600027A RID: 634 RVA: 0x00012A0C File Offset: 0x00010C0C
			[CallerCount(0)]
			public unsafe virtual TEnum Next(out string name)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr = 0;
					ptr2 = &intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomEnum.ByNameEnumGeneratorBase<TEnum>.NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_TEnum_byref_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					name = IL2CPP.Il2CppStringToManaged(intPtr);
					return IL2CPP.PointerToValueGeneric<TEnum>(intPtr2, false, true);
				}
			}

			// Token: 0x0600027B RID: 635 RVA: 0x00012A8C File Offset: 0x00010C8C
			// Note: this type is marked as 'beforefieldinit'.
			static ByNameEnumGeneratorBase()
			{
				Il2CppClassPointerStore<RandomEnum.ByNameEnumGeneratorBase<TEnum>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, "ByNameEnumGeneratorBase`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByNameEnumGeneratorBase<TEnum>>.NativeClassPtr);
				RandomEnum.ByNameEnumGeneratorBase<TEnum>.NativeFieldInfoPtr__values = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByNameEnumGeneratorBase<TEnum>>.NativeClassPtr, "_values");
				RandomEnum.ByNameEnumGeneratorBase<TEnum>.NativeFieldInfoPtr__names = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByNameEnumGeneratorBase<TEnum>>.NativeClassPtr, "_names");
				RandomEnum.ByNameEnumGeneratorBase<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameEnumGeneratorBase<TEnum>>.NativeClassPtr, 100663711);
				RandomEnum.ByNameEnumGeneratorBase<TEnum>.NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_TEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameEnumGeneratorBase<TEnum>>.NativeClassPtr, 100663712);
				RandomEnum.ByNameEnumGeneratorBase<TEnum>.NativeMethodInfoPtr_NextName_Public_Abstract_Virtual_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameEnumGeneratorBase<TEnum>>.NativeClassPtr, 100663713);
				RandomEnum.ByNameEnumGeneratorBase<TEnum>.NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_TEnum_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameEnumGeneratorBase<TEnum>>.NativeClassPtr, 100663714);
			}

			// Token: 0x0600027C RID: 636 RVA: 0x00002F24 File Offset: 0x00001124
			public ByNameEnumGeneratorBase(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000040 RID: 64
			// (get) Token: 0x0600027D RID: 637 RVA: 0x00012B6C File Offset: 0x00010D6C
			// (set) Token: 0x0600027E RID: 638 RVA: 0x00012B95 File Offset: 0x00010D95
			public unsafe Il2CppArrayBase<TEnum> _values
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameEnumGeneratorBase<TEnum>.NativeFieldInfoPtr__values);
					return Il2CppArrayBase<TEnum>.WrapNativeGenericArrayPointer(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameEnumGeneratorBase<TEnum>.NativeFieldInfoPtr__values), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000041 RID: 65
			// (get) Token: 0x0600027F RID: 639 RVA: 0x00012BBC File Offset: 0x00010DBC
			// (set) Token: 0x06000280 RID: 640 RVA: 0x00012BF0 File Offset: 0x00010DF0
			public unsafe Il2CppStringArray _names
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameEnumGeneratorBase<TEnum>.NativeFieldInfoPtr__names);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameEnumGeneratorBase<TEnum>.NativeFieldInfoPtr__names), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040001D2 RID: 466
			private static readonly IntPtr NativeFieldInfoPtr__values;

			// Token: 0x040001D3 RID: 467
			private static readonly IntPtr NativeFieldInfoPtr__names;

			// Token: 0x040001D4 RID: 468
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040001D5 RID: 469
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_TEnum_0;

			// Token: 0x040001D6 RID: 470
			private static readonly IntPtr NativeMethodInfoPtr_NextName_Public_Abstract_Virtual_New_String_0;

			// Token: 0x040001D7 RID: 471
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Abstract_Virtual_New_TEnum_byref_String_0;
		}

		// Token: 0x02000039 RID: 57
		public class ByNameEnumGenerator<TEnum> : RandomEnum.ByNameEnumGeneratorBase<TEnum> where TEnum : new()
		{
			// Token: 0x06000281 RID: 641 RVA: 0x00012C18 File Offset: 0x00010E18
			[CallerCount(0)]
			public unsafe ByNameEnumGenerator(IRandom random)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByNameEnumGenerator<TEnum>>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByNameEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000282 RID: 642 RVA: 0x00012C7C File Offset: 0x00010E7C
			[CallerCount(0)]
			public unsafe override TEnum Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomEnum.ByNameEnumGenerator<TEnum>.NativeMethodInfoPtr_Next_Public_Virtual_TEnum_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TEnum>(intPtr, false, true);
			}

			// Token: 0x06000283 RID: 643 RVA: 0x00012CD4 File Offset: 0x00010ED4
			[CallerCount(0)]
			public unsafe override string NextName()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomEnum.ByNameEnumGenerator<TEnum>.NativeMethodInfoPtr_NextName_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06000284 RID: 644 RVA: 0x00012D2C File Offset: 0x00010F2C
			[CallerCount(0)]
			public unsafe override TEnum Next(out string name)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr = 0;
					ptr2 = &intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomEnum.ByNameEnumGenerator<TEnum>.NativeMethodInfoPtr_Next_Public_Virtual_TEnum_byref_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					name = IL2CPP.Il2CppStringToManaged(intPtr);
					return IL2CPP.PointerToValueGeneric<TEnum>(intPtr2, false, true);
				}
			}

			// Token: 0x06000285 RID: 645 RVA: 0x00012DAC File Offset: 0x00010FAC
			// Note: this type is marked as 'beforefieldinit'.
			static ByNameEnumGenerator()
			{
				Il2CppClassPointerStore<RandomEnum.ByNameEnumGenerator<TEnum>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, "ByNameEnumGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByNameEnumGenerator<TEnum>>.NativeClassPtr);
				RandomEnum.ByNameEnumGenerator<TEnum>.NativeFieldInfoPtr__indexGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByNameEnumGenerator<TEnum>>.NativeClassPtr, "_indexGenerator");
				RandomEnum.ByNameEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameEnumGenerator<TEnum>>.NativeClassPtr, 100663715);
				RandomEnum.ByNameEnumGenerator<TEnum>.NativeMethodInfoPtr_Next_Public_Virtual_TEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameEnumGenerator<TEnum>>.NativeClassPtr, 100663716);
				RandomEnum.ByNameEnumGenerator<TEnum>.NativeMethodInfoPtr_NextName_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameEnumGenerator<TEnum>>.NativeClassPtr, 100663717);
				RandomEnum.ByNameEnumGenerator<TEnum>.NativeMethodInfoPtr_Next_Public_Virtual_TEnum_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameEnumGenerator<TEnum>>.NativeClassPtr, 100663718);
			}

			// Token: 0x06000286 RID: 646 RVA: 0x00012E76 File Offset: 0x00011076
			public ByNameEnumGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000042 RID: 66
			// (get) Token: 0x06000287 RID: 647 RVA: 0x00012E80 File Offset: 0x00011080
			// (set) Token: 0x06000288 RID: 648 RVA: 0x00012EB4 File Offset: 0x000110B4
			public unsafe IRangeGenerator<int> _indexGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameEnumGenerator<TEnum>.NativeFieldInfoPtr__indexGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRangeGenerator<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameEnumGenerator<TEnum>.NativeFieldInfoPtr__indexGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040001D8 RID: 472
			private static readonly IntPtr NativeFieldInfoPtr__indexGenerator;

			// Token: 0x040001D9 RID: 473
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_0;

			// Token: 0x040001DA RID: 474
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_TEnum_0;

			// Token: 0x040001DB RID: 475
			private static readonly IntPtr NativeMethodInfoPtr_NextName_Public_Virtual_String_0;

			// Token: 0x040001DC RID: 476
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_TEnum_byref_String_0;
		}

		// Token: 0x0200003A RID: 58
		public class ByNameWeightedEnumGenerator<TEnum, TWeight, TWeightSum> : RandomEnum.ByNameEnumGeneratorBase<TEnum> where TEnum : new()
		{
			// Token: 0x06000289 RID: 649 RVA: 0x00012EDC File Offset: 0x000110DC
			[CallerCount(0)]
			public unsafe override TEnum Next()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomEnum.ByNameWeightedEnumGenerator<TEnum, TWeight, TWeightSum>.NativeMethodInfoPtr_Next_Public_Virtual_TEnum_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TEnum>(intPtr, false, true);
			}

			// Token: 0x0600028A RID: 650 RVA: 0x00012F34 File Offset: 0x00011134
			[CallerCount(0)]
			public unsafe override string NextName()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomEnum.ByNameWeightedEnumGenerator<TEnum, TWeight, TWeightSum>.NativeMethodInfoPtr_NextName_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0600028B RID: 651 RVA: 0x00012F8C File Offset: 0x0001118C
			[CallerCount(0)]
			public unsafe override TEnum Next(out string name)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr = 0;
					ptr2 = &intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RandomEnum.ByNameWeightedEnumGenerator<TEnum, TWeight, TWeightSum>.NativeMethodInfoPtr_Next_Public_Virtual_TEnum_byref_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					name = IL2CPP.Il2CppStringToManaged(intPtr);
					return IL2CPP.PointerToValueGeneric<TEnum>(intPtr2, false, true);
				}
			}

			// Token: 0x0600028C RID: 652 RVA: 0x0001300C File Offset: 0x0001120C
			[CallerCount(0)]
			public unsafe ByNameWeightedEnumGenerator()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByNameWeightedEnumGenerator<TEnum, TWeight, TWeightSum>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByNameWeightedEnumGenerator<TEnum, TWeight, TWeightSum>.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600028D RID: 653 RVA: 0x00013058 File Offset: 0x00011258
			// Note: this type is marked as 'beforefieldinit'.
			static ByNameWeightedEnumGenerator()
			{
				Il2CppClassPointerStore<RandomEnum.ByNameWeightedEnumGenerator<TEnum, TWeight, TWeightSum>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, "ByNameWeightedEnumGenerator`3"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TWeight>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TWeightSum>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByNameWeightedEnumGenerator<TEnum, TWeight, TWeightSum>>.NativeClassPtr);
				RandomEnum.ByNameWeightedEnumGenerator<TEnum, TWeight, TWeightSum>.NativeFieldInfoPtr__indexGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByNameWeightedEnumGenerator<TEnum, TWeight, TWeightSum>>.NativeClassPtr, "_indexGenerator");
				RandomEnum.ByNameWeightedEnumGenerator<TEnum, TWeight, TWeightSum>.NativeMethodInfoPtr_Next_Public_Virtual_TEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameWeightedEnumGenerator<TEnum, TWeight, TWeightSum>>.NativeClassPtr, 100663719);
				RandomEnum.ByNameWeightedEnumGenerator<TEnum, TWeight, TWeightSum>.NativeMethodInfoPtr_NextName_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameWeightedEnumGenerator<TEnum, TWeight, TWeightSum>>.NativeClassPtr, 100663720);
				RandomEnum.ByNameWeightedEnumGenerator<TEnum, TWeight, TWeightSum>.NativeMethodInfoPtr_Next_Public_Virtual_TEnum_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameWeightedEnumGenerator<TEnum, TWeight, TWeightSum>>.NativeClassPtr, 100663721);
				RandomEnum.ByNameWeightedEnumGenerator<TEnum, TWeight, TWeightSum>.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameWeightedEnumGenerator<TEnum, TWeight, TWeightSum>>.NativeClassPtr, 100663722);
			}

			// Token: 0x0600028E RID: 654 RVA: 0x00012E76 File Offset: 0x00011076
			public ByNameWeightedEnumGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000043 RID: 67
			// (get) Token: 0x0600028F RID: 655 RVA: 0x00013148 File Offset: 0x00011348
			// (set) Token: 0x06000290 RID: 656 RVA: 0x0001317C File Offset: 0x0001137C
			public unsafe IWeightedIndexGenerator<TWeight, TWeightSum> _indexGenerator
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameWeightedEnumGenerator<TEnum, TWeight, TWeightSum>.NativeFieldInfoPtr__indexGenerator);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IWeightedIndexGenerator<TWeight, TWeightSum>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameWeightedEnumGenerator<TEnum, TWeight, TWeightSum>.NativeFieldInfoPtr__indexGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040001DD RID: 477
			private static readonly IntPtr NativeFieldInfoPtr__indexGenerator;

			// Token: 0x040001DE RID: 478
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_TEnum_0;

			// Token: 0x040001DF RID: 479
			private static readonly IntPtr NativeMethodInfoPtr_NextName_Public_Virtual_String_0;

			// Token: 0x040001E0 RID: 480
			private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_TEnum_byref_String_0;

			// Token: 0x040001E1 RID: 481
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
		}

		// Token: 0x0200003B RID: 59
		public class ByNameSByteWeightedEnumGenerator<TEnum> : RandomEnum.ByNameWeightedEnumGenerator<TEnum, sbyte, int> where TEnum : new()
		{
			// Token: 0x06000291 RID: 657 RVA: 0x000131A4 File Offset: 0x000113A4
			[CallerCount(0)]
			public unsafe ByNameSByteWeightedEnumGenerator(IRandom random, Func<string, sbyte> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByNameSByteWeightedEnumGenerator<TEnum>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByNameSByteWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_String_SByte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000292 RID: 658 RVA: 0x00013220 File Offset: 0x00011420
			// Note: this type is marked as 'beforefieldinit'.
			static ByNameSByteWeightedEnumGenerator()
			{
				Il2CppClassPointerStore<RandomEnum.ByNameSByteWeightedEnumGenerator<TEnum>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, "ByNameSByteWeightedEnumGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByNameSByteWeightedEnumGenerator<TEnum>>.NativeClassPtr);
				RandomEnum.ByNameSByteWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_String_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameSByteWeightedEnumGenerator<TEnum>>.NativeClassPtr, 100663723);
			}

			// Token: 0x06000293 RID: 659 RVA: 0x0001329A File Offset: 0x0001149A
			public ByNameSByteWeightedEnumGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040001E2 RID: 482
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_String_SByte_0;

			// Token: 0x0200003C RID: 60
			[ObfuscatedName("MakeIt.Random.RandomEnum/ByNameSByteWeightedEnumGenerator`1/<>c__DisplayClass0_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedFu2StSBweBy1TEUnique : Object
			{
				// Token: 0x06000294 RID: 660 RVA: 0x000132A4 File Offset: 0x000114A4
				[CallerCount(0)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedFu2StSBweBy1TEUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByNameSByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StSBweBy1TEUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByNameSByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StSBweBy1TEUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000295 RID: 661 RVA: 0x000132F0 File Offset: 0x000114F0
				[CallerCount(0)]
				public unsafe sbyte __ctor_b__0(int index)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByNameSByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StSBweBy1TEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_SByte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x06000296 RID: 662 RVA: 0x00013354 File Offset: 0x00011554
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedFu2StSBweBy1TEUnique()
				{
					Il2CppClassPointerStore<RandomEnum.ByNameSByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StSBweBy1TEUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum.ByNameSByteWeightedEnumGenerator<TEnum>>.NativeClassPtr, "<>c__DisplayClass0_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByNameSByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StSBweBy1TEUnique>.NativeClassPtr);
					RandomEnum.ByNameSByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StSBweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByNameSByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StSBweBy1TEUnique>.NativeClassPtr, "weightsAccessor");
					RandomEnum.ByNameSByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StSBweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByNameSByteWeightedEnumGenerator_1_TEnum_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByNameSByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StSBweBy1TEUnique>.NativeClassPtr, "<>4__this");
					RandomEnum.ByNameSByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StSBweBy1TEUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameSByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StSBweBy1TEUnique>.NativeClassPtr, 100663724);
					RandomEnum.ByNameSByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StSBweBy1TEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_SByte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameSByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StSBweBy1TEUnique>.NativeClassPtr, 100663725);
				}

				// Token: 0x06000297 RID: 663 RVA: 0x00002F24 File Offset: 0x00001124
				public ObjectCompilerGeneratedNPrivateSealedFu2StSBweBy1TEUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000044 RID: 68
				// (get) Token: 0x06000298 RID: 664 RVA: 0x0001340C File Offset: 0x0001160C
				// (set) Token: 0x06000299 RID: 665 RVA: 0x00013440 File Offset: 0x00011640
				public unsafe Func<string, sbyte> weightsAccessor
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameSByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StSBweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, sbyte>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameSByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StSBweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000045 RID: 69
				// (get) Token: 0x0600029A RID: 666 RVA: 0x00013468 File Offset: 0x00011668
				// (set) Token: 0x0600029B RID: 667 RVA: 0x0001349C File Offset: 0x0001169C
				public unsafe RandomEnum.ByNameSByteWeightedEnumGenerator<TEnum> field_Public_ByNameSByteWeightedEnumGenerator_1_TEnum_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameSByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StSBweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByNameSByteWeightedEnumGenerator_1_TEnum_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<RandomEnum.ByNameSByteWeightedEnumGenerator<TEnum>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameSByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StSBweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByNameSByteWeightedEnumGenerator_1_TEnum_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040001E3 RID: 483
				private static readonly IntPtr NativeFieldInfoPtr_weightsAccessor;

				// Token: 0x040001E4 RID: 484
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_ByNameSByteWeightedEnumGenerator_1_TEnum_0;

				// Token: 0x040001E5 RID: 485
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040001E6 RID: 486
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_SByte_Int32_0;
			}
		}

		// Token: 0x0200003D RID: 61
		public class ByNameByteWeightedEnumGenerator<TEnum> : RandomEnum.ByNameWeightedEnumGenerator<TEnum, byte, uint> where TEnum : new()
		{
			// Token: 0x0600029C RID: 668 RVA: 0x000134C4 File Offset: 0x000116C4
			[CallerCount(0)]
			public unsafe ByNameByteWeightedEnumGenerator(IRandom random, Func<string, byte> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByNameByteWeightedEnumGenerator<TEnum>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByNameByteWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_String_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600029D RID: 669 RVA: 0x00013540 File Offset: 0x00011740
			// Note: this type is marked as 'beforefieldinit'.
			static ByNameByteWeightedEnumGenerator()
			{
				Il2CppClassPointerStore<RandomEnum.ByNameByteWeightedEnumGenerator<TEnum>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, "ByNameByteWeightedEnumGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByNameByteWeightedEnumGenerator<TEnum>>.NativeClassPtr);
				RandomEnum.ByNameByteWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_String_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameByteWeightedEnumGenerator<TEnum>>.NativeClassPtr, 100663726);
			}

			// Token: 0x0600029E RID: 670 RVA: 0x000135BA File Offset: 0x000117BA
			public ByNameByteWeightedEnumGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040001E7 RID: 487
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_String_Byte_0;

			// Token: 0x0200003E RID: 62
			[ObfuscatedName("MakeIt.Random.RandomEnum/ByNameByteWeightedEnumGenerator`1/<>c__DisplayClass0_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedFu2StBywe1ByTEUnique : Object
			{
				// Token: 0x0600029F RID: 671 RVA: 0x000135C4 File Offset: 0x000117C4
				[CallerCount(0)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedFu2StBywe1ByTEUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByNameByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StBywe1ByTEUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByNameByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StBywe1ByTEUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060002A0 RID: 672 RVA: 0x00013610 File Offset: 0x00011810
				[CallerCount(0)]
				public unsafe byte __ctor_b__0(int index)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByNameByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StBywe1ByTEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x060002A1 RID: 673 RVA: 0x00013674 File Offset: 0x00011874
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedFu2StBywe1ByTEUnique()
				{
					Il2CppClassPointerStore<RandomEnum.ByNameByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StBywe1ByTEUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum.ByNameByteWeightedEnumGenerator<TEnum>>.NativeClassPtr, "<>c__DisplayClass0_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByNameByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StBywe1ByTEUnique>.NativeClassPtr);
					RandomEnum.ByNameByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StBywe1ByTEUnique.NativeFieldInfoPtr_weightsAccessor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByNameByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StBywe1ByTEUnique>.NativeClassPtr, "weightsAccessor");
					RandomEnum.ByNameByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StBywe1ByTEUnique.NativeFieldInfoPtr_field_Public_ByNameByteWeightedEnumGenerator_1_TEnum_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByNameByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StBywe1ByTEUnique>.NativeClassPtr, "<>4__this");
					RandomEnum.ByNameByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StBywe1ByTEUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StBywe1ByTEUnique>.NativeClassPtr, 100663727);
					RandomEnum.ByNameByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StBywe1ByTEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StBywe1ByTEUnique>.NativeClassPtr, 100663728);
				}

				// Token: 0x060002A2 RID: 674 RVA: 0x00002F24 File Offset: 0x00001124
				public ObjectCompilerGeneratedNPrivateSealedFu2StBywe1ByTEUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000046 RID: 70
				// (get) Token: 0x060002A3 RID: 675 RVA: 0x0001372C File Offset: 0x0001192C
				// (set) Token: 0x060002A4 RID: 676 RVA: 0x00013760 File Offset: 0x00011960
				public unsafe Func<string, byte> weightsAccessor
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StBywe1ByTEUnique.NativeFieldInfoPtr_weightsAccessor);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, byte>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StBywe1ByTEUnique.NativeFieldInfoPtr_weightsAccessor), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000047 RID: 71
				// (get) Token: 0x060002A5 RID: 677 RVA: 0x00013788 File Offset: 0x00011988
				// (set) Token: 0x060002A6 RID: 678 RVA: 0x000137BC File Offset: 0x000119BC
				public unsafe RandomEnum.ByNameByteWeightedEnumGenerator<TEnum> field_Public_ByNameByteWeightedEnumGenerator_1_TEnum_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StBywe1ByTEUnique.NativeFieldInfoPtr_field_Public_ByNameByteWeightedEnumGenerator_1_TEnum_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<RandomEnum.ByNameByteWeightedEnumGenerator<TEnum>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameByteWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StBywe1ByTEUnique.NativeFieldInfoPtr_field_Public_ByNameByteWeightedEnumGenerator_1_TEnum_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040001E8 RID: 488
				private static readonly IntPtr NativeFieldInfoPtr_weightsAccessor;

				// Token: 0x040001E9 RID: 489
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_ByNameByteWeightedEnumGenerator_1_TEnum_0;

				// Token: 0x040001EA RID: 490
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040001EB RID: 491
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_Byte_Int32_0;
			}
		}

		// Token: 0x0200003F RID: 63
		public class ByNameShortWeightedEnumGenerator<TEnum> : RandomEnum.ByNameWeightedEnumGenerator<TEnum, short, int> where TEnum : new()
		{
			// Token: 0x060002A7 RID: 679 RVA: 0x000137E4 File Offset: 0x000119E4
			[CallerCount(0)]
			public unsafe ByNameShortWeightedEnumGenerator(IRandom random, Func<string, short> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByNameShortWeightedEnumGenerator<TEnum>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByNameShortWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_String_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002A8 RID: 680 RVA: 0x00013860 File Offset: 0x00011A60
			// Note: this type is marked as 'beforefieldinit'.
			static ByNameShortWeightedEnumGenerator()
			{
				Il2CppClassPointerStore<RandomEnum.ByNameShortWeightedEnumGenerator<TEnum>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, "ByNameShortWeightedEnumGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByNameShortWeightedEnumGenerator<TEnum>>.NativeClassPtr);
				RandomEnum.ByNameShortWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_String_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameShortWeightedEnumGenerator<TEnum>>.NativeClassPtr, 100663729);
			}

			// Token: 0x060002A9 RID: 681 RVA: 0x000138DA File Offset: 0x00011ADA
			public ByNameShortWeightedEnumGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040001EC RID: 492
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_String_Int16_0;

			// Token: 0x02000040 RID: 64
			[ObfuscatedName("MakeIt.Random.RandomEnum/ByNameShortWeightedEnumGenerator`1/<>c__DisplayClass0_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique : Object
			{
				// Token: 0x060002AA RID: 682 RVA: 0x000138E4 File Offset: 0x00011AE4
				[CallerCount(0)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByNameShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByNameShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060002AB RID: 683 RVA: 0x00013930 File Offset: 0x00011B30
				[CallerCount(0)]
				public unsafe short __ctor_b__0(int index)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByNameShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Int16_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x060002AC RID: 684 RVA: 0x00013994 File Offset: 0x00011B94
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique()
				{
					Il2CppClassPointerStore<RandomEnum.ByNameShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum.ByNameShortWeightedEnumGenerator<TEnum>>.NativeClassPtr, "<>c__DisplayClass0_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByNameShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique>.NativeClassPtr);
					RandomEnum.ByNameShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByNameShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique>.NativeClassPtr, "weightsAccessor");
					RandomEnum.ByNameShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByNameShortWeightedEnumGenerator_1_TEnum_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByNameShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique>.NativeClassPtr, "<>4__this");
					RandomEnum.ByNameShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique>.NativeClassPtr, 100663730);
					RandomEnum.ByNameShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Int16_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique>.NativeClassPtr, 100663731);
				}

				// Token: 0x060002AD RID: 685 RVA: 0x00002F24 File Offset: 0x00001124
				public ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000048 RID: 72
				// (get) Token: 0x060002AE RID: 686 RVA: 0x00013A4C File Offset: 0x00011C4C
				// (set) Token: 0x060002AF RID: 687 RVA: 0x00013A80 File Offset: 0x00011C80
				public unsafe Func<string, short> weightsAccessor
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, short>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000049 RID: 73
				// (get) Token: 0x060002B0 RID: 688 RVA: 0x00013AA8 File Offset: 0x00011CA8
				// (set) Token: 0x060002B1 RID: 689 RVA: 0x00013ADC File Offset: 0x00011CDC
				public unsafe RandomEnum.ByNameShortWeightedEnumGenerator<TEnum> field_Public_ByNameShortWeightedEnumGenerator_1_TEnum_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByNameShortWeightedEnumGenerator_1_TEnum_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<RandomEnum.ByNameShortWeightedEnumGenerator<TEnum>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByNameShortWeightedEnumGenerator_1_TEnum_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040001ED RID: 493
				private static readonly IntPtr NativeFieldInfoPtr_weightsAccessor;

				// Token: 0x040001EE RID: 494
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_ByNameShortWeightedEnumGenerator_1_TEnum_0;

				// Token: 0x040001EF RID: 495
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040001F0 RID: 496
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_Int16_Int32_0;
			}
		}

		// Token: 0x02000041 RID: 65
		public class ByNameUShortWeightedEnumGenerator<TEnum> : RandomEnum.ByNameWeightedEnumGenerator<TEnum, ushort, uint> where TEnum : new()
		{
			// Token: 0x060002B2 RID: 690 RVA: 0x00013B04 File Offset: 0x00011D04
			[CallerCount(0)]
			public unsafe ByNameUShortWeightedEnumGenerator(IRandom random, Func<string, ushort> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByNameUShortWeightedEnumGenerator<TEnum>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByNameUShortWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_String_UInt16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002B3 RID: 691 RVA: 0x00013B80 File Offset: 0x00011D80
			// Note: this type is marked as 'beforefieldinit'.
			static ByNameUShortWeightedEnumGenerator()
			{
				Il2CppClassPointerStore<RandomEnum.ByNameUShortWeightedEnumGenerator<TEnum>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, "ByNameUShortWeightedEnumGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByNameUShortWeightedEnumGenerator<TEnum>>.NativeClassPtr);
				RandomEnum.ByNameUShortWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_String_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameUShortWeightedEnumGenerator<TEnum>>.NativeClassPtr, 100663732);
			}

			// Token: 0x060002B4 RID: 692 RVA: 0x00013BFA File Offset: 0x00011DFA
			public ByNameUShortWeightedEnumGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040001F1 RID: 497
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_String_UInt16_0;

			// Token: 0x02000042 RID: 66
			[ObfuscatedName("MakeIt.Random.RandomEnum/ByNameUShortWeightedEnumGenerator`1/<>c__DisplayClass0_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique : Object
			{
				// Token: 0x060002B5 RID: 693 RVA: 0x00013C04 File Offset: 0x00011E04
				[CallerCount(0)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByNameUShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByNameUShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060002B6 RID: 694 RVA: 0x00013C50 File Offset: 0x00011E50
				[CallerCount(0)]
				public unsafe ushort __ctor_b__0(int index)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByNameUShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_UInt16_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x060002B7 RID: 695 RVA: 0x00013CB4 File Offset: 0x00011EB4
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique()
				{
					Il2CppClassPointerStore<RandomEnum.ByNameUShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum.ByNameUShortWeightedEnumGenerator<TEnum>>.NativeClassPtr, "<>c__DisplayClass0_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByNameUShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique>.NativeClassPtr);
					RandomEnum.ByNameUShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByNameUShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique>.NativeClassPtr, "weightsAccessor");
					RandomEnum.ByNameUShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByNameUShortWeightedEnumGenerator_1_TEnum_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByNameUShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique>.NativeClassPtr, "<>4__this");
					RandomEnum.ByNameUShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameUShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique>.NativeClassPtr, 100663733);
					RandomEnum.ByNameUShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_UInt16_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameUShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique>.NativeClassPtr, 100663734);
				}

				// Token: 0x060002B8 RID: 696 RVA: 0x00002F24 File Offset: 0x00001124
				public ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x1700004A RID: 74
				// (get) Token: 0x060002B9 RID: 697 RVA: 0x00013D6C File Offset: 0x00011F6C
				// (set) Token: 0x060002BA RID: 698 RVA: 0x00013DA0 File Offset: 0x00011FA0
				public unsafe Func<string, ushort> weightsAccessor
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameUShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, ushort>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameUShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x1700004B RID: 75
				// (get) Token: 0x060002BB RID: 699 RVA: 0x00013DC8 File Offset: 0x00011FC8
				// (set) Token: 0x060002BC RID: 700 RVA: 0x00013DFC File Offset: 0x00011FFC
				public unsafe RandomEnum.ByNameUShortWeightedEnumGenerator<TEnum> field_Public_ByNameUShortWeightedEnumGenerator_1_TEnum_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameUShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByNameUShortWeightedEnumGenerator_1_TEnum_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<RandomEnum.ByNameUShortWeightedEnumGenerator<TEnum>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameUShortWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByNameUShortWeightedEnumGenerator_1_TEnum_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040001F2 RID: 498
				private static readonly IntPtr NativeFieldInfoPtr_weightsAccessor;

				// Token: 0x040001F3 RID: 499
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_ByNameUShortWeightedEnumGenerator_1_TEnum_0;

				// Token: 0x040001F4 RID: 500
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040001F5 RID: 501
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_UInt16_Int32_0;
			}
		}

		// Token: 0x02000043 RID: 67
		public class ByNameIntWeightedEnumGenerator<TEnum> : RandomEnum.ByNameWeightedEnumGenerator<TEnum, int, int> where TEnum : new()
		{
			// Token: 0x060002BD RID: 701 RVA: 0x00013E24 File Offset: 0x00012024
			[CallerCount(0)]
			public unsafe ByNameIntWeightedEnumGenerator(IRandom random, Func<string, int> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByNameIntWeightedEnumGenerator<TEnum>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByNameIntWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002BE RID: 702 RVA: 0x00013EA0 File Offset: 0x000120A0
			// Note: this type is marked as 'beforefieldinit'.
			static ByNameIntWeightedEnumGenerator()
			{
				Il2CppClassPointerStore<RandomEnum.ByNameIntWeightedEnumGenerator<TEnum>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, "ByNameIntWeightedEnumGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByNameIntWeightedEnumGenerator<TEnum>>.NativeClassPtr);
				RandomEnum.ByNameIntWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameIntWeightedEnumGenerator<TEnum>>.NativeClassPtr, 100663735);
			}

			// Token: 0x060002BF RID: 703 RVA: 0x00013F1A File Offset: 0x0001211A
			public ByNameIntWeightedEnumGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040001F6 RID: 502
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_String_Int32_0;

			// Token: 0x02000044 RID: 68
			[ObfuscatedName("MakeIt.Random.RandomEnum/ByNameIntWeightedEnumGenerator`1/<>c__DisplayClass0_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique : Object
			{
				// Token: 0x060002C0 RID: 704 RVA: 0x00013F24 File Offset: 0x00012124
				[CallerCount(0)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByNameIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByNameIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060002C1 RID: 705 RVA: 0x00013F70 File Offset: 0x00012170
				[CallerCount(0)]
				public unsafe int __ctor_b__0(int index)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByNameIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x060002C2 RID: 706 RVA: 0x00013FD4 File Offset: 0x000121D4
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique()
				{
					Il2CppClassPointerStore<RandomEnum.ByNameIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum.ByNameIntWeightedEnumGenerator<TEnum>>.NativeClassPtr, "<>c__DisplayClass0_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByNameIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique>.NativeClassPtr);
					RandomEnum.ByNameIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByNameIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique>.NativeClassPtr, "weightsAccessor");
					RandomEnum.ByNameIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByNameIntWeightedEnumGenerator_1_TEnum_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByNameIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique>.NativeClassPtr, "<>4__this");
					RandomEnum.ByNameIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique>.NativeClassPtr, 100663736);
					RandomEnum.ByNameIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique>.NativeClassPtr, 100663737);
				}

				// Token: 0x060002C3 RID: 707 RVA: 0x00002F24 File Offset: 0x00001124
				public ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x1700004C RID: 76
				// (get) Token: 0x060002C4 RID: 708 RVA: 0x0001408C File Offset: 0x0001228C
				// (set) Token: 0x060002C5 RID: 709 RVA: 0x000140C0 File Offset: 0x000122C0
				public unsafe Func<string, int> weightsAccessor
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, int>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x1700004D RID: 77
				// (get) Token: 0x060002C6 RID: 710 RVA: 0x000140E8 File Offset: 0x000122E8
				// (set) Token: 0x060002C7 RID: 711 RVA: 0x0001411C File Offset: 0x0001231C
				public unsafe RandomEnum.ByNameIntWeightedEnumGenerator<TEnum> field_Public_ByNameIntWeightedEnumGenerator_1_TEnum_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByNameIntWeightedEnumGenerator_1_TEnum_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<RandomEnum.ByNameIntWeightedEnumGenerator<TEnum>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByNameIntWeightedEnumGenerator_1_TEnum_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040001F7 RID: 503
				private static readonly IntPtr NativeFieldInfoPtr_weightsAccessor;

				// Token: 0x040001F8 RID: 504
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_ByNameIntWeightedEnumGenerator_1_TEnum_0;

				// Token: 0x040001F9 RID: 505
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040001FA RID: 506
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_Int32_Int32_0;
			}
		}

		// Token: 0x02000045 RID: 69
		public class ByNameUIntWeightedEnumGenerator<TEnum> : RandomEnum.ByNameWeightedEnumGenerator<TEnum, uint, uint> where TEnum : new()
		{
			// Token: 0x060002C8 RID: 712 RVA: 0x00014144 File Offset: 0x00012344
			[CallerCount(0)]
			public unsafe ByNameUIntWeightedEnumGenerator(IRandom random, Func<string, uint> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByNameUIntWeightedEnumGenerator<TEnum>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByNameUIntWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_String_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002C9 RID: 713 RVA: 0x000141C0 File Offset: 0x000123C0
			// Note: this type is marked as 'beforefieldinit'.
			static ByNameUIntWeightedEnumGenerator()
			{
				Il2CppClassPointerStore<RandomEnum.ByNameUIntWeightedEnumGenerator<TEnum>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, "ByNameUIntWeightedEnumGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByNameUIntWeightedEnumGenerator<TEnum>>.NativeClassPtr);
				RandomEnum.ByNameUIntWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_String_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameUIntWeightedEnumGenerator<TEnum>>.NativeClassPtr, 100663738);
			}

			// Token: 0x060002CA RID: 714 RVA: 0x0001423A File Offset: 0x0001243A
			public ByNameUIntWeightedEnumGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040001FB RID: 507
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_String_UInt32_0;

			// Token: 0x02000046 RID: 70
			[ObfuscatedName("MakeIt.Random.RandomEnum/ByNameUIntWeightedEnumGenerator`1/<>c__DisplayClass0_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique : Object
			{
				// Token: 0x060002CB RID: 715 RVA: 0x00014244 File Offset: 0x00012444
				[CallerCount(0)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByNameUIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByNameUIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060002CC RID: 716 RVA: 0x00014290 File Offset: 0x00012490
				[CallerCount(0)]
				public unsafe uint __ctor_b__0(int index)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByNameUIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_UInt32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x060002CD RID: 717 RVA: 0x000142F4 File Offset: 0x000124F4
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique()
				{
					Il2CppClassPointerStore<RandomEnum.ByNameUIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum.ByNameUIntWeightedEnumGenerator<TEnum>>.NativeClassPtr, "<>c__DisplayClass0_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByNameUIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique>.NativeClassPtr);
					RandomEnum.ByNameUIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByNameUIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique>.NativeClassPtr, "weightsAccessor");
					RandomEnum.ByNameUIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByNameUIntWeightedEnumGenerator_1_TEnum_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByNameUIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique>.NativeClassPtr, "<>4__this");
					RandomEnum.ByNameUIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameUIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique>.NativeClassPtr, 100663739);
					RandomEnum.ByNameUIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameUIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique>.NativeClassPtr, 100663740);
				}

				// Token: 0x060002CE RID: 718 RVA: 0x00002F24 File Offset: 0x00001124
				public ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x1700004E RID: 78
				// (get) Token: 0x060002CF RID: 719 RVA: 0x000143AC File Offset: 0x000125AC
				// (set) Token: 0x060002D0 RID: 720 RVA: 0x000143E0 File Offset: 0x000125E0
				public unsafe Func<string, uint> weightsAccessor
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameUIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, uint>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameUIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x1700004F RID: 79
				// (get) Token: 0x060002D1 RID: 721 RVA: 0x00014408 File Offset: 0x00012608
				// (set) Token: 0x060002D2 RID: 722 RVA: 0x0001443C File Offset: 0x0001263C
				public unsafe RandomEnum.ByNameUIntWeightedEnumGenerator<TEnum> field_Public_ByNameUIntWeightedEnumGenerator_1_TEnum_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameUIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByNameUIntWeightedEnumGenerator_1_TEnum_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<RandomEnum.ByNameUIntWeightedEnumGenerator<TEnum>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameUIntWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByNameUIntWeightedEnumGenerator_1_TEnum_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x040001FC RID: 508
				private static readonly IntPtr NativeFieldInfoPtr_weightsAccessor;

				// Token: 0x040001FD RID: 509
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_ByNameUIntWeightedEnumGenerator_1_TEnum_0;

				// Token: 0x040001FE RID: 510
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x040001FF RID: 511
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_UInt32_Int32_0;
			}
		}

		// Token: 0x02000047 RID: 71
		public class ByNameLongWeightedEnumGenerator<TEnum> : RandomEnum.ByNameWeightedEnumGenerator<TEnum, long, long> where TEnum : new()
		{
			// Token: 0x060002D3 RID: 723 RVA: 0x00014464 File Offset: 0x00012664
			[CallerCount(0)]
			public unsafe ByNameLongWeightedEnumGenerator(IRandom random, Func<string, long> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByNameLongWeightedEnumGenerator<TEnum>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByNameLongWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_String_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002D4 RID: 724 RVA: 0x000144E0 File Offset: 0x000126E0
			// Note: this type is marked as 'beforefieldinit'.
			static ByNameLongWeightedEnumGenerator()
			{
				Il2CppClassPointerStore<RandomEnum.ByNameLongWeightedEnumGenerator<TEnum>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, "ByNameLongWeightedEnumGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByNameLongWeightedEnumGenerator<TEnum>>.NativeClassPtr);
				RandomEnum.ByNameLongWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_String_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameLongWeightedEnumGenerator<TEnum>>.NativeClassPtr, 100663741);
			}

			// Token: 0x060002D5 RID: 725 RVA: 0x0001455A File Offset: 0x0001275A
			public ByNameLongWeightedEnumGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000200 RID: 512
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_String_Int64_0;

			// Token: 0x02000048 RID: 72
			[ObfuscatedName("MakeIt.Random.RandomEnum/ByNameLongWeightedEnumGenerator`1/<>c__DisplayClass0_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique : Object
			{
				// Token: 0x060002D6 RID: 726 RVA: 0x00014564 File Offset: 0x00012764
				[CallerCount(0)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByNameLongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByNameLongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060002D7 RID: 727 RVA: 0x000145B0 File Offset: 0x000127B0
				[CallerCount(0)]
				public unsafe long __ctor_b__0(int index)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByNameLongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Int64_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x060002D8 RID: 728 RVA: 0x00014614 File Offset: 0x00012814
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique()
				{
					Il2CppClassPointerStore<RandomEnum.ByNameLongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum.ByNameLongWeightedEnumGenerator<TEnum>>.NativeClassPtr, "<>c__DisplayClass0_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByNameLongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique>.NativeClassPtr);
					RandomEnum.ByNameLongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByNameLongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique>.NativeClassPtr, "weightsAccessor");
					RandomEnum.ByNameLongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByNameLongWeightedEnumGenerator_1_TEnum_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByNameLongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique>.NativeClassPtr, "<>4__this");
					RandomEnum.ByNameLongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameLongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique>.NativeClassPtr, 100663742);
					RandomEnum.ByNameLongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Int64_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameLongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique>.NativeClassPtr, 100663743);
				}

				// Token: 0x060002D9 RID: 729 RVA: 0x00002F24 File Offset: 0x00001124
				public ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000050 RID: 80
				// (get) Token: 0x060002DA RID: 730 RVA: 0x000146CC File Offset: 0x000128CC
				// (set) Token: 0x060002DB RID: 731 RVA: 0x00014700 File Offset: 0x00012900
				public unsafe Func<string, long> weightsAccessor
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameLongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, long>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameLongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000051 RID: 81
				// (get) Token: 0x060002DC RID: 732 RVA: 0x00014728 File Offset: 0x00012928
				// (set) Token: 0x060002DD RID: 733 RVA: 0x0001475C File Offset: 0x0001295C
				public unsafe RandomEnum.ByNameLongWeightedEnumGenerator<TEnum> field_Public_ByNameLongWeightedEnumGenerator_1_TEnum_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameLongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByNameLongWeightedEnumGenerator_1_TEnum_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<RandomEnum.ByNameLongWeightedEnumGenerator<TEnum>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameLongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StInweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByNameLongWeightedEnumGenerator_1_TEnum_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000201 RID: 513
				private static readonly IntPtr NativeFieldInfoPtr_weightsAccessor;

				// Token: 0x04000202 RID: 514
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_ByNameLongWeightedEnumGenerator_1_TEnum_0;

				// Token: 0x04000203 RID: 515
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x04000204 RID: 516
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_Int64_Int32_0;
			}
		}

		// Token: 0x02000049 RID: 73
		public class ByNameULongWeightedEnumGenerator<TEnum> : RandomEnum.ByNameWeightedEnumGenerator<TEnum, ulong, ulong> where TEnum : new()
		{
			// Token: 0x060002DE RID: 734 RVA: 0x00014784 File Offset: 0x00012984
			[CallerCount(0)]
			public unsafe ByNameULongWeightedEnumGenerator(IRandom random, Func<string, ulong> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByNameULongWeightedEnumGenerator<TEnum>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByNameULongWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_String_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002DF RID: 735 RVA: 0x00014800 File Offset: 0x00012A00
			// Note: this type is marked as 'beforefieldinit'.
			static ByNameULongWeightedEnumGenerator()
			{
				Il2CppClassPointerStore<RandomEnum.ByNameULongWeightedEnumGenerator<TEnum>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, "ByNameULongWeightedEnumGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByNameULongWeightedEnumGenerator<TEnum>>.NativeClassPtr);
				RandomEnum.ByNameULongWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_String_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameULongWeightedEnumGenerator<TEnum>>.NativeClassPtr, 100663744);
			}

			// Token: 0x060002E0 RID: 736 RVA: 0x0001487A File Offset: 0x00012A7A
			public ByNameULongWeightedEnumGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000205 RID: 517
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_String_UInt64_0;

			// Token: 0x0200004A RID: 74
			[ObfuscatedName("MakeIt.Random.RandomEnum/ByNameULongWeightedEnumGenerator`1/<>c__DisplayClass0_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique : Object
			{
				// Token: 0x060002E1 RID: 737 RVA: 0x00014884 File Offset: 0x00012A84
				[CallerCount(0)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByNameULongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByNameULongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060002E2 RID: 738 RVA: 0x000148D0 File Offset: 0x00012AD0
				[CallerCount(0)]
				public unsafe ulong __ctor_b__0(int index)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByNameULongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_UInt64_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x060002E3 RID: 739 RVA: 0x00014934 File Offset: 0x00012B34
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique()
				{
					Il2CppClassPointerStore<RandomEnum.ByNameULongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum.ByNameULongWeightedEnumGenerator<TEnum>>.NativeClassPtr, "<>c__DisplayClass0_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByNameULongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique>.NativeClassPtr);
					RandomEnum.ByNameULongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByNameULongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique>.NativeClassPtr, "weightsAccessor");
					RandomEnum.ByNameULongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByNameULongWeightedEnumGenerator_1_TEnum_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByNameULongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique>.NativeClassPtr, "<>4__this");
					RandomEnum.ByNameULongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameULongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique>.NativeClassPtr, 100663745);
					RandomEnum.ByNameULongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_UInt64_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameULongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique>.NativeClassPtr, 100663746);
				}

				// Token: 0x060002E4 RID: 740 RVA: 0x00002F24 File Offset: 0x00001124
				public ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000052 RID: 82
				// (get) Token: 0x060002E5 RID: 741 RVA: 0x000149EC File Offset: 0x00012BEC
				// (set) Token: 0x060002E6 RID: 742 RVA: 0x00014A20 File Offset: 0x00012C20
				public unsafe Func<string, ulong> weightsAccessor
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameULongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, ulong>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameULongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000053 RID: 83
				// (get) Token: 0x060002E7 RID: 743 RVA: 0x00014A48 File Offset: 0x00012C48
				// (set) Token: 0x060002E8 RID: 744 RVA: 0x00014A7C File Offset: 0x00012C7C
				public unsafe RandomEnum.ByNameULongWeightedEnumGenerator<TEnum> field_Public_ByNameULongWeightedEnumGenerator_1_TEnum_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameULongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByNameULongWeightedEnumGenerator_1_TEnum_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<RandomEnum.ByNameULongWeightedEnumGenerator<TEnum>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameULongWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StUIweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByNameULongWeightedEnumGenerator_1_TEnum_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000206 RID: 518
				private static readonly IntPtr NativeFieldInfoPtr_weightsAccessor;

				// Token: 0x04000207 RID: 519
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_ByNameULongWeightedEnumGenerator_1_TEnum_0;

				// Token: 0x04000208 RID: 520
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x04000209 RID: 521
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_UInt64_Int32_0;
			}
		}

		// Token: 0x0200004B RID: 75
		public class ByNameFloatWeightedEnumGenerator<TEnum> : RandomEnum.ByNameWeightedEnumGenerator<TEnum, float, float> where TEnum : new()
		{
			// Token: 0x060002E9 RID: 745 RVA: 0x00014AA4 File Offset: 0x00012CA4
			[CallerCount(0)]
			public unsafe ByNameFloatWeightedEnumGenerator(IRandom random, Func<string, float> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByNameFloatWeightedEnumGenerator<TEnum>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByNameFloatWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_String_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002EA RID: 746 RVA: 0x00014B20 File Offset: 0x00012D20
			// Note: this type is marked as 'beforefieldinit'.
			static ByNameFloatWeightedEnumGenerator()
			{
				Il2CppClassPointerStore<RandomEnum.ByNameFloatWeightedEnumGenerator<TEnum>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, "ByNameFloatWeightedEnumGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByNameFloatWeightedEnumGenerator<TEnum>>.NativeClassPtr);
				RandomEnum.ByNameFloatWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_String_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameFloatWeightedEnumGenerator<TEnum>>.NativeClassPtr, 100663747);
			}

			// Token: 0x060002EB RID: 747 RVA: 0x00014B9A File Offset: 0x00012D9A
			public ByNameFloatWeightedEnumGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400020A RID: 522
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_String_Single_0;

			// Token: 0x0200004C RID: 76
			[ObfuscatedName("MakeIt.Random.RandomEnum/ByNameFloatWeightedEnumGenerator`1/<>c__DisplayClass0_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedFu2StSiweBy1TEUnique : Object
			{
				// Token: 0x060002EC RID: 748 RVA: 0x00014BA4 File Offset: 0x00012DA4
				[CallerCount(0)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedFu2StSiweBy1TEUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByNameFloatWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StSiweBy1TEUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByNameFloatWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StSiweBy1TEUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060002ED RID: 749 RVA: 0x00014BF0 File Offset: 0x00012DF0
				[CallerCount(0)]
				public unsafe float __ctor_b__0(int index)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByNameFloatWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StSiweBy1TEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x060002EE RID: 750 RVA: 0x00014C54 File Offset: 0x00012E54
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedFu2StSiweBy1TEUnique()
				{
					Il2CppClassPointerStore<RandomEnum.ByNameFloatWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StSiweBy1TEUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum.ByNameFloatWeightedEnumGenerator<TEnum>>.NativeClassPtr, "<>c__DisplayClass0_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByNameFloatWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StSiweBy1TEUnique>.NativeClassPtr);
					RandomEnum.ByNameFloatWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StSiweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByNameFloatWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StSiweBy1TEUnique>.NativeClassPtr, "weightsAccessor");
					RandomEnum.ByNameFloatWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StSiweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByNameFloatWeightedEnumGenerator_1_TEnum_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByNameFloatWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StSiweBy1TEUnique>.NativeClassPtr, "<>4__this");
					RandomEnum.ByNameFloatWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StSiweBy1TEUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameFloatWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StSiweBy1TEUnique>.NativeClassPtr, 100663748);
					RandomEnum.ByNameFloatWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StSiweBy1TEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameFloatWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StSiweBy1TEUnique>.NativeClassPtr, 100663749);
				}

				// Token: 0x060002EF RID: 751 RVA: 0x00002F24 File Offset: 0x00001124
				public ObjectCompilerGeneratedNPrivateSealedFu2StSiweBy1TEUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000054 RID: 84
				// (get) Token: 0x060002F0 RID: 752 RVA: 0x00014D0C File Offset: 0x00012F0C
				// (set) Token: 0x060002F1 RID: 753 RVA: 0x00014D40 File Offset: 0x00012F40
				public unsafe Func<string, float> weightsAccessor
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameFloatWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StSiweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, float>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameFloatWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StSiweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000055 RID: 85
				// (get) Token: 0x060002F2 RID: 754 RVA: 0x00014D68 File Offset: 0x00012F68
				// (set) Token: 0x060002F3 RID: 755 RVA: 0x00014D9C File Offset: 0x00012F9C
				public unsafe RandomEnum.ByNameFloatWeightedEnumGenerator<TEnum> field_Public_ByNameFloatWeightedEnumGenerator_1_TEnum_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameFloatWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StSiweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByNameFloatWeightedEnumGenerator_1_TEnum_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<RandomEnum.ByNameFloatWeightedEnumGenerator<TEnum>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameFloatWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StSiweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByNameFloatWeightedEnumGenerator_1_TEnum_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x0400020B RID: 523
				private static readonly IntPtr NativeFieldInfoPtr_weightsAccessor;

				// Token: 0x0400020C RID: 524
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_ByNameFloatWeightedEnumGenerator_1_TEnum_0;

				// Token: 0x0400020D RID: 525
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x0400020E RID: 526
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_Single_Int32_0;
			}
		}

		// Token: 0x0200004D RID: 77
		public class ByNameDoubleWeightedEnumGenerator<TEnum> : RandomEnum.ByNameWeightedEnumGenerator<TEnum, double, double> where TEnum : new()
		{
			// Token: 0x060002F4 RID: 756 RVA: 0x00014DC4 File Offset: 0x00012FC4
			[CallerCount(0)]
			public unsafe ByNameDoubleWeightedEnumGenerator(IRandom random, Func<string, double> weightsAccessor)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByNameDoubleWeightedEnumGenerator<TEnum>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(random);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weightsAccessor);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByNameDoubleWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_String_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002F5 RID: 757 RVA: 0x00014E40 File Offset: 0x00013040
			// Note: this type is marked as 'beforefieldinit'.
			static ByNameDoubleWeightedEnumGenerator()
			{
				Il2CppClassPointerStore<RandomEnum.ByNameDoubleWeightedEnumGenerator<TEnum>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum>.NativeClassPtr, "ByNameDoubleWeightedEnumGenerator`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByNameDoubleWeightedEnumGenerator<TEnum>>.NativeClassPtr);
				RandomEnum.ByNameDoubleWeightedEnumGenerator<TEnum>.NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_String_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameDoubleWeightedEnumGenerator<TEnum>>.NativeClassPtr, 100663750);
			}

			// Token: 0x060002F6 RID: 758 RVA: 0x00014EBA File Offset: 0x000130BA
			public ByNameDoubleWeightedEnumGenerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400020F RID: 527
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IRandom_Func_2_String_Double_0;

			// Token: 0x0200004E RID: 78
			[ObfuscatedName("MakeIt.Random.RandomEnum/ByNameDoubleWeightedEnumGenerator`1/<>c__DisplayClass0_0")]
			public sealed class ObjectCompilerGeneratedNPrivateSealedFu2StDoweBy1TEUnique : Object
			{
				// Token: 0x060002F7 RID: 759 RVA: 0x00014EC4 File Offset: 0x000130C4
				[CallerCount(0)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedFu2StDoweBy1TEUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomEnum.ByNameDoubleWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StDoweBy1TEUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByNameDoubleWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StDoweBy1TEUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060002F8 RID: 760 RVA: 0x00014F10 File Offset: 0x00013110
				[CallerCount(0)]
				public unsafe double __ctor_b__0(int index)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomEnum.ByNameDoubleWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StDoweBy1TEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Double_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x060002F9 RID: 761 RVA: 0x00014F74 File Offset: 0x00013174
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedFu2StDoweBy1TEUnique()
				{
					Il2CppClassPointerStore<RandomEnum.ByNameDoubleWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StDoweBy1TEUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RandomEnum.ByNameDoubleWeightedEnumGenerator<TEnum>>.NativeClassPtr, "<>c__DisplayClass0_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) })).TypeHandle.value);
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomEnum.ByNameDoubleWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StDoweBy1TEUnique>.NativeClassPtr);
					RandomEnum.ByNameDoubleWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StDoweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByNameDoubleWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StDoweBy1TEUnique>.NativeClassPtr, "weightsAccessor");
					RandomEnum.ByNameDoubleWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StDoweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByNameDoubleWeightedEnumGenerator_1_TEnum_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomEnum.ByNameDoubleWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StDoweBy1TEUnique>.NativeClassPtr, "<>4__this");
					RandomEnum.ByNameDoubleWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StDoweBy1TEUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameDoubleWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StDoweBy1TEUnique>.NativeClassPtr, 100663751);
					RandomEnum.ByNameDoubleWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StDoweBy1TEUnique.NativeMethodInfoPtr___ctor_b__0_Internal_Double_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomEnum.ByNameDoubleWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StDoweBy1TEUnique>.NativeClassPtr, 100663752);
				}

				// Token: 0x060002FA RID: 762 RVA: 0x00002F24 File Offset: 0x00001124
				public ObjectCompilerGeneratedNPrivateSealedFu2StDoweBy1TEUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000056 RID: 86
				// (get) Token: 0x060002FB RID: 763 RVA: 0x0001502C File Offset: 0x0001322C
				// (set) Token: 0x060002FC RID: 764 RVA: 0x00015060 File Offset: 0x00013260
				public unsafe Func<string, double> weightsAccessor
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameDoubleWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StDoweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, double>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameDoubleWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StDoweBy1TEUnique.NativeFieldInfoPtr_weightsAccessor), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000057 RID: 87
				// (get) Token: 0x060002FD RID: 765 RVA: 0x00015088 File Offset: 0x00013288
				// (set) Token: 0x060002FE RID: 766 RVA: 0x000150BC File Offset: 0x000132BC
				public unsafe RandomEnum.ByNameDoubleWeightedEnumGenerator<TEnum> field_Public_ByNameDoubleWeightedEnumGenerator_1_TEnum_0
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameDoubleWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StDoweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByNameDoubleWeightedEnumGenerator_1_TEnum_0);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<RandomEnum.ByNameDoubleWeightedEnumGenerator<TEnum>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomEnum.ByNameDoubleWeightedEnumGenerator<TEnum>.ObjectCompilerGeneratedNPrivateSealedFu2StDoweBy1TEUnique.NativeFieldInfoPtr_field_Public_ByNameDoubleWeightedEnumGenerator_1_TEnum_0), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000210 RID: 528
				private static readonly IntPtr NativeFieldInfoPtr_weightsAccessor;

				// Token: 0x04000211 RID: 529
				private static readonly IntPtr NativeFieldInfoPtr_field_Public_ByNameDoubleWeightedEnumGenerator_1_TEnum_0;

				// Token: 0x04000212 RID: 530
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x04000213 RID: 531
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_Double_Int32_0;
			}
		}

		// Token: 0x0200004F RID: 79
		private sealed class MethodInfoStoreGeneric_MakeEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Boolean_0<TEnum>
		{
			// Token: 0x04000214 RID: 532
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomEnum.NativeMethodInfoPtr_MakeEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Boolean_0, Il2CppClassPointerStore<RandomEnum>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) }))));
		}

		// Token: 0x02000050 RID: 80
		private sealed class MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_SByte_0<TEnum>
		{
			// Token: 0x04000215 RID: 533
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_SByte_0, Il2CppClassPointerStore<RandomEnum>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) }))));
		}

		// Token: 0x02000051 RID: 81
		private sealed class MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_SByte_0<TEnum>
		{
			// Token: 0x04000216 RID: 534
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_SByte_0, Il2CppClassPointerStore<RandomEnum>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) }))));
		}

		// Token: 0x02000052 RID: 82
		private sealed class MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_Byte_0<TEnum>
		{
			// Token: 0x04000217 RID: 535
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_Byte_0, Il2CppClassPointerStore<RandomEnum>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) }))));
		}

		// Token: 0x02000053 RID: 83
		private sealed class MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_Byte_0<TEnum>
		{
			// Token: 0x04000218 RID: 536
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_Byte_0, Il2CppClassPointerStore<RandomEnum>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) }))));
		}

		// Token: 0x02000054 RID: 84
		private sealed class MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_Int16_0<TEnum>
		{
			// Token: 0x04000219 RID: 537
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_Int16_0, Il2CppClassPointerStore<RandomEnum>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) }))));
		}

		// Token: 0x02000055 RID: 85
		private sealed class MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_Int16_0<TEnum>
		{
			// Token: 0x0400021A RID: 538
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_Int16_0, Il2CppClassPointerStore<RandomEnum>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) }))));
		}

		// Token: 0x02000056 RID: 86
		private sealed class MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_UInt16_0<TEnum>
		{
			// Token: 0x0400021B RID: 539
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_UInt16_0, Il2CppClassPointerStore<RandomEnum>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) }))));
		}

		// Token: 0x02000057 RID: 87
		private sealed class MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_UInt16_0<TEnum>
		{
			// Token: 0x0400021C RID: 540
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_UInt16_0, Il2CppClassPointerStore<RandomEnum>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) }))));
		}

		// Token: 0x02000058 RID: 88
		private sealed class MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_Int32_0<TEnum>
		{
			// Token: 0x0400021D RID: 541
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_Int32_0, Il2CppClassPointerStore<RandomEnum>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) }))));
		}

		// Token: 0x02000059 RID: 89
		private sealed class MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_Int32_0<TEnum>
		{
			// Token: 0x0400021E RID: 542
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_Int32_0, Il2CppClassPointerStore<RandomEnum>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) }))));
		}

		// Token: 0x0200005A RID: 90
		private sealed class MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_UInt32_0<TEnum>
		{
			// Token: 0x0400021F RID: 543
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_UInt32_0, Il2CppClassPointerStore<RandomEnum>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) }))));
		}

		// Token: 0x0200005B RID: 91
		private sealed class MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_UInt32_0<TEnum>
		{
			// Token: 0x04000220 RID: 544
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_UInt32_0, Il2CppClassPointerStore<RandomEnum>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) }))));
		}

		// Token: 0x0200005C RID: 92
		private sealed class MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_Int64_0<TEnum>
		{
			// Token: 0x04000221 RID: 545
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_Int64_0, Il2CppClassPointerStore<RandomEnum>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) }))));
		}

		// Token: 0x0200005D RID: 93
		private sealed class MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_Int64_0<TEnum>
		{
			// Token: 0x04000222 RID: 546
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_Int64_0, Il2CppClassPointerStore<RandomEnum>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) }))));
		}

		// Token: 0x0200005E RID: 94
		private sealed class MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_UInt64_0<TEnum>
		{
			// Token: 0x04000223 RID: 547
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_UInt64_0, Il2CppClassPointerStore<RandomEnum>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) }))));
		}

		// Token: 0x0200005F RID: 95
		private sealed class MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_UInt64_0<TEnum>
		{
			// Token: 0x04000224 RID: 548
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_UInt64_0, Il2CppClassPointerStore<RandomEnum>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) }))));
		}

		// Token: 0x02000060 RID: 96
		private sealed class MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_Single_0<TEnum>
		{
			// Token: 0x04000225 RID: 549
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_Single_0, Il2CppClassPointerStore<RandomEnum>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) }))));
		}

		// Token: 0x02000061 RID: 97
		private sealed class MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_Single_0<TEnum>
		{
			// Token: 0x04000226 RID: 550
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_Single_0, Il2CppClassPointerStore<RandomEnum>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) }))));
		}

		// Token: 0x02000062 RID: 98
		private sealed class MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_Double_0<TEnum>
		{
			// Token: 0x04000227 RID: 551
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_TEnum_Double_0, Il2CppClassPointerStore<RandomEnum>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) }))));
		}

		// Token: 0x02000063 RID: 99
		private sealed class MethodInfoStoreGeneric_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_Double_0<TEnum>
		{
			// Token: 0x04000228 RID: 552
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(RandomEnum.NativeMethodInfoPtr_MakeWeightedEnumGenerator_Public_Static_IEnumGenerator_1_TEnum_IRandom_Func_2_String_Double_0, Il2CppClassPointerStore<RandomEnum>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnum>.NativeClassPtr)) }))));
		}
	}
}
