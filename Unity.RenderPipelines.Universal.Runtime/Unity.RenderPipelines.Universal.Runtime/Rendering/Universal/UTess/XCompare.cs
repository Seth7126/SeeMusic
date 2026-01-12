using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal.UTess
{
	// Token: 0x020001E5 RID: 485
	[StructLayout(2)]
	public struct XCompare
	{
		// Token: 0x0600201A RID: 8218 RVA: 0x0008B350 File Offset: 0x00089550
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 748088, RefRangeEnd = 748089, XrefRangeStart = 748088, XrefRangeEnd = 748088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Compare(double a, double b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XCompare.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_Double_Double_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600201B RID: 8219 RVA: 0x0008B3B6 File Offset: 0x000895B6
		// Note: this type is marked as 'beforefieldinit'.
		static XCompare()
		{
			Il2CppClassPointerStore<XCompare>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.UTess", "XCompare");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XCompare>.NativeClassPtr);
			XCompare.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XCompare>.NativeClassPtr, 100666021);
		}

		// Token: 0x0600201C RID: 8220 RVA: 0x0008B3EF File Offset: 0x000895EF
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<XCompare>.NativeClassPtr, ref this));
		}

		// Token: 0x0400166C RID: 5740
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_Double_Double_0;
	}
}
