using System;
using System.Reflection;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Reflection
{
	// Token: 0x02000605 RID: 1541
	[DefaultMember("Item")]
	public sealed class ParameterModifier : ValueType
	{
		// Token: 0x06004740 RID: 18240 RVA: 0x0017F5D6 File Offset: 0x0017D7D6
		// Note: this type is marked as 'beforefieldinit'.
		static ParameterModifier()
		{
			Il2CppClassPointerStore<ParameterModifier>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "ParameterModifier");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParameterModifier>.NativeClassPtr);
			ParameterModifier.NativeFieldInfoPtr__byRef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParameterModifier>.NativeClassPtr, "_byRef");
		}

		// Token: 0x06004741 RID: 18241 RVA: 0x00007B0B File Offset: 0x00005D0B
		public ParameterModifier(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06004742 RID: 18242 RVA: 0x0017F60F File Offset: 0x0017D80F
		public ParameterModifier()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParameterModifier>.NativeClassPtr))
		{
		}

		// Token: 0x170010E6 RID: 4326
		// (get) Token: 0x06004743 RID: 18243 RVA: 0x0017F624 File Offset: 0x0017D824
		// (set) Token: 0x06004744 RID: 18244 RVA: 0x0017F658 File Offset: 0x0017D858
		public unsafe Il2CppStructArray<bool> _byRef
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParameterModifier.NativeFieldInfoPtr__byRef);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParameterModifier.NativeFieldInfoPtr__byRef), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003B7E RID: 15230
		private static readonly IntPtr NativeFieldInfoPtr__byRef;
	}
}
