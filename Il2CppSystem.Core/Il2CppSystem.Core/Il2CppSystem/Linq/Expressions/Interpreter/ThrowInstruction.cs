using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x0200016C RID: 364
	public sealed class ThrowInstruction : Instruction
	{
		// Token: 0x06000DA6 RID: 3494 RVA: 0x00052A58 File Offset: 0x00050C58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861634, XrefRangeEnd = 861635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ThrowInstruction(bool hasResult, bool isRethrow)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ThrowInstruction>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hasResult;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isRethrow;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowInstruction.NativeMethodInfoPtr__ctor_Private_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06000DA7 RID: 3495 RVA: 0x00052AC8 File Offset: 0x00050CC8
		public unsafe override string InstructionName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861635, XrefRangeEnd = 861637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06000DA8 RID: 3496 RVA: 0x00052B14 File Offset: 0x00050D14
		public unsafe override int ProducedStack
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06000DA9 RID: 3497 RVA: 0x00052B64 File Offset: 0x00050D64
		public unsafe override int ConsumedStack
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DAA RID: 3498 RVA: 0x00052BB4 File Offset: 0x00050DB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861637, XrefRangeEnd = 861657, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int Run(InterpretedFrame frame)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowInstruction.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DAB RID: 3499 RVA: 0x00052C1C File Offset: 0x00050E1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861657, XrefRangeEnd = 861659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception WrapThrownObject(Object thrown)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(thrown);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThrowInstruction.NativeMethodInfoPtr_WrapThrownObject_Private_Static_Exception_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
			}
		}

		// Token: 0x06000DAC RID: 3500 RVA: 0x00052C7C File Offset: 0x00050E7C
		// Note: this type is marked as 'beforefieldinit'.
		static ThrowInstruction()
		{
			Il2CppClassPointerStore<ThrowInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "ThrowInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ThrowInstruction>.NativeClassPtr);
			ThrowInstruction.NativeFieldInfoPtr_Throw = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThrowInstruction>.NativeClassPtr, "Throw");
			ThrowInstruction.NativeFieldInfoPtr_VoidThrow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThrowInstruction>.NativeClassPtr, "VoidThrow");
			ThrowInstruction.NativeFieldInfoPtr_Rethrow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThrowInstruction>.NativeClassPtr, "Rethrow");
			ThrowInstruction.NativeFieldInfoPtr_VoidRethrow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThrowInstruction>.NativeClassPtr, "VoidRethrow");
			ThrowInstruction.NativeFieldInfoPtr__hasResult = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThrowInstruction>.NativeClassPtr, "_hasResult");
			ThrowInstruction.NativeFieldInfoPtr__rethrow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThrowInstruction>.NativeClassPtr, "_rethrow");
			ThrowInstruction.NativeMethodInfoPtr__ctor_Private_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowInstruction>.NativeClassPtr, 100665114);
			ThrowInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowInstruction>.NativeClassPtr, 100665115);
			ThrowInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowInstruction>.NativeClassPtr, 100665116);
			ThrowInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowInstruction>.NativeClassPtr, 100665117);
			ThrowInstruction.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowInstruction>.NativeClassPtr, 100665118);
			ThrowInstruction.NativeMethodInfoPtr_WrapThrownObject_Private_Static_Exception_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThrowInstruction>.NativeClassPtr, 100665119);
		}

		// Token: 0x06000DAD RID: 3501 RVA: 0x0004AD90 File Offset: 0x00048F90
		public ThrowInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06000DAE RID: 3502 RVA: 0x00052D9C File Offset: 0x00050F9C
		// (set) Token: 0x06000DAF RID: 3503 RVA: 0x00052DC7 File Offset: 0x00050FC7
		public unsafe static ThrowInstruction Throw
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ThrowInstruction.NativeFieldInfoPtr_Throw, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThrowInstruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ThrowInstruction.NativeFieldInfoPtr_Throw, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06000DB0 RID: 3504 RVA: 0x00052DDC File Offset: 0x00050FDC
		// (set) Token: 0x06000DB1 RID: 3505 RVA: 0x00052E07 File Offset: 0x00051007
		public unsafe static ThrowInstruction VoidThrow
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ThrowInstruction.NativeFieldInfoPtr_VoidThrow, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThrowInstruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ThrowInstruction.NativeFieldInfoPtr_VoidThrow, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06000DB2 RID: 3506 RVA: 0x00052E1C File Offset: 0x0005101C
		// (set) Token: 0x06000DB3 RID: 3507 RVA: 0x00052E47 File Offset: 0x00051047
		public unsafe static ThrowInstruction Rethrow
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ThrowInstruction.NativeFieldInfoPtr_Rethrow, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThrowInstruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ThrowInstruction.NativeFieldInfoPtr_Rethrow, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06000DB4 RID: 3508 RVA: 0x00052E5C File Offset: 0x0005105C
		// (set) Token: 0x06000DB5 RID: 3509 RVA: 0x00052E87 File Offset: 0x00051087
		public unsafe static ThrowInstruction VoidRethrow
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ThrowInstruction.NativeFieldInfoPtr_VoidRethrow, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThrowInstruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ThrowInstruction.NativeFieldInfoPtr_VoidRethrow, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06000DB6 RID: 3510 RVA: 0x00052E9C File Offset: 0x0005109C
		// (set) Token: 0x06000DB7 RID: 3511 RVA: 0x00052EC4 File Offset: 0x000510C4
		public unsafe bool _hasResult
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThrowInstruction.NativeFieldInfoPtr__hasResult);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThrowInstruction.NativeFieldInfoPtr__hasResult)) = value;
			}
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06000DB8 RID: 3512 RVA: 0x00052EE8 File Offset: 0x000510E8
		// (set) Token: 0x06000DB9 RID: 3513 RVA: 0x00052F10 File Offset: 0x00051110
		public unsafe bool _rethrow
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThrowInstruction.NativeFieldInfoPtr__rethrow);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThrowInstruction.NativeFieldInfoPtr__rethrow)) = value;
			}
		}

		// Token: 0x040009E7 RID: 2535
		private static readonly IntPtr NativeFieldInfoPtr_Throw;

		// Token: 0x040009E8 RID: 2536
		private static readonly IntPtr NativeFieldInfoPtr_VoidThrow;

		// Token: 0x040009E9 RID: 2537
		private static readonly IntPtr NativeFieldInfoPtr_Rethrow;

		// Token: 0x040009EA RID: 2538
		private static readonly IntPtr NativeFieldInfoPtr_VoidRethrow;

		// Token: 0x040009EB RID: 2539
		private static readonly IntPtr NativeFieldInfoPtr__hasResult;

		// Token: 0x040009EC RID: 2540
		private static readonly IntPtr NativeFieldInfoPtr__rethrow;

		// Token: 0x040009ED RID: 2541
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Boolean_Boolean_0;

		// Token: 0x040009EE RID: 2542
		private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;

		// Token: 0x040009EF RID: 2543
		private static readonly IntPtr NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0;

		// Token: 0x040009F0 RID: 2544
		private static readonly IntPtr NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0;

		// Token: 0x040009F1 RID: 2545
		private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

		// Token: 0x040009F2 RID: 2546
		private static readonly IntPtr NativeMethodInfoPtr_WrapThrownObject_Private_Static_Exception_Object_0;
	}
}
