using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x0200015F RID: 351
	public class BranchInstruction : OffsetInstruction
	{
		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06000D19 RID: 3353 RVA: 0x0005010C File Offset: 0x0004E30C
		public unsafe override Il2CppReferenceArray<Instruction> Cache
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861481, XrefRangeEnd = 861505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BranchInstruction.NativeMethodInfoPtr_get_Cache_Public_Virtual_get_Il2CppReferenceArray_1_Instruction_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Instruction>>(intPtr3) : null;
			}
		}

		// Token: 0x06000D1A RID: 3354 RVA: 0x00050170 File Offset: 0x0004E370
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 861506, RefRangeEnd = 861507, XrefRangeStart = 861505, XrefRangeEnd = 861506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BranchInstruction()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BranchInstruction>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BranchInstruction.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D1B RID: 3355 RVA: 0x000501BC File Offset: 0x0004E3BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 861508, RefRangeEnd = 861509, XrefRangeStart = 861507, XrefRangeEnd = 861508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BranchInstruction(bool hasResult, bool hasValue)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BranchInstruction>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hasResult;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BranchInstruction.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06000D1C RID: 3356 RVA: 0x0005022C File Offset: 0x0004E42C
		public unsafe override string InstructionName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861509, XrefRangeEnd = 861511, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BranchInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06000D1D RID: 3357 RVA: 0x00050284 File Offset: 0x0004E484
		public unsafe override int ConsumedStack
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BranchInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06000D1E RID: 3358 RVA: 0x000502E0 File Offset: 0x0004E4E0
		public unsafe override int ProducedStack
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BranchInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D1F RID: 3359 RVA: 0x0005033C File Offset: 0x0004E53C
		[CallerCount(0)]
		public unsafe override int Run(InterpretedFrame frame)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BranchInstruction.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D20 RID: 3360 RVA: 0x000503B0 File Offset: 0x0004E5B0
		// Note: this type is marked as 'beforefieldinit'.
		static BranchInstruction()
		{
			Il2CppClassPointerStore<BranchInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "BranchInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BranchInstruction>.NativeClassPtr);
			BranchInstruction.NativeFieldInfoPtr_s_caches = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BranchInstruction>.NativeClassPtr, "s_caches");
			BranchInstruction.NativeFieldInfoPtr__hasResult = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BranchInstruction>.NativeClassPtr, "_hasResult");
			BranchInstruction.NativeFieldInfoPtr__hasValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BranchInstruction>.NativeClassPtr, "_hasValue");
			BranchInstruction.NativeMethodInfoPtr_get_Cache_Public_Virtual_get_Il2CppReferenceArray_1_Instruction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BranchInstruction>.NativeClassPtr, 100665034);
			BranchInstruction.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BranchInstruction>.NativeClassPtr, 100665035);
			BranchInstruction.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BranchInstruction>.NativeClassPtr, 100665036);
			BranchInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BranchInstruction>.NativeClassPtr, 100665037);
			BranchInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BranchInstruction>.NativeClassPtr, 100665038);
			BranchInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BranchInstruction>.NativeClassPtr, 100665039);
			BranchInstruction.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BranchInstruction>.NativeClassPtr, 100665040);
		}

		// Token: 0x06000D21 RID: 3361 RVA: 0x0004FB3C File Offset: 0x0004DD3C
		public BranchInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06000D22 RID: 3362 RVA: 0x000504A8 File Offset: 0x0004E6A8
		// (set) Token: 0x06000D23 RID: 3363 RVA: 0x000504D3 File Offset: 0x0004E6D3
		public unsafe static Il2CppReferenceArray<Il2CppReferenceArray<Il2CppReferenceArray<Instruction>>> s_caches
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BranchInstruction.NativeFieldInfoPtr_s_caches, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Il2CppReferenceArray<Il2CppReferenceArray<Instruction>>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BranchInstruction.NativeFieldInfoPtr_s_caches, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06000D24 RID: 3364 RVA: 0x000504E8 File Offset: 0x0004E6E8
		// (set) Token: 0x06000D25 RID: 3365 RVA: 0x00050510 File Offset: 0x0004E710
		public unsafe bool _hasResult
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BranchInstruction.NativeFieldInfoPtr__hasResult);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BranchInstruction.NativeFieldInfoPtr__hasResult)) = value;
			}
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06000D26 RID: 3366 RVA: 0x00050534 File Offset: 0x0004E734
		// (set) Token: 0x06000D27 RID: 3367 RVA: 0x0005055C File Offset: 0x0004E75C
		public unsafe bool _hasValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BranchInstruction.NativeFieldInfoPtr__hasValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BranchInstruction.NativeFieldInfoPtr__hasValue)) = value;
			}
		}

		// Token: 0x0400098A RID: 2442
		private static readonly IntPtr NativeFieldInfoPtr_s_caches;

		// Token: 0x0400098B RID: 2443
		private static readonly IntPtr NativeFieldInfoPtr__hasResult;

		// Token: 0x0400098C RID: 2444
		private static readonly IntPtr NativeFieldInfoPtr__hasValue;

		// Token: 0x0400098D RID: 2445
		private static readonly IntPtr NativeMethodInfoPtr_get_Cache_Public_Virtual_get_Il2CppReferenceArray_1_Instruction_0;

		// Token: 0x0400098E RID: 2446
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x0400098F RID: 2447
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_Boolean_0;

		// Token: 0x04000990 RID: 2448
		private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;

		// Token: 0x04000991 RID: 2449
		private static readonly IntPtr NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04000992 RID: 2450
		private static readonly IntPtr NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04000993 RID: 2451
		private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;
	}
}
