using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x0200015A RID: 346
	public class ByRefMethodInfoCallInstruction : MethodInfoCallInstruction
	{
		// Token: 0x06000CED RID: 3309 RVA: 0x0004F39C File Offset: 0x0004D59C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 861379, RefRangeEnd = 861381, XrefRangeStart = 861376, XrefRangeEnd = 861379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ByRefMethodInfoCallInstruction(MethodInfo target, int argumentCount, Il2CppReferenceArray<ByRefUpdater> byrefArgs)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ByRefMethodInfoCallInstruction>.NativeClassPtr))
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ByRefMethodInfoCallInstruction.NativeMethodInfoPtr__ctor_Internal_Void_MethodInfo_Int32_Il2CppReferenceArray_1_ByRefUpdater_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06000CEE RID: 3310 RVA: 0x0004F42C File Offset: 0x0004D62C
		public unsafe override int ProducedStack
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861381, XrefRangeEnd = 861388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ByRefMethodInfoCallInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x0004F488 File Offset: 0x0004D688
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861388, XrefRangeEnd = 861414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int Run(InterpretedFrame frame)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ByRefMethodInfoCallInstruction.NativeMethodInfoPtr_Run_Public_Virtual_Final_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CF0 RID: 3312 RVA: 0x0004F4F0 File Offset: 0x0004D6F0
		// Note: this type is marked as 'beforefieldinit'.
		static ByRefMethodInfoCallInstruction()
		{
			Il2CppClassPointerStore<ByRefMethodInfoCallInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "ByRefMethodInfoCallInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ByRefMethodInfoCallInstruction>.NativeClassPtr);
			ByRefMethodInfoCallInstruction.NativeFieldInfoPtr__byrefArgs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ByRefMethodInfoCallInstruction>.NativeClassPtr, "_byrefArgs");
			ByRefMethodInfoCallInstruction.NativeMethodInfoPtr__ctor_Internal_Void_MethodInfo_Int32_Il2CppReferenceArray_1_ByRefUpdater_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ByRefMethodInfoCallInstruction>.NativeClassPtr, 100665010);
			ByRefMethodInfoCallInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ByRefMethodInfoCallInstruction>.NativeClassPtr, 100665011);
			ByRefMethodInfoCallInstruction.NativeMethodInfoPtr_Run_Public_Virtual_Final_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ByRefMethodInfoCallInstruction>.NativeClassPtr, 100665012);
		}

		// Token: 0x06000CF1 RID: 3313 RVA: 0x0004F570 File Offset: 0x0004D770
		public ByRefMethodInfoCallInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06000CF2 RID: 3314 RVA: 0x0004F57C File Offset: 0x0004D77C
		// (set) Token: 0x06000CF3 RID: 3315 RVA: 0x0004F5B0 File Offset: 0x0004D7B0
		public unsafe Il2CppReferenceArray<ByRefUpdater> _byrefArgs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ByRefMethodInfoCallInstruction.NativeFieldInfoPtr__byrefArgs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ByRefUpdater>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ByRefMethodInfoCallInstruction.NativeFieldInfoPtr__byrefArgs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400096D RID: 2413
		private static readonly IntPtr NativeFieldInfoPtr__byrefArgs;

		// Token: 0x0400096E RID: 2414
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_MethodInfo_Int32_Il2CppReferenceArray_1_ByRefUpdater_0;

		// Token: 0x0400096F RID: 2415
		private static readonly IntPtr NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04000970 RID: 2416
		private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Final_Int32_InterpretedFrame_0;
	}
}
