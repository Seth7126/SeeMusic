using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x0200016F RID: 367
	public class DecrementInstruction : Instruction
	{
		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06000DCC RID: 3532 RVA: 0x000534A8 File Offset: 0x000516A8
		public unsafe override int ConsumedStack
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DecrementInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x06000DCD RID: 3533 RVA: 0x00053504 File Offset: 0x00051704
		public unsafe override int ProducedStack
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DecrementInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x06000DCE RID: 3534 RVA: 0x00053560 File Offset: 0x00051760
		public unsafe override string InstructionName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861727, XrefRangeEnd = 861729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DecrementInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000DCF RID: 3535 RVA: 0x000535B8 File Offset: 0x000517B8
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DecrementInstruction()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecrementInstruction>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecrementInstruction.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000DD0 RID: 3536 RVA: 0x00053604 File Offset: 0x00051804
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 861753, RefRangeEnd = 861754, XrefRangeStart = 861729, XrefRangeEnd = 861753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Instruction Create(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecrementInstruction.NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr3) : null;
			}
		}

		// Token: 0x06000DD1 RID: 3537 RVA: 0x00053664 File Offset: 0x00051864
		// Note: this type is marked as 'beforefieldinit'.
		static DecrementInstruction()
		{
			Il2CppClassPointerStore<DecrementInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "DecrementInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecrementInstruction>.NativeClassPtr);
			DecrementInstruction.NativeFieldInfoPtr_s_Int16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecrementInstruction>.NativeClassPtr, "s_Int16");
			DecrementInstruction.NativeFieldInfoPtr_s_Int32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecrementInstruction>.NativeClassPtr, "s_Int32");
			DecrementInstruction.NativeFieldInfoPtr_s_Int64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecrementInstruction>.NativeClassPtr, "s_Int64");
			DecrementInstruction.NativeFieldInfoPtr_s_UInt16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecrementInstruction>.NativeClassPtr, "s_UInt16");
			DecrementInstruction.NativeFieldInfoPtr_s_UInt32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecrementInstruction>.NativeClassPtr, "s_UInt32");
			DecrementInstruction.NativeFieldInfoPtr_s_UInt64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecrementInstruction>.NativeClassPtr, "s_UInt64");
			DecrementInstruction.NativeFieldInfoPtr_s_Single = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecrementInstruction>.NativeClassPtr, "s_Single");
			DecrementInstruction.NativeFieldInfoPtr_s_Double = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecrementInstruction>.NativeClassPtr, "s_Double");
			DecrementInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecrementInstruction>.NativeClassPtr, 100665129);
			DecrementInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecrementInstruction>.NativeClassPtr, 100665130);
			DecrementInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecrementInstruction>.NativeClassPtr, 100665131);
			DecrementInstruction.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecrementInstruction>.NativeClassPtr, 100665132);
			DecrementInstruction.NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecrementInstruction>.NativeClassPtr, 100665133);
		}

		// Token: 0x06000DD2 RID: 3538 RVA: 0x0004AD90 File Offset: 0x00048F90
		public DecrementInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06000DD3 RID: 3539 RVA: 0x00053798 File Offset: 0x00051998
		// (set) Token: 0x06000DD4 RID: 3540 RVA: 0x000537C3 File Offset: 0x000519C3
		public unsafe static Instruction s_Int16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DecrementInstruction.NativeFieldInfoPtr_s_Int16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DecrementInstruction.NativeFieldInfoPtr_s_Int16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06000DD5 RID: 3541 RVA: 0x000537D8 File Offset: 0x000519D8
		// (set) Token: 0x06000DD6 RID: 3542 RVA: 0x00053803 File Offset: 0x00051A03
		public unsafe static Instruction s_Int32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DecrementInstruction.NativeFieldInfoPtr_s_Int32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DecrementInstruction.NativeFieldInfoPtr_s_Int32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06000DD7 RID: 3543 RVA: 0x00053818 File Offset: 0x00051A18
		// (set) Token: 0x06000DD8 RID: 3544 RVA: 0x00053843 File Offset: 0x00051A43
		public unsafe static Instruction s_Int64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DecrementInstruction.NativeFieldInfoPtr_s_Int64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DecrementInstruction.NativeFieldInfoPtr_s_Int64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06000DD9 RID: 3545 RVA: 0x00053858 File Offset: 0x00051A58
		// (set) Token: 0x06000DDA RID: 3546 RVA: 0x00053883 File Offset: 0x00051A83
		public unsafe static Instruction s_UInt16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DecrementInstruction.NativeFieldInfoPtr_s_UInt16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DecrementInstruction.NativeFieldInfoPtr_s_UInt16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06000DDB RID: 3547 RVA: 0x00053898 File Offset: 0x00051A98
		// (set) Token: 0x06000DDC RID: 3548 RVA: 0x000538C3 File Offset: 0x00051AC3
		public unsafe static Instruction s_UInt32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DecrementInstruction.NativeFieldInfoPtr_s_UInt32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DecrementInstruction.NativeFieldInfoPtr_s_UInt32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06000DDD RID: 3549 RVA: 0x000538D8 File Offset: 0x00051AD8
		// (set) Token: 0x06000DDE RID: 3550 RVA: 0x00053903 File Offset: 0x00051B03
		public unsafe static Instruction s_UInt64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DecrementInstruction.NativeFieldInfoPtr_s_UInt64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DecrementInstruction.NativeFieldInfoPtr_s_UInt64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06000DDF RID: 3551 RVA: 0x00053918 File Offset: 0x00051B18
		// (set) Token: 0x06000DE0 RID: 3552 RVA: 0x00053943 File Offset: 0x00051B43
		public unsafe static Instruction s_Single
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DecrementInstruction.NativeFieldInfoPtr_s_Single, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DecrementInstruction.NativeFieldInfoPtr_s_Single, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06000DE1 RID: 3553 RVA: 0x00053958 File Offset: 0x00051B58
		// (set) Token: 0x06000DE2 RID: 3554 RVA: 0x00053983 File Offset: 0x00051B83
		public unsafe static Instruction s_Double
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DecrementInstruction.NativeFieldInfoPtr_s_Double, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DecrementInstruction.NativeFieldInfoPtr_s_Double, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040009FE RID: 2558
		private static readonly IntPtr NativeFieldInfoPtr_s_Int16;

		// Token: 0x040009FF RID: 2559
		private static readonly IntPtr NativeFieldInfoPtr_s_Int32;

		// Token: 0x04000A00 RID: 2560
		private static readonly IntPtr NativeFieldInfoPtr_s_Int64;

		// Token: 0x04000A01 RID: 2561
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt16;

		// Token: 0x04000A02 RID: 2562
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt32;

		// Token: 0x04000A03 RID: 2563
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt64;

		// Token: 0x04000A04 RID: 2564
		private static readonly IntPtr NativeFieldInfoPtr_s_Single;

		// Token: 0x04000A05 RID: 2565
		private static readonly IntPtr NativeFieldInfoPtr_s_Double;

		// Token: 0x04000A06 RID: 2566
		private static readonly IntPtr NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04000A07 RID: 2567
		private static readonly IntPtr NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04000A08 RID: 2568
		private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;

		// Token: 0x04000A09 RID: 2569
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000A0A RID: 2570
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0;

		// Token: 0x02000170 RID: 368
		public sealed class DecrementInt16 : DecrementInstruction
		{
			// Token: 0x06000DE3 RID: 3555 RVA: 0x00053998 File Offset: 0x00051B98
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861672, XrefRangeEnd = 861677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecrementInstruction.DecrementInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000DE4 RID: 3556 RVA: 0x00053A00 File Offset: 0x00051C00
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DecrementInt16()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecrementInstruction.DecrementInt16>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecrementInstruction.DecrementInt16.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000DE5 RID: 3557 RVA: 0x00053A4C File Offset: 0x00051C4C
			// Note: this type is marked as 'beforefieldinit'.
			static DecrementInt16()
			{
				Il2CppClassPointerStore<DecrementInstruction.DecrementInt16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DecrementInstruction>.NativeClassPtr, "DecrementInt16");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecrementInstruction.DecrementInt16>.NativeClassPtr);
				DecrementInstruction.DecrementInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecrementInstruction.DecrementInt16>.NativeClassPtr, 100665134);
				DecrementInstruction.DecrementInt16.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecrementInstruction.DecrementInt16>.NativeClassPtr, 100665135);
			}

			// Token: 0x06000DE6 RID: 3558 RVA: 0x00053A9F File Offset: 0x00051C9F
			public DecrementInt16(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000A0B RID: 2571
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000A0C RID: 2572
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000171 RID: 369
		public sealed class DecrementInt32 : DecrementInstruction
		{
			// Token: 0x06000DE7 RID: 3559 RVA: 0x00053AA8 File Offset: 0x00051CA8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861677, XrefRangeEnd = 861682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecrementInstruction.DecrementInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000DE8 RID: 3560 RVA: 0x00053B10 File Offset: 0x00051D10
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DecrementInt32()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecrementInstruction.DecrementInt32>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecrementInstruction.DecrementInt32.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000DE9 RID: 3561 RVA: 0x00053B5C File Offset: 0x00051D5C
			// Note: this type is marked as 'beforefieldinit'.
			static DecrementInt32()
			{
				Il2CppClassPointerStore<DecrementInstruction.DecrementInt32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DecrementInstruction>.NativeClassPtr, "DecrementInt32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecrementInstruction.DecrementInt32>.NativeClassPtr);
				DecrementInstruction.DecrementInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecrementInstruction.DecrementInt32>.NativeClassPtr, 100665136);
				DecrementInstruction.DecrementInt32.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecrementInstruction.DecrementInt32>.NativeClassPtr, 100665137);
			}

			// Token: 0x06000DEA RID: 3562 RVA: 0x00053A9F File Offset: 0x00051C9F
			public DecrementInt32(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000A0D RID: 2573
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000A0E RID: 2574
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000172 RID: 370
		public sealed class DecrementInt64 : DecrementInstruction
		{
			// Token: 0x06000DEB RID: 3563 RVA: 0x00053BB0 File Offset: 0x00051DB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861682, XrefRangeEnd = 861690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecrementInstruction.DecrementInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000DEC RID: 3564 RVA: 0x00053C18 File Offset: 0x00051E18
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DecrementInt64()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecrementInstruction.DecrementInt64>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecrementInstruction.DecrementInt64.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000DED RID: 3565 RVA: 0x00053C64 File Offset: 0x00051E64
			// Note: this type is marked as 'beforefieldinit'.
			static DecrementInt64()
			{
				Il2CppClassPointerStore<DecrementInstruction.DecrementInt64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DecrementInstruction>.NativeClassPtr, "DecrementInt64");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecrementInstruction.DecrementInt64>.NativeClassPtr);
				DecrementInstruction.DecrementInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecrementInstruction.DecrementInt64>.NativeClassPtr, 100665138);
				DecrementInstruction.DecrementInt64.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecrementInstruction.DecrementInt64>.NativeClassPtr, 100665139);
			}

			// Token: 0x06000DEE RID: 3566 RVA: 0x00053A9F File Offset: 0x00051C9F
			public DecrementInt64(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000A0F RID: 2575
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000A10 RID: 2576
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000173 RID: 371
		public sealed class DecrementUInt16 : DecrementInstruction
		{
			// Token: 0x06000DEF RID: 3567 RVA: 0x00053CB8 File Offset: 0x00051EB8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861690, XrefRangeEnd = 861695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecrementInstruction.DecrementUInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000DF0 RID: 3568 RVA: 0x00053D20 File Offset: 0x00051F20
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DecrementUInt16()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecrementInstruction.DecrementUInt16>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecrementInstruction.DecrementUInt16.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000DF1 RID: 3569 RVA: 0x00053D6C File Offset: 0x00051F6C
			// Note: this type is marked as 'beforefieldinit'.
			static DecrementUInt16()
			{
				Il2CppClassPointerStore<DecrementInstruction.DecrementUInt16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DecrementInstruction>.NativeClassPtr, "DecrementUInt16");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecrementInstruction.DecrementUInt16>.NativeClassPtr);
				DecrementInstruction.DecrementUInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecrementInstruction.DecrementUInt16>.NativeClassPtr, 100665140);
				DecrementInstruction.DecrementUInt16.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecrementInstruction.DecrementUInt16>.NativeClassPtr, 100665141);
			}

			// Token: 0x06000DF2 RID: 3570 RVA: 0x00053A9F File Offset: 0x00051C9F
			public DecrementUInt16(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000A11 RID: 2577
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000A12 RID: 2578
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000174 RID: 372
		public sealed class DecrementUInt32 : DecrementInstruction
		{
			// Token: 0x06000DF3 RID: 3571 RVA: 0x00053DC0 File Offset: 0x00051FC0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861695, XrefRangeEnd = 861703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecrementInstruction.DecrementUInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000DF4 RID: 3572 RVA: 0x00053E28 File Offset: 0x00052028
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DecrementUInt32()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecrementInstruction.DecrementUInt32>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecrementInstruction.DecrementUInt32.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000DF5 RID: 3573 RVA: 0x00053E74 File Offset: 0x00052074
			// Note: this type is marked as 'beforefieldinit'.
			static DecrementUInt32()
			{
				Il2CppClassPointerStore<DecrementInstruction.DecrementUInt32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DecrementInstruction>.NativeClassPtr, "DecrementUInt32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecrementInstruction.DecrementUInt32>.NativeClassPtr);
				DecrementInstruction.DecrementUInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecrementInstruction.DecrementUInt32>.NativeClassPtr, 100665142);
				DecrementInstruction.DecrementUInt32.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecrementInstruction.DecrementUInt32>.NativeClassPtr, 100665143);
			}

			// Token: 0x06000DF6 RID: 3574 RVA: 0x00053A9F File Offset: 0x00051C9F
			public DecrementUInt32(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000A13 RID: 2579
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000A14 RID: 2580
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000175 RID: 373
		public sealed class DecrementUInt64 : DecrementInstruction
		{
			// Token: 0x06000DF7 RID: 3575 RVA: 0x00053EC8 File Offset: 0x000520C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861703, XrefRangeEnd = 861711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecrementInstruction.DecrementUInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000DF8 RID: 3576 RVA: 0x00053F30 File Offset: 0x00052130
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DecrementUInt64()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecrementInstruction.DecrementUInt64>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecrementInstruction.DecrementUInt64.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000DF9 RID: 3577 RVA: 0x00053F7C File Offset: 0x0005217C
			// Note: this type is marked as 'beforefieldinit'.
			static DecrementUInt64()
			{
				Il2CppClassPointerStore<DecrementInstruction.DecrementUInt64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DecrementInstruction>.NativeClassPtr, "DecrementUInt64");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecrementInstruction.DecrementUInt64>.NativeClassPtr);
				DecrementInstruction.DecrementUInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecrementInstruction.DecrementUInt64>.NativeClassPtr, 100665144);
				DecrementInstruction.DecrementUInt64.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecrementInstruction.DecrementUInt64>.NativeClassPtr, 100665145);
			}

			// Token: 0x06000DFA RID: 3578 RVA: 0x00053A9F File Offset: 0x00051C9F
			public DecrementUInt64(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000A15 RID: 2581
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000A16 RID: 2582
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000176 RID: 374
		public sealed class DecrementSingle : DecrementInstruction
		{
			// Token: 0x06000DFB RID: 3579 RVA: 0x00053FD0 File Offset: 0x000521D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861711, XrefRangeEnd = 861719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecrementInstruction.DecrementSingle.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000DFC RID: 3580 RVA: 0x00054038 File Offset: 0x00052238
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DecrementSingle()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecrementInstruction.DecrementSingle>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecrementInstruction.DecrementSingle.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000DFD RID: 3581 RVA: 0x00054084 File Offset: 0x00052284
			// Note: this type is marked as 'beforefieldinit'.
			static DecrementSingle()
			{
				Il2CppClassPointerStore<DecrementInstruction.DecrementSingle>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DecrementInstruction>.NativeClassPtr, "DecrementSingle");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecrementInstruction.DecrementSingle>.NativeClassPtr);
				DecrementInstruction.DecrementSingle.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecrementInstruction.DecrementSingle>.NativeClassPtr, 100665146);
				DecrementInstruction.DecrementSingle.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecrementInstruction.DecrementSingle>.NativeClassPtr, 100665147);
			}

			// Token: 0x06000DFE RID: 3582 RVA: 0x00053A9F File Offset: 0x00051C9F
			public DecrementSingle(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000A17 RID: 2583
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000A18 RID: 2584
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000177 RID: 375
		public sealed class DecrementDouble : DecrementInstruction
		{
			// Token: 0x06000DFF RID: 3583 RVA: 0x000540D8 File Offset: 0x000522D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861719, XrefRangeEnd = 861727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecrementInstruction.DecrementDouble.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000E00 RID: 3584 RVA: 0x00054140 File Offset: 0x00052340
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DecrementDouble()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecrementInstruction.DecrementDouble>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecrementInstruction.DecrementDouble.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E01 RID: 3585 RVA: 0x0005418C File Offset: 0x0005238C
			// Note: this type is marked as 'beforefieldinit'.
			static DecrementDouble()
			{
				Il2CppClassPointerStore<DecrementInstruction.DecrementDouble>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DecrementInstruction>.NativeClassPtr, "DecrementDouble");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecrementInstruction.DecrementDouble>.NativeClassPtr);
				DecrementInstruction.DecrementDouble.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecrementInstruction.DecrementDouble>.NativeClassPtr, 100665148);
				DecrementInstruction.DecrementDouble.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecrementInstruction.DecrementDouble>.NativeClassPtr, 100665149);
			}

			// Token: 0x06000E02 RID: 3586 RVA: 0x00053A9F File Offset: 0x00051C9F
			public DecrementDouble(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000A19 RID: 2585
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000A1A RID: 2586
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
