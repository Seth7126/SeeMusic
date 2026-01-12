using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x0200026C RID: 620
	public class ModuloInstruction : Instruction
	{
		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x06001532 RID: 5426 RVA: 0x0007C2B4 File Offset: 0x0007A4B4
		public unsafe override int ConsumedStack
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 503578, RefRangeEnd = 503582, XrefRangeStart = 503578, XrefRangeEnd = 503582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ModuloInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x06001533 RID: 5427 RVA: 0x0007C310 File Offset: 0x0007A510
		public unsafe override int ProducedStack
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ModuloInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x06001534 RID: 5428 RVA: 0x0007C36C File Offset: 0x0007A56C
		public unsafe override string InstructionName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869360, XrefRangeEnd = 869362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ModuloInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001535 RID: 5429 RVA: 0x0007C3C4 File Offset: 0x0007A5C4
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ModuloInstruction()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ModuloInstruction>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuloInstruction.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001536 RID: 5430 RVA: 0x0007C410 File Offset: 0x0007A610
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 869386, RefRangeEnd = 869388, XrefRangeStart = 869362, XrefRangeEnd = 869386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Instruction Create(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuloInstruction.NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr3) : null;
			}
		}

		// Token: 0x06001537 RID: 5431 RVA: 0x0007C470 File Offset: 0x0007A670
		// Note: this type is marked as 'beforefieldinit'.
		static ModuloInstruction()
		{
			Il2CppClassPointerStore<ModuloInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "ModuloInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ModuloInstruction>.NativeClassPtr);
			ModuloInstruction.NativeFieldInfoPtr_s_Int16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModuloInstruction>.NativeClassPtr, "s_Int16");
			ModuloInstruction.NativeFieldInfoPtr_s_Int32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModuloInstruction>.NativeClassPtr, "s_Int32");
			ModuloInstruction.NativeFieldInfoPtr_s_Int64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModuloInstruction>.NativeClassPtr, "s_Int64");
			ModuloInstruction.NativeFieldInfoPtr_s_UInt16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModuloInstruction>.NativeClassPtr, "s_UInt16");
			ModuloInstruction.NativeFieldInfoPtr_s_UInt32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModuloInstruction>.NativeClassPtr, "s_UInt32");
			ModuloInstruction.NativeFieldInfoPtr_s_UInt64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModuloInstruction>.NativeClassPtr, "s_UInt64");
			ModuloInstruction.NativeFieldInfoPtr_s_Single = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModuloInstruction>.NativeClassPtr, "s_Single");
			ModuloInstruction.NativeFieldInfoPtr_s_Double = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModuloInstruction>.NativeClassPtr, "s_Double");
			ModuloInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuloInstruction>.NativeClassPtr, 100665956);
			ModuloInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuloInstruction>.NativeClassPtr, 100665957);
			ModuloInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuloInstruction>.NativeClassPtr, 100665958);
			ModuloInstruction.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuloInstruction>.NativeClassPtr, 100665959);
			ModuloInstruction.NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuloInstruction>.NativeClassPtr, 100665960);
		}

		// Token: 0x06001538 RID: 5432 RVA: 0x0004AD90 File Offset: 0x00048F90
		public ModuloInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x06001539 RID: 5433 RVA: 0x0007C5A4 File Offset: 0x0007A7A4
		// (set) Token: 0x0600153A RID: 5434 RVA: 0x0007C5CF File Offset: 0x0007A7CF
		public unsafe static Instruction s_Int16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ModuloInstruction.NativeFieldInfoPtr_s_Int16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ModuloInstruction.NativeFieldInfoPtr_s_Int16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x0600153B RID: 5435 RVA: 0x0007C5E4 File Offset: 0x0007A7E4
		// (set) Token: 0x0600153C RID: 5436 RVA: 0x0007C60F File Offset: 0x0007A80F
		public unsafe static Instruction s_Int32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ModuloInstruction.NativeFieldInfoPtr_s_Int32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ModuloInstruction.NativeFieldInfoPtr_s_Int32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x0600153D RID: 5437 RVA: 0x0007C624 File Offset: 0x0007A824
		// (set) Token: 0x0600153E RID: 5438 RVA: 0x0007C64F File Offset: 0x0007A84F
		public unsafe static Instruction s_Int64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ModuloInstruction.NativeFieldInfoPtr_s_Int64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ModuloInstruction.NativeFieldInfoPtr_s_Int64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x0600153F RID: 5439 RVA: 0x0007C664 File Offset: 0x0007A864
		// (set) Token: 0x06001540 RID: 5440 RVA: 0x0007C68F File Offset: 0x0007A88F
		public unsafe static Instruction s_UInt16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ModuloInstruction.NativeFieldInfoPtr_s_UInt16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ModuloInstruction.NativeFieldInfoPtr_s_UInt16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x06001541 RID: 5441 RVA: 0x0007C6A4 File Offset: 0x0007A8A4
		// (set) Token: 0x06001542 RID: 5442 RVA: 0x0007C6CF File Offset: 0x0007A8CF
		public unsafe static Instruction s_UInt32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ModuloInstruction.NativeFieldInfoPtr_s_UInt32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ModuloInstruction.NativeFieldInfoPtr_s_UInt32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x06001543 RID: 5443 RVA: 0x0007C6E4 File Offset: 0x0007A8E4
		// (set) Token: 0x06001544 RID: 5444 RVA: 0x0007C70F File Offset: 0x0007A90F
		public unsafe static Instruction s_UInt64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ModuloInstruction.NativeFieldInfoPtr_s_UInt64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ModuloInstruction.NativeFieldInfoPtr_s_UInt64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x06001545 RID: 5445 RVA: 0x0007C724 File Offset: 0x0007A924
		// (set) Token: 0x06001546 RID: 5446 RVA: 0x0007C74F File Offset: 0x0007A94F
		public unsafe static Instruction s_Single
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ModuloInstruction.NativeFieldInfoPtr_s_Single, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ModuloInstruction.NativeFieldInfoPtr_s_Single, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x06001547 RID: 5447 RVA: 0x0007C764 File Offset: 0x0007A964
		// (set) Token: 0x06001548 RID: 5448 RVA: 0x0007C78F File Offset: 0x0007A98F
		public unsafe static Instruction s_Double
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ModuloInstruction.NativeFieldInfoPtr_s_Double, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ModuloInstruction.NativeFieldInfoPtr_s_Double, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000EBA RID: 3770
		private static readonly IntPtr NativeFieldInfoPtr_s_Int16;

		// Token: 0x04000EBB RID: 3771
		private static readonly IntPtr NativeFieldInfoPtr_s_Int32;

		// Token: 0x04000EBC RID: 3772
		private static readonly IntPtr NativeFieldInfoPtr_s_Int64;

		// Token: 0x04000EBD RID: 3773
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt16;

		// Token: 0x04000EBE RID: 3774
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt32;

		// Token: 0x04000EBF RID: 3775
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt64;

		// Token: 0x04000EC0 RID: 3776
		private static readonly IntPtr NativeFieldInfoPtr_s_Single;

		// Token: 0x04000EC1 RID: 3777
		private static readonly IntPtr NativeFieldInfoPtr_s_Double;

		// Token: 0x04000EC2 RID: 3778
		private static readonly IntPtr NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04000EC3 RID: 3779
		private static readonly IntPtr NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04000EC4 RID: 3780
		private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;

		// Token: 0x04000EC5 RID: 3781
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000EC6 RID: 3782
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0;

		// Token: 0x0200026D RID: 621
		public sealed class ModuloInt16 : ModuloInstruction
		{
			// Token: 0x06001549 RID: 5449 RVA: 0x0007C7A4 File Offset: 0x0007A9A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869344, XrefRangeEnd = 869346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuloInstruction.ModuloInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600154A RID: 5450 RVA: 0x0007C80C File Offset: 0x0007AA0C
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ModuloInt16()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ModuloInstruction.ModuloInt16>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuloInstruction.ModuloInt16.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600154B RID: 5451 RVA: 0x0007C858 File Offset: 0x0007AA58
			// Note: this type is marked as 'beforefieldinit'.
			static ModuloInt16()
			{
				Il2CppClassPointerStore<ModuloInstruction.ModuloInt16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ModuloInstruction>.NativeClassPtr, "ModuloInt16");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ModuloInstruction.ModuloInt16>.NativeClassPtr);
				ModuloInstruction.ModuloInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuloInstruction.ModuloInt16>.NativeClassPtr, 100665961);
				ModuloInstruction.ModuloInt16.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuloInstruction.ModuloInt16>.NativeClassPtr, 100665962);
			}

			// Token: 0x0600154C RID: 5452 RVA: 0x0007C8AB File Offset: 0x0007AAAB
			public ModuloInt16(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000EC7 RID: 3783
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000EC8 RID: 3784
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200026E RID: 622
		public sealed class ModuloInt32 : ModuloInstruction
		{
			// Token: 0x0600154D RID: 5453 RVA: 0x0007C8B4 File Offset: 0x0007AAB4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869346, XrefRangeEnd = 869348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuloInstruction.ModuloInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600154E RID: 5454 RVA: 0x0007C91C File Offset: 0x0007AB1C
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ModuloInt32()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ModuloInstruction.ModuloInt32>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuloInstruction.ModuloInt32.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600154F RID: 5455 RVA: 0x0007C968 File Offset: 0x0007AB68
			// Note: this type is marked as 'beforefieldinit'.
			static ModuloInt32()
			{
				Il2CppClassPointerStore<ModuloInstruction.ModuloInt32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ModuloInstruction>.NativeClassPtr, "ModuloInt32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ModuloInstruction.ModuloInt32>.NativeClassPtr);
				ModuloInstruction.ModuloInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuloInstruction.ModuloInt32>.NativeClassPtr, 100665963);
				ModuloInstruction.ModuloInt32.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuloInstruction.ModuloInt32>.NativeClassPtr, 100665964);
			}

			// Token: 0x06001550 RID: 5456 RVA: 0x0007C8AB File Offset: 0x0007AAAB
			public ModuloInt32(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000EC9 RID: 3785
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000ECA RID: 3786
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200026F RID: 623
		public sealed class ModuloInt64 : ModuloInstruction
		{
			// Token: 0x06001551 RID: 5457 RVA: 0x0007C9BC File Offset: 0x0007ABBC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869348, XrefRangeEnd = 869350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuloInstruction.ModuloInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001552 RID: 5458 RVA: 0x0007CA24 File Offset: 0x0007AC24
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ModuloInt64()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ModuloInstruction.ModuloInt64>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuloInstruction.ModuloInt64.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001553 RID: 5459 RVA: 0x0007CA70 File Offset: 0x0007AC70
			// Note: this type is marked as 'beforefieldinit'.
			static ModuloInt64()
			{
				Il2CppClassPointerStore<ModuloInstruction.ModuloInt64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ModuloInstruction>.NativeClassPtr, "ModuloInt64");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ModuloInstruction.ModuloInt64>.NativeClassPtr);
				ModuloInstruction.ModuloInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuloInstruction.ModuloInt64>.NativeClassPtr, 100665965);
				ModuloInstruction.ModuloInt64.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuloInstruction.ModuloInt64>.NativeClassPtr, 100665966);
			}

			// Token: 0x06001554 RID: 5460 RVA: 0x0007C8AB File Offset: 0x0007AAAB
			public ModuloInt64(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000ECB RID: 3787
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000ECC RID: 3788
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000270 RID: 624
		public sealed class ModuloUInt16 : ModuloInstruction
		{
			// Token: 0x06001555 RID: 5461 RVA: 0x0007CAC4 File Offset: 0x0007ACC4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869350, XrefRangeEnd = 869352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuloInstruction.ModuloUInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001556 RID: 5462 RVA: 0x0007CB2C File Offset: 0x0007AD2C
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ModuloUInt16()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ModuloInstruction.ModuloUInt16>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuloInstruction.ModuloUInt16.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001557 RID: 5463 RVA: 0x0007CB78 File Offset: 0x0007AD78
			// Note: this type is marked as 'beforefieldinit'.
			static ModuloUInt16()
			{
				Il2CppClassPointerStore<ModuloInstruction.ModuloUInt16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ModuloInstruction>.NativeClassPtr, "ModuloUInt16");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ModuloInstruction.ModuloUInt16>.NativeClassPtr);
				ModuloInstruction.ModuloUInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuloInstruction.ModuloUInt16>.NativeClassPtr, 100665967);
				ModuloInstruction.ModuloUInt16.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuloInstruction.ModuloUInt16>.NativeClassPtr, 100665968);
			}

			// Token: 0x06001558 RID: 5464 RVA: 0x0007C8AB File Offset: 0x0007AAAB
			public ModuloUInt16(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000ECD RID: 3789
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000ECE RID: 3790
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000271 RID: 625
		public sealed class ModuloUInt32 : ModuloInstruction
		{
			// Token: 0x06001559 RID: 5465 RVA: 0x0007CBCC File Offset: 0x0007ADCC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869352, XrefRangeEnd = 869354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuloInstruction.ModuloUInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600155A RID: 5466 RVA: 0x0007CC34 File Offset: 0x0007AE34
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ModuloUInt32()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ModuloInstruction.ModuloUInt32>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuloInstruction.ModuloUInt32.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600155B RID: 5467 RVA: 0x0007CC80 File Offset: 0x0007AE80
			// Note: this type is marked as 'beforefieldinit'.
			static ModuloUInt32()
			{
				Il2CppClassPointerStore<ModuloInstruction.ModuloUInt32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ModuloInstruction>.NativeClassPtr, "ModuloUInt32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ModuloInstruction.ModuloUInt32>.NativeClassPtr);
				ModuloInstruction.ModuloUInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuloInstruction.ModuloUInt32>.NativeClassPtr, 100665969);
				ModuloInstruction.ModuloUInt32.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuloInstruction.ModuloUInt32>.NativeClassPtr, 100665970);
			}

			// Token: 0x0600155C RID: 5468 RVA: 0x0007C8AB File Offset: 0x0007AAAB
			public ModuloUInt32(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000ECF RID: 3791
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000ED0 RID: 3792
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000272 RID: 626
		public sealed class ModuloUInt64 : ModuloInstruction
		{
			// Token: 0x0600155D RID: 5469 RVA: 0x0007CCD4 File Offset: 0x0007AED4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869354, XrefRangeEnd = 869356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuloInstruction.ModuloUInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600155E RID: 5470 RVA: 0x0007CD3C File Offset: 0x0007AF3C
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ModuloUInt64()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ModuloInstruction.ModuloUInt64>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuloInstruction.ModuloUInt64.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600155F RID: 5471 RVA: 0x0007CD88 File Offset: 0x0007AF88
			// Note: this type is marked as 'beforefieldinit'.
			static ModuloUInt64()
			{
				Il2CppClassPointerStore<ModuloInstruction.ModuloUInt64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ModuloInstruction>.NativeClassPtr, "ModuloUInt64");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ModuloInstruction.ModuloUInt64>.NativeClassPtr);
				ModuloInstruction.ModuloUInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuloInstruction.ModuloUInt64>.NativeClassPtr, 100665971);
				ModuloInstruction.ModuloUInt64.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuloInstruction.ModuloUInt64>.NativeClassPtr, 100665972);
			}

			// Token: 0x06001560 RID: 5472 RVA: 0x0007C8AB File Offset: 0x0007AAAB
			public ModuloUInt64(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000ED1 RID: 3793
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000ED2 RID: 3794
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000273 RID: 627
		public sealed class ModuloSingle : ModuloInstruction
		{
			// Token: 0x06001561 RID: 5473 RVA: 0x0007CDDC File Offset: 0x0007AFDC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869356, XrefRangeEnd = 869358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuloInstruction.ModuloSingle.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001562 RID: 5474 RVA: 0x0007CE44 File Offset: 0x0007B044
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ModuloSingle()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ModuloInstruction.ModuloSingle>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuloInstruction.ModuloSingle.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001563 RID: 5475 RVA: 0x0007CE90 File Offset: 0x0007B090
			// Note: this type is marked as 'beforefieldinit'.
			static ModuloSingle()
			{
				Il2CppClassPointerStore<ModuloInstruction.ModuloSingle>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ModuloInstruction>.NativeClassPtr, "ModuloSingle");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ModuloInstruction.ModuloSingle>.NativeClassPtr);
				ModuloInstruction.ModuloSingle.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuloInstruction.ModuloSingle>.NativeClassPtr, 100665973);
				ModuloInstruction.ModuloSingle.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuloInstruction.ModuloSingle>.NativeClassPtr, 100665974);
			}

			// Token: 0x06001564 RID: 5476 RVA: 0x0007C8AB File Offset: 0x0007AAAB
			public ModuloSingle(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000ED3 RID: 3795
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000ED4 RID: 3796
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000274 RID: 628
		public sealed class ModuloDouble : ModuloInstruction
		{
			// Token: 0x06001565 RID: 5477 RVA: 0x0007CEE4 File Offset: 0x0007B0E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869358, XrefRangeEnd = 869360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuloInstruction.ModuloDouble.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001566 RID: 5478 RVA: 0x0007CF4C File Offset: 0x0007B14C
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ModuloDouble()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ModuloInstruction.ModuloDouble>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModuloInstruction.ModuloDouble.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001567 RID: 5479 RVA: 0x0007CF98 File Offset: 0x0007B198
			// Note: this type is marked as 'beforefieldinit'.
			static ModuloDouble()
			{
				Il2CppClassPointerStore<ModuloInstruction.ModuloDouble>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ModuloInstruction>.NativeClassPtr, "ModuloDouble");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ModuloInstruction.ModuloDouble>.NativeClassPtr);
				ModuloInstruction.ModuloDouble.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuloInstruction.ModuloDouble>.NativeClassPtr, 100665975);
				ModuloInstruction.ModuloDouble.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModuloInstruction.ModuloDouble>.NativeClassPtr, 100665976);
			}

			// Token: 0x06001568 RID: 5480 RVA: 0x0007C8AB File Offset: 0x0007AAAB
			public ModuloDouble(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000ED5 RID: 3797
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000ED6 RID: 3798
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
