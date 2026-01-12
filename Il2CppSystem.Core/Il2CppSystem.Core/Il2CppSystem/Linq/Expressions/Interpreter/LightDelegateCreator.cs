using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.CompilerServices;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x0200020F RID: 527
	public sealed class LightDelegateCreator : Object
	{
		// Token: 0x060013B3 RID: 5043 RVA: 0x0006D678 File Offset: 0x0006B878
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 859384, RefRangeEnd = 859387, XrefRangeStart = 859384, XrefRangeEnd = 859387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LightDelegateCreator(Interpreter interpreter, LambdaExpression lambda)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LightDelegateCreator>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(interpreter);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lambda);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightDelegateCreator.NativeMethodInfoPtr__ctor_Internal_Void_Interpreter_LambdaExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x060013B4 RID: 5044 RVA: 0x0006D6F4 File Offset: 0x0006B8F4
		public unsafe Interpreter Interpreter
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightDelegateCreator.NativeMethodInfoPtr_get_Interpreter_Internal_get_Interpreter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Interpreter>(intPtr3) : null;
			}
		}

		// Token: 0x060013B5 RID: 5045 RVA: 0x0006D74C File Offset: 0x0006B94C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 867622, RefRangeEnd = 867625, XrefRangeStart = 867621, XrefRangeEnd = 867622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Delegate CreateDelegate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightDelegateCreator.NativeMethodInfoPtr_CreateDelegate_Public_Delegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Delegate>(intPtr3) : null;
		}

		// Token: 0x060013B6 RID: 5046 RVA: 0x0006D7A4 File Offset: 0x0006B9A4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 867638, RefRangeEnd = 867640, XrefRangeStart = 867625, XrefRangeEnd = 867638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Delegate CreateDelegate(Il2CppReferenceArray<IStrongBox> closure)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(closure);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightDelegateCreator.NativeMethodInfoPtr_CreateDelegate_Internal_Delegate_Il2CppReferenceArray_1_IStrongBox_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Delegate>(intPtr3) : null;
			}
		}

		// Token: 0x060013B7 RID: 5047 RVA: 0x0006D814 File Offset: 0x0006BA14
		// Note: this type is marked as 'beforefieldinit'.
		static LightDelegateCreator()
		{
			Il2CppClassPointerStore<LightDelegateCreator>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "LightDelegateCreator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LightDelegateCreator>.NativeClassPtr);
			LightDelegateCreator.NativeFieldInfoPtr__lambda = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightDelegateCreator>.NativeClassPtr, "_lambda");
			LightDelegateCreator.NativeFieldInfoPtr_field_Private_Interpreter_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightDelegateCreator>.NativeClassPtr, "<Interpreter>k__BackingField");
			LightDelegateCreator.NativeMethodInfoPtr__ctor_Internal_Void_Interpreter_LambdaExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightDelegateCreator>.NativeClassPtr, 100665763);
			LightDelegateCreator.NativeMethodInfoPtr_get_Interpreter_Internal_get_Interpreter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightDelegateCreator>.NativeClassPtr, 100665764);
			LightDelegateCreator.NativeMethodInfoPtr_CreateDelegate_Public_Delegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightDelegateCreator>.NativeClassPtr, 100665765);
			LightDelegateCreator.NativeMethodInfoPtr_CreateDelegate_Internal_Delegate_Il2CppReferenceArray_1_IStrongBox_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightDelegateCreator>.NativeClassPtr, 100665766);
		}

		// Token: 0x060013B8 RID: 5048 RVA: 0x00002075 File Offset: 0x00000275
		public LightDelegateCreator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x060013B9 RID: 5049 RVA: 0x0006D8BC File Offset: 0x0006BABC
		// (set) Token: 0x060013BA RID: 5050 RVA: 0x0006D8F0 File Offset: 0x0006BAF0
		public unsafe LambdaExpression _lambda
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightDelegateCreator.NativeFieldInfoPtr__lambda);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LambdaExpression>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightDelegateCreator.NativeFieldInfoPtr__lambda), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x060013BB RID: 5051 RVA: 0x0006D918 File Offset: 0x0006BB18
		// (set) Token: 0x060013BC RID: 5052 RVA: 0x0006D94C File Offset: 0x0006BB4C
		public unsafe Interpreter field_Private_Interpreter_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightDelegateCreator.NativeFieldInfoPtr_field_Private_Interpreter_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Interpreter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightDelegateCreator.NativeFieldInfoPtr_field_Private_Interpreter_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000D9B RID: 3483
		private static readonly IntPtr NativeFieldInfoPtr__lambda;

		// Token: 0x04000D9C RID: 3484
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Interpreter_0;

		// Token: 0x04000D9D RID: 3485
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Interpreter_LambdaExpression_0;

		// Token: 0x04000D9E RID: 3486
		private static readonly IntPtr NativeMethodInfoPtr_get_Interpreter_Internal_get_Interpreter_0;

		// Token: 0x04000D9F RID: 3487
		private static readonly IntPtr NativeMethodInfoPtr_CreateDelegate_Public_Delegate_0;

		// Token: 0x04000DA0 RID: 3488
		private static readonly IntPtr NativeMethodInfoPtr_CreateDelegate_Internal_Delegate_Il2CppReferenceArray_1_IStrongBox_0;
	}
}
