using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x0200016A RID: 362
	public sealed class EnterExceptionHandlerInstruction : Instruction
	{
		// Token: 0x06000D8D RID: 3469 RVA: 0x0005237C File Offset: 0x0005057C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EnterExceptionHandlerInstruction(bool hasValue)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnterExceptionHandlerInstruction>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hasValue;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnterExceptionHandlerInstruction.NativeMethodInfoPtr__ctor_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x06000D8E RID: 3470 RVA: 0x000523DC File Offset: 0x000505DC
		public unsafe override string InstructionName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861625, XrefRangeEnd = 861627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnterExceptionHandlerInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x06000D8F RID: 3471 RVA: 0x00052428 File Offset: 0x00050628
		public unsafe override int ConsumedStack
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnterExceptionHandlerInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06000D90 RID: 3472 RVA: 0x00052478 File Offset: 0x00050678
		public unsafe override int ProducedStack
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnterExceptionHandlerInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D91 RID: 3473 RVA: 0x000524C8 File Offset: 0x000506C8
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnterExceptionHandlerInstruction.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D92 RID: 3474 RVA: 0x00052530 File Offset: 0x00050730
		// Note: this type is marked as 'beforefieldinit'.
		static EnterExceptionHandlerInstruction()
		{
			Il2CppClassPointerStore<EnterExceptionHandlerInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "EnterExceptionHandlerInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnterExceptionHandlerInstruction>.NativeClassPtr);
			EnterExceptionHandlerInstruction.NativeFieldInfoPtr_Void = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnterExceptionHandlerInstruction>.NativeClassPtr, "Void");
			EnterExceptionHandlerInstruction.NativeFieldInfoPtr_NonVoid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnterExceptionHandlerInstruction>.NativeClassPtr, "NonVoid");
			EnterExceptionHandlerInstruction.NativeFieldInfoPtr__hasValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnterExceptionHandlerInstruction>.NativeClassPtr, "_hasValue");
			EnterExceptionHandlerInstruction.NativeMethodInfoPtr__ctor_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnterExceptionHandlerInstruction>.NativeClassPtr, 100665101);
			EnterExceptionHandlerInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnterExceptionHandlerInstruction>.NativeClassPtr, 100665102);
			EnterExceptionHandlerInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnterExceptionHandlerInstruction>.NativeClassPtr, 100665103);
			EnterExceptionHandlerInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnterExceptionHandlerInstruction>.NativeClassPtr, 100665104);
			EnterExceptionHandlerInstruction.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnterExceptionHandlerInstruction>.NativeClassPtr, 100665105);
		}

		// Token: 0x06000D93 RID: 3475 RVA: 0x0004AD90 File Offset: 0x00048F90
		public EnterExceptionHandlerInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x06000D94 RID: 3476 RVA: 0x00052600 File Offset: 0x00050800
		// (set) Token: 0x06000D95 RID: 3477 RVA: 0x0005262B File Offset: 0x0005082B
		public unsafe static EnterExceptionHandlerInstruction Void
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnterExceptionHandlerInstruction.NativeFieldInfoPtr_Void, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EnterExceptionHandlerInstruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnterExceptionHandlerInstruction.NativeFieldInfoPtr_Void, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06000D96 RID: 3478 RVA: 0x00052640 File Offset: 0x00050840
		// (set) Token: 0x06000D97 RID: 3479 RVA: 0x0005266B File Offset: 0x0005086B
		public unsafe static EnterExceptionHandlerInstruction NonVoid
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EnterExceptionHandlerInstruction.NativeFieldInfoPtr_NonVoid, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EnterExceptionHandlerInstruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EnterExceptionHandlerInstruction.NativeFieldInfoPtr_NonVoid, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06000D98 RID: 3480 RVA: 0x00052680 File Offset: 0x00050880
		// (set) Token: 0x06000D99 RID: 3481 RVA: 0x000526A8 File Offset: 0x000508A8
		public unsafe bool _hasValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnterExceptionHandlerInstruction.NativeFieldInfoPtr__hasValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnterExceptionHandlerInstruction.NativeFieldInfoPtr__hasValue)) = value;
			}
		}

		// Token: 0x040009D7 RID: 2519
		private static readonly IntPtr NativeFieldInfoPtr_Void;

		// Token: 0x040009D8 RID: 2520
		private static readonly IntPtr NativeFieldInfoPtr_NonVoid;

		// Token: 0x040009D9 RID: 2521
		private static readonly IntPtr NativeFieldInfoPtr__hasValue;

		// Token: 0x040009DA RID: 2522
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Boolean_0;

		// Token: 0x040009DB RID: 2523
		private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;

		// Token: 0x040009DC RID: 2524
		private static readonly IntPtr NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0;

		// Token: 0x040009DD RID: 2525
		private static readonly IntPtr NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0;

		// Token: 0x040009DE RID: 2526
		private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;
	}
}
