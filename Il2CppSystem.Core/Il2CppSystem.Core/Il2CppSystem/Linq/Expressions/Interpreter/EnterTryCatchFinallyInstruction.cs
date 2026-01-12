using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x02000162 RID: 354
	public sealed class EnterTryCatchFinallyInstruction : IndexedBranchInstruction
	{
		// Token: 0x06000D40 RID: 3392 RVA: 0x00050CD8 File Offset: 0x0004EED8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTryHandler(TryCatchFinallyHandler tryHandler)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tryHandler);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnterTryCatchFinallyInstruction.NativeMethodInfoPtr_SetTryHandler_Internal_Void_TryCatchFinallyHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06000D41 RID: 3393 RVA: 0x00050D34 File Offset: 0x0004EF34
		public unsafe TryCatchFinallyHandler Handler
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnterTryCatchFinallyInstruction.NativeMethodInfoPtr_get_Handler_Internal_get_TryCatchFinallyHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TryCatchFinallyHandler>(intPtr3) : null;
			}
		}

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06000D42 RID: 3394 RVA: 0x00050D8C File Offset: 0x0004EF8C
		public unsafe override int ProducedContinuations
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnterTryCatchFinallyInstruction.NativeMethodInfoPtr_get_ProducedContinuations_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D43 RID: 3395 RVA: 0x00050DDC File Offset: 0x0004EFDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861545, XrefRangeEnd = 861546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EnterTryCatchFinallyInstruction(int targetIndex, bool hasFinally)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnterTryCatchFinallyInstruction>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref targetIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasFinally;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnterTryCatchFinallyInstruction.NativeMethodInfoPtr__ctor_Private_Void_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D44 RID: 3396 RVA: 0x00050E4C File Offset: 0x0004F04C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 861550, RefRangeEnd = 861552, XrefRangeStart = 861546, XrefRangeEnd = 861550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static EnterTryCatchFinallyInstruction CreateTryFinally(int labelIndex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref labelIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnterTryCatchFinallyInstruction.NativeMethodInfoPtr_CreateTryFinally_Internal_Static_EnterTryCatchFinallyInstruction_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EnterTryCatchFinallyInstruction>(intPtr3) : null;
			}
		}

		// Token: 0x06000D45 RID: 3397 RVA: 0x00050EA8 File Offset: 0x0004F0A8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 861556, RefRangeEnd = 861558, XrefRangeStart = 861552, XrefRangeEnd = 861556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static EnterTryCatchFinallyInstruction CreateTryCatch()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnterTryCatchFinallyInstruction.NativeMethodInfoPtr_CreateTryCatch_Internal_Static_EnterTryCatchFinallyInstruction_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<EnterTryCatchFinallyInstruction>(intPtr3) : null;
		}

		// Token: 0x06000D46 RID: 3398 RVA: 0x00050EF0 File Offset: 0x0004F0F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861558, XrefRangeEnd = 861570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int Run(InterpretedFrame frame)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnterTryCatchFinallyInstruction.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06000D47 RID: 3399 RVA: 0x00050F58 File Offset: 0x0004F158
		public unsafe override string InstructionName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861570, XrefRangeEnd = 861574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnterTryCatchFinallyInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000D48 RID: 3400 RVA: 0x00050FA4 File Offset: 0x0004F1A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861574, XrefRangeEnd = 861582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnterTryCatchFinallyInstruction.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000D49 RID: 3401 RVA: 0x00050FF0 File Offset: 0x0004F1F0
		// Note: this type is marked as 'beforefieldinit'.
		static EnterTryCatchFinallyInstruction()
		{
			Il2CppClassPointerStore<EnterTryCatchFinallyInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "EnterTryCatchFinallyInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnterTryCatchFinallyInstruction>.NativeClassPtr);
			EnterTryCatchFinallyInstruction.NativeFieldInfoPtr__hasFinally = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnterTryCatchFinallyInstruction>.NativeClassPtr, "_hasFinally");
			EnterTryCatchFinallyInstruction.NativeFieldInfoPtr__tryHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnterTryCatchFinallyInstruction>.NativeClassPtr, "_tryHandler");
			EnterTryCatchFinallyInstruction.NativeMethodInfoPtr_SetTryHandler_Internal_Void_TryCatchFinallyHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnterTryCatchFinallyInstruction>.NativeClassPtr, 100665052);
			EnterTryCatchFinallyInstruction.NativeMethodInfoPtr_get_Handler_Internal_get_TryCatchFinallyHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnterTryCatchFinallyInstruction>.NativeClassPtr, 100665053);
			EnterTryCatchFinallyInstruction.NativeMethodInfoPtr_get_ProducedContinuations_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnterTryCatchFinallyInstruction>.NativeClassPtr, 100665054);
			EnterTryCatchFinallyInstruction.NativeMethodInfoPtr__ctor_Private_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnterTryCatchFinallyInstruction>.NativeClassPtr, 100665055);
			EnterTryCatchFinallyInstruction.NativeMethodInfoPtr_CreateTryFinally_Internal_Static_EnterTryCatchFinallyInstruction_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnterTryCatchFinallyInstruction>.NativeClassPtr, 100665056);
			EnterTryCatchFinallyInstruction.NativeMethodInfoPtr_CreateTryCatch_Internal_Static_EnterTryCatchFinallyInstruction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnterTryCatchFinallyInstruction>.NativeClassPtr, 100665057);
			EnterTryCatchFinallyInstruction.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnterTryCatchFinallyInstruction>.NativeClassPtr, 100665058);
			EnterTryCatchFinallyInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnterTryCatchFinallyInstruction>.NativeClassPtr, 100665059);
			EnterTryCatchFinallyInstruction.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnterTryCatchFinallyInstruction>.NativeClassPtr, 100665060);
		}

		// Token: 0x06000D4A RID: 3402 RVA: 0x00050BA8 File Offset: 0x0004EDA8
		public EnterTryCatchFinallyInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06000D4B RID: 3403 RVA: 0x000510FC File Offset: 0x0004F2FC
		// (set) Token: 0x06000D4C RID: 3404 RVA: 0x00051124 File Offset: 0x0004F324
		public unsafe bool _hasFinally
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnterTryCatchFinallyInstruction.NativeFieldInfoPtr__hasFinally);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnterTryCatchFinallyInstruction.NativeFieldInfoPtr__hasFinally)) = value;
			}
		}

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06000D4D RID: 3405 RVA: 0x00051148 File Offset: 0x0004F348
		// (set) Token: 0x06000D4E RID: 3406 RVA: 0x0005117C File Offset: 0x0004F37C
		public unsafe TryCatchFinallyHandler _tryHandler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnterTryCatchFinallyInstruction.NativeFieldInfoPtr__tryHandler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TryCatchFinallyHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnterTryCatchFinallyInstruction.NativeFieldInfoPtr__tryHandler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040009A3 RID: 2467
		private static readonly IntPtr NativeFieldInfoPtr__hasFinally;

		// Token: 0x040009A4 RID: 2468
		private static readonly IntPtr NativeFieldInfoPtr__tryHandler;

		// Token: 0x040009A5 RID: 2469
		private static readonly IntPtr NativeMethodInfoPtr_SetTryHandler_Internal_Void_TryCatchFinallyHandler_0;

		// Token: 0x040009A6 RID: 2470
		private static readonly IntPtr NativeMethodInfoPtr_get_Handler_Internal_get_TryCatchFinallyHandler_0;

		// Token: 0x040009A7 RID: 2471
		private static readonly IntPtr NativeMethodInfoPtr_get_ProducedContinuations_Public_Virtual_get_Int32_0;

		// Token: 0x040009A8 RID: 2472
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Int32_Boolean_0;

		// Token: 0x040009A9 RID: 2473
		private static readonly IntPtr NativeMethodInfoPtr_CreateTryFinally_Internal_Static_EnterTryCatchFinallyInstruction_Int32_0;

		// Token: 0x040009AA RID: 2474
		private static readonly IntPtr NativeMethodInfoPtr_CreateTryCatch_Internal_Static_EnterTryCatchFinallyInstruction_0;

		// Token: 0x040009AB RID: 2475
		private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

		// Token: 0x040009AC RID: 2476
		private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;

		// Token: 0x040009AD RID: 2477
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
