using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace AudioSynthesis.Synthesis
{
	// Token: 0x02000012 RID: 18
	[StructLayout(2)]
	public struct PanComponent
	{
		// Token: 0x0600009F RID: 159 RVA: 0x00004924 File Offset: 0x00002B24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1124255, XrefRangeEnd = 1124261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PanComponent(float value, PanFormulaEnum formula)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref formula;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanComponent.NativeMethodInfoPtr__ctor_Public_Void_Single_PanFormulaEnum_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x0000497C File Offset: 0x00002B7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1124261, XrefRangeEnd = 1124269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PanComponent.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x000049B8 File Offset: 0x00002BB8
		// Note: this type is marked as 'beforefieldinit'.
		static PanComponent()
		{
			Il2CppClassPointerStore<PanComponent>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Synthesis", "PanComponent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PanComponent>.NativeClassPtr);
			PanComponent.NativeFieldInfoPtr_Left = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanComponent>.NativeClassPtr, "Left");
			PanComponent.NativeFieldInfoPtr_Right = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PanComponent>.NativeClassPtr, "Right");
			PanComponent.NativeMethodInfoPtr__ctor_Public_Void_Single_PanFormulaEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanComponent>.NativeClassPtr, 100663351);
			PanComponent.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PanComponent>.NativeClassPtr, 100663352);
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00004A38 File Offset: 0x00002C38
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<PanComponent>.NativeClassPtr, ref this));
		}

		// Token: 0x04000073 RID: 115
		private static readonly IntPtr NativeFieldInfoPtr_Left;

		// Token: 0x04000074 RID: 116
		private static readonly IntPtr NativeFieldInfoPtr_Right;

		// Token: 0x04000075 RID: 117
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_PanFormulaEnum_0;

		// Token: 0x04000076 RID: 118
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000077 RID: 119
		[FieldOffset(0)]
		public float Left;

		// Token: 0x04000078 RID: 120
		[FieldOffset(4)]
		public float Right;
	}
}
