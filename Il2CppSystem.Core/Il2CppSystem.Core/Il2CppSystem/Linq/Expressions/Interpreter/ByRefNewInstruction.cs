using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x02000290 RID: 656
	public class ByRefNewInstruction : NewInstruction
	{
		// Token: 0x06001616 RID: 5654 RVA: 0x0007FB94 File Offset: 0x0007DD94
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 861379, RefRangeEnd = 861381, XrefRangeStart = 861379, XrefRangeEnd = 861381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ByRefNewInstruction(ConstructorInfo target, int argumentCount, Il2CppReferenceArray<ByRefUpdater> byrefArgs)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ByRefNewInstruction>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref argumentCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(byrefArgs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ByRefNewInstruction.NativeMethodInfoPtr__ctor_Internal_Void_ConstructorInfo_Int32_Il2CppReferenceArray_1_ByRefUpdater_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x06001617 RID: 5655 RVA: 0x0007FC24 File Offset: 0x0007DE24
		public unsafe override string InstructionName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869643, XrefRangeEnd = 869645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ByRefNewInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001618 RID: 5656 RVA: 0x0007FC7C File Offset: 0x0007DE7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869645, XrefRangeEnd = 869652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int Run(InterpretedFrame frame)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ByRefNewInstruction.NativeMethodInfoPtr_Run_Public_Virtual_Final_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001619 RID: 5657 RVA: 0x0007FCE4 File Offset: 0x0007DEE4
		// Note: this type is marked as 'beforefieldinit'.
		static ByRefNewInstruction()
		{
			Il2CppClassPointerStore<ByRefNewInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "ByRefNewInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ByRefNewInstruction>.NativeClassPtr);
			ByRefNewInstruction.NativeFieldInfoPtr__byrefArgs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ByRefNewInstruction>.NativeClassPtr, "_byrefArgs");
			ByRefNewInstruction.NativeMethodInfoPtr__ctor_Internal_Void_ConstructorInfo_Int32_Il2CppReferenceArray_1_ByRefUpdater_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ByRefNewInstruction>.NativeClassPtr, 100666048);
			ByRefNewInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ByRefNewInstruction>.NativeClassPtr, 100666049);
			ByRefNewInstruction.NativeMethodInfoPtr_Run_Public_Virtual_Final_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ByRefNewInstruction>.NativeClassPtr, 100666050);
		}

		// Token: 0x0600161A RID: 5658 RVA: 0x0007FD64 File Offset: 0x0007DF64
		public ByRefNewInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x0600161B RID: 5659 RVA: 0x0007FD70 File Offset: 0x0007DF70
		// (set) Token: 0x0600161C RID: 5660 RVA: 0x0007FDA4 File Offset: 0x0007DFA4
		public unsafe Il2CppReferenceArray<ByRefUpdater> _byrefArgs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ByRefNewInstruction.NativeFieldInfoPtr__byrefArgs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ByRefUpdater>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ByRefNewInstruction.NativeFieldInfoPtr__byrefArgs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000F36 RID: 3894
		private static readonly IntPtr NativeFieldInfoPtr__byrefArgs;

		// Token: 0x04000F37 RID: 3895
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ConstructorInfo_Int32_Il2CppReferenceArray_1_ByRefUpdater_0;

		// Token: 0x04000F38 RID: 3896
		private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;

		// Token: 0x04000F39 RID: 3897
		private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Final_Int32_InterpretedFrame_0;
	}
}
