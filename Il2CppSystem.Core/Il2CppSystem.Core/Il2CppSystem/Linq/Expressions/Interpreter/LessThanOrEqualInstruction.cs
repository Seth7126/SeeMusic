using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x020001F0 RID: 496
	public class LessThanOrEqualInstruction : Instruction
	{
		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06001239 RID: 4665 RVA: 0x00066200 File Offset: 0x00064400
		public unsafe override int ConsumedStack
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 503578, RefRangeEnd = 503582, XrefRangeStart = 503578, XrefRangeEnd = 503582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LessThanOrEqualInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x0600123A RID: 4666 RVA: 0x0006625C File Offset: 0x0006445C
		public unsafe override int ProducedStack
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LessThanOrEqualInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x0600123B RID: 4667 RVA: 0x000662B8 File Offset: 0x000644B8
		public unsafe override string InstructionName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865039, XrefRangeEnd = 865041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LessThanOrEqualInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600123C RID: 4668 RVA: 0x00066310 File Offset: 0x00064510
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LessThanOrEqualInstruction(Object nullValue)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(nullValue);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LessThanOrEqualInstruction.NativeMethodInfoPtr__ctor_Private_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600123D RID: 4669 RVA: 0x00066374 File Offset: 0x00064574
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 865073, RefRangeEnd = 865075, XrefRangeStart = 865041, XrefRangeEnd = 865073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Instruction Create(Type type, bool liftedToNull = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref liftedToNull;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LessThanOrEqualInstruction.NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr3) : null;
		}

		// Token: 0x0600123E RID: 4670 RVA: 0x000663E8 File Offset: 0x000645E8
		// Note: this type is marked as 'beforefieldinit'.
		static LessThanOrEqualInstruction()
		{
			Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "LessThanOrEqualInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr);
			LessThanOrEqualInstruction.NativeFieldInfoPtr__nullValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, "_nullValue");
			LessThanOrEqualInstruction.NativeFieldInfoPtr_s_SByte = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, "s_SByte");
			LessThanOrEqualInstruction.NativeFieldInfoPtr_s_Int16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, "s_Int16");
			LessThanOrEqualInstruction.NativeFieldInfoPtr_s_Char = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, "s_Char");
			LessThanOrEqualInstruction.NativeFieldInfoPtr_s_Int32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, "s_Int32");
			LessThanOrEqualInstruction.NativeFieldInfoPtr_s_Int64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, "s_Int64");
			LessThanOrEqualInstruction.NativeFieldInfoPtr_s_Byte = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, "s_Byte");
			LessThanOrEqualInstruction.NativeFieldInfoPtr_s_UInt16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, "s_UInt16");
			LessThanOrEqualInstruction.NativeFieldInfoPtr_s_UInt32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, "s_UInt32");
			LessThanOrEqualInstruction.NativeFieldInfoPtr_s_UInt64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, "s_UInt64");
			LessThanOrEqualInstruction.NativeFieldInfoPtr_s_Single = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, "s_Single");
			LessThanOrEqualInstruction.NativeFieldInfoPtr_s_Double = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, "s_Double");
			LessThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullSByte = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, "s_liftedToNullSByte");
			LessThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullInt16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, "s_liftedToNullInt16");
			LessThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullChar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, "s_liftedToNullChar");
			LessThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullInt32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, "s_liftedToNullInt32");
			LessThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullInt64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, "s_liftedToNullInt64");
			LessThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullByte = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, "s_liftedToNullByte");
			LessThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullUInt16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, "s_liftedToNullUInt16");
			LessThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullUInt32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, "s_liftedToNullUInt32");
			LessThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullUInt64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, "s_liftedToNullUInt64");
			LessThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullSingle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, "s_liftedToNullSingle");
			LessThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullDouble = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, "s_liftedToNullDouble");
			LessThanOrEqualInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, 100665593);
			LessThanOrEqualInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, 100665594);
			LessThanOrEqualInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, 100665595);
			LessThanOrEqualInstruction.NativeMethodInfoPtr__ctor_Private_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, 100665596);
			LessThanOrEqualInstruction.NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, 100665597);
		}

		// Token: 0x0600123F RID: 4671 RVA: 0x0004AD90 File Offset: 0x00048F90
		public LessThanOrEqualInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x06001240 RID: 4672 RVA: 0x00066648 File Offset: 0x00064848
		// (set) Token: 0x06001241 RID: 4673 RVA: 0x0006667C File Offset: 0x0006487C
		public unsafe Object _nullValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LessThanOrEqualInstruction.NativeFieldInfoPtr__nullValue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LessThanOrEqualInstruction.NativeFieldInfoPtr__nullValue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x06001242 RID: 4674 RVA: 0x000666A4 File Offset: 0x000648A4
		// (set) Token: 0x06001243 RID: 4675 RVA: 0x000666CF File Offset: 0x000648CF
		public unsafe static Instruction s_SByte
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_SByte, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_SByte, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x06001244 RID: 4676 RVA: 0x000666E4 File Offset: 0x000648E4
		// (set) Token: 0x06001245 RID: 4677 RVA: 0x0006670F File Offset: 0x0006490F
		public unsafe static Instruction s_Int16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_Int16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_Int16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06001246 RID: 4678 RVA: 0x00066724 File Offset: 0x00064924
		// (set) Token: 0x06001247 RID: 4679 RVA: 0x0006674F File Offset: 0x0006494F
		public unsafe static Instruction s_Char
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_Char, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_Char, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06001248 RID: 4680 RVA: 0x00066764 File Offset: 0x00064964
		// (set) Token: 0x06001249 RID: 4681 RVA: 0x0006678F File Offset: 0x0006498F
		public unsafe static Instruction s_Int32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_Int32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_Int32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x0600124A RID: 4682 RVA: 0x000667A4 File Offset: 0x000649A4
		// (set) Token: 0x0600124B RID: 4683 RVA: 0x000667CF File Offset: 0x000649CF
		public unsafe static Instruction s_Int64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_Int64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_Int64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x0600124C RID: 4684 RVA: 0x000667E4 File Offset: 0x000649E4
		// (set) Token: 0x0600124D RID: 4685 RVA: 0x0006680F File Offset: 0x00064A0F
		public unsafe static Instruction s_Byte
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_Byte, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_Byte, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x0600124E RID: 4686 RVA: 0x00066824 File Offset: 0x00064A24
		// (set) Token: 0x0600124F RID: 4687 RVA: 0x0006684F File Offset: 0x00064A4F
		public unsafe static Instruction s_UInt16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_UInt16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_UInt16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06001250 RID: 4688 RVA: 0x00066864 File Offset: 0x00064A64
		// (set) Token: 0x06001251 RID: 4689 RVA: 0x0006688F File Offset: 0x00064A8F
		public unsafe static Instruction s_UInt32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_UInt32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_UInt32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06001252 RID: 4690 RVA: 0x000668A4 File Offset: 0x00064AA4
		// (set) Token: 0x06001253 RID: 4691 RVA: 0x000668CF File Offset: 0x00064ACF
		public unsafe static Instruction s_UInt64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_UInt64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_UInt64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06001254 RID: 4692 RVA: 0x000668E4 File Offset: 0x00064AE4
		// (set) Token: 0x06001255 RID: 4693 RVA: 0x0006690F File Offset: 0x00064B0F
		public unsafe static Instruction s_Single
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_Single, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_Single, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x06001256 RID: 4694 RVA: 0x00066924 File Offset: 0x00064B24
		// (set) Token: 0x06001257 RID: 4695 RVA: 0x0006694F File Offset: 0x00064B4F
		public unsafe static Instruction s_Double
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_Double, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_Double, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06001258 RID: 4696 RVA: 0x00066964 File Offset: 0x00064B64
		// (set) Token: 0x06001259 RID: 4697 RVA: 0x0006698F File Offset: 0x00064B8F
		public unsafe static Instruction s_liftedToNullSByte
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullSByte, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullSByte, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x0600125A RID: 4698 RVA: 0x000669A4 File Offset: 0x00064BA4
		// (set) Token: 0x0600125B RID: 4699 RVA: 0x000669CF File Offset: 0x00064BCF
		public unsafe static Instruction s_liftedToNullInt16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullInt16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullInt16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x0600125C RID: 4700 RVA: 0x000669E4 File Offset: 0x00064BE4
		// (set) Token: 0x0600125D RID: 4701 RVA: 0x00066A0F File Offset: 0x00064C0F
		public unsafe static Instruction s_liftedToNullChar
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullChar, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullChar, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x0600125E RID: 4702 RVA: 0x00066A24 File Offset: 0x00064C24
		// (set) Token: 0x0600125F RID: 4703 RVA: 0x00066A4F File Offset: 0x00064C4F
		public unsafe static Instruction s_liftedToNullInt32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullInt32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullInt32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06001260 RID: 4704 RVA: 0x00066A64 File Offset: 0x00064C64
		// (set) Token: 0x06001261 RID: 4705 RVA: 0x00066A8F File Offset: 0x00064C8F
		public unsafe static Instruction s_liftedToNullInt64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullInt64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullInt64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x06001262 RID: 4706 RVA: 0x00066AA4 File Offset: 0x00064CA4
		// (set) Token: 0x06001263 RID: 4707 RVA: 0x00066ACF File Offset: 0x00064CCF
		public unsafe static Instruction s_liftedToNullByte
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullByte, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullByte, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06001264 RID: 4708 RVA: 0x00066AE4 File Offset: 0x00064CE4
		// (set) Token: 0x06001265 RID: 4709 RVA: 0x00066B0F File Offset: 0x00064D0F
		public unsafe static Instruction s_liftedToNullUInt16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullUInt16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullUInt16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x06001266 RID: 4710 RVA: 0x00066B24 File Offset: 0x00064D24
		// (set) Token: 0x06001267 RID: 4711 RVA: 0x00066B4F File Offset: 0x00064D4F
		public unsafe static Instruction s_liftedToNullUInt32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullUInt32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullUInt32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x06001268 RID: 4712 RVA: 0x00066B64 File Offset: 0x00064D64
		// (set) Token: 0x06001269 RID: 4713 RVA: 0x00066B8F File Offset: 0x00064D8F
		public unsafe static Instruction s_liftedToNullUInt64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullUInt64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullUInt64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x0600126A RID: 4714 RVA: 0x00066BA4 File Offset: 0x00064DA4
		// (set) Token: 0x0600126B RID: 4715 RVA: 0x00066BCF File Offset: 0x00064DCF
		public unsafe static Instruction s_liftedToNullSingle
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullSingle, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullSingle, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x0600126C RID: 4716 RVA: 0x00066BE4 File Offset: 0x00064DE4
		// (set) Token: 0x0600126D RID: 4717 RVA: 0x00066C0F File Offset: 0x00064E0F
		public unsafe static Instruction s_liftedToNullDouble
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullDouble, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LessThanOrEqualInstruction.NativeFieldInfoPtr_s_liftedToNullDouble, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000CA7 RID: 3239
		private static readonly IntPtr NativeFieldInfoPtr__nullValue;

		// Token: 0x04000CA8 RID: 3240
		private static readonly IntPtr NativeFieldInfoPtr_s_SByte;

		// Token: 0x04000CA9 RID: 3241
		private static readonly IntPtr NativeFieldInfoPtr_s_Int16;

		// Token: 0x04000CAA RID: 3242
		private static readonly IntPtr NativeFieldInfoPtr_s_Char;

		// Token: 0x04000CAB RID: 3243
		private static readonly IntPtr NativeFieldInfoPtr_s_Int32;

		// Token: 0x04000CAC RID: 3244
		private static readonly IntPtr NativeFieldInfoPtr_s_Int64;

		// Token: 0x04000CAD RID: 3245
		private static readonly IntPtr NativeFieldInfoPtr_s_Byte;

		// Token: 0x04000CAE RID: 3246
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt16;

		// Token: 0x04000CAF RID: 3247
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt32;

		// Token: 0x04000CB0 RID: 3248
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt64;

		// Token: 0x04000CB1 RID: 3249
		private static readonly IntPtr NativeFieldInfoPtr_s_Single;

		// Token: 0x04000CB2 RID: 3250
		private static readonly IntPtr NativeFieldInfoPtr_s_Double;

		// Token: 0x04000CB3 RID: 3251
		private static readonly IntPtr NativeFieldInfoPtr_s_liftedToNullSByte;

		// Token: 0x04000CB4 RID: 3252
		private static readonly IntPtr NativeFieldInfoPtr_s_liftedToNullInt16;

		// Token: 0x04000CB5 RID: 3253
		private static readonly IntPtr NativeFieldInfoPtr_s_liftedToNullChar;

		// Token: 0x04000CB6 RID: 3254
		private static readonly IntPtr NativeFieldInfoPtr_s_liftedToNullInt32;

		// Token: 0x04000CB7 RID: 3255
		private static readonly IntPtr NativeFieldInfoPtr_s_liftedToNullInt64;

		// Token: 0x04000CB8 RID: 3256
		private static readonly IntPtr NativeFieldInfoPtr_s_liftedToNullByte;

		// Token: 0x04000CB9 RID: 3257
		private static readonly IntPtr NativeFieldInfoPtr_s_liftedToNullUInt16;

		// Token: 0x04000CBA RID: 3258
		private static readonly IntPtr NativeFieldInfoPtr_s_liftedToNullUInt32;

		// Token: 0x04000CBB RID: 3259
		private static readonly IntPtr NativeFieldInfoPtr_s_liftedToNullUInt64;

		// Token: 0x04000CBC RID: 3260
		private static readonly IntPtr NativeFieldInfoPtr_s_liftedToNullSingle;

		// Token: 0x04000CBD RID: 3261
		private static readonly IntPtr NativeFieldInfoPtr_s_liftedToNullDouble;

		// Token: 0x04000CBE RID: 3262
		private static readonly IntPtr NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04000CBF RID: 3263
		private static readonly IntPtr NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04000CC0 RID: 3264
		private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;

		// Token: 0x04000CC1 RID: 3265
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Object_0;

		// Token: 0x04000CC2 RID: 3266
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_Boolean_0;

		// Token: 0x020001F1 RID: 497
		public sealed class LessThanOrEqualSByte : LessThanOrEqualInstruction
		{
			// Token: 0x0600126E RID: 4718 RVA: 0x00066C24 File Offset: 0x00064E24
			[CallerCount(194)]
			[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LessThanOrEqualSByte(Object nullValue)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualSByte>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(nullValue);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LessThanOrEqualInstruction.LessThanOrEqualSByte.NativeMethodInfoPtr__ctor_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600126F RID: 4719 RVA: 0x00066C88 File Offset: 0x00064E88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 864940, XrefRangeEnd = 864949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LessThanOrEqualInstruction.LessThanOrEqualSByte.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001270 RID: 4720 RVA: 0x00066CF0 File Offset: 0x00064EF0
			// Note: this type is marked as 'beforefieldinit'.
			static LessThanOrEqualSByte()
			{
				Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualSByte>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, "LessThanOrEqualSByte");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualSByte>.NativeClassPtr);
				LessThanOrEqualInstruction.LessThanOrEqualSByte.NativeMethodInfoPtr__ctor_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualSByte>.NativeClassPtr, 100665598);
				LessThanOrEqualInstruction.LessThanOrEqualSByte.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualSByte>.NativeClassPtr, 100665599);
			}

			// Token: 0x06001271 RID: 4721 RVA: 0x00066D43 File Offset: 0x00064F43
			public LessThanOrEqualSByte(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000CC3 RID: 3267
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_0;

			// Token: 0x04000CC4 RID: 3268
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;
		}

		// Token: 0x020001F2 RID: 498
		public sealed class LessThanOrEqualInt16 : LessThanOrEqualInstruction
		{
			// Token: 0x06001272 RID: 4722 RVA: 0x00066D4C File Offset: 0x00064F4C
			[CallerCount(194)]
			[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LessThanOrEqualInt16(Object nullValue)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualInt16>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(nullValue);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LessThanOrEqualInstruction.LessThanOrEqualInt16.NativeMethodInfoPtr__ctor_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001273 RID: 4723 RVA: 0x00066DB0 File Offset: 0x00064FB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 864949, XrefRangeEnd = 864958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LessThanOrEqualInstruction.LessThanOrEqualInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001274 RID: 4724 RVA: 0x00066E18 File Offset: 0x00065018
			// Note: this type is marked as 'beforefieldinit'.
			static LessThanOrEqualInt16()
			{
				Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualInt16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, "LessThanOrEqualInt16");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualInt16>.NativeClassPtr);
				LessThanOrEqualInstruction.LessThanOrEqualInt16.NativeMethodInfoPtr__ctor_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualInt16>.NativeClassPtr, 100665600);
				LessThanOrEqualInstruction.LessThanOrEqualInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualInt16>.NativeClassPtr, 100665601);
			}

			// Token: 0x06001275 RID: 4725 RVA: 0x00066D43 File Offset: 0x00064F43
			public LessThanOrEqualInt16(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000CC5 RID: 3269
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_0;

			// Token: 0x04000CC6 RID: 3270
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;
		}

		// Token: 0x020001F3 RID: 499
		public sealed class LessThanOrEqualChar : LessThanOrEqualInstruction
		{
			// Token: 0x06001276 RID: 4726 RVA: 0x00066E6C File Offset: 0x0006506C
			[CallerCount(194)]
			[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LessThanOrEqualChar(Object nullValue)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualChar>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(nullValue);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LessThanOrEqualInstruction.LessThanOrEqualChar.NativeMethodInfoPtr__ctor_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001277 RID: 4727 RVA: 0x00066ED0 File Offset: 0x000650D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 864958, XrefRangeEnd = 864967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LessThanOrEqualInstruction.LessThanOrEqualChar.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001278 RID: 4728 RVA: 0x00066F38 File Offset: 0x00065138
			// Note: this type is marked as 'beforefieldinit'.
			static LessThanOrEqualChar()
			{
				Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualChar>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, "LessThanOrEqualChar");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualChar>.NativeClassPtr);
				LessThanOrEqualInstruction.LessThanOrEqualChar.NativeMethodInfoPtr__ctor_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualChar>.NativeClassPtr, 100665602);
				LessThanOrEqualInstruction.LessThanOrEqualChar.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualChar>.NativeClassPtr, 100665603);
			}

			// Token: 0x06001279 RID: 4729 RVA: 0x00066D43 File Offset: 0x00064F43
			public LessThanOrEqualChar(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000CC7 RID: 3271
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_0;

			// Token: 0x04000CC8 RID: 3272
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;
		}

		// Token: 0x020001F4 RID: 500
		public sealed class LessThanOrEqualInt32 : LessThanOrEqualInstruction
		{
			// Token: 0x0600127A RID: 4730 RVA: 0x00066F8C File Offset: 0x0006518C
			[CallerCount(194)]
			[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LessThanOrEqualInt32(Object nullValue)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualInt32>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(nullValue);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LessThanOrEqualInstruction.LessThanOrEqualInt32.NativeMethodInfoPtr__ctor_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600127B RID: 4731 RVA: 0x00066FF0 File Offset: 0x000651F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 864967, XrefRangeEnd = 864976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LessThanOrEqualInstruction.LessThanOrEqualInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600127C RID: 4732 RVA: 0x00067058 File Offset: 0x00065258
			// Note: this type is marked as 'beforefieldinit'.
			static LessThanOrEqualInt32()
			{
				Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualInt32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, "LessThanOrEqualInt32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualInt32>.NativeClassPtr);
				LessThanOrEqualInstruction.LessThanOrEqualInt32.NativeMethodInfoPtr__ctor_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualInt32>.NativeClassPtr, 100665604);
				LessThanOrEqualInstruction.LessThanOrEqualInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualInt32>.NativeClassPtr, 100665605);
			}

			// Token: 0x0600127D RID: 4733 RVA: 0x00066D43 File Offset: 0x00064F43
			public LessThanOrEqualInt32(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000CC9 RID: 3273
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_0;

			// Token: 0x04000CCA RID: 3274
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;
		}

		// Token: 0x020001F5 RID: 501
		public sealed class LessThanOrEqualInt64 : LessThanOrEqualInstruction
		{
			// Token: 0x0600127E RID: 4734 RVA: 0x000670AC File Offset: 0x000652AC
			[CallerCount(194)]
			[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LessThanOrEqualInt64(Object nullValue)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualInt64>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(nullValue);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LessThanOrEqualInstruction.LessThanOrEqualInt64.NativeMethodInfoPtr__ctor_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600127F RID: 4735 RVA: 0x00067110 File Offset: 0x00065310
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 864976, XrefRangeEnd = 864985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LessThanOrEqualInstruction.LessThanOrEqualInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001280 RID: 4736 RVA: 0x00067178 File Offset: 0x00065378
			// Note: this type is marked as 'beforefieldinit'.
			static LessThanOrEqualInt64()
			{
				Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualInt64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, "LessThanOrEqualInt64");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualInt64>.NativeClassPtr);
				LessThanOrEqualInstruction.LessThanOrEqualInt64.NativeMethodInfoPtr__ctor_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualInt64>.NativeClassPtr, 100665606);
				LessThanOrEqualInstruction.LessThanOrEqualInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualInt64>.NativeClassPtr, 100665607);
			}

			// Token: 0x06001281 RID: 4737 RVA: 0x00066D43 File Offset: 0x00064F43
			public LessThanOrEqualInt64(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000CCB RID: 3275
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_0;

			// Token: 0x04000CCC RID: 3276
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;
		}

		// Token: 0x020001F6 RID: 502
		public sealed class LessThanOrEqualByte : LessThanOrEqualInstruction
		{
			// Token: 0x06001282 RID: 4738 RVA: 0x000671CC File Offset: 0x000653CC
			[CallerCount(194)]
			[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LessThanOrEqualByte(Object nullValue)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualByte>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(nullValue);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LessThanOrEqualInstruction.LessThanOrEqualByte.NativeMethodInfoPtr__ctor_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001283 RID: 4739 RVA: 0x00067230 File Offset: 0x00065430
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 864985, XrefRangeEnd = 864994, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LessThanOrEqualInstruction.LessThanOrEqualByte.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001284 RID: 4740 RVA: 0x00067298 File Offset: 0x00065498
			// Note: this type is marked as 'beforefieldinit'.
			static LessThanOrEqualByte()
			{
				Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualByte>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, "LessThanOrEqualByte");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualByte>.NativeClassPtr);
				LessThanOrEqualInstruction.LessThanOrEqualByte.NativeMethodInfoPtr__ctor_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualByte>.NativeClassPtr, 100665608);
				LessThanOrEqualInstruction.LessThanOrEqualByte.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualByte>.NativeClassPtr, 100665609);
			}

			// Token: 0x06001285 RID: 4741 RVA: 0x00066D43 File Offset: 0x00064F43
			public LessThanOrEqualByte(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000CCD RID: 3277
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_0;

			// Token: 0x04000CCE RID: 3278
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;
		}

		// Token: 0x020001F7 RID: 503
		public sealed class LessThanOrEqualUInt16 : LessThanOrEqualInstruction
		{
			// Token: 0x06001286 RID: 4742 RVA: 0x000672EC File Offset: 0x000654EC
			[CallerCount(194)]
			[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LessThanOrEqualUInt16(Object nullValue)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualUInt16>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(nullValue);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LessThanOrEqualInstruction.LessThanOrEqualUInt16.NativeMethodInfoPtr__ctor_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001287 RID: 4743 RVA: 0x00067350 File Offset: 0x00065550
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 864994, XrefRangeEnd = 865003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LessThanOrEqualInstruction.LessThanOrEqualUInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001288 RID: 4744 RVA: 0x000673B8 File Offset: 0x000655B8
			// Note: this type is marked as 'beforefieldinit'.
			static LessThanOrEqualUInt16()
			{
				Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualUInt16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, "LessThanOrEqualUInt16");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualUInt16>.NativeClassPtr);
				LessThanOrEqualInstruction.LessThanOrEqualUInt16.NativeMethodInfoPtr__ctor_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualUInt16>.NativeClassPtr, 100665610);
				LessThanOrEqualInstruction.LessThanOrEqualUInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualUInt16>.NativeClassPtr, 100665611);
			}

			// Token: 0x06001289 RID: 4745 RVA: 0x00066D43 File Offset: 0x00064F43
			public LessThanOrEqualUInt16(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000CCF RID: 3279
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_0;

			// Token: 0x04000CD0 RID: 3280
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;
		}

		// Token: 0x020001F8 RID: 504
		public sealed class LessThanOrEqualUInt32 : LessThanOrEqualInstruction
		{
			// Token: 0x0600128A RID: 4746 RVA: 0x0006740C File Offset: 0x0006560C
			[CallerCount(194)]
			[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LessThanOrEqualUInt32(Object nullValue)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualUInt32>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(nullValue);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LessThanOrEqualInstruction.LessThanOrEqualUInt32.NativeMethodInfoPtr__ctor_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600128B RID: 4747 RVA: 0x00067470 File Offset: 0x00065670
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865003, XrefRangeEnd = 865012, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LessThanOrEqualInstruction.LessThanOrEqualUInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600128C RID: 4748 RVA: 0x000674D8 File Offset: 0x000656D8
			// Note: this type is marked as 'beforefieldinit'.
			static LessThanOrEqualUInt32()
			{
				Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualUInt32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, "LessThanOrEqualUInt32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualUInt32>.NativeClassPtr);
				LessThanOrEqualInstruction.LessThanOrEqualUInt32.NativeMethodInfoPtr__ctor_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualUInt32>.NativeClassPtr, 100665612);
				LessThanOrEqualInstruction.LessThanOrEqualUInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualUInt32>.NativeClassPtr, 100665613);
			}

			// Token: 0x0600128D RID: 4749 RVA: 0x00066D43 File Offset: 0x00064F43
			public LessThanOrEqualUInt32(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000CD1 RID: 3281
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_0;

			// Token: 0x04000CD2 RID: 3282
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;
		}

		// Token: 0x020001F9 RID: 505
		public sealed class LessThanOrEqualUInt64 : LessThanOrEqualInstruction
		{
			// Token: 0x0600128E RID: 4750 RVA: 0x0006752C File Offset: 0x0006572C
			[CallerCount(194)]
			[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LessThanOrEqualUInt64(Object nullValue)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualUInt64>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(nullValue);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LessThanOrEqualInstruction.LessThanOrEqualUInt64.NativeMethodInfoPtr__ctor_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600128F RID: 4751 RVA: 0x00067590 File Offset: 0x00065790
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865012, XrefRangeEnd = 865021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LessThanOrEqualInstruction.LessThanOrEqualUInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001290 RID: 4752 RVA: 0x000675F8 File Offset: 0x000657F8
			// Note: this type is marked as 'beforefieldinit'.
			static LessThanOrEqualUInt64()
			{
				Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualUInt64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, "LessThanOrEqualUInt64");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualUInt64>.NativeClassPtr);
				LessThanOrEqualInstruction.LessThanOrEqualUInt64.NativeMethodInfoPtr__ctor_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualUInt64>.NativeClassPtr, 100665614);
				LessThanOrEqualInstruction.LessThanOrEqualUInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualUInt64>.NativeClassPtr, 100665615);
			}

			// Token: 0x06001291 RID: 4753 RVA: 0x00066D43 File Offset: 0x00064F43
			public LessThanOrEqualUInt64(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000CD3 RID: 3283
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_0;

			// Token: 0x04000CD4 RID: 3284
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;
		}

		// Token: 0x020001FA RID: 506
		public sealed class LessThanOrEqualSingle : LessThanOrEqualInstruction
		{
			// Token: 0x06001292 RID: 4754 RVA: 0x0006764C File Offset: 0x0006584C
			[CallerCount(194)]
			[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LessThanOrEqualSingle(Object nullValue)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualSingle>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(nullValue);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LessThanOrEqualInstruction.LessThanOrEqualSingle.NativeMethodInfoPtr__ctor_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001293 RID: 4755 RVA: 0x000676B0 File Offset: 0x000658B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865021, XrefRangeEnd = 865030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LessThanOrEqualInstruction.LessThanOrEqualSingle.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001294 RID: 4756 RVA: 0x00067718 File Offset: 0x00065918
			// Note: this type is marked as 'beforefieldinit'.
			static LessThanOrEqualSingle()
			{
				Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualSingle>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, "LessThanOrEqualSingle");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualSingle>.NativeClassPtr);
				LessThanOrEqualInstruction.LessThanOrEqualSingle.NativeMethodInfoPtr__ctor_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualSingle>.NativeClassPtr, 100665616);
				LessThanOrEqualInstruction.LessThanOrEqualSingle.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualSingle>.NativeClassPtr, 100665617);
			}

			// Token: 0x06001295 RID: 4757 RVA: 0x00066D43 File Offset: 0x00064F43
			public LessThanOrEqualSingle(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000CD5 RID: 3285
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_0;

			// Token: 0x04000CD6 RID: 3286
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;
		}

		// Token: 0x020001FB RID: 507
		public sealed class LessThanOrEqualDouble : LessThanOrEqualInstruction
		{
			// Token: 0x06001296 RID: 4758 RVA: 0x0006776C File Offset: 0x0006596C
			[CallerCount(194)]
			[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LessThanOrEqualDouble(Object nullValue)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualDouble>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(nullValue);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LessThanOrEqualInstruction.LessThanOrEqualDouble.NativeMethodInfoPtr__ctor_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001297 RID: 4759 RVA: 0x000677D0 File Offset: 0x000659D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865030, XrefRangeEnd = 865039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LessThanOrEqualInstruction.LessThanOrEqualDouble.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001298 RID: 4760 RVA: 0x00067838 File Offset: 0x00065A38
			// Note: this type is marked as 'beforefieldinit'.
			static LessThanOrEqualDouble()
			{
				Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualDouble>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LessThanOrEqualInstruction>.NativeClassPtr, "LessThanOrEqualDouble");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualDouble>.NativeClassPtr);
				LessThanOrEqualInstruction.LessThanOrEqualDouble.NativeMethodInfoPtr__ctor_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualDouble>.NativeClassPtr, 100665618);
				LessThanOrEqualInstruction.LessThanOrEqualDouble.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LessThanOrEqualInstruction.LessThanOrEqualDouble>.NativeClassPtr, 100665619);
			}

			// Token: 0x06001299 RID: 4761 RVA: 0x00066D43 File Offset: 0x00064F43
			public LessThanOrEqualDouble(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000CD7 RID: 3287
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_0;

			// Token: 0x04000CD8 RID: 3288
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;
		}
	}
}
