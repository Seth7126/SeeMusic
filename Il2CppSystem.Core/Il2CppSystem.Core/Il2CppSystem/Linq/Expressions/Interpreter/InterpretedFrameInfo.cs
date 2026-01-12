using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x02000203 RID: 515
	public sealed class InterpretedFrameInfo : ValueType
	{
		// Token: 0x060012EA RID: 4842 RVA: 0x00068CF0 File Offset: 0x00066EF0
		[CallerCount(141)]
		[CachedScanResults(RefRangeStart = 4319, RefRangeEnd = 4460, XrefRangeStart = 4319, XrefRangeEnd = 4460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InterpretedFrameInfo(string methodName, DebugInfo info)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InterpretedFrameInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(methodName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InterpretedFrameInfo.NativeMethodInfoPtr__ctor_Public_Void_String_DebugInfo_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012EB RID: 4843 RVA: 0x00068D70 File Offset: 0x00066F70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865154, XrefRangeEnd = 865157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InterpretedFrameInfo.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060012EC RID: 4844 RVA: 0x00068DC0 File Offset: 0x00066FC0
		// Note: this type is marked as 'beforefieldinit'.
		static InterpretedFrameInfo()
		{
			Il2CppClassPointerStore<InterpretedFrameInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "InterpretedFrameInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InterpretedFrameInfo>.NativeClassPtr);
			InterpretedFrameInfo.NativeFieldInfoPtr__methodName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InterpretedFrameInfo>.NativeClassPtr, "_methodName");
			InterpretedFrameInfo.NativeFieldInfoPtr__debugInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InterpretedFrameInfo>.NativeClassPtr, "_debugInfo");
			InterpretedFrameInfo.NativeMethodInfoPtr__ctor_Public_Void_String_DebugInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterpretedFrameInfo>.NativeClassPtr, 100665639);
			InterpretedFrameInfo.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InterpretedFrameInfo>.NativeClassPtr, 100665640);
		}

		// Token: 0x060012ED RID: 4845 RVA: 0x0001C4B6 File Offset: 0x0001A6B6
		public InterpretedFrameInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060012EE RID: 4846 RVA: 0x00068E40 File Offset: 0x00067040
		public InterpretedFrameInfo()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InterpretedFrameInfo>.NativeClassPtr))
		{
		}

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x060012EF RID: 4847 RVA: 0x00068E54 File Offset: 0x00067054
		// (set) Token: 0x060012F0 RID: 4848 RVA: 0x00068E7D File Offset: 0x0006707D
		public unsafe string _methodName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InterpretedFrameInfo.NativeFieldInfoPtr__methodName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InterpretedFrameInfo.NativeFieldInfoPtr__methodName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x060012F1 RID: 4849 RVA: 0x00068EA4 File Offset: 0x000670A4
		// (set) Token: 0x060012F2 RID: 4850 RVA: 0x00068ED8 File Offset: 0x000670D8
		public unsafe DebugInfo _debugInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InterpretedFrameInfo.NativeFieldInfoPtr__debugInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InterpretedFrameInfo.NativeFieldInfoPtr__debugInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000D03 RID: 3331
		private static readonly IntPtr NativeFieldInfoPtr__methodName;

		// Token: 0x04000D04 RID: 3332
		private static readonly IntPtr NativeFieldInfoPtr__debugInfo;

		// Token: 0x04000D05 RID: 3333
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_DebugInfo_0;

		// Token: 0x04000D06 RID: 3334
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
