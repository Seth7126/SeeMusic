using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x02000159 RID: 345
	public class MethodInfoCallInstruction : CallInstruction
	{
		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06000CE1 RID: 3297 RVA: 0x0004EF88 File Offset: 0x0004D188
		public unsafe override int ArgumentCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MethodInfoCallInstruction.NativeMethodInfoPtr_get_ArgumentCount_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CE2 RID: 3298 RVA: 0x0004EFE4 File Offset: 0x0004D1E4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 778604, RefRangeEnd = 778609, XrefRangeStart = 778604, XrefRangeEnd = 778609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MethodInfoCallInstruction(MethodInfo target, int argumentCount)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MethodInfoCallInstruction>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref argumentCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodInfoCallInstruction.NativeMethodInfoPtr__ctor_Internal_Void_MethodInfo_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06000CE3 RID: 3299 RVA: 0x0004F05C File Offset: 0x0004D25C
		public unsafe override int ProducedStack
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861325, XrefRangeEnd = 861332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MethodInfoCallInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CE4 RID: 3300 RVA: 0x0004F0B8 File Offset: 0x0004D2B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861332, XrefRangeEnd = 861354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int Run(InterpretedFrame frame)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MethodInfoCallInstruction.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CE5 RID: 3301 RVA: 0x0004F12C File Offset: 0x0004D32C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 861366, RefRangeEnd = 861370, XrefRangeStart = 861354, XrefRangeEnd = 861366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<Object> GetArgs(InterpretedFrame frame, int first, int skip)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref first;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref skip;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MethodInfoCallInstruction.NativeMethodInfoPtr_GetArgs_Protected_Il2CppReferenceArray_1_Object_InterpretedFrame_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
		}

		// Token: 0x06000CE6 RID: 3302 RVA: 0x0004F1C0 File Offset: 0x0004D3C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861370, XrefRangeEnd = 861376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MethodInfoCallInstruction.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000CE7 RID: 3303 RVA: 0x0004F218 File Offset: 0x0004D418
		// Note: this type is marked as 'beforefieldinit'.
		static MethodInfoCallInstruction()
		{
			Il2CppClassPointerStore<MethodInfoCallInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "MethodInfoCallInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MethodInfoCallInstruction>.NativeClassPtr);
			MethodInfoCallInstruction.NativeFieldInfoPtr__target = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodInfoCallInstruction>.NativeClassPtr, "_target");
			MethodInfoCallInstruction.NativeFieldInfoPtr__argumentCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MethodInfoCallInstruction>.NativeClassPtr, "_argumentCount");
			MethodInfoCallInstruction.NativeMethodInfoPtr_get_ArgumentCount_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodInfoCallInstruction>.NativeClassPtr, 100665004);
			MethodInfoCallInstruction.NativeMethodInfoPtr__ctor_Internal_Void_MethodInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodInfoCallInstruction>.NativeClassPtr, 100665005);
			MethodInfoCallInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodInfoCallInstruction>.NativeClassPtr, 100665006);
			MethodInfoCallInstruction.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodInfoCallInstruction>.NativeClassPtr, 100665007);
			MethodInfoCallInstruction.NativeMethodInfoPtr_GetArgs_Protected_Il2CppReferenceArray_1_Object_InterpretedFrame_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodInfoCallInstruction>.NativeClassPtr, 100665008);
			MethodInfoCallInstruction.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MethodInfoCallInstruction>.NativeClassPtr, 100665009);
		}

		// Token: 0x06000CE8 RID: 3304 RVA: 0x0004F2E8 File Offset: 0x0004D4E8
		public MethodInfoCallInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06000CE9 RID: 3305 RVA: 0x0004F2F4 File Offset: 0x0004D4F4
		// (set) Token: 0x06000CEA RID: 3306 RVA: 0x0004F328 File Offset: 0x0004D528
		public unsafe MethodInfo _target
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodInfoCallInstruction.NativeFieldInfoPtr__target);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodInfoCallInstruction.NativeFieldInfoPtr__target), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06000CEB RID: 3307 RVA: 0x0004F350 File Offset: 0x0004D550
		// (set) Token: 0x06000CEC RID: 3308 RVA: 0x0004F378 File Offset: 0x0004D578
		public unsafe int _argumentCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodInfoCallInstruction.NativeFieldInfoPtr__argumentCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MethodInfoCallInstruction.NativeFieldInfoPtr__argumentCount)) = value;
			}
		}

		// Token: 0x04000965 RID: 2405
		private static readonly IntPtr NativeFieldInfoPtr__target;

		// Token: 0x04000966 RID: 2406
		private static readonly IntPtr NativeFieldInfoPtr__argumentCount;

		// Token: 0x04000967 RID: 2407
		private static readonly IntPtr NativeMethodInfoPtr_get_ArgumentCount_Public_Virtual_get_Int32_0;

		// Token: 0x04000968 RID: 2408
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_MethodInfo_Int32_0;

		// Token: 0x04000969 RID: 2409
		private static readonly IntPtr NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0;

		// Token: 0x0400096A RID: 2410
		private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

		// Token: 0x0400096B RID: 2411
		private static readonly IntPtr NativeMethodInfoPtr_GetArgs_Protected_Il2CppReferenceArray_1_Object_InterpretedFrame_Int32_Int32_0;

		// Token: 0x0400096C RID: 2412
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
