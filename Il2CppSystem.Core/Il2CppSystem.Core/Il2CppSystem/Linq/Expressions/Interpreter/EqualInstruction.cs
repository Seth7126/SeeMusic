using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x02000182 RID: 386
	public class EqualInstruction : Instruction
	{
		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06000E43 RID: 3651 RVA: 0x000551D0 File Offset: 0x000533D0
		public unsafe override int ConsumedStack
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 503578, RefRangeEnd = 503582, XrefRangeStart = 503578, XrefRangeEnd = 503582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EqualInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06000E44 RID: 3652 RVA: 0x0005522C File Offset: 0x0005342C
		public unsafe override int ProducedStack
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EqualInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06000E45 RID: 3653 RVA: 0x00055288 File Offset: 0x00053488
		public unsafe override string InstructionName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862003, XrefRangeEnd = 862005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EqualInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000E46 RID: 3654 RVA: 0x000552E0 File Offset: 0x000534E0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EqualInstruction()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E47 RID: 3655 RVA: 0x0005532C File Offset: 0x0005352C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 862046, RefRangeEnd = 862053, XrefRangeStart = 862005, XrefRangeEnd = 862046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr3) : null;
		}

		// Token: 0x06000E48 RID: 3656 RVA: 0x000553A0 File Offset: 0x000535A0
		// Note: this type is marked as 'beforefieldinit'.
		static EqualInstruction()
		{
			Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "EqualInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr);
			EqualInstruction.NativeFieldInfoPtr_s_reference = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "s_reference");
			EqualInstruction.NativeFieldInfoPtr_s_Boolean = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "s_Boolean");
			EqualInstruction.NativeFieldInfoPtr_s_SByte = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "s_SByte");
			EqualInstruction.NativeFieldInfoPtr_s_Int16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "s_Int16");
			EqualInstruction.NativeFieldInfoPtr_s_Char = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "s_Char");
			EqualInstruction.NativeFieldInfoPtr_s_Int32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "s_Int32");
			EqualInstruction.NativeFieldInfoPtr_s_Int64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "s_Int64");
			EqualInstruction.NativeFieldInfoPtr_s_Byte = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "s_Byte");
			EqualInstruction.NativeFieldInfoPtr_s_UInt16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "s_UInt16");
			EqualInstruction.NativeFieldInfoPtr_s_UInt32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "s_UInt32");
			EqualInstruction.NativeFieldInfoPtr_s_UInt64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "s_UInt64");
			EqualInstruction.NativeFieldInfoPtr_s_Single = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "s_Single");
			EqualInstruction.NativeFieldInfoPtr_s_Double = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "s_Double");
			EqualInstruction.NativeFieldInfoPtr_s_BooleanLiftedToNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "s_BooleanLiftedToNull");
			EqualInstruction.NativeFieldInfoPtr_s_SByteLiftedToNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "s_SByteLiftedToNull");
			EqualInstruction.NativeFieldInfoPtr_s_Int16LiftedToNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "s_Int16LiftedToNull");
			EqualInstruction.NativeFieldInfoPtr_s_CharLiftedToNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "s_CharLiftedToNull");
			EqualInstruction.NativeFieldInfoPtr_s_Int32LiftedToNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "s_Int32LiftedToNull");
			EqualInstruction.NativeFieldInfoPtr_s_Int64LiftedToNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "s_Int64LiftedToNull");
			EqualInstruction.NativeFieldInfoPtr_s_ByteLiftedToNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "s_ByteLiftedToNull");
			EqualInstruction.NativeFieldInfoPtr_s_UInt16LiftedToNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "s_UInt16LiftedToNull");
			EqualInstruction.NativeFieldInfoPtr_s_UInt32LiftedToNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "s_UInt32LiftedToNull");
			EqualInstruction.NativeFieldInfoPtr_s_UInt64LiftedToNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "s_UInt64LiftedToNull");
			EqualInstruction.NativeFieldInfoPtr_s_SingleLiftedToNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "s_SingleLiftedToNull");
			EqualInstruction.NativeFieldInfoPtr_s_DoubleLiftedToNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "s_DoubleLiftedToNull");
			EqualInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, 100665176);
			EqualInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, 100665177);
			EqualInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, 100665178);
			EqualInstruction.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, 100665179);
			EqualInstruction.NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, 100665180);
		}

		// Token: 0x06000E49 RID: 3657 RVA: 0x0004AD90 File Offset: 0x00048F90
		public EqualInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06000E4A RID: 3658 RVA: 0x00055628 File Offset: 0x00053828
		// (set) Token: 0x06000E4B RID: 3659 RVA: 0x00055653 File Offset: 0x00053853
		public unsafe static Instruction s_reference
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EqualInstruction.NativeFieldInfoPtr_s_reference, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EqualInstruction.NativeFieldInfoPtr_s_reference, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06000E4C RID: 3660 RVA: 0x00055668 File Offset: 0x00053868
		// (set) Token: 0x06000E4D RID: 3661 RVA: 0x00055693 File Offset: 0x00053893
		public unsafe static Instruction s_Boolean
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EqualInstruction.NativeFieldInfoPtr_s_Boolean, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EqualInstruction.NativeFieldInfoPtr_s_Boolean, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06000E4E RID: 3662 RVA: 0x000556A8 File Offset: 0x000538A8
		// (set) Token: 0x06000E4F RID: 3663 RVA: 0x000556D3 File Offset: 0x000538D3
		public unsafe static Instruction s_SByte
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EqualInstruction.NativeFieldInfoPtr_s_SByte, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EqualInstruction.NativeFieldInfoPtr_s_SByte, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06000E50 RID: 3664 RVA: 0x000556E8 File Offset: 0x000538E8
		// (set) Token: 0x06000E51 RID: 3665 RVA: 0x00055713 File Offset: 0x00053913
		public unsafe static Instruction s_Int16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EqualInstruction.NativeFieldInfoPtr_s_Int16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EqualInstruction.NativeFieldInfoPtr_s_Int16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06000E52 RID: 3666 RVA: 0x00055728 File Offset: 0x00053928
		// (set) Token: 0x06000E53 RID: 3667 RVA: 0x00055753 File Offset: 0x00053953
		public unsafe static Instruction s_Char
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EqualInstruction.NativeFieldInfoPtr_s_Char, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EqualInstruction.NativeFieldInfoPtr_s_Char, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06000E54 RID: 3668 RVA: 0x00055768 File Offset: 0x00053968
		// (set) Token: 0x06000E55 RID: 3669 RVA: 0x00055793 File Offset: 0x00053993
		public unsafe static Instruction s_Int32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EqualInstruction.NativeFieldInfoPtr_s_Int32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EqualInstruction.NativeFieldInfoPtr_s_Int32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06000E56 RID: 3670 RVA: 0x000557A8 File Offset: 0x000539A8
		// (set) Token: 0x06000E57 RID: 3671 RVA: 0x000557D3 File Offset: 0x000539D3
		public unsafe static Instruction s_Int64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EqualInstruction.NativeFieldInfoPtr_s_Int64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EqualInstruction.NativeFieldInfoPtr_s_Int64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06000E58 RID: 3672 RVA: 0x000557E8 File Offset: 0x000539E8
		// (set) Token: 0x06000E59 RID: 3673 RVA: 0x00055813 File Offset: 0x00053A13
		public unsafe static Instruction s_Byte
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EqualInstruction.NativeFieldInfoPtr_s_Byte, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EqualInstruction.NativeFieldInfoPtr_s_Byte, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06000E5A RID: 3674 RVA: 0x00055828 File Offset: 0x00053A28
		// (set) Token: 0x06000E5B RID: 3675 RVA: 0x00055853 File Offset: 0x00053A53
		public unsafe static Instruction s_UInt16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EqualInstruction.NativeFieldInfoPtr_s_UInt16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EqualInstruction.NativeFieldInfoPtr_s_UInt16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06000E5C RID: 3676 RVA: 0x00055868 File Offset: 0x00053A68
		// (set) Token: 0x06000E5D RID: 3677 RVA: 0x00055893 File Offset: 0x00053A93
		public unsafe static Instruction s_UInt32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EqualInstruction.NativeFieldInfoPtr_s_UInt32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EqualInstruction.NativeFieldInfoPtr_s_UInt32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06000E5E RID: 3678 RVA: 0x000558A8 File Offset: 0x00053AA8
		// (set) Token: 0x06000E5F RID: 3679 RVA: 0x000558D3 File Offset: 0x00053AD3
		public unsafe static Instruction s_UInt64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EqualInstruction.NativeFieldInfoPtr_s_UInt64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EqualInstruction.NativeFieldInfoPtr_s_UInt64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06000E60 RID: 3680 RVA: 0x000558E8 File Offset: 0x00053AE8
		// (set) Token: 0x06000E61 RID: 3681 RVA: 0x00055913 File Offset: 0x00053B13
		public unsafe static Instruction s_Single
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EqualInstruction.NativeFieldInfoPtr_s_Single, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EqualInstruction.NativeFieldInfoPtr_s_Single, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06000E62 RID: 3682 RVA: 0x00055928 File Offset: 0x00053B28
		// (set) Token: 0x06000E63 RID: 3683 RVA: 0x00055953 File Offset: 0x00053B53
		public unsafe static Instruction s_Double
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EqualInstruction.NativeFieldInfoPtr_s_Double, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EqualInstruction.NativeFieldInfoPtr_s_Double, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06000E64 RID: 3684 RVA: 0x00055968 File Offset: 0x00053B68
		// (set) Token: 0x06000E65 RID: 3685 RVA: 0x00055993 File Offset: 0x00053B93
		public unsafe static Instruction s_BooleanLiftedToNull
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EqualInstruction.NativeFieldInfoPtr_s_BooleanLiftedToNull, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EqualInstruction.NativeFieldInfoPtr_s_BooleanLiftedToNull, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06000E66 RID: 3686 RVA: 0x000559A8 File Offset: 0x00053BA8
		// (set) Token: 0x06000E67 RID: 3687 RVA: 0x000559D3 File Offset: 0x00053BD3
		public unsafe static Instruction s_SByteLiftedToNull
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EqualInstruction.NativeFieldInfoPtr_s_SByteLiftedToNull, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EqualInstruction.NativeFieldInfoPtr_s_SByteLiftedToNull, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x06000E68 RID: 3688 RVA: 0x000559E8 File Offset: 0x00053BE8
		// (set) Token: 0x06000E69 RID: 3689 RVA: 0x00055A13 File Offset: 0x00053C13
		public unsafe static Instruction s_Int16LiftedToNull
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EqualInstruction.NativeFieldInfoPtr_s_Int16LiftedToNull, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EqualInstruction.NativeFieldInfoPtr_s_Int16LiftedToNull, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06000E6A RID: 3690 RVA: 0x00055A28 File Offset: 0x00053C28
		// (set) Token: 0x06000E6B RID: 3691 RVA: 0x00055A53 File Offset: 0x00053C53
		public unsafe static Instruction s_CharLiftedToNull
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EqualInstruction.NativeFieldInfoPtr_s_CharLiftedToNull, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EqualInstruction.NativeFieldInfoPtr_s_CharLiftedToNull, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06000E6C RID: 3692 RVA: 0x00055A68 File Offset: 0x00053C68
		// (set) Token: 0x06000E6D RID: 3693 RVA: 0x00055A93 File Offset: 0x00053C93
		public unsafe static Instruction s_Int32LiftedToNull
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EqualInstruction.NativeFieldInfoPtr_s_Int32LiftedToNull, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EqualInstruction.NativeFieldInfoPtr_s_Int32LiftedToNull, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06000E6E RID: 3694 RVA: 0x00055AA8 File Offset: 0x00053CA8
		// (set) Token: 0x06000E6F RID: 3695 RVA: 0x00055AD3 File Offset: 0x00053CD3
		public unsafe static Instruction s_Int64LiftedToNull
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EqualInstruction.NativeFieldInfoPtr_s_Int64LiftedToNull, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EqualInstruction.NativeFieldInfoPtr_s_Int64LiftedToNull, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06000E70 RID: 3696 RVA: 0x00055AE8 File Offset: 0x00053CE8
		// (set) Token: 0x06000E71 RID: 3697 RVA: 0x00055B13 File Offset: 0x00053D13
		public unsafe static Instruction s_ByteLiftedToNull
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EqualInstruction.NativeFieldInfoPtr_s_ByteLiftedToNull, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EqualInstruction.NativeFieldInfoPtr_s_ByteLiftedToNull, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06000E72 RID: 3698 RVA: 0x00055B28 File Offset: 0x00053D28
		// (set) Token: 0x06000E73 RID: 3699 RVA: 0x00055B53 File Offset: 0x00053D53
		public unsafe static Instruction s_UInt16LiftedToNull
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EqualInstruction.NativeFieldInfoPtr_s_UInt16LiftedToNull, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EqualInstruction.NativeFieldInfoPtr_s_UInt16LiftedToNull, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06000E74 RID: 3700 RVA: 0x00055B68 File Offset: 0x00053D68
		// (set) Token: 0x06000E75 RID: 3701 RVA: 0x00055B93 File Offset: 0x00053D93
		public unsafe static Instruction s_UInt32LiftedToNull
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EqualInstruction.NativeFieldInfoPtr_s_UInt32LiftedToNull, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EqualInstruction.NativeFieldInfoPtr_s_UInt32LiftedToNull, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06000E76 RID: 3702 RVA: 0x00055BA8 File Offset: 0x00053DA8
		// (set) Token: 0x06000E77 RID: 3703 RVA: 0x00055BD3 File Offset: 0x00053DD3
		public unsafe static Instruction s_UInt64LiftedToNull
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EqualInstruction.NativeFieldInfoPtr_s_UInt64LiftedToNull, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EqualInstruction.NativeFieldInfoPtr_s_UInt64LiftedToNull, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06000E78 RID: 3704 RVA: 0x00055BE8 File Offset: 0x00053DE8
		// (set) Token: 0x06000E79 RID: 3705 RVA: 0x00055C13 File Offset: 0x00053E13
		public unsafe static Instruction s_SingleLiftedToNull
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EqualInstruction.NativeFieldInfoPtr_s_SingleLiftedToNull, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EqualInstruction.NativeFieldInfoPtr_s_SingleLiftedToNull, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06000E7A RID: 3706 RVA: 0x00055C28 File Offset: 0x00053E28
		// (set) Token: 0x06000E7B RID: 3707 RVA: 0x00055C53 File Offset: 0x00053E53
		public unsafe static Instruction s_DoubleLiftedToNull
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EqualInstruction.NativeFieldInfoPtr_s_DoubleLiftedToNull, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EqualInstruction.NativeFieldInfoPtr_s_DoubleLiftedToNull, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000A3E RID: 2622
		private static readonly IntPtr NativeFieldInfoPtr_s_reference;

		// Token: 0x04000A3F RID: 2623
		private static readonly IntPtr NativeFieldInfoPtr_s_Boolean;

		// Token: 0x04000A40 RID: 2624
		private static readonly IntPtr NativeFieldInfoPtr_s_SByte;

		// Token: 0x04000A41 RID: 2625
		private static readonly IntPtr NativeFieldInfoPtr_s_Int16;

		// Token: 0x04000A42 RID: 2626
		private static readonly IntPtr NativeFieldInfoPtr_s_Char;

		// Token: 0x04000A43 RID: 2627
		private static readonly IntPtr NativeFieldInfoPtr_s_Int32;

		// Token: 0x04000A44 RID: 2628
		private static readonly IntPtr NativeFieldInfoPtr_s_Int64;

		// Token: 0x04000A45 RID: 2629
		private static readonly IntPtr NativeFieldInfoPtr_s_Byte;

		// Token: 0x04000A46 RID: 2630
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt16;

		// Token: 0x04000A47 RID: 2631
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt32;

		// Token: 0x04000A48 RID: 2632
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt64;

		// Token: 0x04000A49 RID: 2633
		private static readonly IntPtr NativeFieldInfoPtr_s_Single;

		// Token: 0x04000A4A RID: 2634
		private static readonly IntPtr NativeFieldInfoPtr_s_Double;

		// Token: 0x04000A4B RID: 2635
		private static readonly IntPtr NativeFieldInfoPtr_s_BooleanLiftedToNull;

		// Token: 0x04000A4C RID: 2636
		private static readonly IntPtr NativeFieldInfoPtr_s_SByteLiftedToNull;

		// Token: 0x04000A4D RID: 2637
		private static readonly IntPtr NativeFieldInfoPtr_s_Int16LiftedToNull;

		// Token: 0x04000A4E RID: 2638
		private static readonly IntPtr NativeFieldInfoPtr_s_CharLiftedToNull;

		// Token: 0x04000A4F RID: 2639
		private static readonly IntPtr NativeFieldInfoPtr_s_Int32LiftedToNull;

		// Token: 0x04000A50 RID: 2640
		private static readonly IntPtr NativeFieldInfoPtr_s_Int64LiftedToNull;

		// Token: 0x04000A51 RID: 2641
		private static readonly IntPtr NativeFieldInfoPtr_s_ByteLiftedToNull;

		// Token: 0x04000A52 RID: 2642
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt16LiftedToNull;

		// Token: 0x04000A53 RID: 2643
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt32LiftedToNull;

		// Token: 0x04000A54 RID: 2644
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt64LiftedToNull;

		// Token: 0x04000A55 RID: 2645
		private static readonly IntPtr NativeFieldInfoPtr_s_SingleLiftedToNull;

		// Token: 0x04000A56 RID: 2646
		private static readonly IntPtr NativeFieldInfoPtr_s_DoubleLiftedToNull;

		// Token: 0x04000A57 RID: 2647
		private static readonly IntPtr NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04000A58 RID: 2648
		private static readonly IntPtr NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04000A59 RID: 2649
		private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;

		// Token: 0x04000A5A RID: 2650
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000A5B RID: 2651
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_Boolean_0;

		// Token: 0x02000183 RID: 387
		public sealed class EqualBoolean : EqualInstruction
		{
			// Token: 0x06000E7C RID: 3708 RVA: 0x00055C68 File Offset: 0x00053E68
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861806, XrefRangeEnd = 861814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualBoolean.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000E7D RID: 3709 RVA: 0x00055CD0 File Offset: 0x00053ED0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EqualBoolean()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EqualInstruction.EqualBoolean>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualBoolean.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E7E RID: 3710 RVA: 0x00055D1C File Offset: 0x00053F1C
			// Note: this type is marked as 'beforefieldinit'.
			static EqualBoolean()
			{
				Il2CppClassPointerStore<EqualInstruction.EqualBoolean>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "EqualBoolean");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EqualInstruction.EqualBoolean>.NativeClassPtr);
				EqualInstruction.EqualBoolean.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualBoolean>.NativeClassPtr, 100665181);
				EqualInstruction.EqualBoolean.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualBoolean>.NativeClassPtr, 100665182);
			}

			// Token: 0x06000E7F RID: 3711 RVA: 0x00055D6F File Offset: 0x00053F6F
			public EqualBoolean(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000A5C RID: 2652
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000A5D RID: 2653
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000184 RID: 388
		public sealed class EqualSByte : EqualInstruction
		{
			// Token: 0x06000E80 RID: 3712 RVA: 0x00055D78 File Offset: 0x00053F78
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861814, XrefRangeEnd = 861822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualSByte.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000E81 RID: 3713 RVA: 0x00055DE0 File Offset: 0x00053FE0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EqualSByte()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EqualInstruction.EqualSByte>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualSByte.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E82 RID: 3714 RVA: 0x00055E2C File Offset: 0x0005402C
			// Note: this type is marked as 'beforefieldinit'.
			static EqualSByte()
			{
				Il2CppClassPointerStore<EqualInstruction.EqualSByte>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "EqualSByte");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EqualInstruction.EqualSByte>.NativeClassPtr);
				EqualInstruction.EqualSByte.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualSByte>.NativeClassPtr, 100665183);
				EqualInstruction.EqualSByte.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualSByte>.NativeClassPtr, 100665184);
			}

			// Token: 0x06000E83 RID: 3715 RVA: 0x00055D6F File Offset: 0x00053F6F
			public EqualSByte(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000A5E RID: 2654
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000A5F RID: 2655
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000185 RID: 389
		public sealed class EqualInt16 : EqualInstruction
		{
			// Token: 0x06000E84 RID: 3716 RVA: 0x00055E80 File Offset: 0x00054080
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861822, XrefRangeEnd = 861830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000E85 RID: 3717 RVA: 0x00055EE8 File Offset: 0x000540E8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EqualInt16()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EqualInstruction.EqualInt16>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualInt16.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E86 RID: 3718 RVA: 0x00055F34 File Offset: 0x00054134
			// Note: this type is marked as 'beforefieldinit'.
			static EqualInt16()
			{
				Il2CppClassPointerStore<EqualInstruction.EqualInt16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "EqualInt16");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EqualInstruction.EqualInt16>.NativeClassPtr);
				EqualInstruction.EqualInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualInt16>.NativeClassPtr, 100665185);
				EqualInstruction.EqualInt16.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualInt16>.NativeClassPtr, 100665186);
			}

			// Token: 0x06000E87 RID: 3719 RVA: 0x00055D6F File Offset: 0x00053F6F
			public EqualInt16(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000A60 RID: 2656
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000A61 RID: 2657
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000186 RID: 390
		public sealed class EqualChar : EqualInstruction
		{
			// Token: 0x06000E88 RID: 3720 RVA: 0x00055F88 File Offset: 0x00054188
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861830, XrefRangeEnd = 861838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualChar.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000E89 RID: 3721 RVA: 0x00055FF0 File Offset: 0x000541F0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EqualChar()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EqualInstruction.EqualChar>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualChar.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E8A RID: 3722 RVA: 0x0005603C File Offset: 0x0005423C
			// Note: this type is marked as 'beforefieldinit'.
			static EqualChar()
			{
				Il2CppClassPointerStore<EqualInstruction.EqualChar>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "EqualChar");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EqualInstruction.EqualChar>.NativeClassPtr);
				EqualInstruction.EqualChar.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualChar>.NativeClassPtr, 100665187);
				EqualInstruction.EqualChar.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualChar>.NativeClassPtr, 100665188);
			}

			// Token: 0x06000E8B RID: 3723 RVA: 0x00055D6F File Offset: 0x00053F6F
			public EqualChar(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000A62 RID: 2658
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000A63 RID: 2659
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000187 RID: 391
		public sealed class EqualInt32 : EqualInstruction
		{
			// Token: 0x06000E8C RID: 3724 RVA: 0x00056090 File Offset: 0x00054290
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861838, XrefRangeEnd = 861846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000E8D RID: 3725 RVA: 0x000560F8 File Offset: 0x000542F8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EqualInt32()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EqualInstruction.EqualInt32>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualInt32.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E8E RID: 3726 RVA: 0x00056144 File Offset: 0x00054344
			// Note: this type is marked as 'beforefieldinit'.
			static EqualInt32()
			{
				Il2CppClassPointerStore<EqualInstruction.EqualInt32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "EqualInt32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EqualInstruction.EqualInt32>.NativeClassPtr);
				EqualInstruction.EqualInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualInt32>.NativeClassPtr, 100665189);
				EqualInstruction.EqualInt32.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualInt32>.NativeClassPtr, 100665190);
			}

			// Token: 0x06000E8F RID: 3727 RVA: 0x00055D6F File Offset: 0x00053F6F
			public EqualInt32(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000A64 RID: 2660
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000A65 RID: 2661
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000188 RID: 392
		public sealed class EqualInt64 : EqualInstruction
		{
			// Token: 0x06000E90 RID: 3728 RVA: 0x00056198 File Offset: 0x00054398
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861846, XrefRangeEnd = 861854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000E91 RID: 3729 RVA: 0x00056200 File Offset: 0x00054400
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EqualInt64()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EqualInstruction.EqualInt64>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualInt64.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E92 RID: 3730 RVA: 0x0005624C File Offset: 0x0005444C
			// Note: this type is marked as 'beforefieldinit'.
			static EqualInt64()
			{
				Il2CppClassPointerStore<EqualInstruction.EqualInt64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "EqualInt64");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EqualInstruction.EqualInt64>.NativeClassPtr);
				EqualInstruction.EqualInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualInt64>.NativeClassPtr, 100665191);
				EqualInstruction.EqualInt64.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualInt64>.NativeClassPtr, 100665192);
			}

			// Token: 0x06000E93 RID: 3731 RVA: 0x00055D6F File Offset: 0x00053F6F
			public EqualInt64(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000A66 RID: 2662
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000A67 RID: 2663
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000189 RID: 393
		public sealed class EqualByte : EqualInstruction
		{
			// Token: 0x06000E94 RID: 3732 RVA: 0x000562A0 File Offset: 0x000544A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861854, XrefRangeEnd = 861862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualByte.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000E95 RID: 3733 RVA: 0x00056308 File Offset: 0x00054508
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EqualByte()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EqualInstruction.EqualByte>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualByte.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E96 RID: 3734 RVA: 0x00056354 File Offset: 0x00054554
			// Note: this type is marked as 'beforefieldinit'.
			static EqualByte()
			{
				Il2CppClassPointerStore<EqualInstruction.EqualByte>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "EqualByte");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EqualInstruction.EqualByte>.NativeClassPtr);
				EqualInstruction.EqualByte.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualByte>.NativeClassPtr, 100665193);
				EqualInstruction.EqualByte.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualByte>.NativeClassPtr, 100665194);
			}

			// Token: 0x06000E97 RID: 3735 RVA: 0x00055D6F File Offset: 0x00053F6F
			public EqualByte(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000A68 RID: 2664
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000A69 RID: 2665
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200018A RID: 394
		public sealed class EqualUInt16 : EqualInstruction
		{
			// Token: 0x06000E98 RID: 3736 RVA: 0x000563A8 File Offset: 0x000545A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861862, XrefRangeEnd = 861870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualUInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000E99 RID: 3737 RVA: 0x00056410 File Offset: 0x00054610
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EqualUInt16()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EqualInstruction.EqualUInt16>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualUInt16.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E9A RID: 3738 RVA: 0x0005645C File Offset: 0x0005465C
			// Note: this type is marked as 'beforefieldinit'.
			static EqualUInt16()
			{
				Il2CppClassPointerStore<EqualInstruction.EqualUInt16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "EqualUInt16");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EqualInstruction.EqualUInt16>.NativeClassPtr);
				EqualInstruction.EqualUInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualUInt16>.NativeClassPtr, 100665195);
				EqualInstruction.EqualUInt16.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualUInt16>.NativeClassPtr, 100665196);
			}

			// Token: 0x06000E9B RID: 3739 RVA: 0x00055D6F File Offset: 0x00053F6F
			public EqualUInt16(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000A6A RID: 2666
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000A6B RID: 2667
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200018B RID: 395
		public sealed class EqualUInt32 : EqualInstruction
		{
			// Token: 0x06000E9C RID: 3740 RVA: 0x000564B0 File Offset: 0x000546B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861870, XrefRangeEnd = 861878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualUInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000E9D RID: 3741 RVA: 0x00056518 File Offset: 0x00054718
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EqualUInt32()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EqualInstruction.EqualUInt32>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualUInt32.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E9E RID: 3742 RVA: 0x00056564 File Offset: 0x00054764
			// Note: this type is marked as 'beforefieldinit'.
			static EqualUInt32()
			{
				Il2CppClassPointerStore<EqualInstruction.EqualUInt32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "EqualUInt32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EqualInstruction.EqualUInt32>.NativeClassPtr);
				EqualInstruction.EqualUInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualUInt32>.NativeClassPtr, 100665197);
				EqualInstruction.EqualUInt32.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualUInt32>.NativeClassPtr, 100665198);
			}

			// Token: 0x06000E9F RID: 3743 RVA: 0x00055D6F File Offset: 0x00053F6F
			public EqualUInt32(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000A6C RID: 2668
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000A6D RID: 2669
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200018C RID: 396
		public sealed class EqualUInt64 : EqualInstruction
		{
			// Token: 0x06000EA0 RID: 3744 RVA: 0x000565B8 File Offset: 0x000547B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861878, XrefRangeEnd = 861886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualUInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000EA1 RID: 3745 RVA: 0x00056620 File Offset: 0x00054820
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EqualUInt64()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EqualInstruction.EqualUInt64>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualUInt64.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000EA2 RID: 3746 RVA: 0x0005666C File Offset: 0x0005486C
			// Note: this type is marked as 'beforefieldinit'.
			static EqualUInt64()
			{
				Il2CppClassPointerStore<EqualInstruction.EqualUInt64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "EqualUInt64");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EqualInstruction.EqualUInt64>.NativeClassPtr);
				EqualInstruction.EqualUInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualUInt64>.NativeClassPtr, 100665199);
				EqualInstruction.EqualUInt64.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualUInt64>.NativeClassPtr, 100665200);
			}

			// Token: 0x06000EA3 RID: 3747 RVA: 0x00055D6F File Offset: 0x00053F6F
			public EqualUInt64(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000A6E RID: 2670
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000A6F RID: 2671
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200018D RID: 397
		public sealed class EqualSingle : EqualInstruction
		{
			// Token: 0x06000EA4 RID: 3748 RVA: 0x000566C0 File Offset: 0x000548C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861886, XrefRangeEnd = 861894, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualSingle.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000EA5 RID: 3749 RVA: 0x00056728 File Offset: 0x00054928
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EqualSingle()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EqualInstruction.EqualSingle>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualSingle.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000EA6 RID: 3750 RVA: 0x00056774 File Offset: 0x00054974
			// Note: this type is marked as 'beforefieldinit'.
			static EqualSingle()
			{
				Il2CppClassPointerStore<EqualInstruction.EqualSingle>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "EqualSingle");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EqualInstruction.EqualSingle>.NativeClassPtr);
				EqualInstruction.EqualSingle.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualSingle>.NativeClassPtr, 100665201);
				EqualInstruction.EqualSingle.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualSingle>.NativeClassPtr, 100665202);
			}

			// Token: 0x06000EA7 RID: 3751 RVA: 0x00055D6F File Offset: 0x00053F6F
			public EqualSingle(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000A70 RID: 2672
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000A71 RID: 2673
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200018E RID: 398
		public sealed class EqualDouble : EqualInstruction
		{
			// Token: 0x06000EA8 RID: 3752 RVA: 0x000567C8 File Offset: 0x000549C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861894, XrefRangeEnd = 861902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualDouble.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000EA9 RID: 3753 RVA: 0x00056830 File Offset: 0x00054A30
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EqualDouble()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EqualInstruction.EqualDouble>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualDouble.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000EAA RID: 3754 RVA: 0x0005687C File Offset: 0x00054A7C
			// Note: this type is marked as 'beforefieldinit'.
			static EqualDouble()
			{
				Il2CppClassPointerStore<EqualInstruction.EqualDouble>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "EqualDouble");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EqualInstruction.EqualDouble>.NativeClassPtr);
				EqualInstruction.EqualDouble.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualDouble>.NativeClassPtr, 100665203);
				EqualInstruction.EqualDouble.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualDouble>.NativeClassPtr, 100665204);
			}

			// Token: 0x06000EAB RID: 3755 RVA: 0x00055D6F File Offset: 0x00053F6F
			public EqualDouble(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000A72 RID: 2674
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000A73 RID: 2675
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200018F RID: 399
		public sealed class EqualReference : EqualInstruction
		{
			// Token: 0x06000EAC RID: 3756 RVA: 0x000568D0 File Offset: 0x00054AD0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861902, XrefRangeEnd = 861903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualReference.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000EAD RID: 3757 RVA: 0x00056938 File Offset: 0x00054B38
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EqualReference()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EqualInstruction.EqualReference>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualReference.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000EAE RID: 3758 RVA: 0x00056984 File Offset: 0x00054B84
			// Note: this type is marked as 'beforefieldinit'.
			static EqualReference()
			{
				Il2CppClassPointerStore<EqualInstruction.EqualReference>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "EqualReference");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EqualInstruction.EqualReference>.NativeClassPtr);
				EqualInstruction.EqualReference.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualReference>.NativeClassPtr, 100665205);
				EqualInstruction.EqualReference.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualReference>.NativeClassPtr, 100665206);
			}

			// Token: 0x06000EAF RID: 3759 RVA: 0x00055D6F File Offset: 0x00053F6F
			public EqualReference(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000A74 RID: 2676
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000A75 RID: 2677
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000190 RID: 400
		public sealed class EqualBooleanLiftedToNull : EqualInstruction
		{
			// Token: 0x06000EB0 RID: 3760 RVA: 0x000569D8 File Offset: 0x00054BD8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861903, XrefRangeEnd = 861911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualBooleanLiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000EB1 RID: 3761 RVA: 0x00056A40 File Offset: 0x00054C40
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EqualBooleanLiftedToNull()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EqualInstruction.EqualBooleanLiftedToNull>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualBooleanLiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000EB2 RID: 3762 RVA: 0x00056A8C File Offset: 0x00054C8C
			// Note: this type is marked as 'beforefieldinit'.
			static EqualBooleanLiftedToNull()
			{
				Il2CppClassPointerStore<EqualInstruction.EqualBooleanLiftedToNull>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "EqualBooleanLiftedToNull");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EqualInstruction.EqualBooleanLiftedToNull>.NativeClassPtr);
				EqualInstruction.EqualBooleanLiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualBooleanLiftedToNull>.NativeClassPtr, 100665207);
				EqualInstruction.EqualBooleanLiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualBooleanLiftedToNull>.NativeClassPtr, 100665208);
			}

			// Token: 0x06000EB3 RID: 3763 RVA: 0x00055D6F File Offset: 0x00053F6F
			public EqualBooleanLiftedToNull(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000A76 RID: 2678
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000A77 RID: 2679
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000191 RID: 401
		public sealed class EqualSByteLiftedToNull : EqualInstruction
		{
			// Token: 0x06000EB4 RID: 3764 RVA: 0x00056AE0 File Offset: 0x00054CE0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861911, XrefRangeEnd = 861919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualSByteLiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000EB5 RID: 3765 RVA: 0x00056B48 File Offset: 0x00054D48
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EqualSByteLiftedToNull()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EqualInstruction.EqualSByteLiftedToNull>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualSByteLiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000EB6 RID: 3766 RVA: 0x00056B94 File Offset: 0x00054D94
			// Note: this type is marked as 'beforefieldinit'.
			static EqualSByteLiftedToNull()
			{
				Il2CppClassPointerStore<EqualInstruction.EqualSByteLiftedToNull>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "EqualSByteLiftedToNull");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EqualInstruction.EqualSByteLiftedToNull>.NativeClassPtr);
				EqualInstruction.EqualSByteLiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualSByteLiftedToNull>.NativeClassPtr, 100665209);
				EqualInstruction.EqualSByteLiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualSByteLiftedToNull>.NativeClassPtr, 100665210);
			}

			// Token: 0x06000EB7 RID: 3767 RVA: 0x00055D6F File Offset: 0x00053F6F
			public EqualSByteLiftedToNull(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000A78 RID: 2680
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000A79 RID: 2681
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000192 RID: 402
		public sealed class EqualInt16LiftedToNull : EqualInstruction
		{
			// Token: 0x06000EB8 RID: 3768 RVA: 0x00056BE8 File Offset: 0x00054DE8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861919, XrefRangeEnd = 861927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualInt16LiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000EB9 RID: 3769 RVA: 0x00056C50 File Offset: 0x00054E50
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EqualInt16LiftedToNull()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EqualInstruction.EqualInt16LiftedToNull>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualInt16LiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000EBA RID: 3770 RVA: 0x00056C9C File Offset: 0x00054E9C
			// Note: this type is marked as 'beforefieldinit'.
			static EqualInt16LiftedToNull()
			{
				Il2CppClassPointerStore<EqualInstruction.EqualInt16LiftedToNull>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "EqualInt16LiftedToNull");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EqualInstruction.EqualInt16LiftedToNull>.NativeClassPtr);
				EqualInstruction.EqualInt16LiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualInt16LiftedToNull>.NativeClassPtr, 100665211);
				EqualInstruction.EqualInt16LiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualInt16LiftedToNull>.NativeClassPtr, 100665212);
			}

			// Token: 0x06000EBB RID: 3771 RVA: 0x00055D6F File Offset: 0x00053F6F
			public EqualInt16LiftedToNull(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000A7A RID: 2682
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000A7B RID: 2683
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000193 RID: 403
		public sealed class EqualCharLiftedToNull : EqualInstruction
		{
			// Token: 0x06000EBC RID: 3772 RVA: 0x00056CF0 File Offset: 0x00054EF0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861927, XrefRangeEnd = 861935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualCharLiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000EBD RID: 3773 RVA: 0x00056D58 File Offset: 0x00054F58
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EqualCharLiftedToNull()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EqualInstruction.EqualCharLiftedToNull>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualCharLiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000EBE RID: 3774 RVA: 0x00056DA4 File Offset: 0x00054FA4
			// Note: this type is marked as 'beforefieldinit'.
			static EqualCharLiftedToNull()
			{
				Il2CppClassPointerStore<EqualInstruction.EqualCharLiftedToNull>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "EqualCharLiftedToNull");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EqualInstruction.EqualCharLiftedToNull>.NativeClassPtr);
				EqualInstruction.EqualCharLiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualCharLiftedToNull>.NativeClassPtr, 100665213);
				EqualInstruction.EqualCharLiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualCharLiftedToNull>.NativeClassPtr, 100665214);
			}

			// Token: 0x06000EBF RID: 3775 RVA: 0x00055D6F File Offset: 0x00053F6F
			public EqualCharLiftedToNull(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000A7C RID: 2684
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000A7D RID: 2685
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000194 RID: 404
		public sealed class EqualInt32LiftedToNull : EqualInstruction
		{
			// Token: 0x06000EC0 RID: 3776 RVA: 0x00056DF8 File Offset: 0x00054FF8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861935, XrefRangeEnd = 861943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualInt32LiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000EC1 RID: 3777 RVA: 0x00056E60 File Offset: 0x00055060
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EqualInt32LiftedToNull()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EqualInstruction.EqualInt32LiftedToNull>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualInt32LiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000EC2 RID: 3778 RVA: 0x00056EAC File Offset: 0x000550AC
			// Note: this type is marked as 'beforefieldinit'.
			static EqualInt32LiftedToNull()
			{
				Il2CppClassPointerStore<EqualInstruction.EqualInt32LiftedToNull>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "EqualInt32LiftedToNull");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EqualInstruction.EqualInt32LiftedToNull>.NativeClassPtr);
				EqualInstruction.EqualInt32LiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualInt32LiftedToNull>.NativeClassPtr, 100665215);
				EqualInstruction.EqualInt32LiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualInt32LiftedToNull>.NativeClassPtr, 100665216);
			}

			// Token: 0x06000EC3 RID: 3779 RVA: 0x00055D6F File Offset: 0x00053F6F
			public EqualInt32LiftedToNull(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000A7E RID: 2686
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000A7F RID: 2687
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000195 RID: 405
		public sealed class EqualInt64LiftedToNull : EqualInstruction
		{
			// Token: 0x06000EC4 RID: 3780 RVA: 0x00056F00 File Offset: 0x00055100
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861943, XrefRangeEnd = 861951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualInt64LiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000EC5 RID: 3781 RVA: 0x00056F68 File Offset: 0x00055168
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EqualInt64LiftedToNull()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EqualInstruction.EqualInt64LiftedToNull>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualInt64LiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000EC6 RID: 3782 RVA: 0x00056FB4 File Offset: 0x000551B4
			// Note: this type is marked as 'beforefieldinit'.
			static EqualInt64LiftedToNull()
			{
				Il2CppClassPointerStore<EqualInstruction.EqualInt64LiftedToNull>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "EqualInt64LiftedToNull");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EqualInstruction.EqualInt64LiftedToNull>.NativeClassPtr);
				EqualInstruction.EqualInt64LiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualInt64LiftedToNull>.NativeClassPtr, 100665217);
				EqualInstruction.EqualInt64LiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualInt64LiftedToNull>.NativeClassPtr, 100665218);
			}

			// Token: 0x06000EC7 RID: 3783 RVA: 0x00055D6F File Offset: 0x00053F6F
			public EqualInt64LiftedToNull(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000A80 RID: 2688
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000A81 RID: 2689
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000196 RID: 406
		public sealed class EqualByteLiftedToNull : EqualInstruction
		{
			// Token: 0x06000EC8 RID: 3784 RVA: 0x00057008 File Offset: 0x00055208
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861951, XrefRangeEnd = 861959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualByteLiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000EC9 RID: 3785 RVA: 0x00057070 File Offset: 0x00055270
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EqualByteLiftedToNull()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EqualInstruction.EqualByteLiftedToNull>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualByteLiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000ECA RID: 3786 RVA: 0x000570BC File Offset: 0x000552BC
			// Note: this type is marked as 'beforefieldinit'.
			static EqualByteLiftedToNull()
			{
				Il2CppClassPointerStore<EqualInstruction.EqualByteLiftedToNull>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "EqualByteLiftedToNull");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EqualInstruction.EqualByteLiftedToNull>.NativeClassPtr);
				EqualInstruction.EqualByteLiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualByteLiftedToNull>.NativeClassPtr, 100665219);
				EqualInstruction.EqualByteLiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualByteLiftedToNull>.NativeClassPtr, 100665220);
			}

			// Token: 0x06000ECB RID: 3787 RVA: 0x00055D6F File Offset: 0x00053F6F
			public EqualByteLiftedToNull(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000A82 RID: 2690
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000A83 RID: 2691
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000197 RID: 407
		public sealed class EqualUInt16LiftedToNull : EqualInstruction
		{
			// Token: 0x06000ECC RID: 3788 RVA: 0x00057110 File Offset: 0x00055310
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861959, XrefRangeEnd = 861967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualUInt16LiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000ECD RID: 3789 RVA: 0x00057178 File Offset: 0x00055378
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EqualUInt16LiftedToNull()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EqualInstruction.EqualUInt16LiftedToNull>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualUInt16LiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000ECE RID: 3790 RVA: 0x000571C4 File Offset: 0x000553C4
			// Note: this type is marked as 'beforefieldinit'.
			static EqualUInt16LiftedToNull()
			{
				Il2CppClassPointerStore<EqualInstruction.EqualUInt16LiftedToNull>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "EqualUInt16LiftedToNull");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EqualInstruction.EqualUInt16LiftedToNull>.NativeClassPtr);
				EqualInstruction.EqualUInt16LiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualUInt16LiftedToNull>.NativeClassPtr, 100665221);
				EqualInstruction.EqualUInt16LiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualUInt16LiftedToNull>.NativeClassPtr, 100665222);
			}

			// Token: 0x06000ECF RID: 3791 RVA: 0x00055D6F File Offset: 0x00053F6F
			public EqualUInt16LiftedToNull(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000A84 RID: 2692
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000A85 RID: 2693
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000198 RID: 408
		public sealed class EqualUInt32LiftedToNull : EqualInstruction
		{
			// Token: 0x06000ED0 RID: 3792 RVA: 0x00057218 File Offset: 0x00055418
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861967, XrefRangeEnd = 861975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualUInt32LiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000ED1 RID: 3793 RVA: 0x00057280 File Offset: 0x00055480
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EqualUInt32LiftedToNull()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EqualInstruction.EqualUInt32LiftedToNull>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualUInt32LiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000ED2 RID: 3794 RVA: 0x000572CC File Offset: 0x000554CC
			// Note: this type is marked as 'beforefieldinit'.
			static EqualUInt32LiftedToNull()
			{
				Il2CppClassPointerStore<EqualInstruction.EqualUInt32LiftedToNull>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "EqualUInt32LiftedToNull");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EqualInstruction.EqualUInt32LiftedToNull>.NativeClassPtr);
				EqualInstruction.EqualUInt32LiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualUInt32LiftedToNull>.NativeClassPtr, 100665223);
				EqualInstruction.EqualUInt32LiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualUInt32LiftedToNull>.NativeClassPtr, 100665224);
			}

			// Token: 0x06000ED3 RID: 3795 RVA: 0x00055D6F File Offset: 0x00053F6F
			public EqualUInt32LiftedToNull(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000A86 RID: 2694
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000A87 RID: 2695
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000199 RID: 409
		public sealed class EqualUInt64LiftedToNull : EqualInstruction
		{
			// Token: 0x06000ED4 RID: 3796 RVA: 0x00057320 File Offset: 0x00055520
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861975, XrefRangeEnd = 861983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualUInt64LiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000ED5 RID: 3797 RVA: 0x00057388 File Offset: 0x00055588
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EqualUInt64LiftedToNull()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EqualInstruction.EqualUInt64LiftedToNull>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualUInt64LiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000ED6 RID: 3798 RVA: 0x000573D4 File Offset: 0x000555D4
			// Note: this type is marked as 'beforefieldinit'.
			static EqualUInt64LiftedToNull()
			{
				Il2CppClassPointerStore<EqualInstruction.EqualUInt64LiftedToNull>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "EqualUInt64LiftedToNull");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EqualInstruction.EqualUInt64LiftedToNull>.NativeClassPtr);
				EqualInstruction.EqualUInt64LiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualUInt64LiftedToNull>.NativeClassPtr, 100665225);
				EqualInstruction.EqualUInt64LiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualUInt64LiftedToNull>.NativeClassPtr, 100665226);
			}

			// Token: 0x06000ED7 RID: 3799 RVA: 0x00055D6F File Offset: 0x00053F6F
			public EqualUInt64LiftedToNull(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000A88 RID: 2696
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000A89 RID: 2697
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200019A RID: 410
		public sealed class EqualSingleLiftedToNull : EqualInstruction
		{
			// Token: 0x06000ED8 RID: 3800 RVA: 0x00057428 File Offset: 0x00055628
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861983, XrefRangeEnd = 861993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualSingleLiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000ED9 RID: 3801 RVA: 0x00057490 File Offset: 0x00055690
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EqualSingleLiftedToNull()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EqualInstruction.EqualSingleLiftedToNull>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualSingleLiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000EDA RID: 3802 RVA: 0x000574DC File Offset: 0x000556DC
			// Note: this type is marked as 'beforefieldinit'.
			static EqualSingleLiftedToNull()
			{
				Il2CppClassPointerStore<EqualInstruction.EqualSingleLiftedToNull>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "EqualSingleLiftedToNull");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EqualInstruction.EqualSingleLiftedToNull>.NativeClassPtr);
				EqualInstruction.EqualSingleLiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualSingleLiftedToNull>.NativeClassPtr, 100665227);
				EqualInstruction.EqualSingleLiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualSingleLiftedToNull>.NativeClassPtr, 100665228);
			}

			// Token: 0x06000EDB RID: 3803 RVA: 0x00055D6F File Offset: 0x00053F6F
			public EqualSingleLiftedToNull(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000A8A RID: 2698
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000A8B RID: 2699
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200019B RID: 411
		public sealed class EqualDoubleLiftedToNull : EqualInstruction
		{
			// Token: 0x06000EDC RID: 3804 RVA: 0x00057530 File Offset: 0x00055730
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861993, XrefRangeEnd = 862003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualDoubleLiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000EDD RID: 3805 RVA: 0x00057598 File Offset: 0x00055798
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EqualDoubleLiftedToNull()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EqualInstruction.EqualDoubleLiftedToNull>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EqualInstruction.EqualDoubleLiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000EDE RID: 3806 RVA: 0x000575E4 File Offset: 0x000557E4
			// Note: this type is marked as 'beforefieldinit'.
			static EqualDoubleLiftedToNull()
			{
				Il2CppClassPointerStore<EqualInstruction.EqualDoubleLiftedToNull>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EqualInstruction>.NativeClassPtr, "EqualDoubleLiftedToNull");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EqualInstruction.EqualDoubleLiftedToNull>.NativeClassPtr);
				EqualInstruction.EqualDoubleLiftedToNull.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualDoubleLiftedToNull>.NativeClassPtr, 100665229);
				EqualInstruction.EqualDoubleLiftedToNull.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EqualInstruction.EqualDoubleLiftedToNull>.NativeClassPtr, 100665230);
			}

			// Token: 0x06000EDF RID: 3807 RVA: 0x00055D6F File Offset: 0x00053F6F
			public EqualDoubleLiftedToNull(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000A8C RID: 2700
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000A8D RID: 2701
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
