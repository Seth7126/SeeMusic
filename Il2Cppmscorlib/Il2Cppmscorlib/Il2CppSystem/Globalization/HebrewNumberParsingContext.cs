using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Globalization
{
	// Token: 0x0200066A RID: 1642
	[StructLayout(2)]
	public struct HebrewNumberParsingContext
	{
		// Token: 0x06004DDF RID: 19935 RVA: 0x001A6D98 File Offset: 0x001A4F98
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1349965, RefRangeEnd = 1349968, XrefRangeStart = 1349965, XrefRangeEnd = 1349965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HebrewNumberParsingContext(int result)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref result;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HebrewNumberParsingContext.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004DE0 RID: 19936 RVA: 0x001A6DE0 File Offset: 0x001A4FE0
		// Note: this type is marked as 'beforefieldinit'.
		static HebrewNumberParsingContext()
		{
			Il2CppClassPointerStore<HebrewNumberParsingContext>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Globalization", "HebrewNumberParsingContext");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HebrewNumberParsingContext>.NativeClassPtr);
			HebrewNumberParsingContext.NativeFieldInfoPtr_state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HebrewNumberParsingContext>.NativeClassPtr, "state");
			HebrewNumberParsingContext.NativeFieldInfoPtr_result = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HebrewNumberParsingContext>.NativeClassPtr, "result");
			HebrewNumberParsingContext.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HebrewNumberParsingContext>.NativeClassPtr, 100673766);
		}

		// Token: 0x06004DE1 RID: 19937 RVA: 0x001A6E4C File Offset: 0x001A504C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<HebrewNumberParsingContext>.NativeClassPtr, ref this));
		}

		// Token: 0x040041FD RID: 16893
		private static readonly IntPtr NativeFieldInfoPtr_state;

		// Token: 0x040041FE RID: 16894
		private static readonly IntPtr NativeFieldInfoPtr_result;

		// Token: 0x040041FF RID: 16895
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04004200 RID: 16896
		[FieldOffset(0)]
		public HebrewNumber.HS state;

		// Token: 0x04004201 RID: 16897
		[FieldOffset(4)]
		public int result;
	}
}
