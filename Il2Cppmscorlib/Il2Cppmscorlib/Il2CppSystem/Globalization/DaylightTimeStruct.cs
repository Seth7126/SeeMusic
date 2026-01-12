using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Globalization
{
	// Token: 0x02000669 RID: 1641
	[StructLayout(2)]
	public struct DaylightTimeStruct
	{
		// Token: 0x06004DDC RID: 19932 RVA: 0x001A6C98 File Offset: 0x001A4E98
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1349964, RefRangeEnd = 1349965, XrefRangeStart = 1349964, XrefRangeEnd = 1349964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DaylightTimeStruct(DateTime start, DateTime end, TimeSpan delta)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref start;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delta;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DaylightTimeStruct.NativeMethodInfoPtr__ctor_Public_Void_DateTime_DateTime_TimeSpan_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004DDD RID: 19933 RVA: 0x001A6D04 File Offset: 0x001A4F04
		// Note: this type is marked as 'beforefieldinit'.
		static DaylightTimeStruct()
		{
			Il2CppClassPointerStore<DaylightTimeStruct>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Globalization", "DaylightTimeStruct");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DaylightTimeStruct>.NativeClassPtr);
			DaylightTimeStruct.NativeFieldInfoPtr_Start = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DaylightTimeStruct>.NativeClassPtr, "Start");
			DaylightTimeStruct.NativeFieldInfoPtr_End = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DaylightTimeStruct>.NativeClassPtr, "End");
			DaylightTimeStruct.NativeFieldInfoPtr_Delta = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DaylightTimeStruct>.NativeClassPtr, "Delta");
			DaylightTimeStruct.NativeMethodInfoPtr__ctor_Public_Void_DateTime_DateTime_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DaylightTimeStruct>.NativeClassPtr, 100673765);
		}

		// Token: 0x06004DDE RID: 19934 RVA: 0x001A6D84 File Offset: 0x001A4F84
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DaylightTimeStruct>.NativeClassPtr, ref this));
		}

		// Token: 0x040041F6 RID: 16886
		private static readonly IntPtr NativeFieldInfoPtr_Start;

		// Token: 0x040041F7 RID: 16887
		private static readonly IntPtr NativeFieldInfoPtr_End;

		// Token: 0x040041F8 RID: 16888
		private static readonly IntPtr NativeFieldInfoPtr_Delta;

		// Token: 0x040041F9 RID: 16889
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DateTime_DateTime_TimeSpan_0;

		// Token: 0x040041FA RID: 16890
		[FieldOffset(0)]
		public readonly DateTime Start;

		// Token: 0x040041FB RID: 16891
		[FieldOffset(8)]
		public readonly DateTime End;

		// Token: 0x040041FC RID: 16892
		[FieldOffset(16)]
		public readonly TimeSpan Delta;
	}
}
