using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Unity.Services.Core.Telemetry.Internal
{
	// Token: 0x02000015 RID: 21
	[Serializable]
	public sealed class Diagnostic : ValueType
	{
		// Token: 0x060000B2 RID: 178 RVA: 0x00005822 File Offset: 0x00003A22
		// Note: this type is marked as 'beforefieldinit'.
		static Diagnostic()
		{
			Il2CppClassPointerStore<Diagnostic>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Telemetry.dll", "Unity.Services.Core.Telemetry.Internal", "Diagnostic");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Diagnostic>.NativeClassPtr);
			Diagnostic.NativeFieldInfoPtr_Content = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Diagnostic>.NativeClassPtr, "Content");
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00003C67 File Offset: 0x00001E67
		public Diagnostic(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x0000585B File Offset: 0x00003A5B
		public Diagnostic()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Diagnostic>.NativeClassPtr))
		{
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00005870 File Offset: 0x00003A70
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x000058A4 File Offset: 0x00003AA4
		public unsafe IDictionary<string, string> Content
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Diagnostic.NativeFieldInfoPtr_Content);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary<string, string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Diagnostic.NativeFieldInfoPtr_Content), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400006D RID: 109
		private static readonly IntPtr NativeFieldInfoPtr_Content;
	}
}
