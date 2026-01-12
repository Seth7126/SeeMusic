using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x02000275 RID: 629
	public class MulInstruction : Instruction
	{
		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x06001569 RID: 5481 RVA: 0x0007CFEC File Offset: 0x0007B1EC
		public unsafe override int ConsumedStack
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 503578, RefRangeEnd = 503582, XrefRangeStart = 503578, XrefRangeEnd = 503582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MulInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x0600156A RID: 5482 RVA: 0x0007D048 File Offset: 0x0007B248
		public unsafe override int ProducedStack
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MulInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x0600156B RID: 5483 RVA: 0x0007D0A4 File Offset: 0x0007B2A4
		public unsafe override string InstructionName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869404, XrefRangeEnd = 869406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MulInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600156C RID: 5484 RVA: 0x0007D0FC File Offset: 0x0007B2FC
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MulInstruction()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MulInstruction>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulInstruction.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600156D RID: 5485 RVA: 0x0007D148 File Offset: 0x0007B348
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 869430, RefRangeEnd = 869432, XrefRangeStart = 869406, XrefRangeEnd = 869430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Instruction Create(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulInstruction.NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr3) : null;
			}
		}

		// Token: 0x0600156E RID: 5486 RVA: 0x0007D1A8 File Offset: 0x0007B3A8
		// Note: this type is marked as 'beforefieldinit'.
		static MulInstruction()
		{
			Il2CppClassPointerStore<MulInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "MulInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MulInstruction>.NativeClassPtr);
			MulInstruction.NativeFieldInfoPtr_s_Int16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MulInstruction>.NativeClassPtr, "s_Int16");
			MulInstruction.NativeFieldInfoPtr_s_Int32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MulInstruction>.NativeClassPtr, "s_Int32");
			MulInstruction.NativeFieldInfoPtr_s_Int64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MulInstruction>.NativeClassPtr, "s_Int64");
			MulInstruction.NativeFieldInfoPtr_s_UInt16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MulInstruction>.NativeClassPtr, "s_UInt16");
			MulInstruction.NativeFieldInfoPtr_s_UInt32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MulInstruction>.NativeClassPtr, "s_UInt32");
			MulInstruction.NativeFieldInfoPtr_s_UInt64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MulInstruction>.NativeClassPtr, "s_UInt64");
			MulInstruction.NativeFieldInfoPtr_s_Single = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MulInstruction>.NativeClassPtr, "s_Single");
			MulInstruction.NativeFieldInfoPtr_s_Double = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MulInstruction>.NativeClassPtr, "s_Double");
			MulInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulInstruction>.NativeClassPtr, 100665977);
			MulInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulInstruction>.NativeClassPtr, 100665978);
			MulInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulInstruction>.NativeClassPtr, 100665979);
			MulInstruction.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulInstruction>.NativeClassPtr, 100665980);
			MulInstruction.NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulInstruction>.NativeClassPtr, 100665981);
		}

		// Token: 0x0600156F RID: 5487 RVA: 0x0004AD90 File Offset: 0x00048F90
		public MulInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x06001570 RID: 5488 RVA: 0x0007D2DC File Offset: 0x0007B4DC
		// (set) Token: 0x06001571 RID: 5489 RVA: 0x0007D307 File Offset: 0x0007B507
		public unsafe static Instruction s_Int16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MulInstruction.NativeFieldInfoPtr_s_Int16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MulInstruction.NativeFieldInfoPtr_s_Int16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x06001572 RID: 5490 RVA: 0x0007D31C File Offset: 0x0007B51C
		// (set) Token: 0x06001573 RID: 5491 RVA: 0x0007D347 File Offset: 0x0007B547
		public unsafe static Instruction s_Int32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MulInstruction.NativeFieldInfoPtr_s_Int32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MulInstruction.NativeFieldInfoPtr_s_Int32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x06001574 RID: 5492 RVA: 0x0007D35C File Offset: 0x0007B55C
		// (set) Token: 0x06001575 RID: 5493 RVA: 0x0007D387 File Offset: 0x0007B587
		public unsafe static Instruction s_Int64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MulInstruction.NativeFieldInfoPtr_s_Int64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MulInstruction.NativeFieldInfoPtr_s_Int64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x06001576 RID: 5494 RVA: 0x0007D39C File Offset: 0x0007B59C
		// (set) Token: 0x06001577 RID: 5495 RVA: 0x0007D3C7 File Offset: 0x0007B5C7
		public unsafe static Instruction s_UInt16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MulInstruction.NativeFieldInfoPtr_s_UInt16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MulInstruction.NativeFieldInfoPtr_s_UInt16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x06001578 RID: 5496 RVA: 0x0007D3DC File Offset: 0x0007B5DC
		// (set) Token: 0x06001579 RID: 5497 RVA: 0x0007D407 File Offset: 0x0007B607
		public unsafe static Instruction s_UInt32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MulInstruction.NativeFieldInfoPtr_s_UInt32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MulInstruction.NativeFieldInfoPtr_s_UInt32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x0600157A RID: 5498 RVA: 0x0007D41C File Offset: 0x0007B61C
		// (set) Token: 0x0600157B RID: 5499 RVA: 0x0007D447 File Offset: 0x0007B647
		public unsafe static Instruction s_UInt64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MulInstruction.NativeFieldInfoPtr_s_UInt64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MulInstruction.NativeFieldInfoPtr_s_UInt64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x0600157C RID: 5500 RVA: 0x0007D45C File Offset: 0x0007B65C
		// (set) Token: 0x0600157D RID: 5501 RVA: 0x0007D487 File Offset: 0x0007B687
		public unsafe static Instruction s_Single
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MulInstruction.NativeFieldInfoPtr_s_Single, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MulInstruction.NativeFieldInfoPtr_s_Single, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x0600157E RID: 5502 RVA: 0x0007D49C File Offset: 0x0007B69C
		// (set) Token: 0x0600157F RID: 5503 RVA: 0x0007D4C7 File Offset: 0x0007B6C7
		public unsafe static Instruction s_Double
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MulInstruction.NativeFieldInfoPtr_s_Double, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MulInstruction.NativeFieldInfoPtr_s_Double, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000ED7 RID: 3799
		private static readonly IntPtr NativeFieldInfoPtr_s_Int16;

		// Token: 0x04000ED8 RID: 3800
		private static readonly IntPtr NativeFieldInfoPtr_s_Int32;

		// Token: 0x04000ED9 RID: 3801
		private static readonly IntPtr NativeFieldInfoPtr_s_Int64;

		// Token: 0x04000EDA RID: 3802
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt16;

		// Token: 0x04000EDB RID: 3803
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt32;

		// Token: 0x04000EDC RID: 3804
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt64;

		// Token: 0x04000EDD RID: 3805
		private static readonly IntPtr NativeFieldInfoPtr_s_Single;

		// Token: 0x04000EDE RID: 3806
		private static readonly IntPtr NativeFieldInfoPtr_s_Double;

		// Token: 0x04000EDF RID: 3807
		private static readonly IntPtr NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04000EE0 RID: 3808
		private static readonly IntPtr NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04000EE1 RID: 3809
		private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;

		// Token: 0x04000EE2 RID: 3810
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000EE3 RID: 3811
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0;

		// Token: 0x02000276 RID: 630
		public sealed class MulInt16 : MulInstruction
		{
			// Token: 0x06001580 RID: 5504 RVA: 0x0007D4DC File Offset: 0x0007B6DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869388, XrefRangeEnd = 869390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulInstruction.MulInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001581 RID: 5505 RVA: 0x0007D544 File Offset: 0x0007B744
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MulInt16()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MulInstruction.MulInt16>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulInstruction.MulInt16.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001582 RID: 5506 RVA: 0x0007D590 File Offset: 0x0007B790
			// Note: this type is marked as 'beforefieldinit'.
			static MulInt16()
			{
				Il2CppClassPointerStore<MulInstruction.MulInt16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MulInstruction>.NativeClassPtr, "MulInt16");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MulInstruction.MulInt16>.NativeClassPtr);
				MulInstruction.MulInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulInstruction.MulInt16>.NativeClassPtr, 100665982);
				MulInstruction.MulInt16.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulInstruction.MulInt16>.NativeClassPtr, 100665983);
			}

			// Token: 0x06001583 RID: 5507 RVA: 0x0007D5E3 File Offset: 0x0007B7E3
			public MulInt16(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000EE4 RID: 3812
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000EE5 RID: 3813
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000277 RID: 631
		public sealed class MulInt32 : MulInstruction
		{
			// Token: 0x06001584 RID: 5508 RVA: 0x0007D5EC File Offset: 0x0007B7EC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869390, XrefRangeEnd = 869392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulInstruction.MulInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001585 RID: 5509 RVA: 0x0007D654 File Offset: 0x0007B854
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MulInt32()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MulInstruction.MulInt32>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulInstruction.MulInt32.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001586 RID: 5510 RVA: 0x0007D6A0 File Offset: 0x0007B8A0
			// Note: this type is marked as 'beforefieldinit'.
			static MulInt32()
			{
				Il2CppClassPointerStore<MulInstruction.MulInt32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MulInstruction>.NativeClassPtr, "MulInt32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MulInstruction.MulInt32>.NativeClassPtr);
				MulInstruction.MulInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulInstruction.MulInt32>.NativeClassPtr, 100665984);
				MulInstruction.MulInt32.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulInstruction.MulInt32>.NativeClassPtr, 100665985);
			}

			// Token: 0x06001587 RID: 5511 RVA: 0x0007D5E3 File Offset: 0x0007B7E3
			public MulInt32(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000EE6 RID: 3814
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000EE7 RID: 3815
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000278 RID: 632
		public sealed class MulInt64 : MulInstruction
		{
			// Token: 0x06001588 RID: 5512 RVA: 0x0007D6F4 File Offset: 0x0007B8F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869392, XrefRangeEnd = 869394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulInstruction.MulInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001589 RID: 5513 RVA: 0x0007D75C File Offset: 0x0007B95C
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MulInt64()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MulInstruction.MulInt64>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulInstruction.MulInt64.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600158A RID: 5514 RVA: 0x0007D7A8 File Offset: 0x0007B9A8
			// Note: this type is marked as 'beforefieldinit'.
			static MulInt64()
			{
				Il2CppClassPointerStore<MulInstruction.MulInt64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MulInstruction>.NativeClassPtr, "MulInt64");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MulInstruction.MulInt64>.NativeClassPtr);
				MulInstruction.MulInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulInstruction.MulInt64>.NativeClassPtr, 100665986);
				MulInstruction.MulInt64.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulInstruction.MulInt64>.NativeClassPtr, 100665987);
			}

			// Token: 0x0600158B RID: 5515 RVA: 0x0007D5E3 File Offset: 0x0007B7E3
			public MulInt64(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000EE8 RID: 3816
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000EE9 RID: 3817
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000279 RID: 633
		public sealed class MulUInt16 : MulInstruction
		{
			// Token: 0x0600158C RID: 5516 RVA: 0x0007D7FC File Offset: 0x0007B9FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869394, XrefRangeEnd = 869396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulInstruction.MulUInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600158D RID: 5517 RVA: 0x0007D864 File Offset: 0x0007BA64
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MulUInt16()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MulInstruction.MulUInt16>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulInstruction.MulUInt16.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600158E RID: 5518 RVA: 0x0007D8B0 File Offset: 0x0007BAB0
			// Note: this type is marked as 'beforefieldinit'.
			static MulUInt16()
			{
				Il2CppClassPointerStore<MulInstruction.MulUInt16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MulInstruction>.NativeClassPtr, "MulUInt16");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MulInstruction.MulUInt16>.NativeClassPtr);
				MulInstruction.MulUInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulInstruction.MulUInt16>.NativeClassPtr, 100665988);
				MulInstruction.MulUInt16.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulInstruction.MulUInt16>.NativeClassPtr, 100665989);
			}

			// Token: 0x0600158F RID: 5519 RVA: 0x0007D5E3 File Offset: 0x0007B7E3
			public MulUInt16(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000EEA RID: 3818
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000EEB RID: 3819
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200027A RID: 634
		public sealed class MulUInt32 : MulInstruction
		{
			// Token: 0x06001590 RID: 5520 RVA: 0x0007D904 File Offset: 0x0007BB04
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869396, XrefRangeEnd = 869398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulInstruction.MulUInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001591 RID: 5521 RVA: 0x0007D96C File Offset: 0x0007BB6C
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MulUInt32()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MulInstruction.MulUInt32>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulInstruction.MulUInt32.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001592 RID: 5522 RVA: 0x0007D9B8 File Offset: 0x0007BBB8
			// Note: this type is marked as 'beforefieldinit'.
			static MulUInt32()
			{
				Il2CppClassPointerStore<MulInstruction.MulUInt32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MulInstruction>.NativeClassPtr, "MulUInt32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MulInstruction.MulUInt32>.NativeClassPtr);
				MulInstruction.MulUInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulInstruction.MulUInt32>.NativeClassPtr, 100665990);
				MulInstruction.MulUInt32.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulInstruction.MulUInt32>.NativeClassPtr, 100665991);
			}

			// Token: 0x06001593 RID: 5523 RVA: 0x0007D5E3 File Offset: 0x0007B7E3
			public MulUInt32(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000EEC RID: 3820
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000EED RID: 3821
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200027B RID: 635
		public sealed class MulUInt64 : MulInstruction
		{
			// Token: 0x06001594 RID: 5524 RVA: 0x0007DA0C File Offset: 0x0007BC0C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869398, XrefRangeEnd = 869400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulInstruction.MulUInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001595 RID: 5525 RVA: 0x0007DA74 File Offset: 0x0007BC74
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MulUInt64()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MulInstruction.MulUInt64>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulInstruction.MulUInt64.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001596 RID: 5526 RVA: 0x0007DAC0 File Offset: 0x0007BCC0
			// Note: this type is marked as 'beforefieldinit'.
			static MulUInt64()
			{
				Il2CppClassPointerStore<MulInstruction.MulUInt64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MulInstruction>.NativeClassPtr, "MulUInt64");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MulInstruction.MulUInt64>.NativeClassPtr);
				MulInstruction.MulUInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulInstruction.MulUInt64>.NativeClassPtr, 100665992);
				MulInstruction.MulUInt64.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulInstruction.MulUInt64>.NativeClassPtr, 100665993);
			}

			// Token: 0x06001597 RID: 5527 RVA: 0x0007D5E3 File Offset: 0x0007B7E3
			public MulUInt64(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000EEE RID: 3822
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000EEF RID: 3823
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200027C RID: 636
		public sealed class MulSingle : MulInstruction
		{
			// Token: 0x06001598 RID: 5528 RVA: 0x0007DB14 File Offset: 0x0007BD14
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869400, XrefRangeEnd = 869402, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulInstruction.MulSingle.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001599 RID: 5529 RVA: 0x0007DB7C File Offset: 0x0007BD7C
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MulSingle()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MulInstruction.MulSingle>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulInstruction.MulSingle.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600159A RID: 5530 RVA: 0x0007DBC8 File Offset: 0x0007BDC8
			// Note: this type is marked as 'beforefieldinit'.
			static MulSingle()
			{
				Il2CppClassPointerStore<MulInstruction.MulSingle>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MulInstruction>.NativeClassPtr, "MulSingle");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MulInstruction.MulSingle>.NativeClassPtr);
				MulInstruction.MulSingle.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulInstruction.MulSingle>.NativeClassPtr, 100665994);
				MulInstruction.MulSingle.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulInstruction.MulSingle>.NativeClassPtr, 100665995);
			}

			// Token: 0x0600159B RID: 5531 RVA: 0x0007D5E3 File Offset: 0x0007B7E3
			public MulSingle(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000EF0 RID: 3824
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000EF1 RID: 3825
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200027D RID: 637
		public sealed class MulDouble : MulInstruction
		{
			// Token: 0x0600159C RID: 5532 RVA: 0x0007DC1C File Offset: 0x0007BE1C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869402, XrefRangeEnd = 869404, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulInstruction.MulDouble.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600159D RID: 5533 RVA: 0x0007DC84 File Offset: 0x0007BE84
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MulDouble()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MulInstruction.MulDouble>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MulInstruction.MulDouble.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600159E RID: 5534 RVA: 0x0007DCD0 File Offset: 0x0007BED0
			// Note: this type is marked as 'beforefieldinit'.
			static MulDouble()
			{
				Il2CppClassPointerStore<MulInstruction.MulDouble>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MulInstruction>.NativeClassPtr, "MulDouble");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MulInstruction.MulDouble>.NativeClassPtr);
				MulInstruction.MulDouble.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulInstruction.MulDouble>.NativeClassPtr, 100665996);
				MulInstruction.MulDouble.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MulInstruction.MulDouble>.NativeClassPtr, 100665997);
			}

			// Token: 0x0600159F RID: 5535 RVA: 0x0007D5E3 File Offset: 0x0007B7E3
			public MulDouble(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000EF2 RID: 3826
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000EF3 RID: 3827
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
