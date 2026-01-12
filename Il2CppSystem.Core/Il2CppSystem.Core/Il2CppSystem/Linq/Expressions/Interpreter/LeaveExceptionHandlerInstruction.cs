using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x0200016B RID: 363
	public sealed class LeaveExceptionHandlerInstruction : IndexedBranchInstruction
	{
		// Token: 0x06000D9A RID: 3482 RVA: 0x000526CC File Offset: 0x000508CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LeaveExceptionHandlerInstruction(int labelIndex, bool hasValue)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LeaveExceptionHandlerInstruction>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref labelIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeaveExceptionHandlerInstruction.NativeMethodInfoPtr__ctor_Private_Void_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06000D9B RID: 3483 RVA: 0x0005273C File Offset: 0x0005093C
		public unsafe override string InstructionName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861627, XrefRangeEnd = 861629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeaveExceptionHandlerInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06000D9C RID: 3484 RVA: 0x00052788 File Offset: 0x00050988
		public unsafe override int ConsumedStack
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeaveExceptionHandlerInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06000D9D RID: 3485 RVA: 0x000527D8 File Offset: 0x000509D8
		public unsafe override int ProducedStack
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeaveExceptionHandlerInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D9E RID: 3486 RVA: 0x00052828 File Offset: 0x00050A28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 861633, RefRangeEnd = 861634, XrefRangeStart = 861629, XrefRangeEnd = 861633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static LeaveExceptionHandlerInstruction Create(int labelIndex, bool hasValue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref labelIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeaveExceptionHandlerInstruction.NativeMethodInfoPtr_Create_Internal_Static_LeaveExceptionHandlerInstruction_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LeaveExceptionHandlerInstruction>(intPtr3) : null;
		}

		// Token: 0x06000D9F RID: 3487 RVA: 0x00052894 File Offset: 0x00050A94
		[CallerCount(0)]
		public unsafe override int Run(InterpretedFrame frame)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeaveExceptionHandlerInstruction.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DA0 RID: 3488 RVA: 0x000528FC File Offset: 0x00050AFC
		// Note: this type is marked as 'beforefieldinit'.
		static LeaveExceptionHandlerInstruction()
		{
			Il2CppClassPointerStore<LeaveExceptionHandlerInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "LeaveExceptionHandlerInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LeaveExceptionHandlerInstruction>.NativeClassPtr);
			LeaveExceptionHandlerInstruction.NativeFieldInfoPtr_s_cache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LeaveExceptionHandlerInstruction>.NativeClassPtr, "s_cache");
			LeaveExceptionHandlerInstruction.NativeFieldInfoPtr__hasValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LeaveExceptionHandlerInstruction>.NativeClassPtr, "_hasValue");
			LeaveExceptionHandlerInstruction.NativeMethodInfoPtr__ctor_Private_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeaveExceptionHandlerInstruction>.NativeClassPtr, 100665107);
			LeaveExceptionHandlerInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeaveExceptionHandlerInstruction>.NativeClassPtr, 100665108);
			LeaveExceptionHandlerInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeaveExceptionHandlerInstruction>.NativeClassPtr, 100665109);
			LeaveExceptionHandlerInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeaveExceptionHandlerInstruction>.NativeClassPtr, 100665110);
			LeaveExceptionHandlerInstruction.NativeMethodInfoPtr_Create_Internal_Static_LeaveExceptionHandlerInstruction_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeaveExceptionHandlerInstruction>.NativeClassPtr, 100665111);
			LeaveExceptionHandlerInstruction.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeaveExceptionHandlerInstruction>.NativeClassPtr, 100665112);
		}

		// Token: 0x06000DA1 RID: 3489 RVA: 0x00050BA8 File Offset: 0x0004EDA8
		public LeaveExceptionHandlerInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06000DA2 RID: 3490 RVA: 0x000529CC File Offset: 0x00050BCC
		// (set) Token: 0x06000DA3 RID: 3491 RVA: 0x000529F7 File Offset: 0x00050BF7
		public unsafe static Il2CppReferenceArray<LeaveExceptionHandlerInstruction> s_cache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LeaveExceptionHandlerInstruction.NativeFieldInfoPtr_s_cache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<LeaveExceptionHandlerInstruction>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LeaveExceptionHandlerInstruction.NativeFieldInfoPtr_s_cache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06000DA4 RID: 3492 RVA: 0x00052A0C File Offset: 0x00050C0C
		// (set) Token: 0x06000DA5 RID: 3493 RVA: 0x00052A34 File Offset: 0x00050C34
		public unsafe bool _hasValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LeaveExceptionHandlerInstruction.NativeFieldInfoPtr__hasValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LeaveExceptionHandlerInstruction.NativeFieldInfoPtr__hasValue)) = value;
			}
		}

		// Token: 0x040009DF RID: 2527
		private static readonly IntPtr NativeFieldInfoPtr_s_cache;

		// Token: 0x040009E0 RID: 2528
		private static readonly IntPtr NativeFieldInfoPtr__hasValue;

		// Token: 0x040009E1 RID: 2529
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Int32_Boolean_0;

		// Token: 0x040009E2 RID: 2530
		private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;

		// Token: 0x040009E3 RID: 2531
		private static readonly IntPtr NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0;

		// Token: 0x040009E4 RID: 2532
		private static readonly IntPtr NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0;

		// Token: 0x040009E5 RID: 2533
		private static readonly IntPtr NativeMethodInfoPtr_Create_Internal_Static_LeaveExceptionHandlerInstruction_Int32_Boolean_0;

		// Token: 0x040009E6 RID: 2534
		private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;
	}
}
