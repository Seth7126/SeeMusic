using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x0200025B RID: 603
	public sealed class StoreLocalBoxedInstruction : LocalAccessInstruction
	{
		// Token: 0x060014A6 RID: 5286 RVA: 0x000799AC File Offset: 0x00077BAC
		[CallerCount(27)]
		[CachedScanResults(RefRangeStart = 606072, RefRangeEnd = 606099, XrefRangeStart = 606072, XrefRangeEnd = 606099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StoreLocalBoxedInstruction(int index)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StoreLocalBoxedInstruction>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StoreLocalBoxedInstruction.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x060014A7 RID: 5287 RVA: 0x00079A0C File Offset: 0x00077C0C
		public unsafe override int ConsumedStack
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StoreLocalBoxedInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x060014A8 RID: 5288 RVA: 0x00079A5C File Offset: 0x00077C5C
		public unsafe override string InstructionName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869070, XrefRangeEnd = 869072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StoreLocalBoxedInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060014A9 RID: 5289 RVA: 0x00079AA8 File Offset: 0x00077CA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869072, XrefRangeEnd = 869079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int Run(InterpretedFrame frame)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StoreLocalBoxedInstruction.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060014AA RID: 5290 RVA: 0x00079B10 File Offset: 0x00077D10
		// Note: this type is marked as 'beforefieldinit'.
		static StoreLocalBoxedInstruction()
		{
			Il2CppClassPointerStore<StoreLocalBoxedInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "StoreLocalBoxedInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StoreLocalBoxedInstruction>.NativeClassPtr);
			StoreLocalBoxedInstruction.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StoreLocalBoxedInstruction>.NativeClassPtr, 100665888);
			StoreLocalBoxedInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StoreLocalBoxedInstruction>.NativeClassPtr, 100665889);
			StoreLocalBoxedInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StoreLocalBoxedInstruction>.NativeClassPtr, 100665890);
			StoreLocalBoxedInstruction.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StoreLocalBoxedInstruction>.NativeClassPtr, 100665891);
		}

		// Token: 0x060014AB RID: 5291 RVA: 0x00078C88 File Offset: 0x00076E88
		public StoreLocalBoxedInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000E64 RID: 3684
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_0;

		// Token: 0x04000E65 RID: 3685
		private static readonly IntPtr NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04000E66 RID: 3686
		private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;

		// Token: 0x04000E67 RID: 3687
		private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;
	}
}
