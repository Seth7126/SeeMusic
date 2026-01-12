using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x020002E1 RID: 737
	public sealed class CreateDelegateInstruction : Instruction
	{
		// Token: 0x0600181F RID: 6175 RVA: 0x00087ED8 File Offset: 0x000860D8
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 492325, RefRangeEnd = 492345, XrefRangeStart = 492325, XrefRangeEnd = 492345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CreateDelegateInstruction(LightDelegateCreator delegateCreator)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CreateDelegateInstruction>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(delegateCreator);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CreateDelegateInstruction.NativeMethodInfoPtr__ctor_Internal_Void_LightDelegateCreator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x06001820 RID: 6176 RVA: 0x00087F3C File Offset: 0x0008613C
		public unsafe override int ConsumedStack
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870699, XrefRangeEnd = 870701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CreateDelegateInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x06001821 RID: 6177 RVA: 0x00087F8C File Offset: 0x0008618C
		public unsafe override int ProducedStack
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CreateDelegateInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x06001822 RID: 6178 RVA: 0x00087FDC File Offset: 0x000861DC
		public unsafe override string InstructionName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870701, XrefRangeEnd = 870703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CreateDelegateInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001823 RID: 6179 RVA: 0x00088028 File Offset: 0x00086228
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870703, XrefRangeEnd = 870707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int Run(InterpretedFrame frame)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CreateDelegateInstruction.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001824 RID: 6180 RVA: 0x00088090 File Offset: 0x00086290
		// Note: this type is marked as 'beforefieldinit'.
		static CreateDelegateInstruction()
		{
			Il2CppClassPointerStore<CreateDelegateInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "CreateDelegateInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CreateDelegateInstruction>.NativeClassPtr);
			CreateDelegateInstruction.NativeFieldInfoPtr__creator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CreateDelegateInstruction>.NativeClassPtr, "_creator");
			CreateDelegateInstruction.NativeMethodInfoPtr__ctor_Internal_Void_LightDelegateCreator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CreateDelegateInstruction>.NativeClassPtr, 100666262);
			CreateDelegateInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CreateDelegateInstruction>.NativeClassPtr, 100666263);
			CreateDelegateInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CreateDelegateInstruction>.NativeClassPtr, 100666264);
			CreateDelegateInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CreateDelegateInstruction>.NativeClassPtr, 100666265);
			CreateDelegateInstruction.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CreateDelegateInstruction>.NativeClassPtr, 100666266);
		}

		// Token: 0x06001825 RID: 6181 RVA: 0x0004AD90 File Offset: 0x00048F90
		public CreateDelegateInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x06001826 RID: 6182 RVA: 0x00088138 File Offset: 0x00086338
		// (set) Token: 0x06001827 RID: 6183 RVA: 0x0008816C File Offset: 0x0008636C
		public unsafe LightDelegateCreator _creator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CreateDelegateInstruction.NativeFieldInfoPtr__creator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LightDelegateCreator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CreateDelegateInstruction.NativeFieldInfoPtr__creator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001053 RID: 4179
		private static readonly IntPtr NativeFieldInfoPtr__creator;

		// Token: 0x04001054 RID: 4180
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_LightDelegateCreator_0;

		// Token: 0x04001055 RID: 4181
		private static readonly IntPtr NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04001056 RID: 4182
		private static readonly IntPtr NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04001057 RID: 4183
		private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;

		// Token: 0x04001058 RID: 4184
		private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;
	}
}
