using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x020001C3 RID: 451
	public class IncrementInstruction : Instruction
	{
		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06000FFE RID: 4094 RVA: 0x0005BB78 File Offset: 0x00059D78
		public unsafe override int ConsumedStack
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IncrementInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06000FFF RID: 4095 RVA: 0x0005BBD4 File Offset: 0x00059DD4
		public unsafe override int ProducedStack
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IncrementInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06001000 RID: 4096 RVA: 0x0005BC30 File Offset: 0x00059E30
		public unsafe override string InstructionName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862489, XrefRangeEnd = 862491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IncrementInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001001 RID: 4097 RVA: 0x0005BC88 File Offset: 0x00059E88
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IncrementInstruction()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IncrementInstruction>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IncrementInstruction.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001002 RID: 4098 RVA: 0x0005BCD4 File Offset: 0x00059ED4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 862515, RefRangeEnd = 862516, XrefRangeStart = 862491, XrefRangeEnd = 862515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Instruction Create(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IncrementInstruction.NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr3) : null;
			}
		}

		// Token: 0x06001003 RID: 4099 RVA: 0x0005BD34 File Offset: 0x00059F34
		// Note: this type is marked as 'beforefieldinit'.
		static IncrementInstruction()
		{
			Il2CppClassPointerStore<IncrementInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "IncrementInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IncrementInstruction>.NativeClassPtr);
			IncrementInstruction.NativeFieldInfoPtr_s_Int16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IncrementInstruction>.NativeClassPtr, "s_Int16");
			IncrementInstruction.NativeFieldInfoPtr_s_Int32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IncrementInstruction>.NativeClassPtr, "s_Int32");
			IncrementInstruction.NativeFieldInfoPtr_s_Int64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IncrementInstruction>.NativeClassPtr, "s_Int64");
			IncrementInstruction.NativeFieldInfoPtr_s_UInt16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IncrementInstruction>.NativeClassPtr, "s_UInt16");
			IncrementInstruction.NativeFieldInfoPtr_s_UInt32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IncrementInstruction>.NativeClassPtr, "s_UInt32");
			IncrementInstruction.NativeFieldInfoPtr_s_UInt64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IncrementInstruction>.NativeClassPtr, "s_UInt64");
			IncrementInstruction.NativeFieldInfoPtr_s_Single = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IncrementInstruction>.NativeClassPtr, "s_Single");
			IncrementInstruction.NativeFieldInfoPtr_s_Double = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IncrementInstruction>.NativeClassPtr, "s_Double");
			IncrementInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IncrementInstruction>.NativeClassPtr, 100665327);
			IncrementInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IncrementInstruction>.NativeClassPtr, 100665328);
			IncrementInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IncrementInstruction>.NativeClassPtr, 100665329);
			IncrementInstruction.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IncrementInstruction>.NativeClassPtr, 100665330);
			IncrementInstruction.NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IncrementInstruction>.NativeClassPtr, 100665331);
		}

		// Token: 0x06001004 RID: 4100 RVA: 0x0004AD90 File Offset: 0x00048F90
		public IncrementInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x06001005 RID: 4101 RVA: 0x0005BE68 File Offset: 0x0005A068
		// (set) Token: 0x06001006 RID: 4102 RVA: 0x0005BE93 File Offset: 0x0005A093
		public unsafe static Instruction s_Int16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(IncrementInstruction.NativeFieldInfoPtr_s_Int16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(IncrementInstruction.NativeFieldInfoPtr_s_Int16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x06001007 RID: 4103 RVA: 0x0005BEA8 File Offset: 0x0005A0A8
		// (set) Token: 0x06001008 RID: 4104 RVA: 0x0005BED3 File Offset: 0x0005A0D3
		public unsafe static Instruction s_Int32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(IncrementInstruction.NativeFieldInfoPtr_s_Int32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(IncrementInstruction.NativeFieldInfoPtr_s_Int32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x06001009 RID: 4105 RVA: 0x0005BEE8 File Offset: 0x0005A0E8
		// (set) Token: 0x0600100A RID: 4106 RVA: 0x0005BF13 File Offset: 0x0005A113
		public unsafe static Instruction s_Int64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(IncrementInstruction.NativeFieldInfoPtr_s_Int64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(IncrementInstruction.NativeFieldInfoPtr_s_Int64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x0600100B RID: 4107 RVA: 0x0005BF28 File Offset: 0x0005A128
		// (set) Token: 0x0600100C RID: 4108 RVA: 0x0005BF53 File Offset: 0x0005A153
		public unsafe static Instruction s_UInt16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(IncrementInstruction.NativeFieldInfoPtr_s_UInt16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(IncrementInstruction.NativeFieldInfoPtr_s_UInt16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x0600100D RID: 4109 RVA: 0x0005BF68 File Offset: 0x0005A168
		// (set) Token: 0x0600100E RID: 4110 RVA: 0x0005BF93 File Offset: 0x0005A193
		public unsafe static Instruction s_UInt32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(IncrementInstruction.NativeFieldInfoPtr_s_UInt32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(IncrementInstruction.NativeFieldInfoPtr_s_UInt32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x0600100F RID: 4111 RVA: 0x0005BFA8 File Offset: 0x0005A1A8
		// (set) Token: 0x06001010 RID: 4112 RVA: 0x0005BFD3 File Offset: 0x0005A1D3
		public unsafe static Instruction s_UInt64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(IncrementInstruction.NativeFieldInfoPtr_s_UInt64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(IncrementInstruction.NativeFieldInfoPtr_s_UInt64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x06001011 RID: 4113 RVA: 0x0005BFE8 File Offset: 0x0005A1E8
		// (set) Token: 0x06001012 RID: 4114 RVA: 0x0005C013 File Offset: 0x0005A213
		public unsafe static Instruction s_Single
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(IncrementInstruction.NativeFieldInfoPtr_s_Single, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(IncrementInstruction.NativeFieldInfoPtr_s_Single, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06001013 RID: 4115 RVA: 0x0005C028 File Offset: 0x0005A228
		// (set) Token: 0x06001014 RID: 4116 RVA: 0x0005C053 File Offset: 0x0005A253
		public unsafe static Instruction s_Double
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(IncrementInstruction.NativeFieldInfoPtr_s_Double, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(IncrementInstruction.NativeFieldInfoPtr_s_Double, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000B26 RID: 2854
		private static readonly IntPtr NativeFieldInfoPtr_s_Int16;

		// Token: 0x04000B27 RID: 2855
		private static readonly IntPtr NativeFieldInfoPtr_s_Int32;

		// Token: 0x04000B28 RID: 2856
		private static readonly IntPtr NativeFieldInfoPtr_s_Int64;

		// Token: 0x04000B29 RID: 2857
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt16;

		// Token: 0x04000B2A RID: 2858
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt32;

		// Token: 0x04000B2B RID: 2859
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt64;

		// Token: 0x04000B2C RID: 2860
		private static readonly IntPtr NativeFieldInfoPtr_s_Single;

		// Token: 0x04000B2D RID: 2861
		private static readonly IntPtr NativeFieldInfoPtr_s_Double;

		// Token: 0x04000B2E RID: 2862
		private static readonly IntPtr NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04000B2F RID: 2863
		private static readonly IntPtr NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04000B30 RID: 2864
		private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;

		// Token: 0x04000B31 RID: 2865
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000B32 RID: 2866
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0;

		// Token: 0x020001C4 RID: 452
		public sealed class IncrementInt16 : IncrementInstruction
		{
			// Token: 0x06001015 RID: 4117 RVA: 0x0005C068 File Offset: 0x0005A268
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862434, XrefRangeEnd = 862438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IncrementInstruction.IncrementInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001016 RID: 4118 RVA: 0x0005C0D0 File Offset: 0x0005A2D0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IncrementInt16()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IncrementInstruction.IncrementInt16>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IncrementInstruction.IncrementInt16.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001017 RID: 4119 RVA: 0x0005C11C File Offset: 0x0005A31C
			// Note: this type is marked as 'beforefieldinit'.
			static IncrementInt16()
			{
				Il2CppClassPointerStore<IncrementInstruction.IncrementInt16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IncrementInstruction>.NativeClassPtr, "IncrementInt16");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IncrementInstruction.IncrementInt16>.NativeClassPtr);
				IncrementInstruction.IncrementInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IncrementInstruction.IncrementInt16>.NativeClassPtr, 100665332);
				IncrementInstruction.IncrementInt16.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IncrementInstruction.IncrementInt16>.NativeClassPtr, 100665333);
			}

			// Token: 0x06001018 RID: 4120 RVA: 0x0005C16F File Offset: 0x0005A36F
			public IncrementInt16(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000B33 RID: 2867
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000B34 RID: 2868
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020001C5 RID: 453
		public sealed class IncrementInt32 : IncrementInstruction
		{
			// Token: 0x06001019 RID: 4121 RVA: 0x0005C178 File Offset: 0x0005A378
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862438, XrefRangeEnd = 862445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IncrementInstruction.IncrementInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600101A RID: 4122 RVA: 0x0005C1E0 File Offset: 0x0005A3E0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IncrementInt32()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IncrementInstruction.IncrementInt32>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IncrementInstruction.IncrementInt32.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600101B RID: 4123 RVA: 0x0005C22C File Offset: 0x0005A42C
			// Note: this type is marked as 'beforefieldinit'.
			static IncrementInt32()
			{
				Il2CppClassPointerStore<IncrementInstruction.IncrementInt32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IncrementInstruction>.NativeClassPtr, "IncrementInt32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IncrementInstruction.IncrementInt32>.NativeClassPtr);
				IncrementInstruction.IncrementInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IncrementInstruction.IncrementInt32>.NativeClassPtr, 100665334);
				IncrementInstruction.IncrementInt32.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IncrementInstruction.IncrementInt32>.NativeClassPtr, 100665335);
			}

			// Token: 0x0600101C RID: 4124 RVA: 0x0005C16F File Offset: 0x0005A36F
			public IncrementInt32(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000B35 RID: 2869
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000B36 RID: 2870
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020001C6 RID: 454
		public sealed class IncrementInt64 : IncrementInstruction
		{
			// Token: 0x0600101D RID: 4125 RVA: 0x0005C280 File Offset: 0x0005A480
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862445, XrefRangeEnd = 862453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IncrementInstruction.IncrementInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600101E RID: 4126 RVA: 0x0005C2E8 File Offset: 0x0005A4E8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IncrementInt64()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IncrementInstruction.IncrementInt64>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IncrementInstruction.IncrementInt64.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600101F RID: 4127 RVA: 0x0005C334 File Offset: 0x0005A534
			// Note: this type is marked as 'beforefieldinit'.
			static IncrementInt64()
			{
				Il2CppClassPointerStore<IncrementInstruction.IncrementInt64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IncrementInstruction>.NativeClassPtr, "IncrementInt64");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IncrementInstruction.IncrementInt64>.NativeClassPtr);
				IncrementInstruction.IncrementInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IncrementInstruction.IncrementInt64>.NativeClassPtr, 100665336);
				IncrementInstruction.IncrementInt64.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IncrementInstruction.IncrementInt64>.NativeClassPtr, 100665337);
			}

			// Token: 0x06001020 RID: 4128 RVA: 0x0005C16F File Offset: 0x0005A36F
			public IncrementInt64(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000B37 RID: 2871
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000B38 RID: 2872
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020001C7 RID: 455
		public sealed class IncrementUInt16 : IncrementInstruction
		{
			// Token: 0x06001021 RID: 4129 RVA: 0x0005C388 File Offset: 0x0005A588
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862453, XrefRangeEnd = 862457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IncrementInstruction.IncrementUInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001022 RID: 4130 RVA: 0x0005C3F0 File Offset: 0x0005A5F0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IncrementUInt16()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IncrementInstruction.IncrementUInt16>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IncrementInstruction.IncrementUInt16.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001023 RID: 4131 RVA: 0x0005C43C File Offset: 0x0005A63C
			// Note: this type is marked as 'beforefieldinit'.
			static IncrementUInt16()
			{
				Il2CppClassPointerStore<IncrementInstruction.IncrementUInt16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IncrementInstruction>.NativeClassPtr, "IncrementUInt16");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IncrementInstruction.IncrementUInt16>.NativeClassPtr);
				IncrementInstruction.IncrementUInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IncrementInstruction.IncrementUInt16>.NativeClassPtr, 100665338);
				IncrementInstruction.IncrementUInt16.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IncrementInstruction.IncrementUInt16>.NativeClassPtr, 100665339);
			}

			// Token: 0x06001024 RID: 4132 RVA: 0x0005C16F File Offset: 0x0005A36F
			public IncrementUInt16(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000B39 RID: 2873
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000B3A RID: 2874
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020001C8 RID: 456
		public sealed class IncrementUInt32 : IncrementInstruction
		{
			// Token: 0x06001025 RID: 4133 RVA: 0x0005C490 File Offset: 0x0005A690
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862457, XrefRangeEnd = 862465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IncrementInstruction.IncrementUInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001026 RID: 4134 RVA: 0x0005C4F8 File Offset: 0x0005A6F8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IncrementUInt32()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IncrementInstruction.IncrementUInt32>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IncrementInstruction.IncrementUInt32.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001027 RID: 4135 RVA: 0x0005C544 File Offset: 0x0005A744
			// Note: this type is marked as 'beforefieldinit'.
			static IncrementUInt32()
			{
				Il2CppClassPointerStore<IncrementInstruction.IncrementUInt32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IncrementInstruction>.NativeClassPtr, "IncrementUInt32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IncrementInstruction.IncrementUInt32>.NativeClassPtr);
				IncrementInstruction.IncrementUInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IncrementInstruction.IncrementUInt32>.NativeClassPtr, 100665340);
				IncrementInstruction.IncrementUInt32.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IncrementInstruction.IncrementUInt32>.NativeClassPtr, 100665341);
			}

			// Token: 0x06001028 RID: 4136 RVA: 0x0005C16F File Offset: 0x0005A36F
			public IncrementUInt32(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000B3B RID: 2875
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000B3C RID: 2876
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020001C9 RID: 457
		public sealed class IncrementUInt64 : IncrementInstruction
		{
			// Token: 0x06001029 RID: 4137 RVA: 0x0005C598 File Offset: 0x0005A798
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862465, XrefRangeEnd = 862473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IncrementInstruction.IncrementUInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600102A RID: 4138 RVA: 0x0005C600 File Offset: 0x0005A800
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IncrementUInt64()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IncrementInstruction.IncrementUInt64>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IncrementInstruction.IncrementUInt64.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600102B RID: 4139 RVA: 0x0005C64C File Offset: 0x0005A84C
			// Note: this type is marked as 'beforefieldinit'.
			static IncrementUInt64()
			{
				Il2CppClassPointerStore<IncrementInstruction.IncrementUInt64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IncrementInstruction>.NativeClassPtr, "IncrementUInt64");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IncrementInstruction.IncrementUInt64>.NativeClassPtr);
				IncrementInstruction.IncrementUInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IncrementInstruction.IncrementUInt64>.NativeClassPtr, 100665342);
				IncrementInstruction.IncrementUInt64.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IncrementInstruction.IncrementUInt64>.NativeClassPtr, 100665343);
			}

			// Token: 0x0600102C RID: 4140 RVA: 0x0005C16F File Offset: 0x0005A36F
			public IncrementUInt64(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000B3D RID: 2877
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000B3E RID: 2878
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020001CA RID: 458
		public sealed class IncrementSingle : IncrementInstruction
		{
			// Token: 0x0600102D RID: 4141 RVA: 0x0005C6A0 File Offset: 0x0005A8A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862473, XrefRangeEnd = 862481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IncrementInstruction.IncrementSingle.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600102E RID: 4142 RVA: 0x0005C708 File Offset: 0x0005A908
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IncrementSingle()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IncrementInstruction.IncrementSingle>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IncrementInstruction.IncrementSingle.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600102F RID: 4143 RVA: 0x0005C754 File Offset: 0x0005A954
			// Note: this type is marked as 'beforefieldinit'.
			static IncrementSingle()
			{
				Il2CppClassPointerStore<IncrementInstruction.IncrementSingle>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IncrementInstruction>.NativeClassPtr, "IncrementSingle");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IncrementInstruction.IncrementSingle>.NativeClassPtr);
				IncrementInstruction.IncrementSingle.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IncrementInstruction.IncrementSingle>.NativeClassPtr, 100665344);
				IncrementInstruction.IncrementSingle.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IncrementInstruction.IncrementSingle>.NativeClassPtr, 100665345);
			}

			// Token: 0x06001030 RID: 4144 RVA: 0x0005C16F File Offset: 0x0005A36F
			public IncrementSingle(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000B3F RID: 2879
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000B40 RID: 2880
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020001CB RID: 459
		public sealed class IncrementDouble : IncrementInstruction
		{
			// Token: 0x06001031 RID: 4145 RVA: 0x0005C7A8 File Offset: 0x0005A9A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 862481, XrefRangeEnd = 862489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IncrementInstruction.IncrementDouble.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001032 RID: 4146 RVA: 0x0005C810 File Offset: 0x0005AA10
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IncrementDouble()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IncrementInstruction.IncrementDouble>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IncrementInstruction.IncrementDouble.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001033 RID: 4147 RVA: 0x0005C85C File Offset: 0x0005AA5C
			// Note: this type is marked as 'beforefieldinit'.
			static IncrementDouble()
			{
				Il2CppClassPointerStore<IncrementInstruction.IncrementDouble>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IncrementInstruction>.NativeClassPtr, "IncrementDouble");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IncrementInstruction.IncrementDouble>.NativeClassPtr);
				IncrementInstruction.IncrementDouble.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IncrementInstruction.IncrementDouble>.NativeClassPtr, 100665346);
				IncrementInstruction.IncrementDouble.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IncrementInstruction.IncrementDouble>.NativeClassPtr, 100665347);
			}

			// Token: 0x06001034 RID: 4148 RVA: 0x0005C16F File Offset: 0x0005A36F
			public IncrementDouble(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000B41 RID: 2881
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000B42 RID: 2882
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
