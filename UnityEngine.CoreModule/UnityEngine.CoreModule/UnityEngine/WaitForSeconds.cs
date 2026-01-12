using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x020005C3 RID: 1475
	public sealed class WaitForSeconds : YieldInstruction
	{
		// Token: 0x06001E97 RID: 7831 RVA: 0x000631B0 File Offset: 0x000613B0
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 821672, RefRangeEnd = 821682, XrefRangeStart = 821671, XrefRangeEnd = 821672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WaitForSeconds(float seconds)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WaitForSeconds>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref seconds;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaitForSeconds.NativeMethodInfoPtr__ctor_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001E98 RID: 7832 RVA: 0x00063210 File Offset: 0x00061410
		// Note: this type is marked as 'beforefieldinit'.
		static WaitForSeconds()
		{
			Il2CppClassPointerStore<WaitForSeconds>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "WaitForSeconds");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WaitForSeconds>.NativeClassPtr);
			WaitForSeconds.NativeFieldInfoPtr_m_Seconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaitForSeconds>.NativeClassPtr, "m_Seconds");
			WaitForSeconds.NativeMethodInfoPtr__ctor_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaitForSeconds>.NativeClassPtr, 100665572);
		}

		// Token: 0x06001E99 RID: 7833 RVA: 0x0005892F File Offset: 0x00056B2F
		public WaitForSeconds(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x06001E9A RID: 7834 RVA: 0x00063268 File Offset: 0x00061468
		// (set) Token: 0x06001E9B RID: 7835 RVA: 0x00063290 File Offset: 0x00061490
		public unsafe float m_Seconds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaitForSeconds.NativeFieldInfoPtr_m_Seconds);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaitForSeconds.NativeFieldInfoPtr_m_Seconds)) = value;
			}
		}

		// Token: 0x04001330 RID: 4912
		private static readonly IntPtr NativeFieldInfoPtr_m_Seconds;

		// Token: 0x04001331 RID: 4913
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_0;
	}
}
