using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x0200019C RID: 412
	public class ExclusiveOrInstruction : Instruction
	{
		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06000EE0 RID: 3808 RVA: 0x00057638 File Offset: 0x00055838
		public unsafe override int ConsumedStack
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 503578, RefRangeEnd = 503582, XrefRangeStart = 503578, XrefRangeEnd = 503582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExclusiveOrInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x06000EE1 RID: 3809 RVA: 0x00057694 File Offset: 0x00055894
		public unsafe override int ProducedStack
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExclusiveOrInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x06000EE2 RID: 3810 RVA: 0x000576F0 File Offset: 0x000558F0
		public unsafe override string InstructionName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862116, XrefRangeEnd = 862118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExclusiveOrInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000EE3 RID: 3811 RVA: 0x00057748 File Offset: 0x00055948
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExclusiveOrInstruction()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExclusiveOrInstruction>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExclusiveOrInstruction.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EE4 RID: 3812 RVA: 0x00057794 File Offset: 0x00055994
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 862143, RefRangeEnd = 862144, XrefRangeStart = 862118, XrefRangeEnd = 862143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Instruction Create(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExclusiveOrInstruction.NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr3) : null;
			}
		}

		// Token: 0x06000EE5 RID: 3813 RVA: 0x000577F4 File Offset: 0x000559F4
		// Note: this type is marked as 'beforefieldinit'.
		static ExclusiveOrInstruction()
		{
			Il2CppClassPointerStore<ExclusiveOrInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "ExclusiveOrInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExclusiveOrInstruction>.NativeClassPtr);
			ExclusiveOrInstruction.NativeFieldInfoPtr_s_SByte = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExclusiveOrInstruction>.NativeClassPtr, "s_SByte");
			ExclusiveOrInstruction.NativeFieldInfoPtr_s_Int16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExclusiveOrInstruction>.NativeClassPtr, "s_Int16");
			ExclusiveOrInstruction.NativeFieldInfoPtr_s_Int32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExclusiveOrInstruction>.NativeClassPtr, "s_Int32");
			ExclusiveOrInstruction.NativeFieldInfoPtr_s_Int64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExclusiveOrInstruction>.NativeClassPtr, "s_Int64");
			ExclusiveOrInstruction.NativeFieldInfoPtr_s_Byte = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExclusiveOrInstruction>.NativeClassPtr, "s_Byte");
			ExclusiveOrInstruction.NativeFieldInfoPtr_s_UInt16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExclusiveOrInstruction>.NativeClassPtr, "s_UInt16");
			ExclusiveOrInstruction.NativeFieldInfoPtr_s_UInt32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExclusiveOrInstruction>.NativeClassPtr, "s_UInt32");
			ExclusiveOrInstruction.NativeFieldInfoPtr_s_UInt64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExclusiveOrInstruction>.NativeClassPtr, "s_UInt64");
			ExclusiveOrInstruction.NativeFieldInfoPtr_s_Boolean = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExclusiveOrInstruction>.NativeClassPtr, "s_Boolean");
			ExclusiveOrInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExclusiveOrInstruction>.NativeClassPtr, 100665231);
			ExclusiveOrInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExclusiveOrInstruction>.NativeClassPtr, 100665232);
			ExclusiveOrInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExclusiveOrInstruction>.NativeClassPtr, 100665233);
			ExclusiveOrInstruction.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExclusiveOrInstruction>.NativeClassPtr, 100665234);
			ExclusiveOrInstruction.NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExclusiveOrInstruction>.NativeClassPtr, 100665235);
		}

		// Token: 0x06000EE6 RID: 3814 RVA: 0x0004AD90 File Offset: 0x00048F90
		public ExclusiveOrInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x06000EE7 RID: 3815 RVA: 0x0005793C File Offset: 0x00055B3C
		// (set) Token: 0x06000EE8 RID: 3816 RVA: 0x00057967 File Offset: 0x00055B67
		public unsafe static Instruction s_SByte
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExclusiveOrInstruction.NativeFieldInfoPtr_s_SByte, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExclusiveOrInstruction.NativeFieldInfoPtr_s_SByte, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06000EE9 RID: 3817 RVA: 0x0005797C File Offset: 0x00055B7C
		// (set) Token: 0x06000EEA RID: 3818 RVA: 0x000579A7 File Offset: 0x00055BA7
		public unsafe static Instruction s_Int16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExclusiveOrInstruction.NativeFieldInfoPtr_s_Int16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExclusiveOrInstruction.NativeFieldInfoPtr_s_Int16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06000EEB RID: 3819 RVA: 0x000579BC File Offset: 0x00055BBC
		// (set) Token: 0x06000EEC RID: 3820 RVA: 0x000579E7 File Offset: 0x00055BE7
		public unsafe static Instruction s_Int32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExclusiveOrInstruction.NativeFieldInfoPtr_s_Int32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExclusiveOrInstruction.NativeFieldInfoPtr_s_Int32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06000EED RID: 3821 RVA: 0x000579FC File Offset: 0x00055BFC
		// (set) Token: 0x06000EEE RID: 3822 RVA: 0x00057A27 File Offset: 0x00055C27
		public unsafe static Instruction s_Int64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExclusiveOrInstruction.NativeFieldInfoPtr_s_Int64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExclusiveOrInstruction.NativeFieldInfoPtr_s_Int64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06000EEF RID: 3823 RVA: 0x00057A3C File Offset: 0x00055C3C
		// (set) Token: 0x06000EF0 RID: 3824 RVA: 0x00057A67 File Offset: 0x00055C67
		public unsafe static Instruction s_Byte
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExclusiveOrInstruction.NativeFieldInfoPtr_s_Byte, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExclusiveOrInstruction.NativeFieldInfoPtr_s_Byte, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x06000EF1 RID: 3825 RVA: 0x00057A7C File Offset: 0x00055C7C
		// (set) Token: 0x06000EF2 RID: 3826 RVA: 0x00057AA7 File Offset: 0x00055CA7
		public unsafe static Instruction s_UInt16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExclusiveOrInstruction.NativeFieldInfoPtr_s_UInt16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExclusiveOrInstruction.NativeFieldInfoPtr_s_UInt16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x06000EF3 RID: 3827 RVA: 0x00057ABC File Offset: 0x00055CBC
		// (set) Token: 0x06000EF4 RID: 3828 RVA: 0x00057AE7 File Offset: 0x00055CE7
		public unsafe static Instruction s_UInt32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExclusiveOrInstruction.NativeFieldInfoPtr_s_UInt32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExclusiveOrInstruction.NativeFieldInfoPtr_s_UInt32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06000EF5 RID: 3829 RVA: 0x00057AFC File Offset: 0x00055CFC
		// (set) Token: 0x06000EF6 RID: 3830 RVA: 0x00057B27 File Offset: 0x00055D27
		public unsafe static Instruction s_UInt64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExclusiveOrInstruction.NativeFieldInfoPtr_s_UInt64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExclusiveOrInstruction.NativeFieldInfoPtr_s_UInt64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x06000EF7 RID: 3831 RVA: 0x00057B3C File Offset: 0x00055D3C
		// (set) Token: 0x06000EF8 RID: 3832 RVA: 0x00057B67 File Offset: 0x00055D67
		public unsafe static Instruction s_Boolean
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExclusiveOrInstruction.NativeFieldInfoPtr_s_Boolean, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExclusiveOrInstruction.NativeFieldInfoPtr_s_Boolean, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000A8E RID: 2702
		private static readonly IntPtr NativeFieldInfoPtr_s_SByte;

		// Token: 0x04000A8F RID: 2703
		private static readonly IntPtr NativeFieldInfoPtr_s_Int16;

		// Token: 0x04000A90 RID: 2704
		private static readonly IntPtr NativeFieldInfoPtr_s_Int32;

		// Token: 0x04000A91 RID: 2705
		private static readonly IntPtr NativeFieldInfoPtr_s_Int64;

		// Token: 0x04000A92 RID: 2706
		private static readonly IntPtr NativeFieldInfoPtr_s_Byte;

		// Token: 0x04000A93 RID: 2707
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt16;

		// Token: 0x04000A94 RID: 2708
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt32;

		// Token: 0x04000A95 RID: 2709
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt64;

		// Token: 0x04000A96 RID: 2710
		private static readonly IntPtr NativeFieldInfoPtr_s_Boolean;

		// Token: 0x04000A97 RID: 2711
		private static readonly IntPtr NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04000A98 RID: 2712
		private static readonly IntPtr NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04000A99 RID: 2713
		private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;

		// Token: 0x04000A9A RID: 2714
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000A9B RID: 2715
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0;

		// Token: 0x0200019D RID: 413
		public sealed class ExclusiveOrSByte : ExclusiveOrInstruction
		{
			// Token: 0x06000EF9 RID: 3833 RVA: 0x00057B7C File Offset: 0x00055D7C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862053, XrefRangeEnd = 862059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExclusiveOrInstruction.ExclusiveOrSByte.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000EFA RID: 3834 RVA: 0x00057BE4 File Offset: 0x00055DE4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ExclusiveOrSByte()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrSByte>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExclusiveOrInstruction.ExclusiveOrSByte.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000EFB RID: 3835 RVA: 0x00057C30 File Offset: 0x00055E30
			// Note: this type is marked as 'beforefieldinit'.
			static ExclusiveOrSByte()
			{
				Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrSByte>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExclusiveOrInstruction>.NativeClassPtr, "ExclusiveOrSByte");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrSByte>.NativeClassPtr);
				ExclusiveOrInstruction.ExclusiveOrSByte.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrSByte>.NativeClassPtr, 100665236);
				ExclusiveOrInstruction.ExclusiveOrSByte.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrSByte>.NativeClassPtr, 100665237);
			}

			// Token: 0x06000EFC RID: 3836 RVA: 0x00057C83 File Offset: 0x00055E83
			public ExclusiveOrSByte(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000A9C RID: 2716
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000A9D RID: 2717
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200019E RID: 414
		public sealed class ExclusiveOrInt16 : ExclusiveOrInstruction
		{
			// Token: 0x06000EFD RID: 3837 RVA: 0x00057C8C File Offset: 0x00055E8C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862059, XrefRangeEnd = 862065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExclusiveOrInstruction.ExclusiveOrInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000EFE RID: 3838 RVA: 0x00057CF4 File Offset: 0x00055EF4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ExclusiveOrInt16()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrInt16>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExclusiveOrInstruction.ExclusiveOrInt16.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000EFF RID: 3839 RVA: 0x00057D40 File Offset: 0x00055F40
			// Note: this type is marked as 'beforefieldinit'.
			static ExclusiveOrInt16()
			{
				Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrInt16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExclusiveOrInstruction>.NativeClassPtr, "ExclusiveOrInt16");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrInt16>.NativeClassPtr);
				ExclusiveOrInstruction.ExclusiveOrInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrInt16>.NativeClassPtr, 100665238);
				ExclusiveOrInstruction.ExclusiveOrInt16.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrInt16>.NativeClassPtr, 100665239);
			}

			// Token: 0x06000F00 RID: 3840 RVA: 0x00057C83 File Offset: 0x00055E83
			public ExclusiveOrInt16(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000A9E RID: 2718
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000A9F RID: 2719
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200019F RID: 415
		public sealed class ExclusiveOrInt32 : ExclusiveOrInstruction
		{
			// Token: 0x06000F01 RID: 3841 RVA: 0x00057D94 File Offset: 0x00055F94
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862065, XrefRangeEnd = 862071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExclusiveOrInstruction.ExclusiveOrInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000F02 RID: 3842 RVA: 0x00057DFC File Offset: 0x00055FFC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ExclusiveOrInt32()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrInt32>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExclusiveOrInstruction.ExclusiveOrInt32.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000F03 RID: 3843 RVA: 0x00057E48 File Offset: 0x00056048
			// Note: this type is marked as 'beforefieldinit'.
			static ExclusiveOrInt32()
			{
				Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrInt32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExclusiveOrInstruction>.NativeClassPtr, "ExclusiveOrInt32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrInt32>.NativeClassPtr);
				ExclusiveOrInstruction.ExclusiveOrInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrInt32>.NativeClassPtr, 100665240);
				ExclusiveOrInstruction.ExclusiveOrInt32.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrInt32>.NativeClassPtr, 100665241);
			}

			// Token: 0x06000F04 RID: 3844 RVA: 0x00057C83 File Offset: 0x00055E83
			public ExclusiveOrInt32(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000AA0 RID: 2720
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000AA1 RID: 2721
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020001A0 RID: 416
		public sealed class ExclusiveOrInt64 : ExclusiveOrInstruction
		{
			// Token: 0x06000F05 RID: 3845 RVA: 0x00057E9C File Offset: 0x0005609C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862071, XrefRangeEnd = 862080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExclusiveOrInstruction.ExclusiveOrInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000F06 RID: 3846 RVA: 0x00057F04 File Offset: 0x00056104
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ExclusiveOrInt64()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrInt64>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExclusiveOrInstruction.ExclusiveOrInt64.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000F07 RID: 3847 RVA: 0x00057F50 File Offset: 0x00056150
			// Note: this type is marked as 'beforefieldinit'.
			static ExclusiveOrInt64()
			{
				Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrInt64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExclusiveOrInstruction>.NativeClassPtr, "ExclusiveOrInt64");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrInt64>.NativeClassPtr);
				ExclusiveOrInstruction.ExclusiveOrInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrInt64>.NativeClassPtr, 100665242);
				ExclusiveOrInstruction.ExclusiveOrInt64.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrInt64>.NativeClassPtr, 100665243);
			}

			// Token: 0x06000F08 RID: 3848 RVA: 0x00057C83 File Offset: 0x00055E83
			public ExclusiveOrInt64(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000AA2 RID: 2722
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000AA3 RID: 2723
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020001A1 RID: 417
		public sealed class ExclusiveOrByte : ExclusiveOrInstruction
		{
			// Token: 0x06000F09 RID: 3849 RVA: 0x00057FA4 File Offset: 0x000561A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862080, XrefRangeEnd = 862086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExclusiveOrInstruction.ExclusiveOrByte.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000F0A RID: 3850 RVA: 0x0005800C File Offset: 0x0005620C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ExclusiveOrByte()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrByte>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExclusiveOrInstruction.ExclusiveOrByte.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000F0B RID: 3851 RVA: 0x00058058 File Offset: 0x00056258
			// Note: this type is marked as 'beforefieldinit'.
			static ExclusiveOrByte()
			{
				Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrByte>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExclusiveOrInstruction>.NativeClassPtr, "ExclusiveOrByte");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrByte>.NativeClassPtr);
				ExclusiveOrInstruction.ExclusiveOrByte.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrByte>.NativeClassPtr, 100665244);
				ExclusiveOrInstruction.ExclusiveOrByte.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrByte>.NativeClassPtr, 100665245);
			}

			// Token: 0x06000F0C RID: 3852 RVA: 0x00057C83 File Offset: 0x00055E83
			public ExclusiveOrByte(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000AA4 RID: 2724
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000AA5 RID: 2725
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020001A2 RID: 418
		public sealed class ExclusiveOrUInt16 : ExclusiveOrInstruction
		{
			// Token: 0x06000F0D RID: 3853 RVA: 0x000580AC File Offset: 0x000562AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862086, XrefRangeEnd = 862092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExclusiveOrInstruction.ExclusiveOrUInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000F0E RID: 3854 RVA: 0x00058114 File Offset: 0x00056314
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ExclusiveOrUInt16()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrUInt16>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExclusiveOrInstruction.ExclusiveOrUInt16.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000F0F RID: 3855 RVA: 0x00058160 File Offset: 0x00056360
			// Note: this type is marked as 'beforefieldinit'.
			static ExclusiveOrUInt16()
			{
				Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrUInt16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExclusiveOrInstruction>.NativeClassPtr, "ExclusiveOrUInt16");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrUInt16>.NativeClassPtr);
				ExclusiveOrInstruction.ExclusiveOrUInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrUInt16>.NativeClassPtr, 100665246);
				ExclusiveOrInstruction.ExclusiveOrUInt16.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrUInt16>.NativeClassPtr, 100665247);
			}

			// Token: 0x06000F10 RID: 3856 RVA: 0x00057C83 File Offset: 0x00055E83
			public ExclusiveOrUInt16(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000AA6 RID: 2726
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000AA7 RID: 2727
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020001A3 RID: 419
		public sealed class ExclusiveOrUInt32 : ExclusiveOrInstruction
		{
			// Token: 0x06000F11 RID: 3857 RVA: 0x000581B4 File Offset: 0x000563B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862092, XrefRangeEnd = 862101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExclusiveOrInstruction.ExclusiveOrUInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000F12 RID: 3858 RVA: 0x0005821C File Offset: 0x0005641C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ExclusiveOrUInt32()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrUInt32>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExclusiveOrInstruction.ExclusiveOrUInt32.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000F13 RID: 3859 RVA: 0x00058268 File Offset: 0x00056468
			// Note: this type is marked as 'beforefieldinit'.
			static ExclusiveOrUInt32()
			{
				Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrUInt32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExclusiveOrInstruction>.NativeClassPtr, "ExclusiveOrUInt32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrUInt32>.NativeClassPtr);
				ExclusiveOrInstruction.ExclusiveOrUInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrUInt32>.NativeClassPtr, 100665248);
				ExclusiveOrInstruction.ExclusiveOrUInt32.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrUInt32>.NativeClassPtr, 100665249);
			}

			// Token: 0x06000F14 RID: 3860 RVA: 0x00057C83 File Offset: 0x00055E83
			public ExclusiveOrUInt32(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000AA8 RID: 2728
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000AA9 RID: 2729
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020001A4 RID: 420
		public sealed class ExclusiveOrUInt64 : ExclusiveOrInstruction
		{
			// Token: 0x06000F15 RID: 3861 RVA: 0x000582BC File Offset: 0x000564BC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862101, XrefRangeEnd = 862110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExclusiveOrInstruction.ExclusiveOrUInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000F16 RID: 3862 RVA: 0x00058324 File Offset: 0x00056524
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ExclusiveOrUInt64()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrUInt64>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExclusiveOrInstruction.ExclusiveOrUInt64.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000F17 RID: 3863 RVA: 0x00058370 File Offset: 0x00056570
			// Note: this type is marked as 'beforefieldinit'.
			static ExclusiveOrUInt64()
			{
				Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrUInt64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExclusiveOrInstruction>.NativeClassPtr, "ExclusiveOrUInt64");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrUInt64>.NativeClassPtr);
				ExclusiveOrInstruction.ExclusiveOrUInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrUInt64>.NativeClassPtr, 100665250);
				ExclusiveOrInstruction.ExclusiveOrUInt64.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrUInt64>.NativeClassPtr, 100665251);
			}

			// Token: 0x06000F18 RID: 3864 RVA: 0x00057C83 File Offset: 0x00055E83
			public ExclusiveOrUInt64(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000AAA RID: 2730
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000AAB RID: 2731
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020001A5 RID: 421
		public sealed class ExclusiveOrBoolean : ExclusiveOrInstruction
		{
			// Token: 0x06000F19 RID: 3865 RVA: 0x000583C4 File Offset: 0x000565C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862110, XrefRangeEnd = 862116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExclusiveOrInstruction.ExclusiveOrBoolean.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000F1A RID: 3866 RVA: 0x0005842C File Offset: 0x0005662C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ExclusiveOrBoolean()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrBoolean>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExclusiveOrInstruction.ExclusiveOrBoolean.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000F1B RID: 3867 RVA: 0x00058478 File Offset: 0x00056678
			// Note: this type is marked as 'beforefieldinit'.
			static ExclusiveOrBoolean()
			{
				Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrBoolean>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExclusiveOrInstruction>.NativeClassPtr, "ExclusiveOrBoolean");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrBoolean>.NativeClassPtr);
				ExclusiveOrInstruction.ExclusiveOrBoolean.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrBoolean>.NativeClassPtr, 100665252);
				ExclusiveOrInstruction.ExclusiveOrBoolean.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExclusiveOrInstruction.ExclusiveOrBoolean>.NativeClassPtr, 100665253);
			}

			// Token: 0x06000F1C RID: 3868 RVA: 0x00057C83 File Offset: 0x00055E83
			public ExclusiveOrBoolean(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000AAC RID: 2732
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000AAD RID: 2733
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
