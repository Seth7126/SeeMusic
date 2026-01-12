using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x02000156 RID: 342
	[StructLayout(2)]
	public struct RuntimeLabel
	{
		// Token: 0x06000CBA RID: 3258 RVA: 0x0004E1DC File Offset: 0x0004C3DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 861109, RefRangeEnd = 861110, XrefRangeStart = 861109, XrefRangeEnd = 861109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RuntimeLabel(int index, int continuationStackDepth, int stackDepth)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref continuationStackDepth;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stackDepth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeLabel.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CBB RID: 3259 RVA: 0x0004E248 File Offset: 0x0004C448
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861110, XrefRangeEnd = 861124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeLabel.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000CBC RID: 3260 RVA: 0x0004E284 File Offset: 0x0004C484
		// Note: this type is marked as 'beforefieldinit'.
		static RuntimeLabel()
		{
			Il2CppClassPointerStore<RuntimeLabel>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "RuntimeLabel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RuntimeLabel>.NativeClassPtr);
			RuntimeLabel.NativeFieldInfoPtr_Index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeLabel>.NativeClassPtr, "Index");
			RuntimeLabel.NativeFieldInfoPtr_StackDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeLabel>.NativeClassPtr, "StackDepth");
			RuntimeLabel.NativeFieldInfoPtr_ContinuationStackDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeLabel>.NativeClassPtr, "ContinuationStackDepth");
			RuntimeLabel.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeLabel>.NativeClassPtr, 100664981);
			RuntimeLabel.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeLabel>.NativeClassPtr, 100664982);
		}

		// Token: 0x06000CBD RID: 3261 RVA: 0x0004E318 File Offset: 0x0004C518
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RuntimeLabel>.NativeClassPtr, ref this));
		}

		// Token: 0x04000943 RID: 2371
		private static readonly IntPtr NativeFieldInfoPtr_Index;

		// Token: 0x04000944 RID: 2372
		private static readonly IntPtr NativeFieldInfoPtr_StackDepth;

		// Token: 0x04000945 RID: 2373
		private static readonly IntPtr NativeFieldInfoPtr_ContinuationStackDepth;

		// Token: 0x04000946 RID: 2374
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0;

		// Token: 0x04000947 RID: 2375
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000948 RID: 2376
		[FieldOffset(0)]
		public readonly int Index;

		// Token: 0x04000949 RID: 2377
		[FieldOffset(4)]
		public readonly int StackDepth;

		// Token: 0x0400094A RID: 2378
		[FieldOffset(8)]
		public readonly int ContinuationStackDepth;
	}
}
