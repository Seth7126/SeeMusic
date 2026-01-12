using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x02000291 RID: 657
	public class NotEqualInstruction : Instruction
	{
		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x0600161D RID: 5661 RVA: 0x0007FDCC File Offset: 0x0007DFCC
		public unsafe override int ConsumedStack
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 503578, RefRangeEnd = 503582, XrefRangeStart = 503578, XrefRangeEnd = 503582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NotEqualInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x0600161E RID: 5662 RVA: 0x0007FE28 File Offset: 0x0007E028
		public unsafe override int ProducedStack
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NotEqualInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x0600161F RID: 5663 RVA: 0x0007FE84 File Offset: 0x0007E084
		public unsafe override string InstructionName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869889, XrefRangeEnd = 869891, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NotEqualInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001620 RID: 5664 RVA: 0x0007FEDC File Offset: 0x0007E0DC
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NotEqualInstruction()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001621 RID: 5665 RVA: 0x0007FF28 File Offset: 0x0007E128
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 869931, RefRangeEnd = 869934, XrefRangeStart = 869891, XrefRangeEnd = 869931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Instruction Create(Type type, bool liftedToNull)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref liftedToNull;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr3) : null;
		}

		// Token: 0x06001622 RID: 5666 RVA: 0x0007FF9C File Offset: 0x0007E19C
		// Note: this type is marked as 'beforefieldinit'.
		static NotEqualInstruction()
		{
			Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "NotEqualInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr);
			NotEqualInstruction.NativeFieldInfoPtr_s_reference = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "s_reference");
			NotEqualInstruction.NativeFieldInfoPtr_s_Boolean = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "s_Boolean");
			NotEqualInstruction.NativeFieldInfoPtr_s_SByte = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "s_SByte");
			NotEqualInstruction.NativeFieldInfoPtr_s_Int16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "s_Int16");
			NotEqualInstruction.NativeFieldInfoPtr_s_Char = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "s_Char");
			NotEqualInstruction.NativeFieldInfoPtr_s_Int32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "s_Int32");
			NotEqualInstruction.NativeFieldInfoPtr_s_Int64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "s_Int64");
			NotEqualInstruction.NativeFieldInfoPtr_s_Byte = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "s_Byte");
			NotEqualInstruction.NativeFieldInfoPtr_s_UInt16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "s_UInt16");
			NotEqualInstruction.NativeFieldInfoPtr_s_UInt32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "s_UInt32");
			NotEqualInstruction.NativeFieldInfoPtr_s_UInt64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "s_UInt64");
			NotEqualInstruction.NativeFieldInfoPtr_s_Single = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "s_Single");
			NotEqualInstruction.NativeFieldInfoPtr_s_Double = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "s_Double");
			NotEqualInstruction.NativeFieldInfoPtr_s_SByteLiftedToNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "s_SByteLiftedToNull");
			NotEqualInstruction.NativeFieldInfoPtr_s_Int16LiftedToNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "s_Int16LiftedToNull");
			NotEqualInstruction.NativeFieldInfoPtr_s_CharLiftedToNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "s_CharLiftedToNull");
			NotEqualInstruction.NativeFieldInfoPtr_s_Int32LiftedToNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "s_Int32LiftedToNull");
			NotEqualInstruction.NativeFieldInfoPtr_s_Int64LiftedToNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "s_Int64LiftedToNull");
			NotEqualInstruction.NativeFieldInfoPtr_s_ByteLiftedToNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "s_ByteLiftedToNull");
			NotEqualInstruction.NativeFieldInfoPtr_s_UInt16LiftedToNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "s_UInt16LiftedToNull");
			NotEqualInstruction.NativeFieldInfoPtr_s_UInt32LiftedToNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "s_UInt32LiftedToNull");
			NotEqualInstruction.NativeFieldInfoPtr_s_UInt64LiftedToNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "s_UInt64LiftedToNull");
			NotEqualInstruction.NativeFieldInfoPtr_s_SingleLiftedToNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "s_SingleLiftedToNull");
			NotEqualInstruction.NativeFieldInfoPtr_s_DoubleLiftedToNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "s_DoubleLiftedToNull");
			NotEqualInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, 100666051);
			NotEqualInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, 100666052);
			NotEqualInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, 100666053);
			NotEqualInstruction.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, 100666054);
			NotEqualInstruction.NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, 100666055);
		}

		// Token: 0x06001623 RID: 5667 RVA: 0x0004AD90 File Offset: 0x00048F90
		public NotEqualInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x06001624 RID: 5668 RVA: 0x00080210 File Offset: 0x0007E410
		// (set) Token: 0x06001625 RID: 5669 RVA: 0x0008023B File Offset: 0x0007E43B
		public unsafe static Instruction s_reference
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NotEqualInstruction.NativeFieldInfoPtr_s_reference, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NotEqualInstruction.NativeFieldInfoPtr_s_reference, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x06001626 RID: 5670 RVA: 0x00080250 File Offset: 0x0007E450
		// (set) Token: 0x06001627 RID: 5671 RVA: 0x0008027B File Offset: 0x0007E47B
		public unsafe static Instruction s_Boolean
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NotEqualInstruction.NativeFieldInfoPtr_s_Boolean, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NotEqualInstruction.NativeFieldInfoPtr_s_Boolean, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x06001628 RID: 5672 RVA: 0x00080290 File Offset: 0x0007E490
		// (set) Token: 0x06001629 RID: 5673 RVA: 0x000802BB File Offset: 0x0007E4BB
		public unsafe static Instruction s_SByte
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NotEqualInstruction.NativeFieldInfoPtr_s_SByte, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NotEqualInstruction.NativeFieldInfoPtr_s_SByte, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x0600162A RID: 5674 RVA: 0x000802D0 File Offset: 0x0007E4D0
		// (set) Token: 0x0600162B RID: 5675 RVA: 0x000802FB File Offset: 0x0007E4FB
		public unsafe static Instruction s_Int16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NotEqualInstruction.NativeFieldInfoPtr_s_Int16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NotEqualInstruction.NativeFieldInfoPtr_s_Int16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x0600162C RID: 5676 RVA: 0x00080310 File Offset: 0x0007E510
		// (set) Token: 0x0600162D RID: 5677 RVA: 0x0008033B File Offset: 0x0007E53B
		public unsafe static Instruction s_Char
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NotEqualInstruction.NativeFieldInfoPtr_s_Char, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NotEqualInstruction.NativeFieldInfoPtr_s_Char, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x0600162E RID: 5678 RVA: 0x00080350 File Offset: 0x0007E550
		// (set) Token: 0x0600162F RID: 5679 RVA: 0x0008037B File Offset: 0x0007E57B
		public unsafe static Instruction s_Int32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NotEqualInstruction.NativeFieldInfoPtr_s_Int32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NotEqualInstruction.NativeFieldInfoPtr_s_Int32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x06001630 RID: 5680 RVA: 0x00080390 File Offset: 0x0007E590
		// (set) Token: 0x06001631 RID: 5681 RVA: 0x000803BB File Offset: 0x0007E5BB
		public unsafe static Instruction s_Int64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NotEqualInstruction.NativeFieldInfoPtr_s_Int64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NotEqualInstruction.NativeFieldInfoPtr_s_Int64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x06001632 RID: 5682 RVA: 0x000803D0 File Offset: 0x0007E5D0
		// (set) Token: 0x06001633 RID: 5683 RVA: 0x000803FB File Offset: 0x0007E5FB
		public unsafe static Instruction s_Byte
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NotEqualInstruction.NativeFieldInfoPtr_s_Byte, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NotEqualInstruction.NativeFieldInfoPtr_s_Byte, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x06001634 RID: 5684 RVA: 0x00080410 File Offset: 0x0007E610
		// (set) Token: 0x06001635 RID: 5685 RVA: 0x0008043B File Offset: 0x0007E63B
		public unsafe static Instruction s_UInt16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NotEqualInstruction.NativeFieldInfoPtr_s_UInt16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NotEqualInstruction.NativeFieldInfoPtr_s_UInt16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x06001636 RID: 5686 RVA: 0x00080450 File Offset: 0x0007E650
		// (set) Token: 0x06001637 RID: 5687 RVA: 0x0008047B File Offset: 0x0007E67B
		public unsafe static Instruction s_UInt32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NotEqualInstruction.NativeFieldInfoPtr_s_UInt32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NotEqualInstruction.NativeFieldInfoPtr_s_UInt32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x06001638 RID: 5688 RVA: 0x00080490 File Offset: 0x0007E690
		// (set) Token: 0x06001639 RID: 5689 RVA: 0x000804BB File Offset: 0x0007E6BB
		public unsafe static Instruction s_UInt64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NotEqualInstruction.NativeFieldInfoPtr_s_UInt64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NotEqualInstruction.NativeFieldInfoPtr_s_UInt64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x0600163A RID: 5690 RVA: 0x000804D0 File Offset: 0x0007E6D0
		// (set) Token: 0x0600163B RID: 5691 RVA: 0x000804FB File Offset: 0x0007E6FB
		public unsafe static Instruction s_Single
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NotEqualInstruction.NativeFieldInfoPtr_s_Single, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NotEqualInstruction.NativeFieldInfoPtr_s_Single, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x0600163C RID: 5692 RVA: 0x00080510 File Offset: 0x0007E710
		// (set) Token: 0x0600163D RID: 5693 RVA: 0x0008053B File Offset: 0x0007E73B
		public unsafe static Instruction s_Double
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NotEqualInstruction.NativeFieldInfoPtr_s_Double, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NotEqualInstruction.NativeFieldInfoPtr_s_Double, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x0600163E RID: 5694 RVA: 0x00080550 File Offset: 0x0007E750
		// (set) Token: 0x0600163F RID: 5695 RVA: 0x0008057B File Offset: 0x0007E77B
		public unsafe static Instruction s_SByteLiftedToNull
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NotEqualInstruction.NativeFieldInfoPtr_s_SByteLiftedToNull, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NotEqualInstruction.NativeFieldInfoPtr_s_SByteLiftedToNull, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x06001640 RID: 5696 RVA: 0x00080590 File Offset: 0x0007E790
		// (set) Token: 0x06001641 RID: 5697 RVA: 0x000805BB File Offset: 0x0007E7BB
		public unsafe static Instruction s_Int16LiftedToNull
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NotEqualInstruction.NativeFieldInfoPtr_s_Int16LiftedToNull, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NotEqualInstruction.NativeFieldInfoPtr_s_Int16LiftedToNull, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x06001642 RID: 5698 RVA: 0x000805D0 File Offset: 0x0007E7D0
		// (set) Token: 0x06001643 RID: 5699 RVA: 0x000805FB File Offset: 0x0007E7FB
		public unsafe static Instruction s_CharLiftedToNull
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NotEqualInstruction.NativeFieldInfoPtr_s_CharLiftedToNull, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NotEqualInstruction.NativeFieldInfoPtr_s_CharLiftedToNull, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x06001644 RID: 5700 RVA: 0x00080610 File Offset: 0x0007E810
		// (set) Token: 0x06001645 RID: 5701 RVA: 0x0008063B File Offset: 0x0007E83B
		public unsafe static Instruction s_Int32LiftedToNull
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NotEqualInstruction.NativeFieldInfoPtr_s_Int32LiftedToNull, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NotEqualInstruction.NativeFieldInfoPtr_s_Int32LiftedToNull, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x06001646 RID: 5702 RVA: 0x00080650 File Offset: 0x0007E850
		// (set) Token: 0x06001647 RID: 5703 RVA: 0x0008067B File Offset: 0x0007E87B
		public unsafe static Instruction s_Int64LiftedToNull
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NotEqualInstruction.NativeFieldInfoPtr_s_Int64LiftedToNull, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NotEqualInstruction.NativeFieldInfoPtr_s_Int64LiftedToNull, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x06001648 RID: 5704 RVA: 0x00080690 File Offset: 0x0007E890
		// (set) Token: 0x06001649 RID: 5705 RVA: 0x000806BB File Offset: 0x0007E8BB
		public unsafe static Instruction s_ByteLiftedToNull
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NotEqualInstruction.NativeFieldInfoPtr_s_ByteLiftedToNull, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NotEqualInstruction.NativeFieldInfoPtr_s_ByteLiftedToNull, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x0600164A RID: 5706 RVA: 0x000806D0 File Offset: 0x0007E8D0
		// (set) Token: 0x0600164B RID: 5707 RVA: 0x000806FB File Offset: 0x0007E8FB
		public unsafe static Instruction s_UInt16LiftedToNull
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NotEqualInstruction.NativeFieldInfoPtr_s_UInt16LiftedToNull, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NotEqualInstruction.NativeFieldInfoPtr_s_UInt16LiftedToNull, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x0600164C RID: 5708 RVA: 0x00080710 File Offset: 0x0007E910
		// (set) Token: 0x0600164D RID: 5709 RVA: 0x0008073B File Offset: 0x0007E93B
		public unsafe static Instruction s_UInt32LiftedToNull
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NotEqualInstruction.NativeFieldInfoPtr_s_UInt32LiftedToNull, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NotEqualInstruction.NativeFieldInfoPtr_s_UInt32LiftedToNull, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x0600164E RID: 5710 RVA: 0x00080750 File Offset: 0x0007E950
		// (set) Token: 0x0600164F RID: 5711 RVA: 0x0008077B File Offset: 0x0007E97B
		public unsafe static Instruction s_UInt64LiftedToNull
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NotEqualInstruction.NativeFieldInfoPtr_s_UInt64LiftedToNull, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NotEqualInstruction.NativeFieldInfoPtr_s_UInt64LiftedToNull, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x06001650 RID: 5712 RVA: 0x00080790 File Offset: 0x0007E990
		// (set) Token: 0x06001651 RID: 5713 RVA: 0x000807BB File Offset: 0x0007E9BB
		public unsafe static Instruction s_SingleLiftedToNull
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NotEqualInstruction.NativeFieldInfoPtr_s_SingleLiftedToNull, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NotEqualInstruction.NativeFieldInfoPtr_s_SingleLiftedToNull, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x06001652 RID: 5714 RVA: 0x000807D0 File Offset: 0x0007E9D0
		// (set) Token: 0x06001653 RID: 5715 RVA: 0x000807FB File Offset: 0x0007E9FB
		public unsafe static Instruction s_DoubleLiftedToNull
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NotEqualInstruction.NativeFieldInfoPtr_s_DoubleLiftedToNull, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NotEqualInstruction.NativeFieldInfoPtr_s_DoubleLiftedToNull, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000F3A RID: 3898
		private static readonly IntPtr NativeFieldInfoPtr_s_reference;

		// Token: 0x04000F3B RID: 3899
		private static readonly IntPtr NativeFieldInfoPtr_s_Boolean;

		// Token: 0x04000F3C RID: 3900
		private static readonly IntPtr NativeFieldInfoPtr_s_SByte;

		// Token: 0x04000F3D RID: 3901
		private static readonly IntPtr NativeFieldInfoPtr_s_Int16;

		// Token: 0x04000F3E RID: 3902
		private static readonly IntPtr NativeFieldInfoPtr_s_Char;

		// Token: 0x04000F3F RID: 3903
		private static readonly IntPtr NativeFieldInfoPtr_s_Int32;

		// Token: 0x04000F40 RID: 3904
		private static readonly IntPtr NativeFieldInfoPtr_s_Int64;

		// Token: 0x04000F41 RID: 3905
		private static readonly IntPtr NativeFieldInfoPtr_s_Byte;

		// Token: 0x04000F42 RID: 3906
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt16;

		// Token: 0x04000F43 RID: 3907
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt32;

		// Token: 0x04000F44 RID: 3908
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt64;

		// Token: 0x04000F45 RID: 3909
		private static readonly IntPtr NativeFieldInfoPtr_s_Single;

		// Token: 0x04000F46 RID: 3910
		private static readonly IntPtr NativeFieldInfoPtr_s_Double;

		// Token: 0x04000F47 RID: 3911
		private static readonly IntPtr NativeFieldInfoPtr_s_SByteLiftedToNull;

		// Token: 0x04000F48 RID: 3912
		private static readonly IntPtr NativeFieldInfoPtr_s_Int16LiftedToNull;

		// Token: 0x04000F49 RID: 3913
		private static readonly IntPtr NativeFieldInfoPtr_s_CharLiftedToNull;

		// Token: 0x04000F4A RID: 3914
		private static readonly IntPtr NativeFieldInfoPtr_s_Int32LiftedToNull;

		// Token: 0x04000F4B RID: 3915
		private static readonly IntPtr NativeFieldInfoPtr_s_Int64LiftedToNull;

		// Token: 0x04000F4C RID: 3916
		private static readonly IntPtr NativeFieldInfoPtr_s_ByteLiftedToNull;

		// Token: 0x04000F4D RID: 3917
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt16LiftedToNull;

		// Token: 0x04000F4E RID: 3918
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt32LiftedToNull;

		// Token: 0x04000F4F RID: 3919
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt64LiftedToNull;

		// Token: 0x04000F50 RID: 3920
		private static readonly IntPtr NativeFieldInfoPtr_s_SingleLiftedToNull;

		// Token: 0x04000F51 RID: 3921
		private static readonly IntPtr NativeFieldInfoPtr_s_DoubleLiftedToNull;

		// Token: 0x04000F52 RID: 3922
		private static readonly IntPtr NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04000F53 RID: 3923
		private static readonly IntPtr NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04000F54 RID: 3924
		private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;

		// Token: 0x04000F55 RID: 3925
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000F56 RID: 3926
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_Boolean_0;

		// Token: 0x02000292 RID: 658
		public sealed class NotEqualBoolean : NotEqualInstruction
		{
			// Token: 0x06001654 RID: 5716 RVA: 0x00080810 File Offset: 0x0007EA10
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869652, XrefRangeEnd = 869662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualBoolean.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001655 RID: 5717 RVA: 0x00080878 File Offset: 0x0007EA78
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NotEqualBoolean()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NotEqualInstruction.NotEqualBoolean>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualBoolean.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001656 RID: 5718 RVA: 0x000808C4 File Offset: 0x0007EAC4
			// Note: this type is marked as 'beforefieldinit'.
			static NotEqualBoolean()
			{
				Il2CppClassPointerStore<NotEqualInstruction.NotEqualBoolean>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "NotEqualBoolean");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NotEqualInstruction.NotEqualBoolean>.NativeClassPtr);
				NotEqualInstruction.NotEqualBoolean.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualBoolean>.NativeClassPtr, 100666056);
				NotEqualInstruction.NotEqualBoolean.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualBoolean>.NativeClassPtr, 100666057);
			}

			// Token: 0x06001657 RID: 5719 RVA: 0x00080917 File Offset: 0x0007EB17
			public NotEqualBoolean(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F57 RID: 3927
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000F58 RID: 3928
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000293 RID: 659
		public sealed class NotEqualSByte : NotEqualInstruction
		{
			// Token: 0x06001658 RID: 5720 RVA: 0x00080920 File Offset: 0x0007EB20
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869662, XrefRangeEnd = 869672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualSByte.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001659 RID: 5721 RVA: 0x00080988 File Offset: 0x0007EB88
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NotEqualSByte()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NotEqualInstruction.NotEqualSByte>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualSByte.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600165A RID: 5722 RVA: 0x000809D4 File Offset: 0x0007EBD4
			// Note: this type is marked as 'beforefieldinit'.
			static NotEqualSByte()
			{
				Il2CppClassPointerStore<NotEqualInstruction.NotEqualSByte>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "NotEqualSByte");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NotEqualInstruction.NotEqualSByte>.NativeClassPtr);
				NotEqualInstruction.NotEqualSByte.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualSByte>.NativeClassPtr, 100666058);
				NotEqualInstruction.NotEqualSByte.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualSByte>.NativeClassPtr, 100666059);
			}

			// Token: 0x0600165B RID: 5723 RVA: 0x00080917 File Offset: 0x0007EB17
			public NotEqualSByte(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F59 RID: 3929
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000F5A RID: 3930
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000294 RID: 660
		public sealed class NotEqualInt16 : NotEqualInstruction
		{
			// Token: 0x0600165C RID: 5724 RVA: 0x00080A28 File Offset: 0x0007EC28
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869672, XrefRangeEnd = 869682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600165D RID: 5725 RVA: 0x00080A90 File Offset: 0x0007EC90
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NotEqualInt16()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NotEqualInstruction.NotEqualInt16>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualInt16.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600165E RID: 5726 RVA: 0x00080ADC File Offset: 0x0007ECDC
			// Note: this type is marked as 'beforefieldinit'.
			static NotEqualInt16()
			{
				Il2CppClassPointerStore<NotEqualInstruction.NotEqualInt16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "NotEqualInt16");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NotEqualInstruction.NotEqualInt16>.NativeClassPtr);
				NotEqualInstruction.NotEqualInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualInt16>.NativeClassPtr, 100666060);
				NotEqualInstruction.NotEqualInt16.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualInt16>.NativeClassPtr, 100666061);
			}

			// Token: 0x0600165F RID: 5727 RVA: 0x00080917 File Offset: 0x0007EB17
			public NotEqualInt16(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F5B RID: 3931
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000F5C RID: 3932
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000295 RID: 661
		public sealed class NotEqualChar : NotEqualInstruction
		{
			// Token: 0x06001660 RID: 5728 RVA: 0x00080B30 File Offset: 0x0007ED30
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869682, XrefRangeEnd = 869692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualChar.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001661 RID: 5729 RVA: 0x00080B98 File Offset: 0x0007ED98
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NotEqualChar()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NotEqualInstruction.NotEqualChar>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualChar.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001662 RID: 5730 RVA: 0x00080BE4 File Offset: 0x0007EDE4
			// Note: this type is marked as 'beforefieldinit'.
			static NotEqualChar()
			{
				Il2CppClassPointerStore<NotEqualInstruction.NotEqualChar>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "NotEqualChar");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NotEqualInstruction.NotEqualChar>.NativeClassPtr);
				NotEqualInstruction.NotEqualChar.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualChar>.NativeClassPtr, 100666062);
				NotEqualInstruction.NotEqualChar.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualChar>.NativeClassPtr, 100666063);
			}

			// Token: 0x06001663 RID: 5731 RVA: 0x00080917 File Offset: 0x0007EB17
			public NotEqualChar(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F5D RID: 3933
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000F5E RID: 3934
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000296 RID: 662
		public sealed class NotEqualInt32 : NotEqualInstruction
		{
			// Token: 0x06001664 RID: 5732 RVA: 0x00080C38 File Offset: 0x0007EE38
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869692, XrefRangeEnd = 869702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001665 RID: 5733 RVA: 0x00080CA0 File Offset: 0x0007EEA0
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NotEqualInt32()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NotEqualInstruction.NotEqualInt32>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualInt32.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001666 RID: 5734 RVA: 0x00080CEC File Offset: 0x0007EEEC
			// Note: this type is marked as 'beforefieldinit'.
			static NotEqualInt32()
			{
				Il2CppClassPointerStore<NotEqualInstruction.NotEqualInt32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "NotEqualInt32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NotEqualInstruction.NotEqualInt32>.NativeClassPtr);
				NotEqualInstruction.NotEqualInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualInt32>.NativeClassPtr, 100666064);
				NotEqualInstruction.NotEqualInt32.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualInt32>.NativeClassPtr, 100666065);
			}

			// Token: 0x06001667 RID: 5735 RVA: 0x00080917 File Offset: 0x0007EB17
			public NotEqualInt32(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F5F RID: 3935
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000F60 RID: 3936
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000297 RID: 663
		public sealed class NotEqualInt64 : NotEqualInstruction
		{
			// Token: 0x06001668 RID: 5736 RVA: 0x00080D40 File Offset: 0x0007EF40
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869702, XrefRangeEnd = 869712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001669 RID: 5737 RVA: 0x00080DA8 File Offset: 0x0007EFA8
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NotEqualInt64()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NotEqualInstruction.NotEqualInt64>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualInt64.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600166A RID: 5738 RVA: 0x00080DF4 File Offset: 0x0007EFF4
			// Note: this type is marked as 'beforefieldinit'.
			static NotEqualInt64()
			{
				Il2CppClassPointerStore<NotEqualInstruction.NotEqualInt64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "NotEqualInt64");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NotEqualInstruction.NotEqualInt64>.NativeClassPtr);
				NotEqualInstruction.NotEqualInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualInt64>.NativeClassPtr, 100666066);
				NotEqualInstruction.NotEqualInt64.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualInt64>.NativeClassPtr, 100666067);
			}

			// Token: 0x0600166B RID: 5739 RVA: 0x00080917 File Offset: 0x0007EB17
			public NotEqualInt64(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F61 RID: 3937
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000F62 RID: 3938
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000298 RID: 664
		public sealed class NotEqualByte : NotEqualInstruction
		{
			// Token: 0x0600166C RID: 5740 RVA: 0x00080E48 File Offset: 0x0007F048
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869712, XrefRangeEnd = 869722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualByte.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600166D RID: 5741 RVA: 0x00080EB0 File Offset: 0x0007F0B0
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NotEqualByte()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NotEqualInstruction.NotEqualByte>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualByte.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600166E RID: 5742 RVA: 0x00080EFC File Offset: 0x0007F0FC
			// Note: this type is marked as 'beforefieldinit'.
			static NotEqualByte()
			{
				Il2CppClassPointerStore<NotEqualInstruction.NotEqualByte>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "NotEqualByte");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NotEqualInstruction.NotEqualByte>.NativeClassPtr);
				NotEqualInstruction.NotEqualByte.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualByte>.NativeClassPtr, 100666068);
				NotEqualInstruction.NotEqualByte.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualByte>.NativeClassPtr, 100666069);
			}

			// Token: 0x0600166F RID: 5743 RVA: 0x00080917 File Offset: 0x0007EB17
			public NotEqualByte(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F63 RID: 3939
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000F64 RID: 3940
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000299 RID: 665
		public sealed class NotEqualUInt16 : NotEqualInstruction
		{
			// Token: 0x06001670 RID: 5744 RVA: 0x00080F50 File Offset: 0x0007F150
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869722, XrefRangeEnd = 869732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualUInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001671 RID: 5745 RVA: 0x00080FB8 File Offset: 0x0007F1B8
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NotEqualUInt16()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NotEqualInstruction.NotEqualUInt16>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualUInt16.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001672 RID: 5746 RVA: 0x00081004 File Offset: 0x0007F204
			// Note: this type is marked as 'beforefieldinit'.
			static NotEqualUInt16()
			{
				Il2CppClassPointerStore<NotEqualInstruction.NotEqualUInt16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "NotEqualUInt16");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NotEqualInstruction.NotEqualUInt16>.NativeClassPtr);
				NotEqualInstruction.NotEqualUInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualUInt16>.NativeClassPtr, 100666070);
				NotEqualInstruction.NotEqualUInt16.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualUInt16>.NativeClassPtr, 100666071);
			}

			// Token: 0x06001673 RID: 5747 RVA: 0x00080917 File Offset: 0x0007EB17
			public NotEqualUInt16(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F65 RID: 3941
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000F66 RID: 3942
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200029A RID: 666
		public sealed class NotEqualUInt32 : NotEqualInstruction
		{
			// Token: 0x06001674 RID: 5748 RVA: 0x00081058 File Offset: 0x0007F258
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869732, XrefRangeEnd = 869742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualUInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001675 RID: 5749 RVA: 0x000810C0 File Offset: 0x0007F2C0
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NotEqualUInt32()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NotEqualInstruction.NotEqualUInt32>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualUInt32.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001676 RID: 5750 RVA: 0x0008110C File Offset: 0x0007F30C
			// Note: this type is marked as 'beforefieldinit'.
			static NotEqualUInt32()
			{
				Il2CppClassPointerStore<NotEqualInstruction.NotEqualUInt32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "NotEqualUInt32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NotEqualInstruction.NotEqualUInt32>.NativeClassPtr);
				NotEqualInstruction.NotEqualUInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualUInt32>.NativeClassPtr, 100666072);
				NotEqualInstruction.NotEqualUInt32.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualUInt32>.NativeClassPtr, 100666073);
			}

			// Token: 0x06001677 RID: 5751 RVA: 0x00080917 File Offset: 0x0007EB17
			public NotEqualUInt32(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F67 RID: 3943
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000F68 RID: 3944
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200029B RID: 667
		public sealed class NotEqualUInt64 : NotEqualInstruction
		{
			// Token: 0x06001678 RID: 5752 RVA: 0x00081160 File Offset: 0x0007F360
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869742, XrefRangeEnd = 869752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualUInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001679 RID: 5753 RVA: 0x000811C8 File Offset: 0x0007F3C8
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NotEqualUInt64()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NotEqualInstruction.NotEqualUInt64>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualUInt64.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600167A RID: 5754 RVA: 0x00081214 File Offset: 0x0007F414
			// Note: this type is marked as 'beforefieldinit'.
			static NotEqualUInt64()
			{
				Il2CppClassPointerStore<NotEqualInstruction.NotEqualUInt64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "NotEqualUInt64");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NotEqualInstruction.NotEqualUInt64>.NativeClassPtr);
				NotEqualInstruction.NotEqualUInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualUInt64>.NativeClassPtr, 100666074);
				NotEqualInstruction.NotEqualUInt64.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualUInt64>.NativeClassPtr, 100666075);
			}

			// Token: 0x0600167B RID: 5755 RVA: 0x00080917 File Offset: 0x0007EB17
			public NotEqualUInt64(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F69 RID: 3945
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000F6A RID: 3946
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200029C RID: 668
		public sealed class NotEqualSingle : NotEqualInstruction
		{
			// Token: 0x0600167C RID: 5756 RVA: 0x00081268 File Offset: 0x0007F468
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869752, XrefRangeEnd = 869762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualSingle.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600167D RID: 5757 RVA: 0x000812D0 File Offset: 0x0007F4D0
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NotEqualSingle()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NotEqualInstruction.NotEqualSingle>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualSingle.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600167E RID: 5758 RVA: 0x0008131C File Offset: 0x0007F51C
			// Note: this type is marked as 'beforefieldinit'.
			static NotEqualSingle()
			{
				Il2CppClassPointerStore<NotEqualInstruction.NotEqualSingle>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "NotEqualSingle");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NotEqualInstruction.NotEqualSingle>.NativeClassPtr);
				NotEqualInstruction.NotEqualSingle.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualSingle>.NativeClassPtr, 100666076);
				NotEqualInstruction.NotEqualSingle.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualSingle>.NativeClassPtr, 100666077);
			}

			// Token: 0x0600167F RID: 5759 RVA: 0x00080917 File Offset: 0x0007EB17
			public NotEqualSingle(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F6B RID: 3947
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000F6C RID: 3948
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200029D RID: 669
		public sealed class NotEqualDouble : NotEqualInstruction
		{
			// Token: 0x06001680 RID: 5760 RVA: 0x00081370 File Offset: 0x0007F570
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869762, XrefRangeEnd = 869772, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualDouble.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001681 RID: 5761 RVA: 0x000813D8 File Offset: 0x0007F5D8
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NotEqualDouble()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NotEqualInstruction.NotEqualDouble>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualDouble.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001682 RID: 5762 RVA: 0x00081424 File Offset: 0x0007F624
			// Note: this type is marked as 'beforefieldinit'.
			static NotEqualDouble()
			{
				Il2CppClassPointerStore<NotEqualInstruction.NotEqualDouble>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "NotEqualDouble");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NotEqualInstruction.NotEqualDouble>.NativeClassPtr);
				NotEqualInstruction.NotEqualDouble.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualDouble>.NativeClassPtr, 100666078);
				NotEqualInstruction.NotEqualDouble.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualDouble>.NativeClassPtr, 100666079);
			}

			// Token: 0x06001683 RID: 5763 RVA: 0x00080917 File Offset: 0x0007EB17
			public NotEqualDouble(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F6D RID: 3949
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000F6E RID: 3950
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200029E RID: 670
		public sealed class NotEqualReference : NotEqualInstruction
		{
			// Token: 0x06001684 RID: 5764 RVA: 0x00081478 File Offset: 0x0007F678
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869772, XrefRangeEnd = 869775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualReference.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001685 RID: 5765 RVA: 0x000814E0 File Offset: 0x0007F6E0
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NotEqualReference()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NotEqualInstruction.NotEqualReference>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualReference.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001686 RID: 5766 RVA: 0x0008152C File Offset: 0x0007F72C
			// Note: this type is marked as 'beforefieldinit'.
			static NotEqualReference()
			{
				Il2CppClassPointerStore<NotEqualInstruction.NotEqualReference>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "NotEqualReference");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NotEqualInstruction.NotEqualReference>.NativeClassPtr);
				NotEqualInstruction.NotEqualReference.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualReference>.NativeClassPtr, 100666080);
				NotEqualInstruction.NotEqualReference.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualReference>.NativeClassPtr, 100666081);
			}

			// Token: 0x06001687 RID: 5767 RVA: 0x00080917 File Offset: 0x0007EB17
			public NotEqualReference(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F6F RID: 3951
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000F70 RID: 3952
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200029F RID: 671
		public sealed class NotEqualSByteLiftedToNull : NotEqualInstruction
		{
			// Token: 0x06001688 RID: 5768 RVA: 0x00081580 File Offset: 0x0007F780
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869775, XrefRangeEnd = 869785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualSByteLiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001689 RID: 5769 RVA: 0x000815E8 File Offset: 0x0007F7E8
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NotEqualSByteLiftedToNull()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NotEqualInstruction.NotEqualSByteLiftedToNull>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualSByteLiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600168A RID: 5770 RVA: 0x00081634 File Offset: 0x0007F834
			// Note: this type is marked as 'beforefieldinit'.
			static NotEqualSByteLiftedToNull()
			{
				Il2CppClassPointerStore<NotEqualInstruction.NotEqualSByteLiftedToNull>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "NotEqualSByteLiftedToNull");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NotEqualInstruction.NotEqualSByteLiftedToNull>.NativeClassPtr);
				NotEqualInstruction.NotEqualSByteLiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualSByteLiftedToNull>.NativeClassPtr, 100666082);
				NotEqualInstruction.NotEqualSByteLiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualSByteLiftedToNull>.NativeClassPtr, 100666083);
			}

			// Token: 0x0600168B RID: 5771 RVA: 0x00080917 File Offset: 0x0007EB17
			public NotEqualSByteLiftedToNull(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F71 RID: 3953
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000F72 RID: 3954
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020002A0 RID: 672
		public sealed class NotEqualInt16LiftedToNull : NotEqualInstruction
		{
			// Token: 0x0600168C RID: 5772 RVA: 0x00081688 File Offset: 0x0007F888
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869785, XrefRangeEnd = 869795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualInt16LiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600168D RID: 5773 RVA: 0x000816F0 File Offset: 0x0007F8F0
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NotEqualInt16LiftedToNull()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NotEqualInstruction.NotEqualInt16LiftedToNull>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualInt16LiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600168E RID: 5774 RVA: 0x0008173C File Offset: 0x0007F93C
			// Note: this type is marked as 'beforefieldinit'.
			static NotEqualInt16LiftedToNull()
			{
				Il2CppClassPointerStore<NotEqualInstruction.NotEqualInt16LiftedToNull>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "NotEqualInt16LiftedToNull");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NotEqualInstruction.NotEqualInt16LiftedToNull>.NativeClassPtr);
				NotEqualInstruction.NotEqualInt16LiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualInt16LiftedToNull>.NativeClassPtr, 100666084);
				NotEqualInstruction.NotEqualInt16LiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualInt16LiftedToNull>.NativeClassPtr, 100666085);
			}

			// Token: 0x0600168F RID: 5775 RVA: 0x00080917 File Offset: 0x0007EB17
			public NotEqualInt16LiftedToNull(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F73 RID: 3955
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000F74 RID: 3956
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020002A1 RID: 673
		public sealed class NotEqualCharLiftedToNull : NotEqualInstruction
		{
			// Token: 0x06001690 RID: 5776 RVA: 0x00081790 File Offset: 0x0007F990
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869795, XrefRangeEnd = 869805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualCharLiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001691 RID: 5777 RVA: 0x000817F8 File Offset: 0x0007F9F8
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NotEqualCharLiftedToNull()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NotEqualInstruction.NotEqualCharLiftedToNull>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualCharLiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001692 RID: 5778 RVA: 0x00081844 File Offset: 0x0007FA44
			// Note: this type is marked as 'beforefieldinit'.
			static NotEqualCharLiftedToNull()
			{
				Il2CppClassPointerStore<NotEqualInstruction.NotEqualCharLiftedToNull>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "NotEqualCharLiftedToNull");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NotEqualInstruction.NotEqualCharLiftedToNull>.NativeClassPtr);
				NotEqualInstruction.NotEqualCharLiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualCharLiftedToNull>.NativeClassPtr, 100666086);
				NotEqualInstruction.NotEqualCharLiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualCharLiftedToNull>.NativeClassPtr, 100666087);
			}

			// Token: 0x06001693 RID: 5779 RVA: 0x00080917 File Offset: 0x0007EB17
			public NotEqualCharLiftedToNull(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F75 RID: 3957
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000F76 RID: 3958
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020002A2 RID: 674
		public sealed class NotEqualInt32LiftedToNull : NotEqualInstruction
		{
			// Token: 0x06001694 RID: 5780 RVA: 0x00081898 File Offset: 0x0007FA98
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869805, XrefRangeEnd = 869815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualInt32LiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001695 RID: 5781 RVA: 0x00081900 File Offset: 0x0007FB00
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NotEqualInt32LiftedToNull()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NotEqualInstruction.NotEqualInt32LiftedToNull>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualInt32LiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001696 RID: 5782 RVA: 0x0008194C File Offset: 0x0007FB4C
			// Note: this type is marked as 'beforefieldinit'.
			static NotEqualInt32LiftedToNull()
			{
				Il2CppClassPointerStore<NotEqualInstruction.NotEqualInt32LiftedToNull>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "NotEqualInt32LiftedToNull");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NotEqualInstruction.NotEqualInt32LiftedToNull>.NativeClassPtr);
				NotEqualInstruction.NotEqualInt32LiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualInt32LiftedToNull>.NativeClassPtr, 100666088);
				NotEqualInstruction.NotEqualInt32LiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualInt32LiftedToNull>.NativeClassPtr, 100666089);
			}

			// Token: 0x06001697 RID: 5783 RVA: 0x00080917 File Offset: 0x0007EB17
			public NotEqualInt32LiftedToNull(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F77 RID: 3959
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000F78 RID: 3960
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020002A3 RID: 675
		public sealed class NotEqualInt64LiftedToNull : NotEqualInstruction
		{
			// Token: 0x06001698 RID: 5784 RVA: 0x000819A0 File Offset: 0x0007FBA0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869815, XrefRangeEnd = 869825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualInt64LiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001699 RID: 5785 RVA: 0x00081A08 File Offset: 0x0007FC08
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NotEqualInt64LiftedToNull()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NotEqualInstruction.NotEqualInt64LiftedToNull>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualInt64LiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600169A RID: 5786 RVA: 0x00081A54 File Offset: 0x0007FC54
			// Note: this type is marked as 'beforefieldinit'.
			static NotEqualInt64LiftedToNull()
			{
				Il2CppClassPointerStore<NotEqualInstruction.NotEqualInt64LiftedToNull>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "NotEqualInt64LiftedToNull");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NotEqualInstruction.NotEqualInt64LiftedToNull>.NativeClassPtr);
				NotEqualInstruction.NotEqualInt64LiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualInt64LiftedToNull>.NativeClassPtr, 100666090);
				NotEqualInstruction.NotEqualInt64LiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualInt64LiftedToNull>.NativeClassPtr, 100666091);
			}

			// Token: 0x0600169B RID: 5787 RVA: 0x00080917 File Offset: 0x0007EB17
			public NotEqualInt64LiftedToNull(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F79 RID: 3961
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000F7A RID: 3962
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020002A4 RID: 676
		public sealed class NotEqualByteLiftedToNull : NotEqualInstruction
		{
			// Token: 0x0600169C RID: 5788 RVA: 0x00081AA8 File Offset: 0x0007FCA8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869825, XrefRangeEnd = 869835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualByteLiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600169D RID: 5789 RVA: 0x00081B10 File Offset: 0x0007FD10
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NotEqualByteLiftedToNull()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NotEqualInstruction.NotEqualByteLiftedToNull>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualByteLiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600169E RID: 5790 RVA: 0x00081B5C File Offset: 0x0007FD5C
			// Note: this type is marked as 'beforefieldinit'.
			static NotEqualByteLiftedToNull()
			{
				Il2CppClassPointerStore<NotEqualInstruction.NotEqualByteLiftedToNull>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "NotEqualByteLiftedToNull");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NotEqualInstruction.NotEqualByteLiftedToNull>.NativeClassPtr);
				NotEqualInstruction.NotEqualByteLiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualByteLiftedToNull>.NativeClassPtr, 100666092);
				NotEqualInstruction.NotEqualByteLiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualByteLiftedToNull>.NativeClassPtr, 100666093);
			}

			// Token: 0x0600169F RID: 5791 RVA: 0x00080917 File Offset: 0x0007EB17
			public NotEqualByteLiftedToNull(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F7B RID: 3963
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000F7C RID: 3964
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020002A5 RID: 677
		public sealed class NotEqualUInt16LiftedToNull : NotEqualInstruction
		{
			// Token: 0x060016A0 RID: 5792 RVA: 0x00081BB0 File Offset: 0x0007FDB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869835, XrefRangeEnd = 869845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualUInt16LiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060016A1 RID: 5793 RVA: 0x00081C18 File Offset: 0x0007FE18
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NotEqualUInt16LiftedToNull()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NotEqualInstruction.NotEqualUInt16LiftedToNull>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualUInt16LiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060016A2 RID: 5794 RVA: 0x00081C64 File Offset: 0x0007FE64
			// Note: this type is marked as 'beforefieldinit'.
			static NotEqualUInt16LiftedToNull()
			{
				Il2CppClassPointerStore<NotEqualInstruction.NotEqualUInt16LiftedToNull>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "NotEqualUInt16LiftedToNull");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NotEqualInstruction.NotEqualUInt16LiftedToNull>.NativeClassPtr);
				NotEqualInstruction.NotEqualUInt16LiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualUInt16LiftedToNull>.NativeClassPtr, 100666094);
				NotEqualInstruction.NotEqualUInt16LiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualUInt16LiftedToNull>.NativeClassPtr, 100666095);
			}

			// Token: 0x060016A3 RID: 5795 RVA: 0x00080917 File Offset: 0x0007EB17
			public NotEqualUInt16LiftedToNull(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F7D RID: 3965
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000F7E RID: 3966
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020002A6 RID: 678
		public sealed class NotEqualUInt32LiftedToNull : NotEqualInstruction
		{
			// Token: 0x060016A4 RID: 5796 RVA: 0x00081CB8 File Offset: 0x0007FEB8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869845, XrefRangeEnd = 869855, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualUInt32LiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060016A5 RID: 5797 RVA: 0x00081D20 File Offset: 0x0007FF20
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NotEqualUInt32LiftedToNull()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NotEqualInstruction.NotEqualUInt32LiftedToNull>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualUInt32LiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060016A6 RID: 5798 RVA: 0x00081D6C File Offset: 0x0007FF6C
			// Note: this type is marked as 'beforefieldinit'.
			static NotEqualUInt32LiftedToNull()
			{
				Il2CppClassPointerStore<NotEqualInstruction.NotEqualUInt32LiftedToNull>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "NotEqualUInt32LiftedToNull");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NotEqualInstruction.NotEqualUInt32LiftedToNull>.NativeClassPtr);
				NotEqualInstruction.NotEqualUInt32LiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualUInt32LiftedToNull>.NativeClassPtr, 100666096);
				NotEqualInstruction.NotEqualUInt32LiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualUInt32LiftedToNull>.NativeClassPtr, 100666097);
			}

			// Token: 0x060016A7 RID: 5799 RVA: 0x00080917 File Offset: 0x0007EB17
			public NotEqualUInt32LiftedToNull(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F7F RID: 3967
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000F80 RID: 3968
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020002A7 RID: 679
		public sealed class NotEqualUInt64LiftedToNull : NotEqualInstruction
		{
			// Token: 0x060016A8 RID: 5800 RVA: 0x00081DC0 File Offset: 0x0007FFC0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869855, XrefRangeEnd = 869865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualUInt64LiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060016A9 RID: 5801 RVA: 0x00081E28 File Offset: 0x00080028
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NotEqualUInt64LiftedToNull()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NotEqualInstruction.NotEqualUInt64LiftedToNull>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualUInt64LiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060016AA RID: 5802 RVA: 0x00081E74 File Offset: 0x00080074
			// Note: this type is marked as 'beforefieldinit'.
			static NotEqualUInt64LiftedToNull()
			{
				Il2CppClassPointerStore<NotEqualInstruction.NotEqualUInt64LiftedToNull>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "NotEqualUInt64LiftedToNull");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NotEqualInstruction.NotEqualUInt64LiftedToNull>.NativeClassPtr);
				NotEqualInstruction.NotEqualUInt64LiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualUInt64LiftedToNull>.NativeClassPtr, 100666098);
				NotEqualInstruction.NotEqualUInt64LiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualUInt64LiftedToNull>.NativeClassPtr, 100666099);
			}

			// Token: 0x060016AB RID: 5803 RVA: 0x00080917 File Offset: 0x0007EB17
			public NotEqualUInt64LiftedToNull(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F81 RID: 3969
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000F82 RID: 3970
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020002A8 RID: 680
		public sealed class NotEqualSingleLiftedToNull : NotEqualInstruction
		{
			// Token: 0x060016AC RID: 5804 RVA: 0x00081EC8 File Offset: 0x000800C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869865, XrefRangeEnd = 869877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualSingleLiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060016AD RID: 5805 RVA: 0x00081F30 File Offset: 0x00080130
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NotEqualSingleLiftedToNull()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NotEqualInstruction.NotEqualSingleLiftedToNull>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualSingleLiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060016AE RID: 5806 RVA: 0x00081F7C File Offset: 0x0008017C
			// Note: this type is marked as 'beforefieldinit'.
			static NotEqualSingleLiftedToNull()
			{
				Il2CppClassPointerStore<NotEqualInstruction.NotEqualSingleLiftedToNull>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "NotEqualSingleLiftedToNull");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NotEqualInstruction.NotEqualSingleLiftedToNull>.NativeClassPtr);
				NotEqualInstruction.NotEqualSingleLiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualSingleLiftedToNull>.NativeClassPtr, 100666100);
				NotEqualInstruction.NotEqualSingleLiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualSingleLiftedToNull>.NativeClassPtr, 100666101);
			}

			// Token: 0x060016AF RID: 5807 RVA: 0x00080917 File Offset: 0x0007EB17
			public NotEqualSingleLiftedToNull(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F83 RID: 3971
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000F84 RID: 3972
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020002A9 RID: 681
		public sealed class NotEqualDoubleLiftedToNull : NotEqualInstruction
		{
			// Token: 0x060016B0 RID: 5808 RVA: 0x00081FD0 File Offset: 0x000801D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869877, XrefRangeEnd = 869889, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualDoubleLiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060016B1 RID: 5809 RVA: 0x00082038 File Offset: 0x00080238
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NotEqualDoubleLiftedToNull()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NotEqualInstruction.NotEqualDoubleLiftedToNull>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotEqualInstruction.NotEqualDoubleLiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060016B2 RID: 5810 RVA: 0x00082084 File Offset: 0x00080284
			// Note: this type is marked as 'beforefieldinit'.
			static NotEqualDoubleLiftedToNull()
			{
				Il2CppClassPointerStore<NotEqualInstruction.NotEqualDoubleLiftedToNull>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NotEqualInstruction>.NativeClassPtr, "NotEqualDoubleLiftedToNull");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NotEqualInstruction.NotEqualDoubleLiftedToNull>.NativeClassPtr);
				NotEqualInstruction.NotEqualDoubleLiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualDoubleLiftedToNull>.NativeClassPtr, 100666102);
				NotEqualInstruction.NotEqualDoubleLiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotEqualInstruction.NotEqualDoubleLiftedToNull>.NativeClassPtr, 100666103);
			}

			// Token: 0x060016B3 RID: 5811 RVA: 0x00080917 File Offset: 0x0007EB17
			public NotEqualDoubleLiftedToNull(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F85 RID: 3973
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000F86 RID: 3974
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
