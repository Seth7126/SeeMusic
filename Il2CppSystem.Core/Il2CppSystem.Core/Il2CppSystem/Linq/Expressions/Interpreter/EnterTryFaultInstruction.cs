using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x02000163 RID: 355
	public sealed class EnterTryFaultInstruction : IndexedBranchInstruction
	{
		// Token: 0x06000D4F RID: 3407 RVA: 0x000511A4 File Offset: 0x0004F3A4
		[CallerCount(27)]
		[CachedScanResults(RefRangeStart = 606072, RefRangeEnd = 606099, XrefRangeStart = 606072, XrefRangeEnd = 606099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EnterTryFaultInstruction(int targetIndex)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnterTryFaultInstruction>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref targetIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnterTryFaultInstruction.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06000D50 RID: 3408 RVA: 0x00051204 File Offset: 0x0004F404
		public unsafe override string InstructionName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861582, XrefRangeEnd = 861584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnterTryFaultInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06000D51 RID: 3409 RVA: 0x00051250 File Offset: 0x0004F450
		public unsafe override int ProducedContinuations
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnterTryFaultInstruction.NativeMethodInfoPtr_get_ProducedContinuations_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06000D52 RID: 3410 RVA: 0x000512A0 File Offset: 0x0004F4A0
		public unsafe TryFaultHandler Handler
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnterTryFaultInstruction.NativeMethodInfoPtr_get_Handler_Internal_get_TryFaultHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TryFaultHandler>(intPtr3) : null;
			}
		}

		// Token: 0x06000D53 RID: 3411 RVA: 0x000512F8 File Offset: 0x0004F4F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTryHandler(TryFaultHandler tryHandler)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tryHandler);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnterTryFaultInstruction.NativeMethodInfoPtr_SetTryHandler_Internal_Void_TryFaultHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D54 RID: 3412 RVA: 0x00051354 File Offset: 0x0004F554
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861584, XrefRangeEnd = 861590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int Run(InterpretedFrame frame)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnterTryFaultInstruction.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D55 RID: 3413 RVA: 0x000513BC File Offset: 0x0004F5BC
		// Note: this type is marked as 'beforefieldinit'.
		static EnterTryFaultInstruction()
		{
			Il2CppClassPointerStore<EnterTryFaultInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "EnterTryFaultInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnterTryFaultInstruction>.NativeClassPtr);
			EnterTryFaultInstruction.NativeFieldInfoPtr__tryHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnterTryFaultInstruction>.NativeClassPtr, "_tryHandler");
			EnterTryFaultInstruction.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnterTryFaultInstruction>.NativeClassPtr, 100665061);
			EnterTryFaultInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnterTryFaultInstruction>.NativeClassPtr, 100665062);
			EnterTryFaultInstruction.NativeMethodInfoPtr_get_ProducedContinuations_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnterTryFaultInstruction>.NativeClassPtr, 100665063);
			EnterTryFaultInstruction.NativeMethodInfoPtr_get_Handler_Internal_get_TryFaultHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnterTryFaultInstruction>.NativeClassPtr, 100665064);
			EnterTryFaultInstruction.NativeMethodInfoPtr_SetTryHandler_Internal_Void_TryFaultHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnterTryFaultInstruction>.NativeClassPtr, 100665065);
			EnterTryFaultInstruction.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnterTryFaultInstruction>.NativeClassPtr, 100665066);
		}

		// Token: 0x06000D56 RID: 3414 RVA: 0x00050BA8 File Offset: 0x0004EDA8
		public EnterTryFaultInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06000D57 RID: 3415 RVA: 0x00051478 File Offset: 0x0004F678
		// (set) Token: 0x06000D58 RID: 3416 RVA: 0x000514AC File Offset: 0x0004F6AC
		public unsafe TryFaultHandler _tryHandler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnterTryFaultInstruction.NativeFieldInfoPtr__tryHandler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TryFaultHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnterTryFaultInstruction.NativeFieldInfoPtr__tryHandler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040009AE RID: 2478
		private static readonly IntPtr NativeFieldInfoPtr__tryHandler;

		// Token: 0x040009AF RID: 2479
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_0;

		// Token: 0x040009B0 RID: 2480
		private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;

		// Token: 0x040009B1 RID: 2481
		private static readonly IntPtr NativeMethodInfoPtr_get_ProducedContinuations_Public_Virtual_get_Int32_0;

		// Token: 0x040009B2 RID: 2482
		private static readonly IntPtr NativeMethodInfoPtr_get_Handler_Internal_get_TryFaultHandler_0;

		// Token: 0x040009B3 RID: 2483
		private static readonly IntPtr NativeMethodInfoPtr_SetTryHandler_Internal_Void_TryFaultHandler_0;

		// Token: 0x040009B4 RID: 2484
		private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;
	}
}
