using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x0200035F RID: 863
	[StructLayout(2)]
	public struct MatchResultInfo
	{
		// Token: 0x06002EF6 RID: 12022 RVA: 0x000DC104 File Offset: 0x000DA304
		[CallerCount(0)]
		public unsafe MatchResultInfo(bool success, PseudoStates triggerPseudoMask, PseudoStates dependencyPseudoMask)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref success;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref triggerPseudoMask;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dependencyPseudoMask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MatchResultInfo.NativeMethodInfoPtr__ctor_Public_Void_Boolean_PseudoStates_PseudoStates_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002EF7 RID: 12023 RVA: 0x000DC170 File Offset: 0x000DA370
		// Note: this type is marked as 'beforefieldinit'.
		static MatchResultInfo()
		{
			Il2CppClassPointerStore<MatchResultInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.StyleSheets", "MatchResultInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MatchResultInfo>.NativeClassPtr);
			MatchResultInfo.NativeFieldInfoPtr_success = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MatchResultInfo>.NativeClassPtr, "success");
			MatchResultInfo.NativeFieldInfoPtr_triggerPseudoMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MatchResultInfo>.NativeClassPtr, "triggerPseudoMask");
			MatchResultInfo.NativeFieldInfoPtr_dependencyPseudoMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MatchResultInfo>.NativeClassPtr, "dependencyPseudoMask");
			MatchResultInfo.NativeMethodInfoPtr__ctor_Public_Void_Boolean_PseudoStates_PseudoStates_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MatchResultInfo>.NativeClassPtr, 100668584);
		}

		// Token: 0x06002EF8 RID: 12024 RVA: 0x000DC1F0 File Offset: 0x000DA3F0
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<MatchResultInfo>.NativeClassPtr, ref this));
		}

		// Token: 0x04002141 RID: 8513
		private static readonly IntPtr NativeFieldInfoPtr_success;

		// Token: 0x04002142 RID: 8514
		private static readonly IntPtr NativeFieldInfoPtr_triggerPseudoMask;

		// Token: 0x04002143 RID: 8515
		private static readonly IntPtr NativeFieldInfoPtr_dependencyPseudoMask;

		// Token: 0x04002144 RID: 8516
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_PseudoStates_PseudoStates_0;

		// Token: 0x04002145 RID: 8517
		[FieldOffset(0)]
		[MarshalAs(4)]
		public readonly bool success;

		// Token: 0x04002146 RID: 8518
		[FieldOffset(4)]
		public readonly PseudoStates triggerPseudoMask;

		// Token: 0x04002147 RID: 8519
		[FieldOffset(8)]
		public readonly PseudoStates dependencyPseudoMask;
	}
}
