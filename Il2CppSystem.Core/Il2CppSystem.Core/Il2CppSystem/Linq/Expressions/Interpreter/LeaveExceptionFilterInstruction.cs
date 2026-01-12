using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x02000169 RID: 361
	public sealed class LeaveExceptionFilterInstruction : Instruction
	{
		// Token: 0x06000D85 RID: 3461 RVA: 0x00052158 File Offset: 0x00050358
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LeaveExceptionFilterInstruction()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LeaveExceptionFilterInstruction>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeaveExceptionFilterInstruction.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06000D86 RID: 3462 RVA: 0x000521A4 File Offset: 0x000503A4
		public unsafe override string InstructionName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861623, XrefRangeEnd = 861625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeaveExceptionFilterInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x06000D87 RID: 3463 RVA: 0x000521F0 File Offset: 0x000503F0
		public unsafe override int ConsumedStack
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 503578, RefRangeEnd = 503582, XrefRangeStart = 503578, XrefRangeEnd = 503582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeaveExceptionFilterInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D88 RID: 3464 RVA: 0x00052240 File Offset: 0x00050440
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int Run(InterpretedFrame frame)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeaveExceptionFilterInstruction.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D89 RID: 3465 RVA: 0x000522A8 File Offset: 0x000504A8
		// Note: this type is marked as 'beforefieldinit'.
		static LeaveExceptionFilterInstruction()
		{
			Il2CppClassPointerStore<LeaveExceptionFilterInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "LeaveExceptionFilterInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LeaveExceptionFilterInstruction>.NativeClassPtr);
			LeaveExceptionFilterInstruction.NativeFieldInfoPtr_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LeaveExceptionFilterInstruction>.NativeClassPtr, "Instance");
			LeaveExceptionFilterInstruction.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeaveExceptionFilterInstruction>.NativeClassPtr, 100665096);
			LeaveExceptionFilterInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeaveExceptionFilterInstruction>.NativeClassPtr, 100665097);
			LeaveExceptionFilterInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeaveExceptionFilterInstruction>.NativeClassPtr, 100665098);
			LeaveExceptionFilterInstruction.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeaveExceptionFilterInstruction>.NativeClassPtr, 100665099);
		}

		// Token: 0x06000D8A RID: 3466 RVA: 0x0004AD90 File Offset: 0x00048F90
		public LeaveExceptionFilterInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06000D8B RID: 3467 RVA: 0x0005233C File Offset: 0x0005053C
		// (set) Token: 0x06000D8C RID: 3468 RVA: 0x00052367 File Offset: 0x00050567
		public unsafe static LeaveExceptionFilterInstruction Instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LeaveExceptionFilterInstruction.NativeFieldInfoPtr_Instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LeaveExceptionFilterInstruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LeaveExceptionFilterInstruction.NativeFieldInfoPtr_Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040009D2 RID: 2514
		private static readonly IntPtr NativeFieldInfoPtr_Instance;

		// Token: 0x040009D3 RID: 2515
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x040009D4 RID: 2516
		private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;

		// Token: 0x040009D5 RID: 2517
		private static readonly IntPtr NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0;

		// Token: 0x040009D6 RID: 2518
		private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;
	}
}
