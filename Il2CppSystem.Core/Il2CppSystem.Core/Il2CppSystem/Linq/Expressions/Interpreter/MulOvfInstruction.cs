using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x0200027E RID: 638
	public class MulOvfInstruction : Instruction
	{
		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x060015A0 RID: 5536 RVA: 0x0007DD24 File Offset: 0x0007BF24
		public unsafe override int ConsumedStack
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 503578, RefRangeEnd = 503582, XrefRangeStart = 503578, XrefRangeEnd = 503582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MulOvfInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x060015A1 RID: 5537 RVA: 0x0007DD80 File Offset: 0x0007BF80
		public unsafe override int ProducedStack
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MulOvfInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x060015A2 RID: 5538 RVA: 0x0007DDDC File Offset: 0x0007BFDC
		public unsafe override string InstructionName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869450, XrefRangeEnd = 869452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MulOvfInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060015A3 RID: 5539 RVA: 0x0007DE34 File Offset: 0x0007C034
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MulOvfInstruction()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MulOvfInstruction>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulOvfInstruction.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060015A4 RID: 5540 RVA: 0x0007DE80 File Offset: 0x0007C080
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 869474, RefRangeEnd = 869476, XrefRangeStart = 869452, XrefRangeEnd = 869474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Instruction Create(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulOvfInstruction.NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr3) : null;
			}
		}

		// Token: 0x060015A5 RID: 5541 RVA: 0x0007DEE0 File Offset: 0x0007C0E0
		// Note: this type is marked as 'beforefieldinit'.
		static MulOvfInstruction()
		{
			Il2CppClassPointerStore<MulOvfInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "MulOvfInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MulOvfInstruction>.NativeClassPtr);
			MulOvfInstruction.NativeFieldInfoPtr_s_Int16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MulOvfInstruction>.NativeClassPtr, "s_Int16");
			MulOvfInstruction.NativeFieldInfoPtr_s_Int32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MulOvfInstruction>.NativeClassPtr, "s_Int32");
			MulOvfInstruction.NativeFieldInfoPtr_s_Int64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MulOvfInstruction>.NativeClassPtr, "s_Int64");
			MulOvfInstruction.NativeFieldInfoPtr_s_UInt16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MulOvfInstruction>.NativeClassPtr, "s_UInt16");
			MulOvfInstruction.NativeFieldInfoPtr_s_UInt32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MulOvfInstruction>.NativeClassPtr, "s_UInt32");
			MulOvfInstruction.NativeFieldInfoPtr_s_UInt64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MulOvfInstruction>.NativeClassPtr, "s_UInt64");
			MulOvfInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulOvfInstruction>.NativeClassPtr, 100665998);
			MulOvfInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulOvfInstruction>.NativeClassPtr, 100665999);
			MulOvfInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulOvfInstruction>.NativeClassPtr, 100666000);
			MulOvfInstruction.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulOvfInstruction>.NativeClassPtr, 100666001);
			MulOvfInstruction.NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulOvfInstruction>.NativeClassPtr, 100666002);
		}

		// Token: 0x060015A6 RID: 5542 RVA: 0x0004AD90 File Offset: 0x00048F90
		public MulOvfInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x060015A7 RID: 5543 RVA: 0x0007DFEC File Offset: 0x0007C1EC
		// (set) Token: 0x060015A8 RID: 5544 RVA: 0x0007E017 File Offset: 0x0007C217
		public unsafe static Instruction s_Int16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MulOvfInstruction.NativeFieldInfoPtr_s_Int16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MulOvfInstruction.NativeFieldInfoPtr_s_Int16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x060015A9 RID: 5545 RVA: 0x0007E02C File Offset: 0x0007C22C
		// (set) Token: 0x060015AA RID: 5546 RVA: 0x0007E057 File Offset: 0x0007C257
		public unsafe static Instruction s_Int32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MulOvfInstruction.NativeFieldInfoPtr_s_Int32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MulOvfInstruction.NativeFieldInfoPtr_s_Int32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x060015AB RID: 5547 RVA: 0x0007E06C File Offset: 0x0007C26C
		// (set) Token: 0x060015AC RID: 5548 RVA: 0x0007E097 File Offset: 0x0007C297
		public unsafe static Instruction s_Int64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MulOvfInstruction.NativeFieldInfoPtr_s_Int64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MulOvfInstruction.NativeFieldInfoPtr_s_Int64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x060015AD RID: 5549 RVA: 0x0007E0AC File Offset: 0x0007C2AC
		// (set) Token: 0x060015AE RID: 5550 RVA: 0x0007E0D7 File Offset: 0x0007C2D7
		public unsafe static Instruction s_UInt16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MulOvfInstruction.NativeFieldInfoPtr_s_UInt16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MulOvfInstruction.NativeFieldInfoPtr_s_UInt16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x060015AF RID: 5551 RVA: 0x0007E0EC File Offset: 0x0007C2EC
		// (set) Token: 0x060015B0 RID: 5552 RVA: 0x0007E117 File Offset: 0x0007C317
		public unsafe static Instruction s_UInt32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MulOvfInstruction.NativeFieldInfoPtr_s_UInt32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MulOvfInstruction.NativeFieldInfoPtr_s_UInt32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x060015B1 RID: 5553 RVA: 0x0007E12C File Offset: 0x0007C32C
		// (set) Token: 0x060015B2 RID: 5554 RVA: 0x0007E157 File Offset: 0x0007C357
		public unsafe static Instruction s_UInt64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MulOvfInstruction.NativeFieldInfoPtr_s_UInt64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MulOvfInstruction.NativeFieldInfoPtr_s_UInt64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000EF4 RID: 3828
		private static readonly IntPtr NativeFieldInfoPtr_s_Int16;

		// Token: 0x04000EF5 RID: 3829
		private static readonly IntPtr NativeFieldInfoPtr_s_Int32;

		// Token: 0x04000EF6 RID: 3830
		private static readonly IntPtr NativeFieldInfoPtr_s_Int64;

		// Token: 0x04000EF7 RID: 3831
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt16;

		// Token: 0x04000EF8 RID: 3832
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt32;

		// Token: 0x04000EF9 RID: 3833
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt64;

		// Token: 0x04000EFA RID: 3834
		private static readonly IntPtr NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04000EFB RID: 3835
		private static readonly IntPtr NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04000EFC RID: 3836
		private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;

		// Token: 0x04000EFD RID: 3837
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000EFE RID: 3838
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0;

		// Token: 0x0200027F RID: 639
		public sealed class MulOvfInt16 : MulOvfInstruction
		{
			// Token: 0x060015B3 RID: 5555 RVA: 0x0007E16C File Offset: 0x0007C36C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869432, XrefRangeEnd = 869435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulOvfInstruction.MulOvfInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060015B4 RID: 5556 RVA: 0x0007E1D4 File Offset: 0x0007C3D4
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MulOvfInt16()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MulOvfInstruction.MulOvfInt16>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulOvfInstruction.MulOvfInt16.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060015B5 RID: 5557 RVA: 0x0007E220 File Offset: 0x0007C420
			// Note: this type is marked as 'beforefieldinit'.
			static MulOvfInt16()
			{
				Il2CppClassPointerStore<MulOvfInstruction.MulOvfInt16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MulOvfInstruction>.NativeClassPtr, "MulOvfInt16");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MulOvfInstruction.MulOvfInt16>.NativeClassPtr);
				MulOvfInstruction.MulOvfInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulOvfInstruction.MulOvfInt16>.NativeClassPtr, 100666003);
				MulOvfInstruction.MulOvfInt16.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulOvfInstruction.MulOvfInt16>.NativeClassPtr, 100666004);
			}

			// Token: 0x060015B6 RID: 5558 RVA: 0x0007E273 File Offset: 0x0007C473
			public MulOvfInt16(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000EFF RID: 3839
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000F00 RID: 3840
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000280 RID: 640
		public sealed class MulOvfInt32 : MulOvfInstruction
		{
			// Token: 0x060015B7 RID: 5559 RVA: 0x0007E27C File Offset: 0x0007C47C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869435, XrefRangeEnd = 869438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulOvfInstruction.MulOvfInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060015B8 RID: 5560 RVA: 0x0007E2E4 File Offset: 0x0007C4E4
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MulOvfInt32()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MulOvfInstruction.MulOvfInt32>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulOvfInstruction.MulOvfInt32.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060015B9 RID: 5561 RVA: 0x0007E330 File Offset: 0x0007C530
			// Note: this type is marked as 'beforefieldinit'.
			static MulOvfInt32()
			{
				Il2CppClassPointerStore<MulOvfInstruction.MulOvfInt32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MulOvfInstruction>.NativeClassPtr, "MulOvfInt32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MulOvfInstruction.MulOvfInt32>.NativeClassPtr);
				MulOvfInstruction.MulOvfInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulOvfInstruction.MulOvfInt32>.NativeClassPtr, 100666005);
				MulOvfInstruction.MulOvfInt32.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulOvfInstruction.MulOvfInt32>.NativeClassPtr, 100666006);
			}

			// Token: 0x060015BA RID: 5562 RVA: 0x0007E273 File Offset: 0x0007C473
			public MulOvfInt32(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F01 RID: 3841
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000F02 RID: 3842
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000281 RID: 641
		public sealed class MulOvfInt64 : MulOvfInstruction
		{
			// Token: 0x060015BB RID: 5563 RVA: 0x0007E384 File Offset: 0x0007C584
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869438, XrefRangeEnd = 869441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulOvfInstruction.MulOvfInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060015BC RID: 5564 RVA: 0x0007E3EC File Offset: 0x0007C5EC
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MulOvfInt64()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MulOvfInstruction.MulOvfInt64>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulOvfInstruction.MulOvfInt64.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060015BD RID: 5565 RVA: 0x0007E438 File Offset: 0x0007C638
			// Note: this type is marked as 'beforefieldinit'.
			static MulOvfInt64()
			{
				Il2CppClassPointerStore<MulOvfInstruction.MulOvfInt64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MulOvfInstruction>.NativeClassPtr, "MulOvfInt64");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MulOvfInstruction.MulOvfInt64>.NativeClassPtr);
				MulOvfInstruction.MulOvfInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulOvfInstruction.MulOvfInt64>.NativeClassPtr, 100666007);
				MulOvfInstruction.MulOvfInt64.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulOvfInstruction.MulOvfInt64>.NativeClassPtr, 100666008);
			}

			// Token: 0x060015BE RID: 5566 RVA: 0x0007E273 File Offset: 0x0007C473
			public MulOvfInt64(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F03 RID: 3843
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000F04 RID: 3844
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000282 RID: 642
		public sealed class MulOvfUInt16 : MulOvfInstruction
		{
			// Token: 0x060015BF RID: 5567 RVA: 0x0007E48C File Offset: 0x0007C68C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869441, XrefRangeEnd = 869444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulOvfInstruction.MulOvfUInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060015C0 RID: 5568 RVA: 0x0007E4F4 File Offset: 0x0007C6F4
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MulOvfUInt16()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MulOvfInstruction.MulOvfUInt16>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulOvfInstruction.MulOvfUInt16.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060015C1 RID: 5569 RVA: 0x0007E540 File Offset: 0x0007C740
			// Note: this type is marked as 'beforefieldinit'.
			static MulOvfUInt16()
			{
				Il2CppClassPointerStore<MulOvfInstruction.MulOvfUInt16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MulOvfInstruction>.NativeClassPtr, "MulOvfUInt16");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MulOvfInstruction.MulOvfUInt16>.NativeClassPtr);
				MulOvfInstruction.MulOvfUInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulOvfInstruction.MulOvfUInt16>.NativeClassPtr, 100666009);
				MulOvfInstruction.MulOvfUInt16.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulOvfInstruction.MulOvfUInt16>.NativeClassPtr, 100666010);
			}

			// Token: 0x060015C2 RID: 5570 RVA: 0x0007E273 File Offset: 0x0007C473
			public MulOvfUInt16(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F05 RID: 3845
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000F06 RID: 3846
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000283 RID: 643
		public sealed class MulOvfUInt32 : MulOvfInstruction
		{
			// Token: 0x060015C3 RID: 5571 RVA: 0x0007E594 File Offset: 0x0007C794
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869444, XrefRangeEnd = 869447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulOvfInstruction.MulOvfUInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060015C4 RID: 5572 RVA: 0x0007E5FC File Offset: 0x0007C7FC
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MulOvfUInt32()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MulOvfInstruction.MulOvfUInt32>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulOvfInstruction.MulOvfUInt32.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060015C5 RID: 5573 RVA: 0x0007E648 File Offset: 0x0007C848
			// Note: this type is marked as 'beforefieldinit'.
			static MulOvfUInt32()
			{
				Il2CppClassPointerStore<MulOvfInstruction.MulOvfUInt32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MulOvfInstruction>.NativeClassPtr, "MulOvfUInt32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MulOvfInstruction.MulOvfUInt32>.NativeClassPtr);
				MulOvfInstruction.MulOvfUInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulOvfInstruction.MulOvfUInt32>.NativeClassPtr, 100666011);
				MulOvfInstruction.MulOvfUInt32.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulOvfInstruction.MulOvfUInt32>.NativeClassPtr, 100666012);
			}

			// Token: 0x060015C6 RID: 5574 RVA: 0x0007E273 File Offset: 0x0007C473
			public MulOvfUInt32(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F07 RID: 3847
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000F08 RID: 3848
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000284 RID: 644
		public sealed class MulOvfUInt64 : MulOvfInstruction
		{
			// Token: 0x060015C7 RID: 5575 RVA: 0x0007E69C File Offset: 0x0007C89C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869447, XrefRangeEnd = 869450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulOvfInstruction.MulOvfUInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060015C8 RID: 5576 RVA: 0x0007E704 File Offset: 0x0007C904
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MulOvfUInt64()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MulOvfInstruction.MulOvfUInt64>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulOvfInstruction.MulOvfUInt64.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060015C9 RID: 5577 RVA: 0x0007E750 File Offset: 0x0007C950
			// Note: this type is marked as 'beforefieldinit'.
			static MulOvfUInt64()
			{
				Il2CppClassPointerStore<MulOvfInstruction.MulOvfUInt64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MulOvfInstruction>.NativeClassPtr, "MulOvfUInt64");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MulOvfInstruction.MulOvfUInt64>.NativeClassPtr);
				MulOvfInstruction.MulOvfUInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulOvfInstruction.MulOvfUInt64>.NativeClassPtr, 100666013);
				MulOvfInstruction.MulOvfUInt64.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulOvfInstruction.MulOvfUInt64>.NativeClassPtr, 100666014);
			}

			// Token: 0x060015CA RID: 5578 RVA: 0x0007E273 File Offset: 0x0007C473
			public MulOvfUInt64(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F09 RID: 3849
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000F0A RID: 3850
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
